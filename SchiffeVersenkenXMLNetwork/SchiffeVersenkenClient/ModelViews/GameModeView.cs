using SchiffeVersenkenClient.Model;
using SchiffeVersenkenClient.Network;
using SchiffeVersenkenClient.Util;
using System.ComponentModel;
using System.Diagnostics;
using System.Net.Sockets;
using System.Numerics;
using System.Windows;
using System.Windows.Input;

namespace SchiffeVersenkenClient.ModelViews
{
    /// <summary>
    /// Haupt-ViewModel fuer das Spiel.
    /// Verbindet GameModel, Netzwerk (Transfer/Receiver) und die Views.
    /// Implementiert Receiver um XML-Nachrichten zu empfangen.
    /// </summary>
    public class GameModeView : INotifyPropertyChanged, Receiver
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private readonly GameModel model = new();

        // Die Netzwerk-Verbindung zum Server (null bis verbunden)
        private Transfer? transfer;

        // Listen fuer die zwei Spielfeld-Views
        public List<CellModelView> OwnCells { get; } = new();
        public List<CellModelView> EnemyCells { get; } = new();

        // Commands fuer die Buttons
        public ICommand PlaceShipCommand { get; }
        public ICommand ShootCommand { get; }
        public ICommand HostCommand { get; }
        public ICommand JoinCommand { get; }

        // Merkt sich welche Zelle wir gerade beschossen haben (fuer das Ergebnis)
        private CellModelView? pendingShot;

        // Ist der Gegner bereit? (hat alle Schiffe platziert)
        private bool enemyReady;

        // Sind wir verbunden?
        private bool isConnected;

        // Eingabefeld: Port
        private string _port = "5000";
        public string Port
        {
            get => _port;
            set { _port = value; OnPropertyChanged(nameof(Port)); }
        }

        // Eingabefeld: IP-Adresse des Servers
        private string _ip = "127.0.0.1";
        public string IpAddress
        {
            get => _ip;
            set { _ip = value; OnPropertyChanged(nameof(IpAddress)); }
        }

        // Statustext der unten im Fenster angezeigt wird
        private string _statusText = "Verbinde dich zuerst mit dem Server!";
        public string StatusText
        {
            get => _statusText;
            set { _statusText = value; OnPropertyChanged(nameof(StatusText)); }
        }

        public GameModeView()
        {
            // CellModelViews fuer beide Bretter erstellen
            foreach (var cell in model.ownBrett.CellList)
                OwnCells.Add(new CellModelView(cell, true));

            foreach (var cell in model.enemyBrett.CellList)
                EnemyCells.Add(new CellModelView(cell, false));

            // Commands einrichten
            PlaceShipCommand = new RelayCommand<CellModelView>(
                execute: PlaceShip,
                canExecute: cell => model.currentPhase == GAMESTATE.PLACE
                                    && cell.State == CELLSTATE.EMPTY
                                    && isConnected
            );

            ShootCommand = new RelayCommand<CellModelView>(
                execute: Shoot,
                canExecute: cell => model.currentPhase == GAMESTATE.PLAY
                                    && cell.State == CELLSTATE.EMPTY
                                    && model.isMyTurn
            );

            // Verbinden-Button: Verbindet sich mit dem Server
            HostCommand = new RelayCommand(
                execute: () => ConnectToServer(),
                canExecute: () => !isConnected
            );

            // Join-Button macht dasselbe (beide verbinden sich zum Server)
            JoinCommand = new RelayCommand(
                execute: () => ConnectToServer(),
                canExecute: () => !isConnected
            );
        }

        // ──────────────────────────────────────
        // Verbindung zum Server herstellen
        // ──────────────────────────────────────

