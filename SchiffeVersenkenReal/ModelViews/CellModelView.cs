using SchiffeVersenkenReal.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Media;
using System.Text;

namespace SchiffeVersenkenReal.ModelViews
{
    public class CellModelView:INotifyPropertyChanged
    {
        public Cell cell;
        public bool isOwn {  get; set; }

        public void Refresh()
        {
            OnPropertyChanged(nameof(State));
            OnPropertyChanged(nameof(CellColor));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public CellModelView(Cell cell, bool isOwn)
        {
            this.cell = cell; 
            this.isOwn = isOwn;
        }

        public Brush CellColor => cell.state switch
        {
            CELLSTATE.SHIP => isOwn ? Brushes.Gray : Brushes.DarkBlue,
            CELLSTATE.HIT => Brushes.Red,
            CELLSTATE.MISS => Brushes.LightBlue,
            _ => Brushes.DarkBlue
        };

        public CELLSTATE State
        {
            get => cell.state;
            set {
                cell.state = value;
                Refresh();
            }
        }


    }
}
