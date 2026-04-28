using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;

namespace A1
{
    internal class Equal : AbstractExpression
    {
        List<AbstractExpression> list = new List<AbstractExpression>();
        public override bool Interpret(Dictionary<char, bool> context)
        {
            bool Left = list[0].Interpret(context);
            if (list.Count == 1) 
            {
                return Left;
            }

            bool Right = list[1].Interpret(context);
            return Left == Right;
        }

        public override void ParseFormel(List<Token> tokenList)
        {
            Impliziz left = new Impliziz();
            left.ParseFormel(tokenList);
            list.Add(left);
            while (tokenList.Count > 0)
            {
                if (tokenList[0].Type == TokenType.Equals)
                {
                    tokenList.RemoveAt(0);
                    Impliziz right = new Impliziz();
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
