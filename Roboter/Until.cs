using AbcRobotCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Roboter
{
    class Until : IExpression
    {
        string direction = String.Empty;
        Block block;
        public override void Parse(List<TokenInfo> tokens)
        {
            if (tokens[0].Type == Token.Direction)
            {
                direction = tokens[0].Value;
                tokens.RemoveAt(0);

                if (tokens[0].Type == Token.IsA)
                {
                    tokens.RemoveAt(0);

                    if (tokens[0].Type == Token.Obstacle)
                    {
                        tokens.RemoveAt(0);
                        block = new Block();
                        block.Parse(tokens);
                    }
                }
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
            bool abbruch = false;
            while (!abbruch)
            {
                if (field.IsObstacle(dir)) { abbruch = true; break; }
                block.Run(field);
            }
        }
    }
}
