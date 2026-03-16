using System.Windows;
using System.Windows.Controls;
using Gomoku.Controller;
using Gomoku.Model;

namespace Gomoku
{
    public partial class MainWindow : Window
    {
        private IGameController? controller;
        private Board? board;

        public MainWindow()
        {
            InitializeComponent();
        }

        // Spielmodus gewählt - passende Eingabefelder ein/ausblenden
        private void Mode_Changed(object sender, RoutedEventArgs e)
        {
            if (SizePanel == null) return; // Design-Time guard

            // Größe kann bei Server und lokalen Modi eingestellt werden
            bool isClient = RbClient.IsChecked == true;
            SizePanel.Visibility = isClient ? Visibility.Collapsed : Visibility.Visible;
            IpPanel.Visibility = isClient ? Visibility.Visible : Visibility.Collapsed;
        }

        // Spiel starten-Button geklickt
        private void StartGame_Click(object sender, RoutedEventArgs e)
        {
            // Alten Controller aufräumen
            controller?.Stop();

            int size = 15;
            int.TryParse(TbSize.Text, out size);
            if (size < 5) size = 5;
            if (size > 30) size = 30;

            // Controller basierend auf Modus erstellen
            if (RbLocal.IsChecked == true)
            {
                controller = new LocalController();
                SetupBoard(size);
            }
            else if (RbComputer.IsChecked == true)
            {
                controller = new ComputerController();
                SetupBoard(size);
            }
            else if (RbServer.IsChecked == true)
            {
                controller = new ServerController();
                SetupBoard(size);
            }
            else if (RbClient.IsChecked == true)
            {
                // Client bekommt die Boardgröße vom Server
                ClientController? clientCtrl = null;
                clientCtrl = new ClientController(TbIP.Text, (serverSize) =>
                {
                    // Callback: Board mit der vom Server vorgegebenen Größe erstellen
                    SetupBoard(serverSize);
                    clientCtrl!.SetBoard(board!);
                });

                controller = clientCtrl;
                // Temporäres Board bis Server die Größe sendet
                SetupBoard(size);
            }

            // Startbildschirm ausblenden, Spielfeld anzeigen
            StartPanel.Visibility = Visibility.Collapsed;
            GamePanel.Visibility = Visibility.Visible;

            controller.StartGame(board!);
        }

        // Board erstellen und an die View binden
        private void SetupBoard(int size)
        {
            board = new Board(size);
            // DataContext setzen - alle Bindings im XAML zeigen auf das Board
            GamePanel.DataContext = board;
        }

        // Klick auf eine Zelle - wird an den Controller weitergeleitet (MVC)
        private void Cell_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is Cell cell)
            {
                controller?.CellClicked(cell.Row, cell.Col);
            }
        }

        // Beim Schließen den Controller aufräumen
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            controller?.Stop();
        }
    }
}
