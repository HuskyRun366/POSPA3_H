using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A1
{
    internal class Impliziz : AbstractExpression
    {
        List<AbstractExpression> list = new List<AbstractExpression>();
        public override bool Interpret(Dictionary<char, bool> context)
        {
            bool left = list[0].Interpret(context);
            
            if (list.Count == 1)
            {
                return left;
            }
            bool right = list[1].Interpret(context);
            if (right == false && left == true)
            {
                return false;
            }
            return true;
        }

        public override void ParseFormel(List<Token> tokenList)
        {
            Or left = new Or();
            left.ParseFormel(tokenList);
            list.Add(left);
            if (tokenList.Count > 0 && tokenList[0].Type == TokenType.Implication)
            {
                tokenList.RemoveAt(0);
                Impliziz right = new Impliziz();
                right.ParseFormel(tokenList);
                list.Add(right);
            }
        }
    }
}
