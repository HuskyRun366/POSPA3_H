using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A1
{
    public abstract class AbstractExpression
    {
        public abstract void ParseFormel(List<Token> tokenList);

        //Variablenliste wird beim Parsen befüllt
        public static List<char> variables = new List<char>();

        public abstract bool Interpret(Dictionary<char, bool> context);
    }
}
