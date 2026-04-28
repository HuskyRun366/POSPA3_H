using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;

namespace A1
{
    internal class Negotiation : AbstractExpression
    {
        List<AbstractExpression> list = new List<AbstractExpression>();
        bool negertiv = false;
        public override bool Interpret(Dictionary<char, bool> context)
        {
            bool left = list[0].Interpret(context);
            if (negertiv)
            {
                return !left;
            }
            return left;
        }

        public override void ParseFormel(List<Token> tokenList)
        {
            if (tokenList.Count > 0 && tokenList[0].Type == TokenType.Not)
            {
                tokenList.RemoveAt(0);
                negertiv = true;
                Negotiation right = new Negotiation();
                right.ParseFormel(tokenList);
                list.Add(right);
            }
            else if(tokenList.Count > 0)
            {
                Atom right = new Atom();
                right.ParseFormel(tokenList);
                list.Add(right);
            }
        }
    }
}
