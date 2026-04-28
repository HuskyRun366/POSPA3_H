using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace A1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public enum TokenType
    {
        Variable,
        Or,
        And,
        Implication,
        Equals,
        Not,
        BracketOpen,
        BracketClose,
        Error
    }
public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void button_Click(object sender, RoutedEventArgs e)
        {
            AbstractExpression parser = new Statement(); //mit konkreter Klasse anlegen

            //Variablenliste zurücksetzen
            AbstractExpression.variables.Clear();

            List<Token> tokens = Tokenize();
            if(tokens.Any(s => s.Type == TokenType.Error))
            {
                foreach (var item in tokens.Where(s => s.Type == TokenType.Error))
                {
                    MessageBox.Show("Error at value: " + item.Value.ToString());
                }
            }
            //Formel parsen
            parser.ParseFormel(tokens);

            //Auswerten für Feld 0001
            //bool result = parser.Interpret(getBooleanFromInt(AbstractExpression.variables, 1));

            Diagramm.VariableCount = AbstractExpression.variables.Count;
            Diagramm.VariableList.Clear();
            foreach (var item in AbstractExpression.variables)
            {
                Diagramm.VariableList.Add(item);
            }

            for (int i = 0; i < Math.Pow(2,AbstractExpression.variables.Count); i++)
            {
                bool result = parser.Interpret(getBooleanFromInt(AbstractExpression.variables, i));
                Diagramm.SetValue(i, result);
            }

            // Diagramm.SetValue();
        }

        public Dictionary<char, bool> getBooleanFromInt(List<char> variables, int value)
        {
            string binary = Convert.ToString(value, 2).PadLeft(variables.Count, '0');
            if (variables.Count != binary.Length)
                throw new ArgumentException("Not enough variables");
            Dictionary<char, bool> res = new Dictionary<char, bool>();
            for(int i = 0; i < variables.Count; i++)
            {
                res.Add(variables[i], binary[i] == '0' ? false : true);
            }
            return res;
        }

        public List<Token> Tokenize()
        {
            string Input = textBox.Text;
            string Checker = Input.ToString();
            List<Token> tokens = new List<Token>();
            foreach (var item in Input)
            {
                if (Regex.IsMatch(item.ToString(),@"[a-z]"))
                {
                    tokens.Add(new Token() { Type = TokenType.Variable, Value = item });
                }
                else if (Regex.IsMatch(item.ToString(), @"!"))
                {
                    tokens.Add(new Token() { Type = TokenType.Not, Value = item });
                }
                else if (Regex.IsMatch(item.ToString(), @"&"))
                {
                    tokens.Add(new Token() { Type = TokenType.And, Value = item });
                }
                else if (Regex.IsMatch(item.ToString(), @"="))
                {
                    tokens.Add(new Token() { Type = TokenType.Equals, Value = item });
                }
                else if (Regex.IsMatch(item.ToString(), @"\|"))
                {
                    tokens.Add(new Token() { Type = TokenType.Or, Value = item });
                }
                else if (Regex.IsMatch(item.ToString(), @">"))
                {
                    tokens.Add(new Token() { Type = TokenType.Implication, Value = item });
                }
                else if (Regex.IsMatch(item.ToString(), @"\("))
                {
                    tokens.Add(new Token() { Type = TokenType.BracketOpen, Value = item });
                }
                else if (Regex.IsMatch(item.ToString(), @"\)"))
                {
                    tokens.Add(new Token() { Type = TokenType.BracketClose, Value = item });
                }
                else
                {
                    tokens.Add(new Token() { Type = TokenType.Error, Value = item });
                }
            }            
            return tokens;

        }


    }
}
