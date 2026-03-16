using System;
using System.Collections.Generic;
using System.Text;

namespace SchiffeVersenkenReal.Model
{
    public enum CELLSTATE
    {
        HIT,
        SHIP,
        MISS,
        EMPTY
    }
    public class Cell
    {
        public CELLSTATE state { get; set; } = CELLSTATE.EMPTY;

        public int Row {  get; set; }
        public int Column { get; set; }

        public bool HasShip => state == CELLSTATE.SHIP || state == CELLSTATE.HIT;

        public Cell(int row, int column)
        {
            this.Row = row;
            this.Column = column;
        }
        
    }
}
