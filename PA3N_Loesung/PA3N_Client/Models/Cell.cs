using System.ComponentModel;

namespace PA3N_Client.Models
{
    public class Cell : INotifyPropertyChanged
    {
        public int X { get; set; }
        public int Y { get; set; }

        private int _value = -1;
        public int Value
        {
            get => _value;
            set
            {
                _value = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
            }
        }

        public Cell(int x, int y)
        {
            X = x;
            Y = y;
            Value = -1;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
