using System.Net;
using System.Net.Sockets;
using System.Windows;
using Gomoku.Model;
using Gomoku.Network;

namespace Gomoku.Controller
{
    // Controller für Netzwerk-Server: Wartet auf einen Client und spielt gegen ihn
    // Server ist immer Schwarz (beginnt)
    public class ServerController : IGameController, Receiver
    {
        private Board? board;
        private TcpListener? listener;
        private Transfer? transfer;
        private bool myTurn = true;

        public void StartGame(Board board)
        {
            this.board = board;
            board.StatusText = "Warte auf Gegner (Port 12345)...";

            // Server-Thread starten um auf Client zu warten
            Thread serverThread = new(() => WaitForClient());
            serverThread.IsBackground = true;
            serverThread.Start();
        }

        private void WaitForClient()
        {
            try
            {
                listener = new TcpListener(IPAddress.Any, 12345);
                listener.Start();
                TcpClient client = listener.AcceptTcpClient();
                transfer = new Transfer(client, this);
                transfer.Start();

                // Spielfeldgröße an Client senden
                transfer.Send(new MSG { Type = "SETTINGS", BoardSize = board!.Size });

                // Auf UI-Thread: Spiel starten
                Application.Current.Dispatcher.Invoke(() =>
                {
                    board.StatusText = "Du bist am Zug (Schwarz)";
                    myTurn = true;
                });
            }
            catch (Exception) { }
        }

        public void CellClicked(int row, int col)
        {
            if (board == null || board.GameOver || !myTurn) return;

            var cell = board.GetCell(row, col);
            if (cell.State != CellState.Empty) return;

            // Eigenen Zug setzen und senden
            cell.State = CellState.Black;
            transfer?.Send(new MSG { Type = "MOVE", Row = row, Col = col });

            if (board.CheckWin(row, col))
            {
                board.StatusText = "Du hast gewonnen!";
                board.GameOver = true;
                return;
            }

            myTurn = false;
            board.CurrentPlayer = CellState.White;
            board.StatusText = "Gegner ist am Zug...";
        }

        // Nachricht vom Client empfangen (wird auf Netzwerk-Thread aufgerufen)
        public void ReceiveMessage(MSG m, Transfer t)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                if (board == null || board.GameOver) return;

                if (m.Type == "MOVE")
                {
                    // Gegnerzug setzen
                    var cell = board.GetCell(m.Row, m.Col);
                    cell.State = CellState.White;

                    if (board.CheckWin(m.Row, m.Col))
                    {
                        board.StatusText = "Gegner hat gewonnen!";
                        board.GameOver = true;
                        return;
                    }

                    myTurn = true;
                    board.CurrentPlayer = CellState.Black;
                    board.StatusText = "Du bist am Zug (Schwarz)";
                }
            });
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
            try { listener?.Stop(); } catch { }
        }
    }
}
