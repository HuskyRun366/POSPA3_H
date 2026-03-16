using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace SchiffeVersenkenReal.Model
{
    public class Schiff
    {
        public ObservableCollection<Cell> Points = new();
        public bool isSunken() => Points.All(p => p.state == CELLSTATE.HIT);
        
    }
}