        /// <summary>
        /// Verbindet sich per TCP zum Server und startet den Empfang.
        /// </summary>
        private void ConnectToServer()
        {
            try
            {
                int port = int.Parse(Port);
                StatusText = $"Verbinde zu {IpAddress}:{port}...";

                // TCP-Verbindung zum Server aufbauen
                TcpClient client = new TcpClient();
                client.Connect(IpAddress, port);

                // Transfer erstellt und Empfangs-Thread gestartet
                transfer = new Transfer(client, this);
                transfer.Start();

                isConnected = true;
                model.isMyTurn = false;
                StatusText = "Verbunden! Platziere deine Schiffe!";
            }
            catch (Exception ex)
            {
                StatusText = $"Verbindung fehlgeschlagen: {ex.Message}";
            }
        }

        // ──────────────────────────────────────
        // Receiver-Interface: Nachrichten vom Server empfangen
        // ──────────────────────────────────────

        /// <summary>
        /// Wird aufgerufen wenn eine XML-Nachricht vom Server ankommt.
        /// Muss auf den UI-Thread wechseln weil WPF das erfordert.
        /// </summary>
        public void ReceiveMessage(MSG m, Transfer t)
        {
            // Auf UI-Thread wechseln
            App.Current.Dispatcher.Invoke(() =>
            {
                switch (m.Type)
                {
                    case "SHOOT":
                        // Gegner hat auf uns geschossen
                        HandleEnemyShoot(m);
                        break;

                    case "RESULT":
                        // Ergebnis unseres Schusses
                        HandleShootResult(m);
                        break;

                    case "READY":
                        // Gegner hat alle Schiffe platziert
                        HandleEnemyReady();
                        break;

                    case "START":
                        // Server sagt: Spiel beginnt, du bist dran (oder nicht)
                        HandleGameStart(m);
                        break;
                }
            });
        }

        /// <summary>
        /// Verbindung zum Server wurde getrennt.
        /// </summary>
        public void TransferDisconnected(Transfer t)
        {
            App.Current.Dispatcher.Invoke(() =>
            {
                isConnected = false;
                StatusText = "Verbindung zum Server verloren!";
            });
        }

        /// <summary>
        /// Debug-Ausgabe (wird in die Konsole geschrieben).
        /// </summary>
        public void AddDebugInfo(Transfer t, string m, bool sent)
        {
            Debug.WriteLine($"{(sent ? "GESENDET" : "EMPFANGEN")}: {m}");
        }

        // ──────────────────────────────────────
        // Nachrichten-Handler
        // ──────────────────────────────────────

        /// <summary>
        /// Gegner hat auf uns geschossen. Wir pruefen ob Treffer und senden Ergebnis zurueck.
        /// </summary>
        private void HandleEnemyShoot(MSG m)
        {
            int x = m.X;
            int y = m.Y;

            // Schuss auf eigenem Brett auswerten
            bool hit = model.ReceiveShoot(x, y);

            // Zelle in der View aktualisieren
            var cell = OwnCells.First(c => c.cell.Row == y && c.cell.Column == x);
            cell.Refresh();

            // Ergebnis an Server senden
            var result = new MSG { Type = "RESULT" };

            if (model.currentPhase == GAMESTATE.END)
            {
                // Alle Schiffe versenkt -> Spiel vorbei
                result.Data = "HIT:GAMEOVER";
                transfer?.Send(result);
                StatusText = "Du hast verloren!";
            }
            else
            {
                result.Data = hit ? "HIT" : "MISS";
                transfer?.Send(result);

                // Treffer = Gegner nochmal, Verfehlt = wir dran
                model.isMyTurn = !hit;
                StatusText = hit ? "Gegner hat getroffen! Gegner nochmal..." : "Gegner verfehlt - Dein Zug!";
            }
        }

