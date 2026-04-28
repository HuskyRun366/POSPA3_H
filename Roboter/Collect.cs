using AbcRobotCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Roboter
{
    class Collect : IExpression
    {
        string letter = string.Empty;
        public override void Parse(List<TokenInfo> tokens)
        {
            /*
            if (tokens[0].Type == Token.Letter)
            {

                letter = tokens[0].Value;
                tokens.RemoveAt(0);
            }
            else
            {
                throw new Exception("Wrong Token");
            }*/
        }

        public override void Run(RobotField field)
        {
            field.Collect();
            //throw new NotImplementedException();

        }
    }
}
