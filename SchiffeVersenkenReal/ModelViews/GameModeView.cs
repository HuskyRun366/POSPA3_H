using SchiffeVersenkenReal.Model;
using SchiffeVersenkenReal.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Numerics;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace SchiffeVersenkenReal.ModelViews
{
    public class GameModeView : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private readonly GameModel model = new();
        private readonly Netzwerk netzwerk = new();

        // Listen für die zwei Views
        public List<CellModelView> OwnCells { get; } = new();
        public List<CellModelView> EnemyCells { get; } = new();

        // Commands
        public ICommand PlaceShipCommand { get; }
        public ICommand ShootCommand { get; }
        public ICommand HostCommand { get; }
        public ICommand JoinCommand { get; }

        // Netzwerk-State
        private CellModelView? pendingShot;  // merkt sich welche Zelle wir gerade beschossen haben
        private bool isHost;
        private bool enemyReady;
        private bool isConnected;

        // Binding-Properties für die Eingabefelder
        private string _port = "5000";
        public string Port
        {
            get => _port;
            set { _port = value; OnPropertyChanged(nameof(Port)); }
        }

        private string _ip = "127.0.0.1";
        public string IpAddress
        {
            get => _ip;
            set { _ip = value; OnPropertyChanged(nameof(IpAddress)); }
        }

        public GameModeView()
        {
            foreach (var cell in model.ownBrett.CellList)
                OwnCells.Add(new CellModelView(cell, true));

            foreach (var cell in model.enemyBrett.CellList)
                EnemyCells.Add(new CellModelView(cell, false));

            PlaceShipCommand = new RelayCommand<CellModelView>(
                execute: PlaceShip,
                canExecute: cell => model.currentPhase == GAMESTATE.PLACE && cell.State == CELLSTATE.EMPTY && isConnected
                );

            ShootCommand = new RelayCommand<CellModelView>(
                execute: Shoot,
                canExecute: cell => model.currentPhase == GAMESTATE.PLAY && cell.State == CELLSTATE.EMPTY && model.isMyTurn
                );

            HostCommand = new RelayCommand(
                execute: () => HostGame(),
                canExecute: () => !isConnected
                );

            JoinCommand = new RelayCommand(
                execute: () => JoinGame(),
                canExecute: () => !isConnected
                );

            netzwerk.MessageReceived += OnMessageReceived;
        }

        // Status
        private string _statusText = "Verbinde dich zuerst!";
        public string StatusText
        {
            get => _statusText;
            set { _statusText = value; OnPropertyChanged(nameof(StatusText)); }
        }

        // ──────────────────────────────────────
        // c) Host / Join Methoden
        // ──────────────────────────────────────

        private async void HostGame()
        {
            int port = int.Parse(Port);
            StatusText = $"Warte auf Gegner (Port {port})...";
            await netzwerk.StartServer(port);

            isConnected = true;
            isHost = true;
            model.isMyTurn = false;
            StatusText = "Verbunden! Platziere deine Schiffe!";

            _ = netzwerk.StartReciving();
        }

        private async void JoinGame()
        {
            int port = int.Parse(Port);
            StatusText = $"Verbinde zu {IpAddress}:{port}...";
            await netzwerk.ConnectClient(IpAddress, port);

            isConnected = true;
            isHost = false;
            model.isMyTurn = false;
            StatusText = "Verbunden! Platziere deine Schiffe!";

            _ = netzwerk.StartReciving();
        }

        // ──────────────────────────────────────
        // b) Nachrichten vom Gegner verarbeiten
        // ──────────────────────────────────────

        private void OnMessageReceived(string message)
        {
            // Dispatcher.Invoke = zurück auf den UI-Thread, sonst crasht WPF
            App.Current.Dispatcher.Invoke(() =>
            {
                if (message.StartsWith("SHOOT:"))
                {
                    // Gegner hat auf uns geschossen
                    var parts = message.Substring(6).Split(',');
                    int x = int.Parse(parts[0]);
                    int y = int.Parse(parts[1]);

                    bool hit = model.ReceiveShoot(x, y);
                    var cell = OwnCells.First(c => c.cell.Row == y && c.cell.Column == x);
                    cell.Refresh();

                    if (model.currentPhase == GAMESTATE.END)
                    {
                        _ = netzwerk.SendMessage("RESULT:HIT:GAMEOVER");
                        StatusText = "Du hast verloren!";
                    }
                    else
                    {
                        _ = netzwerk.SendMessage(hit ? "RESULT:HIT" : "RESULT:MISS");
                        model.isMyTurn = !hit; // Treffer = Gegner nochmal, Verfehlt = wir dran
                        StatusText = hit ? "Gegner hat getroffen! Gegner nochmal..." : "Gegner verfehlt — Dein Zug!";
                    }
                }
                else if (message.StartsWith("RESULT:"))
                {
                    // Antwort auf unseren Schuss
                    string result = message.Substring(7);

                    if (pendingShot != null)
                    {
                        if (result.StartsWith("HIT"))
                        {
                            pendingShot.State = CELLSTATE.HIT;

                            if (result == "HIT:GAMEOVER")
                            {
                                model.currentPhase = GAMESTATE.END;
                                StatusText = "Du hast gewonnen!";
                            }
                            else
                            {
                                model.isMyTurn = true; // Treffer = nochmal schießen
                                StatusText = "Treffer! Nochmal!";
                            }
                        }
                        else
                        {
                            pendingShot.State = CELLSTATE.MISS;
                            model.isMyTurn = false; // Verfehlt = Gegner ist dran
                            StatusText = "Verfehlt — Gegner ist dran...";
                        }
                        pendingShot = null;
                    }
                }
                else if (message.StartsWith("READY"))
                {
                    // Gegner hat alle Schiffe platziert
                    enemyReady = true;
                    if (model.currentPhase == GAMESTATE.PLAY)
                    {
                        model.isMyTurn = isHost;
                        StatusText = isHost ? "Beide bereit! Dein Zug!" : "Beide bereit! Gegner beginnt...";
                    }
                }
            });
        }

        // ──────────────────────────────────────
        // Schiffe platzieren
        // ──────────────────────────────────────

        private List<CellModelView> currentShipCells = new();
        private readonly int[] shipSizes = { 2, 2, 2, 2, 3, 3, 3, 4, 4, 5 };
        private int currentShipIndex = 0;

        private void PlaceShip(CellModelView cell)
        {
            cell.State = CELLSTATE.SHIP;
            currentShipCells.Add(cell);

            int requiredSize = shipSizes[currentShipIndex];
            StatusText = $"Schiff {currentShipIndex + 1} ({requiredSize} Felder): " +
                         $"{currentShipCells.Count}/{requiredSize} gesetzt";

            if (currentShipCells.Count == requiredSize)
            {
                List<Vector2> pso = [];
                foreach (var item in currentShipCells)
                {
                    Vector2 temp = new Vector2();
                    temp.X = item.cell.Column;
                    temp.Y = item.cell.Row;
                    pso.Add(temp);
                }
                model.PlaceShips(pso);
                currentShipCells.Clear();
                currentShipIndex++;

                if (model.currentPhase == GAMESTATE.PLAY)
                {
                    // Alle Schiffe platziert — Gegner Bescheid sagen
                    _ = netzwerk.SendMessage("READY");

                    if (enemyReady)
                    {
                        model.isMyTurn = isHost;
                        StatusText = isHost ? "Beide bereit! Dein Zug!" : "Beide bereit! Gegner beginnt...";
                    }
                    else
                    {
                        model.isMyTurn = false;
                        StatusText = "Warte auf Gegner...";
                    }
                }
                else
                    StatusText = $"Nächstes Schiff ({shipSizes[currentShipIndex]} Felder)";
            }
        }

        // ──────────────────────────────────────
        // Schießen — schickt Schuss übers Netzwerk
        // ──────────────────────────────────────

        private async void Shoot(CellModelView cell)
        {
            pendingShot = cell;
            model.isMyTurn = false;
            await netzwerk.SendMessage($"SHOOT:{cell.cell.Column},{cell.cell.Row}");
            StatusText = "Warte auf Ergebnis...";
        }
    }
}
