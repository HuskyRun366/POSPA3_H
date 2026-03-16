using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchiffeVersenken.Models
{
    public enum FieldState
    {
        Water,
        OwnShip,
        Hit,
        Miss
    }

    public class FieldModel : INotifyPropertyChanged
    {
        public int Row { get; }
        public int Column { get; }

        private FieldState _state;
        public FieldState State
        {
            get => _state;
            set
            {
                _state = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(State)));
            }
        }

        public FieldModel(int row, int column)
        {
            Row = row;
            Column = column;
            State = FieldState.Water;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
