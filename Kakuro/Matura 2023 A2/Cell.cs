using Kakuro;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

public enum CellType
{
    Input,
    Sum,
    Inactiv,
    Empty
}


namespace Matura_2023_A2
{
    public class Cell
    {
        public int Horizontal {  get; set; }
        public int Vertical { get; set; }
        public CellType Type { get; set; }
        public TextBox Interactive { get; set; }
        public TextBlock Blocked { get; set; }
        public KakuroControl Sum { get; set; }

        public int Value { get; set; }

        public Cell(CellType type, int hori=0, int verti=0) 
        {
            Type = type;
            Horizontal = hori;
            Vertical = verti;
        }
    }
}
