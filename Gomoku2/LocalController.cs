using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;

namespace Gomoku2
{
    class LocalController : IController
    {
        public override Field Feld { get; } = new Field();

        public LocalController(int size) 
        {
            Feld.Size = size;
            Feld.currentPlayer = Player.Self;
            for (int i = 0; i < Feld.Size; i++)
            {
                Feld.field.Add(new List<Cell>());
                for (int j = 0; j < Feld.Size; j++)
                {
                    Feld.field[i].Add(new Cell());
                }
            }
        }
        public override bool ChangeCell(Cell cell)
        {
            if(cell.Player == Player.None)
            {
                cell.Player = Feld.currentPlayer;
                //cell.ChangeImg();
                return true;
            }
            return false;
            //throw new NotImplementedException();
        }

        public override Player EvalWinner(Cell clicked)
        {
            int SelfNormalCount = Math.Max(getVertix(clicked).Where(s => s.Player == Player.Self).Count(), getHoriz(clicked).Where(s => s.Player == Player.Self).Count());
            int SelfStrangeCount = Math.Max(getDiaLeft(clicked).Where(s=>s.Player == Player.Self).Count(), getDiaRight(clicked).Where(s => s.Player == Player.Self).Count());
            int SelfMax = Math.Max(SelfStrangeCount,SelfNormalCount);
            int OtherNormalCount = Math.Max(getVertix(clicked).Where(s => s.Player == Player.Other).Count(), getHoriz(clicked).Where(s => s.Player == Player.Other).Count());
            int OtherStrangeCount = Math.Max(getDiaLeft(clicked).Where(s => s.Player == Player.Other).Count(), getDiaRight(clicked).Where(s => s.Player == Player.Other).Count());
            int OtherMax = Math.Max(OtherNormalCount,OtherStrangeCount);

            if(SelfMax == 5)
            {
                return Player.Self;
            }
            if (OtherMax == 5)
            {
                return Player.Other;
            }
            return Player.None;
        }

        public override void SwitchPlayer()
        {
            if(Feld.currentPlayer == Player.Self)
            {
                Feld.currentPlayer = Player.Other;
                return;
            }
            Feld.currentPlayer = Player.Self;
            //throw new NotImplementedException();
        }

        public override string MainEval(Cell cell)
        {
            if (cell.Player == Player.None)
            {
                //cell.Player = Player.Self;
                if (!ChangeCell(cell))
                {
                    //MessageBox.Show("Zelle belegt");
                    return "Zelle belegte";
                }
                Player pi = EvalWinner(cell);
                if (pi == Player.Self)
                {
                    return "Spieler 1 hat gewonnen";

                }
                if (pi == Player.Other)
                {
                    return "Player 2 won";
                }
                Feld.Winner = pi;

            } else { return "Zelle belegt"; }
            SwitchPlayer();
            return string.Empty;
        }
    }
    }
