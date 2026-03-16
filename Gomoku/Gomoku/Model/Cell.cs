using System.ComponentModel;

namespace Gomoku.Model
{
    // Mögliche Zustände einer Zelle
    public enum CellState
    {
        Empty,  // Leer
        Black,  // Spieler 1 (Schwarz)
        White   // Spieler 2 (Weiß)
    }

    // Eine einzelne Zelle am Spielfeld
    public class Cell : INotifyPropertyChanged
    {
        public int Row { get; set; }
        public int Col { get; set; }

        private CellState state = CellState.Empty;
        public CellState State
        {
            get => state;
            set
            {
                state = value;
                // UI benachrichtigen, dass sich der Zustand geändert hat
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(State)));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
