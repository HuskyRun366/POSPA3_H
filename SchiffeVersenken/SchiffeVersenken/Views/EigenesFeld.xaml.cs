
using SchiffeVersenken.Models;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SchiffeVersenken.Views
{
    /// <summary>
    /// Interaktionslogik für EigenesFeld.xaml
    /// </summary>
    public partial class EigenesFeld : UserControl
    {
        public event EventHandler? PlacementFinished;
        public EigenesFeld()
        {
            InitializeComponent();
        }

        private void Field_Click(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is not GameModel game)
                return;

            if (game.Phase != GamePhase.Placement)
                return;

            var field = (sender as FrameworkElement)?.DataContext as FieldModel;
            if (field == null)
                return;

            PlaceShip(game, field);
        }
        private void PlaceShip(GameModel game, FieldModel field)
        {
          
            if (game.ShipsToPlace.Count == 0)
            {
                return;
            }

            if (game.CurrentShip.Count == 0)
            {
                if (!CheckSpace(game, field) || field.State == FieldState.OwnShip)
                    return;

                field.State = FieldState.OwnShip;
                game.CurrentShip.Add(field);
                return;
            }


            PlaceFullShip(game, field);
        }

        private void PlaceFullShip(GameModel game, FieldModel secondField)
        {
            var start = game.CurrentShip.First();
            int length = game.ShipsToPlace[0];

            int dRow = 0;
            int dCol = 0;

            if (secondField.Row == start.Row)
                dCol = secondField.Column > start.Column ? 1 : -1;
            else if (secondField.Column == start.Column)
                dRow = secondField.Row > start.Row ? 1 : -1;
            else
            {
                game.CurrentShip[0].State = FieldState.Water;

                game.CurrentShip.Clear();
                return;                
            }

            var fieldsToPlace = new List<FieldModel>();

            for (int i = 1; i < length; i++)
            {
                int r = start.Row + i * dRow;
                int c = start.Column + i * dCol;

                var field = game.OwnFields.FirstOrDefault(f => f.Row == r && f.Column == c);

                if (field == null || field.State != FieldState.Water)
                {
                    game.CurrentShip[0].State = FieldState.Water;

                    game.CurrentShip.Clear();
                    return;
                }
                    
                if(!CheckSpace(game, field))
                {
                    game.CurrentShip[0].State = FieldState.Water;
                    game.CurrentShip.Clear();
                    return;
                }

                fieldsToPlace.Add(field);
            }

            foreach (var f in fieldsToPlace)
                f.State = FieldState.OwnShip;

            game.CurrentShip.Clear();
            game.ShipsToPlace.RemoveAt(0);

           
        }

        private bool CheckSpace(GameModel game, FieldModel field)
        {
            for (int r = field.Row - 1; r <= field.Row + 1; r++)
            {
                for (int c = field.Column - 1; c <= field.Column + 1; c++)
                {
                    var neighbor = game.OwnFields
                        .FirstOrDefault(f => f.Row == r && f.Column == c);



                    if (neighbor != null && neighbor.State == FieldState.OwnShip && !game.CurrentShip.Contains(neighbor))
                        return false;
                }
            }
            return true;
        }
        


        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is not GameModel game)
                return;
            if(game.Phase != GamePhase.Placement)
            {
                return;
            }
            game.Phase -= GamePhase.Placement;
            game.CurrentShip.Clear();
            game.ShipsToPlace = new() { 5, 4, 4, 3, 3, 3, 2, 2, 2, 2 };
            foreach (var field in game.OwnFields)
                field.State = FieldState.Water;
        }

        private void ReadyButton_Click(object sender, RoutedEventArgs e)
        {
            if(((GameModel)DataContext).Phase != GamePhase.Placement)
            {
                return;
            }
            else if (((GameModel)DataContext).ShipsToPlace.Count == 0 )
            {
                ((GameModel)DataContext).Phase = GamePhase.Ready;
                PlacementFinished?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                MessageBox.Show("Du musst alle Schiffe plazieren");
            }
        }
    }
}
