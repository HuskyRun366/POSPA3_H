using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Gomoku2
{
    public enum Player
    {
        None,
        Self,
        Other,
    }
    public class Cell : INotifyPropertyChanged
    {
        private Player _Player;
        public Player Player
        {
            get
            {
                return _Player;
            }
            set
            {
                _Player = value;
                PropertyChanged(this, new PropertyChangedEventArgs("Player"));
            }
        }// = Player.None;

        public event PropertyChangedEventHandler? PropertyChanged;
        //public Brush Color = Brushes.Pink;

        //public Ellipse ellipse { get; set; } = new();

    }
}
