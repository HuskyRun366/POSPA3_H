using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A1
{
    internal class Atom : AbstractExpression
    {
        private char variableName;
        AbstractExpression nestedExpression;
        bool variable = false;
        public override bool Interpret(Dictionary<char, bool> context)
        {
            if (variable) 
            { 
                return context[variableName];
            }
            return nestedExpression.Interpret(context);
        }

        public override void ParseFormel(List<Token> tokenList)
        {
            if (tokenList.Count > 0 && tokenList[0].Type == TokenType.Variable)
            {
                variableName = tokenList[0].Value;

                if (!AbstractExpression.variables.Contains(variableName))
                    AbstractExpression.variables.Add(variableName);
                variable = true;
                tokenList.RemoveAt(0);
                return;
            }
            else if (tokenList.Count > 0)
            {
                tokenList.RemoveAt(0); // '('

                Statement statement = new Statement();
                statement.ParseFormel(tokenList);
                nestedExpression = statement;

                if (tokenList.Count == 0 || tokenList[0].Type != TokenType.BracketClose)
                    throw new FormatException("Fehlende schließende Klammer ')'");

                tokenList.RemoveAt(0); // ')'
                return;
            }
        }
    }
}
