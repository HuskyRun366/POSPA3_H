using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Numerics;
using System.Text;
using System.Windows.Controls;
using System.Windows.Shapes;

namespace SchiffeVersenkenReal.Model
{
   public class Brett
    {
        public ObservableCollection<Cell> CellList = [];
        public ObservableCollection<Schiff> Schiffe = [];
        public bool AllShipsSunk() => Schiffe.All(s => s.isSunken());

        public Brett()
        { 
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    CellList.Add(new Cell(i,j));
                }
            }
        }

        public void placeShip(Schiff schiff, List<Vector2> points)
        {
            foreach (var item in points)
            {
                var cell = GetCell((int) item.X,(int) item.Y);
                cell.state = CELLSTATE.SHIP;
                schiff.Points.Add(cell);
            }
            Schiffe.Add(schiff);
        }

        public bool attack(int x, int y)
        {
            var cell = GetCell(x, y);
            cell.state = cell.HasShip ? CELLSTATE.HIT : CELLSTATE.MISS;
            return cell.state == CELLSTATE.HIT;
        }

        public Cell GetCell(int x, int y)
        {
            return CellList.FirstOrDefault(c => c.Row == y && c.Column == x);
        }
    }
}
