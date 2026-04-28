using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Sockets;
using System.Text;
using System.Windows;
using System.Windows.Threading;
using Point = System.Drawing.Point;

namespace Gomoku2
{
    class NetworkController : IController, Receiver
    {
        public override Field Feld { get; } = new Field();
        Transfer Trans;
        public NetworkController(int size)
        {
            Feld.Size = size;
            //Feld.currentPlayer = Player.Self;
            for (int i = 0; i < Feld.Size; i++)
            {
                Feld.field.Add(new List<Cell>());
                for (int j = 0; j < Feld.Size; j++)
                {
                    Feld.field[i].Add(new Cell());
                }
            }
            TcpClient client = new TcpClient();
            client.Connect("127.0.0.1", 12345);
            Trans = new Transfer(client, this);
            Trans.Start();
        }

        public override bool ChangeCell(Cell cell)
        {
            if (cell.Player == Player.None)
            {
                cell.Player = Feld.currentPlayer;
                Point poi = cellCount(cell);
                MSG m = new MSG();
                m.X = poi.X; 
                m.Y = poi.Y;
                Trans.Send(m);
                return true;
            }
            return false;
            //throw new NotImplementedException();
        }

        public override Player EvalWinner(Cell clicked)
        {
            int SelfNormalCount = Math.Max(getVertix(clicked).Where(s => s.Player == Player.Self).Count(), getHoriz(clicked).Where(s => s.Player == Player.Self).Count());
            int SelfStrangeCount = Math.Max(getDiaLeft(clicked).Where(s => s.Player == Player.Self).Count(), getDiaRight(clicked).Where(s => s.Player == Player.Self).Count());
            int SelfMax = Math.Max(SelfStrangeCount, SelfNormalCount);
            int OtherNormalCount = Math.Max(getVertix(clicked).Where(s => s.Player == Player.Other).Count(), getHoriz(clicked).Where(s => s.Player == Player.Other).Count());
            int OtherStrangeCount = Math.Max(getDiaLeft(clicked).Where(s => s.Player == Player.Other).Count(), getDiaRight(clicked).Where(s => s.Player == Player.Other).Count());
            int OtherMax = Math.Max(OtherNormalCount, OtherStrangeCount);

            if (SelfMax == 5)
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
            MSG m = new MSG();
            m.type = MSGType.Switch;
            Trans.Send(m);
            Feld.currentPlayer = Player.Other;
            //throw new NotImplementedException();
        }

        public override string MainEval(Cell cell)
        {
            if(Feld.currentPlayer == Player.Other)
            {
                return "Nicht dein Zug";
            }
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
                    MSG m = new();
                    m.type = MSGType.End;
                    m.starter = false;
                    Trans.Send(m);
                    return "Spieler 1 hat gewonnen";

                }
                if (pi == Player.Other)
                {
                    MSG m = new();
                    m.type = MSGType.End;
                    m.starter = true;
                    Trans.Send(m);
                    return "Player 2 won";
                }
                Feld.Winner = pi;

            }
            else { return "Zelle belegt"; }
            SwitchPlayer();
            return string.Empty;
        }

        private Cell cellByPoint(Point poi)
        {
            return Feld.field[poi.Y][poi.X];
        }

        public void ReceiveMessage(MSG m, Transfer t)
        {
            Application.Current.Dispatcher.Invoke(() => { 
            if(m.type == MSGType.Switch)
            {
                Feld.currentPlayer = Player.Self;
                MessageBox.Show("Dein Zug");

            }
            if (m.type == MSGType.Clicked)
            {
                Point poi = new();
                poi.X = m.X;
                poi.Y = m.Y;
                Cell cell = cellByPoint(poi);
                cell.Player = Player.Other;
            }
            if (m.type == MSGType.Start)
            {
                if (m.starter)
                {
                    Feld.currentPlayer = Player.Self;
                    MessageBox.Show("Du beginnst");
                } else { Feld.currentPlayer = Player.Other; MessageBox.Show("Anderer beginnt"); }
            }
                if (m.type == MSGType.End)
                {
                    if (m.starter)
                    {
                        //Feld.currentPlayer = Player.Self;
                        MessageBox.Show("Du hast gewonnen");
                    }
                    else { MessageBox.Show("Andere hat gewonnen"); }
                }
            });
        }

        public void TransferDisconnected(Transfer t)
        {
            
        }

        public void AddDebugInfo(Transfer t, string m, bool sent)
        {
            
        }
    }
}
