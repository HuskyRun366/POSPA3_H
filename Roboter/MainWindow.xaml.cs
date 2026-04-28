using Microsoft.Win32;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Roboter
{
    enum Token
    {
        None,
        Move,       // MOVE
        Repeat,     // REPEAT
        Until,      // UNTIL
        Collect,    // COLLECT
        If,         // IF
        IsA,        // IS-A
        Obstacle,   // OBSTACLE
        Direction,  // UP | DOWN | LEFT | RIGHT
        Number,     // [0-9]+
        Letter,     // [A-Z]
        OpenBrace,  // {
        CloseBrace  // }
    }

    record TokenInfo(Token Type, string Value);

    public partial class MainWindow : Window
    {
        // Reihenfolge ist wichtig: Schlüsselwörter vor Richtungen vor Buchstaben
        private static readonly Regex TokenPattern = new Regex(
            @"(?<Repeat>REPEAT)|(?<Collect>COLLECT)|(?<Until>UNTIL)|(?<Obstacle>OBSTACLE)|(?<Move>MOVE)|(?<IsA>IS-A)|(?<If>IF)|(?<Direction>UP|DOWN|LEFT|RIGHT)|(?<Number>[0-9]+)|(?<Letter>[A-Z])|(?<OpenBrace>\{)|(?<CloseBrace>\})",
            RegexOptions.Compiled
        );

        public MainWindow()
        {
            InitializeComponent();
        }

        List<TokenInfo> tokens;

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "XML | *.xml";
            if (openFileDialog.ShowDialog() == true)
            {
                RoboField.LoadField(openFileDialog.FileName);
            }
            
        }

        private List<TokenInfo> Tokenizer(string input)
        {
            var tokens = new List<TokenInfo>();

            foreach (Match match in TokenPattern.Matches(input))
            {
                var groups = match.Groups;
                Token type = groups switch
                {
                    var g when g["Move"].Success     => Token.Move,
                    var g when g["Repeat"].Success   => Token.Repeat,
                    var g when g["Collect"].Success  => Token.Collect,
                    var g when g["If"].Success       => Token.If,
                    var g when g["Until"].Success    => Token.Until,
                    var g when g["IsA"].Success      => Token.IsA,
                    var g when g["Obstacle"].Success => Token.Obstacle,
                    var g when g["Direction"].Success => Token.Direction,
                    var g when g["Number"].Success   => Token.Number,
                    var g when g["Letter"].Success   => Token.Letter,
                    var g when g["OpenBrace"].Success  => Token.OpenBrace,
                    var g when g["CloseBrace"].Success => Token.CloseBrace,
                    _ => Token.None
                };
                tokens.Add(new TokenInfo(type, match.Value));
            }

            return tokens;
        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            tokens = Tokenizer(Box.Text);
            Programm pro = new Programm();
            try
            {
                pro.Parse(tokens);
            }
            catch (Exception ex)
            { 
                MessageBox.Show(ex.Message);
            }
            //MessageBox.Show(tokens.Count.ToString())
            pro.Run(RoboField);
        }
    }
}