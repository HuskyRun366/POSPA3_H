using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Gomoku2
{
    public class Field
    {
        public List<List<Cell>> field { get; set; } = new();
        public bool HasWon;
        public bool IsTurn { get; set; }
        public Player currentPlayer {  get; set; } = Player.None;

        public int Size { get; set; }

        public Player Winner { get; set; } = Player.None;
    }
}
