using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A1
{
    internal class Statement : AbstractExpression
    {
        List<AbstractExpression> list = new List<AbstractExpression>();
        public override void ParseFormel(List<Token> tokenList)
        {
            Equal left = new Equal();
            left.ParseFormel(tokenList);
            list.Add(left);
        }

        public override bool Interpret(Dictionary<char, bool> context)
        {
            return list[0].Interpret(context);
        }
    }
}
