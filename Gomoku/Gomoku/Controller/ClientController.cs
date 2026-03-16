using System.Net.Sockets;
using System.Windows;
using Gomoku.Model;
using Gomoku.Network;

namespace Gomoku.Controller
{
    // Controller für Netzwerk-Client: Verbindet sich mit Server
    // Client ist immer Weiß
    public class ClientController : IGameController, Receiver
    {
        private Board? board;
        private Transfer? transfer;
        private string serverIP;
        private bool myTurn = false;
        // Callback um das Board neu zu erstellen wenn die Größe vom Server kommt
        private Action<int>? onBoardSizeReceived;

        public ClientController(string ip, Action<int> onBoardSizeReceived)
        {
            serverIP = ip;
            this.onBoardSizeReceived = onBoardSizeReceived;
        }

        public void StartGame(Board board)
        {
            this.board = board;
            board.StatusText = "Verbinde mit Server...";

            // Verbindungs-Thread starten
            Thread connectThread = new(() => ConnectToServer());
            connectThread.IsBackground = true;
            connectThread.Start();
        }

        private void ConnectToServer()
        {
            try
            {
                TcpClient client = new TcpClient(serverIP, 12345);
                transfer = new Transfer(client, this);
                transfer.Start();
                // Warten auf SETTINGS-Nachricht vom Server
            }
            catch (Exception)
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    if (board != null)
                        board.StatusText = "Verbindung fehlgeschlagen!";
                });
            }
        }

        public void CellClicked(int row, int col)
        {
            if (board == null || board.GameOver || !myTurn) return;

            var cell = board.GetCell(row, col);
            if (cell.State != CellState.Empty) return;

            // Eigenen Zug setzen und senden
            cell.State = CellState.White;
            transfer?.Send(new MSG { Type = "MOVE", Row = row, Col = col });

            if (board.CheckWin(row, col))
            {
                board.StatusText = "Du hast gewonnen!";
                board.GameOver = true;
                return;
            }

            myTurn = false;
            board.CurrentPlayer = CellState.Black;
            board.StatusText = "Gegner ist am Zug...";
        }

        // Nachricht vom Server empfangen
        public void ReceiveMessage(MSG m, Transfer t)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                if (m.Type == "SETTINGS")
                {
                    // Spielfeldgröße vom Server übernehmen und Board neu erstellen
                    onBoardSizeReceived?.Invoke(m.BoardSize);
                    return;
                }

                if (board == null || board.GameOver) return;

                if (m.Type == "MOVE")
                {
                    // Gegnerzug setzen
                    var cell = board.GetCell(m.Row, m.Col);
                    cell.State = CellState.Black;

                    if (board.CheckWin(m.Row, m.Col))
                    {
                        board.StatusText = "Gegner hat gewonnen!";
                        board.GameOver = true;
                        return;
                    }

                    myTurn = true;
                    board.CurrentPlayer = CellState.White;
                    board.StatusText = "Du bist am Zug (Weiß)";
                }
            });
        }

        // Wird aufgerufen nachdem das Board mit der richtigen Größe erstellt wurde
        public void SetBoard(Board board)
        {
            this.board = board;
            board.StatusText = "Gegner ist am Zug...";
            myTurn = false;
        }

        public void TransferDisconnected(Transfer t)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                if (board != null && !board.GameOver)
                {
                    board.StatusText = "Verbindung getrennt!";
                    board.GameOver = true;
                }
            });
        }

        public void AddDebugInfo(Transfer t, String m, bool sent) { }

        public void Stop()
        {
            try { transfer?.Stop(); } catch { }
        }
    }
}
