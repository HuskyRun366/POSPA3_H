using LinqToDB;
using NetworkLib;
using PA3N_Client.Data;
using PA3N_Client.Models;
using System.Collections.ObjectModel;
using System.Net.Sockets;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace PA3N_Client;

public partial class MainWindow : Window, Receiver
{
    // Aufgabe 2: Transfer-Objekt
    private Transfer client;

    // Aufgabe 3: ObservableCollection für das Spielfeld
    private ObservableCollection<Cell> cells = new ObservableCollection<Cell>();

    // Aufgabe 5: Spielnummer und aktuelle Spielparameter
    private int currentGameNumber = -1;
    private int currentSize = 5;
    private int currentMines = 5;

    public MainWindow()
    {
        InitializeComponent();

        // Aufgabe 5: Datenbank-Tabelle erstellen falls nicht vorhanden
        GameDb.EnsureCreated();

        // Aufgabe 3: ListBox an ObservableCollection binden
        FieldListBox.ItemsSource = cells;

        // Aufgabe 2: Verbindung zum Server herstellen
        client = new Transfer(new TcpClient("127.0.0.1", 12345), this);
        client.Start();
    }

    // Aufgabe 3: Start-Button
    private void StartButton_Click(object sender, RoutedEventArgs e)
    {
        // Größe aus ComboBox lesen
        var selectedItem = (ComboBoxItem)SizeComboBox.SelectedItem;
        currentSize = int.Parse(selectedItem.Content.ToString()!);
        currentMines = int.Parse(MinesTextBox.Text);

        // NEW an Server senden
        client.Send(new MSG { type = MSG.Type.NEW, size = currentSize, mines = currentMines });

        // ListBox befüllen mit Cell-Elementen (alle Werte -1)
        FillField(currentSize);
    }

    private void FillField(int size)
    {
        cells.Clear();
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                cells.Add(new Cell(x, y));

        // UniformGrid Rows/Columns anpassen
        Dispatcher.Invoke(() =>
        {
            var panel = FindUniformGrid(FieldListBox);
            if (panel != null)
            {
                panel.Rows = size;
                panel.Columns = size;
            }
        });
    }

    private UniformGrid? FindUniformGrid(DependencyObject parent)
    {
        FieldListBox.UpdateLayout();
        for (int i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = System.Windows.Media.VisualTreeHelper.GetChild(parent, i);
            if (child is UniformGrid ug) return ug;
            var result = FindUniformGrid(child);
            if (result != null) return result;
        }
        return null;
    }

    // Aufgabe 4: Klick auf ein Spielfeld-Element
    private void FieldListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (FieldListBox.SelectedItem is not Cell cell) return;

        // Nur aufdecken wenn Value == -1 (noch nicht aufgedeckt)
        if (cell.Value == -1)
        {
            client.Send(new MSG { type = MSG.Type.PICK, x = cell.X, y = cell.Y });
        }

