using Gomoku.Model;

namespace Gomoku.Controller
{
    // Controller für Spiel gegen den Computer
    // Spieler ist Schwarz, Computer ist Weiß
    public class ComputerController : IGameController
    {
        private Board? board;
        private Random random = new();

        public void StartGame(Board board)
        {
            this.board = board;
            board.StatusText = "Du bist am Zug (Schwarz)";
        }

        public void CellClicked(int row, int col)
        {
            if (board == null || board.GameOver) return;
            // Nur der Spieler (Schwarz) darf klicken
            if (board.CurrentPlayer != CellState.Black) return;

            var cell = board.GetCell(row, col);
            if (cell.State != CellState.Empty) return;

            // Spielerzug setzen
            cell.State = CellState.Black;

            if (board.CheckWin(row, col))
            {
                board.StatusText = "Du hast gewonnen!";
                board.GameOver = true;
                return;
            }

            // Computer ist dran
            board.CurrentPlayer = CellState.White;
            board.StatusText = "Computer denkt...";
            ComputerMove();
        }

        // Einfache KI: versucht zu gewinnen, dann zu blocken, sonst neben bestehende Steine
        private void ComputerMove()
        {
            if (board == null) return;

            // 1. Kann der Computer gewinnen?
            var move = FindWinningMove(CellState.White);
            // 2. Muss der Computer den Spieler blocken?
            move ??= FindWinningMove(CellState.Black);
            // 3. Sonst: beste Position neben bestehenden Steinen
            move ??= FindBestMove();

            if (move == null)
            {
                board.StatusText = "Unentschieden!";
                board.GameOver = true;
                return;
            }

            var cell = board.GetCell(move.Value.row, move.Value.col);
            cell.State = CellState.White;

            if (board.CheckWin(move.Value.row, move.Value.col))
            {
                board.StatusText = "Computer hat gewonnen!";
                board.GameOver = true;
                return;
            }

            board.CurrentPlayer = CellState.Black;
            board.StatusText = "Du bist am Zug (Schwarz)";
        }

        // Sucht einen Zug der sofort 5 in einer Reihe ergibt
        private (int row, int col)? FindWinningMove(CellState player)
        {
            if (board == null) return null;
            foreach (var cell in board.Cells)
            {
                if (cell.State != CellState.Empty) continue;
                // Temporär setzen und prüfen
                cell.State = player;
                bool wins = board.CheckWin(cell.Row, cell.Col);
                cell.State = CellState.Empty;
                if (wins) return (cell.Row, cell.Col);
            }
            return null;
        }

        // Sucht die beste freie Zelle in der Nähe bestehender Steine
        private (int row, int col)? FindBestMove()
        {
            if (board == null) return null;

            (int row, int col)? best = null;
            int bestScore = -1;

            foreach (var cell in board.Cells)
            {
                if (cell.State != CellState.Empty) continue;

                // Zähle benachbarte belegte Zellen als Score
                int score = 0;
                for (int dr = -1; dr <= 1; dr++)
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        if (dr == 0 && dc == 0) continue;
                        int nr = cell.Row + dr, nc = cell.Col + dc;
                        if (nr >= 0 && nr < board.Size && nc >= 0 && nc < board.Size
                            && board.GetCell(nr, nc).State != CellState.Empty)
                            score++;
                    }

                // Leichter Zufall damit es nicht immer gleich spielt
                if (score > bestScore || (score == bestScore && random.Next(3) == 0))
                {
                    bestScore = score;
                    best = (cell.Row, cell.Col);
                }
            }

            // Falls Board komplett leer ist: Mitte wählen
            if (bestScore == 0)
                best = (board.Size / 2, board.Size / 2);

            return best;
        }

        public void Stop() { }
    }
}
