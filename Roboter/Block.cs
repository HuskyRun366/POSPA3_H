using AbcRobotCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Roboter
{
    class Block : IExpression
    {
        IExpression programm;
        public override void Parse(List<TokenInfo> tokens)
        {
            if (tokens[0].Type == Token.OpenBrace)
            {
                tokens.RemoveAt(0);
                programm = new Programm();
                programm.Parse(tokens);

                tokens.RemoveAt(0);
            }
            else { throw new Exception("Wrong Token"); }
        }

        public override void Run(RobotField field)
        {
            programm.Run(field);
        }
    }
}
