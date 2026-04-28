using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Shapes;

namespace Gomoku2
{
    public abstract class IController
    {
        public abstract Field Feld { get; }
        public abstract Player EvalWinner(Cell clicked);
        public abstract bool ChangeCell(Cell cell);

        public abstract string MainEval(Cell cell);
        public Point cellCount(Cell cell)
        {
            Point Returner = new Point();
            int counter1 = 0;
            foreach (var item in Feld.field)
            {
                counter1 = 0;
                foreach (var item1 in item)
                {
                    if(ReferenceEquals(item1, cell))
                    {
                        Returner.X = counter1;
                    }
                    counter1++;
                }
            }

            for (int i = 0; i < Feld.Size; i++)
            {
                for (int j = 0; j < Feld.Size; j++)
                {
                    if (ReferenceEquals(Feld.field[j][i], cell))
                    {
                        Returner.Y = j;
                    }
                }
            }

            return Returner;
        }

        public List<Cell> getVertix(Cell cell)
        {
            List<Cell> cells = new List<Cell>();
            Point point = cellCount(cell);
            for (int i = 0; i < Feld.Size; i++)
            {
                cells.Add(Feld.field[i][point.X]);
            }

            return cells;
        }

        public List<Cell> getHoriz(Cell cell)
        {
            List<Cell> cells = new List<Cell>();
            Point point = cellCount(cell);
            for (int i = 0; i < Feld.Size; i++)
            {
                cells.Add(Feld.field[point.Y][i]);
            }

            return cells;
        }

        public List<Cell> getDiaLeft(Cell cell) 
        {
            List<Cell> cells = new List<Cell>();
            HashSet<Cell> seti = new();
            Point point = cellCount(cell);
            int count = 0;
            for (int i = 0; i < Feld.Size; i++)
            {
                try
                {
                    Cell celu = Feld.field[point.Y - i][point.X - i];
                }
                catch (Exception e) { count = 0; break; }
                //cells.Add(Feld.field[point.Y+1][point.X+1]);
            }
            for (int i = 0; i < Feld.Size; i++)
            {
                try
                {
                    Cell celu = Feld.field[point.Y + i][point.X + i];
                    cells.Add(celu);
                }
                catch (Exception e) { break; }
                //cells.Add(Feld.field[point.Y+1][point.X+1]);
            }

            return cells;
        }

        public List<Cell> getDiaRight(Cell cell)
        {
            List<Cell> cells = new List<Cell>();
            HashSet<Cell> seti = new();
            Point point = cellCount(cell);
            int count = 0;
            for (int i = 0; i < Feld.Size; i++)
            {
                try
                {
                    Cell celu = Feld.field[point.Y - i][point.X + i];
                }
                catch (Exception e) { count = 0; break; }
                //cells.Add(Feld.field[point.Y+1][point.X+1]);
            }
            for (int i = 0; i < Feld.Size; i++)
            {
                try
                {
                    Cell celu = Feld.field[point.Y + i][point.X - i];
                    cells.Add(celu);
                }
                catch (Exception e) { break; }
                //cells.Add(Feld.field[point.Y+1][point.X+1]);
            }

            return cells;
        }

        public abstract void SwitchPlayer();
    }
}
