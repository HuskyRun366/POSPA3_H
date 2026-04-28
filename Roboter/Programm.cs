using AbcRobotCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Roboter
{
    class Programm : IExpression
    {
        List<IExpression> anweisungen = new List<IExpression>();
        public override void Parse(List<TokenInfo> tokens)
        {
            while (tokens.Count > 0) 
            {
                if (tokens[0].Type == Token.Collect)
                {
                    tokens.RemoveAt(0);
                    Collect collect = new Collect();
                    collect.Parse(tokens);
                    anweisungen.Add(collect);
                }
                else if (tokens[0].Type == Token.Move)
                {
                    tokens.RemoveAt(0);
                    Move mv = new Move();
                    mv.Parse(tokens);
                    anweisungen.Add(mv);
                }
                else if (tokens[0].Type == Token.If) 
                { 
                    tokens.RemoveAt(0);
                    If iFF = new If();
                    iFF.Parse(tokens);
                    anweisungen.Add(iFF);
                }
                else if (tokens[0].Type == Token.Repeat)
                {
                    tokens.RemoveAt(0);
                    Repeat rep = new Repeat();
                    rep.Parse(tokens);
                    anweisungen.Add(rep);
                }
                else if (tokens[0].Type == Token.Until)
                {
                    tokens.RemoveAt(0);
                    Until until = new Until();
                    until.Parse(tokens);
                    anweisungen.Add(until);
                }
                else if (tokens[0].Type == Token.CloseBrace) { return; }
                else
                {
                    throw new Exception("Wrong Syntax");
                }
                
            }
        }

        public override void Run(RobotField field)
        {
            foreach (var item in anweisungen)
            {
                item.Run(field);
            }
        }
    }
}
