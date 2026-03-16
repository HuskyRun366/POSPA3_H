using SchiffeVersenkenClient.Model;
using System.ComponentModel;
using System.Windows.Media;

namespace SchiffeVersenkenClient.ModelViews
{
    /// <summary>
    /// ViewModel fuer eine einzelne Zelle.
    /// Verbindet das Cell-Model mit der WPF-View (Farbe, Zustand).
    /// </summary>
    public class CellModelView : INotifyPropertyChanged
    {
        public Cell cell;           // Die zugehoerige Model-Zelle
        public bool isOwn { get; set; }  // Eigenes oder gegnerisches Brett?

        // Benachrichtigt die View dass sich etwas geaendert hat
        public void Refresh()
        {
            OnPropertyChanged(nameof(State));
            OnPropertyChanged(nameof(CellColor));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public CellModelView(Cell cell, bool isOwn)
        {
            this.cell = cell;
            this.isOwn = isOwn;
        }

        // Farbe der Zelle je nach Zustand
        // Eigenes Brett: Schiffe sind grau sichtbar
        // Gegner-Brett: Alles dunkelblau bis getroffen/verfehlt
        public Brush CellColor => cell.state switch
        {
            CELLSTATE.SHIP => isOwn ? Brushes.Gray : Brushes.DarkBlue,
            CELLSTATE.HIT => Brushes.Red,
            CELLSTATE.MISS => Brushes.LightBlue,
            _ => Brushes.DarkBlue
        };

        // Zustand der Zelle (lesen/schreiben mit automatischem UI-Update)
        public CELLSTATE State
        {
            get => cell.state;
            set
            {
                cell.state = value;
                Refresh();
            }
        }
    }
}
