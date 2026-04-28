using System;
using System.Collections.Generic;
using System.Text;

namespace Matura_2023_A2
{
    public class Field
    {
        public int Row { get; set; }
        public int Column { get; set; }
        public List<List<Cell>> cells { get; set; }

        public Field()
        {
            cells = new List<List<Cell>>();
        }
    }
}