        /// <summary>
        /// Ergebnis unseres Schusses ist vom Server gekommen.
        /// </summary>
        private void HandleShootResult(MSG m)
        {
            if (pendingShot == null) return;

            string result = m.Data;

            if (result.StartsWith("HIT"))
            {
                // Treffer!
                pendingShot.State = CELLSTATE.HIT;

                if (result == "HIT:GAMEOVER")
                {
                    model.currentPhase = GAMESTATE.END;
                    StatusText = "Du hast gewonnen!";
                }
                else
                {
                    model.isMyTurn = true; // Treffer = nochmal schiessen
                    StatusText = "Treffer! Nochmal!";
                }
            }
            else
            {
                // Verfehlt
                pendingShot.State = CELLSTATE.MISS;
                model.isMyTurn = false; // Gegner ist dran
                StatusText = "Verfehlt - Gegner ist dran...";
            }

            pendingShot = null;
        }

        /// <summary>
        /// Gegner hat alle Schiffe platziert.
        /// </summary>
        private void HandleEnemyReady()
        {
            enemyReady = true;

            // Wenn wir auch schon fertig sind, kann es losgehen
            if (model.currentPhase == GAMESTATE.PLAY)
            {
                StatusText = "Beide bereit! Warte auf Startsignal vom Server...";
            }
        }

        /// <summary>
        /// Server schickt das Startsignal: Wer faengt an?
        /// </summary>
        private void HandleGameStart(MSG m)
        {
            // Data = "YOUR_TURN" oder "ENEMY_TURN"
            model.isMyTurn = m.Data == "YOUR_TURN";
            StatusText = model.isMyTurn ? "Spiel startet! Dein Zug!" : "Spiel startet! Gegner beginnt...";
        }

        // ──────────────────────────────────────
        // Schiffe platzieren
        // ──────────────────────────────────────

        private List<CellModelView> currentShipCells = new();
        private readonly int[] shipSizes = { 2, 2, 2, 2, 3, 3, 3, 4, 4, 5 };
        private int currentShipIndex = 0;

        /// <summary>
        /// Platziert eine Zelle des aktuellen Schiffs.
        /// Wenn alle Zellen gesetzt sind, wird das Schiff im Model platziert.
        /// </summary>
        private void PlaceShip(CellModelView cell)
        {
            cell.State = CELLSTATE.SHIP;
            currentShipCells.Add(cell);

            int requiredSize = shipSizes[currentShipIndex];
            StatusText = $"Schiff {currentShipIndex + 1} ({requiredSize} Felder): " +
                         $"{currentShipCells.Count}/{requiredSize} gesetzt";

            // Schiff komplett?
            if (currentShipCells.Count == requiredSize)
            {
                // Positionen sammeln und ans Model geben
                List<Vector2> positions = [];
                foreach (var item in currentShipCells)
                {
                    positions.Add(new Vector2(item.cell.Column, item.cell.Row));
                }
                model.PlaceShips(positions);
                currentShipCells.Clear();
                currentShipIndex++;

                // Alle 10 Schiffe platziert?
                if (model.currentPhase == GAMESTATE.PLAY)
                {
                    // Server Bescheid sagen dass wir bereit sind
                    transfer?.Send(new MSG { Type = "READY" });

                    if (enemyReady)
                    {
                        StatusText = "Beide bereit! Warte auf Startsignal vom Server...";
                    }
                    else
                    {
                        model.isMyTurn = false;
                        StatusText = "Warte auf Gegner...";
                    }
                }
                else
                {
                    StatusText = $"Naechstes Schiff ({shipSizes[currentShipIndex]} Felder)";
                }
            }
        }

        // ──────────────────────────────────────
        // Schiessen
        // ──────────────────────────────────────

        /// <summary>
        /// Schiesst auf eine Zelle des Gegner-Bretts.
        /// Sendet den Schuss als XML-Nachricht zum Server.
        /// </summary>
        private void Shoot(CellModelView cell)
        {
            pendingShot = cell;
            model.isMyTurn = false;

            // Schuss-Nachricht an Server senden
            transfer?.Send(new MSG
            {
                Type = "SHOOT",
                X = cell.cell.Column,
                Y = cell.cell.Row
            });

            StatusText = "Warte auf Ergebnis...";
        }
    }
}
