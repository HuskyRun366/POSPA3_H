using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Gomoku.Model
{
    // Das Spielbrett - enthält alle Zellen und den aktuellen Spielzustand
    public class Board : INotifyPropertyChanged
    {
        public int Size { get; }
        // Flache Liste aller Zellen (für UniformGrid-Binding)
        public ObservableCollection<Cell> Cells { get; } = new();

        private CellState currentPlayer = CellState.Black;
        // Welcher Spieler gerade am Zug ist
        public CellState CurrentPlayer
        {
            get => currentPlayer;
            set { currentPlayer = value; OnPropertyChanged(nameof(CurrentPlayer)); }
        }

        private string statusText = "Schwarz ist am Zug";
        // Statusanzeige für den Spieler
        public string StatusText
        {
            get => statusText;
            set { statusText = value; OnPropertyChanged(nameof(StatusText)); }
        }

        private bool gameOver = false;
        public bool GameOver
        {
            get => gameOver;
            set { gameOver = value; OnPropertyChanged(nameof(GameOver)); }
        }

        public Board(int size)
        {
            Size = size;
            // Alle Zellen erstellen (Zeile für Zeile)
            for (int r = 0; r < size; r++)
                for (int c = 0; c < size; c++)
                    Cells.Add(new Cell { Row = r, Col = c });
        }

        // Zelle an Position (row, col) holen
        public Cell GetCell(int row, int col)
        {
            return Cells[row * Size + col];
        }

        // Prüft ob ab Position (row, col) 5 gleiche Steine in eine Richtung liegen
        private int CountInDirection(int row, int col, int dr, int dc, CellState player)
        {
            int count = 0;
            int r = row + dr, c = col + dc;
            while (r >= 0 && r < Size && c >= 0 && c < Size && GetCell(r, c).State == player)
            {
                count++;
                r += dr;
                c += dc;
            }
            return count;
        }

        // Prüft ob der Spieler an Position (row, col) gewonnen hat
        public bool CheckWin(int row, int col)
        {
            CellState player = GetCell(row, col).State;
            if (player == CellState.Empty) return false;

            // 4 Richtungspaare prüfen: horizontal, vertikal, diagonal, anti-diagonal
            int[][] directions = [
                [0, 1],   // horizontal
                [1, 0],   // vertikal
                [1, 1],   // diagonal
                [1, -1]   // anti-diagonal
            ];

            foreach (var dir in directions)
            {
                // In beide Richtungen zählen + den Stein selbst
                int total = 1
                    + CountInDirection(row, col, dir[0], dir[1], player)
                    + CountInDirection(row, col, -dir[0], -dir[1], player);

                if (total >= 5) return true;
            }
            return false;
        }

        // Prüft ob das Brett voll ist (Unentschieden)
        public bool IsFull()
        {
            foreach (var cell in Cells)
                if (cell.State == CellState.Empty) return true;
            return false;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
