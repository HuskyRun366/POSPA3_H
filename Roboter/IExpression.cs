using AbcRobotCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Roboter
{
    abstract class IExpression
    {
        public abstract void Parse(List<TokenInfo> tokens);
        static List<IExpression> Expressions = new List<IExpression>();
        public abstract void Run(RobotField field);
    }
}
