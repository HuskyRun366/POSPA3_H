using AbcRobotCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Roboter
{
    class Repeat : IExpression
    {
        int count = 0;
        Block block;
        public override void Parse(List<TokenInfo> tokens)
        {
            if (tokens[0].Type == Token.Number)
            {
                count = int.Parse(tokens[0].Value);
                tokens.RemoveAt(0);
                block = new Block();
                block.Parse(tokens);
            }
            else { throw new Exception("Wrong Token"); }
        }

        public override void Run(RobotField field)
        {
            for (int i = 0; i < count; i++)
            {
                block.Run(field);
            }
        }
    }
}
