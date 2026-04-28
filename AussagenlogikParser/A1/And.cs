using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A1
{
    internal class And : AbstractExpression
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
            return left && right;
        }

        public override void ParseFormel(List<Token> tokenList)
        {
            Negotiation left = new Negotiation();
            left.ParseFormel(tokenList);
            list.Add(left); 
            while (tokenList.Count > 0)
            {
                if (tokenList[0].Type == TokenType.And)
                {
                    tokenList.RemoveAt(0);
                    Negotiation right = new Negotiation();
                    right.ParseFormel(tokenList);
                    list.Add(right);
                }
                else
                {
                    break;
                }
            }
            ;
        }
    }
}
