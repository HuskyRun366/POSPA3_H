using AbcRobotCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Roboter
{
    class Move : IExpression
    {
        string direction = string.Empty;
        public override void Parse(List<TokenInfo> tokens)
        {

            if (tokens[0].Type == Token.Direction)
            {
                direction = tokens[0].Value;
                tokens.RemoveAt(0);
            }
            else
            {
                throw new Exception("Wrong Token");
            }
        }

        public override void Run(RobotField field)
        {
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
            field.Move(dir);
            Thread.Sleep(1000);
        }
    }
}