        FieldListBox.SelectedItem = null;
    }

    // Aufgabe 2/3/4: Nachrichten vom Server empfangen
    public void ReceiveMessage(MSG m, Transfer t)
    {
        Dispatcher.Invoke(() =>
        {
            if (m.type == MSG.Type.NEW)
            {
                // Aufgabe 5: Spielnummer speichern
                currentGameNumber = m.gameNumber;
            }
            else if (m.type == MSG.Type.SAVE)
            {
                // Aufgabe 4: Anzahl der Bomben auf Nachbarfeldern eintragen
                var cell = cells.FirstOrDefault(c => c.X == m.x && c.Y == m.y);
                if (cell != null)
                {
                    cell.Value = m.value;
                }
            }
            else if (m.type == MSG.Type.EXPLODE)
            {
                // Aufgabe 4: Explosion - MessageBox anzeigen
                MessageBox.Show("BOOM! Du hast eine Mine getroffen!", "Explosion",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        });
    }

    // Aufgabe 6: Spiel speichern
    private void SaveGame_Click(object sender, RoutedEventArgs e)
    {
        if (currentGameNumber == -1)
        {
            MessageBox.Show("Kein aktives Spiel vorhanden.", "Fehler",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        string? name = ShowInputDialog("Spielname eingeben:", "Spiel speichern");
        if (string.IsNullOrWhiteSpace(name)) return;

        using var db = new GameDb();

        // Prüfen ob Name bereits existiert
        if (db.SavedGames.Any(g => g.Name == name))
        {
            MessageBox.Show("Ein Spiel mit diesem Namen existiert bereits!", "Fehler",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        // Spielfeld als String speichern
        string fieldData = string.Join(",", cells.Select(c => c.Value));

        db.InsertAsync(new SavedGame
        {
            Name = name,
            GameNumber = currentGameNumber,
            Size = currentSize,
            Mines = currentMines,
            FieldData = fieldData
        }).Wait();

        MessageBox.Show("Spiel gespeichert!", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    // Aufgabe 7: Spiel laden
    private void LoadGame_Click(object sender, RoutedEventArgs e)
    {
        using var db = new GameDb();

        var savedGames = db.SavedGames.ToList();
        if (savedGames.Count == 0)
        {
            MessageBox.Show("Keine gespeicherten Spiele vorhanden.", "Info",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        string? selectedName = ShowSelectDialog(savedGames.Select(g => g.Name).ToList(),
            "Spiel auswählen:", "Spiel laden");
        if (selectedName == null) return;

        var game = savedGames.First(g => g.Name == selectedName);

        currentGameNumber = game.GameNumber;
        currentSize = game.Size;
        currentMines = game.Mines;

        // Aufgabe 7: Bombenanzahl und Abmessungen an Server senden (nicht GUI-Elemente auslesen!)
        client.Send(new MSG
        {
            type = MSG.Type.NEW,
            size = game.Size,
            mines = game.Mines
        });

        // Spielfeld wiederherstellen
        FillField(game.Size);

        var values = game.FieldData.Split(',').Select(int.Parse).ToArray();
        for (int i = 0; i < values.Length && i < cells.Count; i++)
        {
            cells[i].Value = values[i];
        }

        // ComboBox auf richtige Größe setzen
        for (int i = 0; i < SizeComboBox.Items.Count; i++)
        {
            if (((ComboBoxItem)SizeComboBox.Items[i]).Content.ToString() == game.Size.ToString())
            {
                SizeComboBox.SelectedIndex = i;
                break;
            }
        }
        MinesTextBox.Text = game.Mines.ToString();
    }

    // Hilfsmethode: Eingabe-Dialog
    private string? ShowInputDialog(string prompt, string title)
    {
        var dialog = new Window
        {
            Title = title,
            Width = 300,
            Height = 150,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Owner = this,
            ResizeMode = ResizeMode.NoResize
        };

        var panel = new StackPanel { Margin = new Thickness(10) };
        panel.Children.Add(new TextBlock { Text = prompt });
        var textBox = new TextBox { Margin = new Thickness(0, 5, 0, 10) };
        panel.Children.Add(textBox);
        var btn = new Button { Content = "OK", Width = 80, HorizontalAlignment = HorizontalAlignment.Right };
        btn.Click += (s, e) => { dialog.DialogResult = true; dialog.Close(); };
        panel.Children.Add(btn);

        dialog.Content = panel;

        return dialog.ShowDialog() == true ? textBox.Text : null;
    }

    // Hilfsmethode: Auswahl-Dialog
    private string? ShowSelectDialog(List<string> items, string prompt, string title)
    {
        var dialog = new Window
        {
            Title = title,
            Width = 300,
            Height = 250,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Owner = this,
            ResizeMode = ResizeMode.NoResize
        };

        var panel = new StackPanel { Margin = new Thickness(10) };
        panel.Children.Add(new TextBlock { Text = prompt });
        var listBox = new ListBox { Margin = new Thickness(0, 5, 0, 10), Height = 130 };
        foreach (var item in items) listBox.Items.Add(item);
        panel.Children.Add(listBox);
        var btn = new Button { Content = "Laden", Width = 80, HorizontalAlignment = HorizontalAlignment.Right };
        btn.Click += (s, e) =>
        {
            if (listBox.SelectedItem != null)
            {
                dialog.DialogResult = true;
                dialog.Close();
            }
        };
        panel.Children.Add(btn);

        dialog.Content = panel;

        return dialog.ShowDialog() == true ? listBox.SelectedItem?.ToString() : null;
    }

    public void TransferDisconnected(Transfer t)
    {
        return;
    }

    public void AddDebugInfo(Transfer t, string m, bool sent)
    {
        return;
    }
}
