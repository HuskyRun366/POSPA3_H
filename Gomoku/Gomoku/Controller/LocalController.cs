using Gomoku.Model;

namespace Gomoku.Controller
{
    // Controller für lokales Spiel: Mensch gegen Mensch am selben PC
    public class LocalController : IGameController
    {
        private Board? board;

        public void StartGame(Board board)
        {
            this.board = board;
            board.StatusText = "Schwarz ist am Zug";
        }

        public void CellClicked(int row, int col)
        {
            if (board == null || board.GameOver) return;

            var cell = board.GetCell(row, col);
            // Nur auf leere Zellen setzen
            if (cell.State != CellState.Empty) return;

            // Stein setzen
            cell.State = board.CurrentPlayer;

            // Gewinnprüfung
            if (board.CheckWin(row, col))
            {
                board.StatusText = $"{board.CurrentPlayer} hat gewonnen!";
                board.GameOver = true;
                return;
            }

            // Spieler wechseln
            board.CurrentPlayer = board.CurrentPlayer == CellState.Black
                ? CellState.White : CellState.Black;
            board.StatusText = $"{board.CurrentPlayer} ist am Zug";
        }

        public void Stop() { }
    }
}
