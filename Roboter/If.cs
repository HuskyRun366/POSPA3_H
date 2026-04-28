using AbcRobotCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Roboter
{
    class If : IExpression
    {
        string direction = string.Empty;
        string buchstabe = string.Empty;
        IExpression Block;
        public override void Parse(List<TokenInfo> tokens)
        {
            if (tokens[0].Type == Token.Direction)
            {
                direction = tokens[0].Value;
                tokens.RemoveAt(0);
                if (tokens[0].Type == Token.IsA)
                {
                    tokens.RemoveAt(0);
                    if (tokens[0].Type == Token.Letter)
                    {
                        buchstabe = tokens[0].Value;
                        tokens.RemoveAt(0);
                        Block = new Block();
                        Block.Parse(tokens);
                    } else { throw new Exception("Wrong Token"); }
                }
                else { throw new Exception("Wrong Token"); }
            }
            else { throw new Exception("Wrong Token"); }
        }

        public override void Run(RobotField field)
        {
            bool abbruch = false;
            RobotField.Direction dir = RobotField.Direction.Up;
            switch (direction.ToLower())
            {
                case "up":
                    dir = RobotField.Direction.Up;
                    break;
                case "down":
                    dir = RobotField.Direction.Down;
                    break;
                case "left":
                    dir = RobotField.Direction.Left;
                    break;
                case "right":
                    dir = RobotField.Direction.Right;
                    break;
            }
            if (field.IsLetter(buchstabe, dir))
            {
                Block.Run(field);
            }
        }
    }
}
