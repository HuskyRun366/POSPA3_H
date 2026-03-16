using System.Collections.ObjectModel;

namespace SchiffeVersenkenClient.Model
{
    /// <summary>
    /// Ein Schiff besteht aus mehreren Zellen.
    /// Es ist versenkt wenn alle Zellen getroffen wurden.
    /// </summary>
    public class Schiff
    {
        // Die Zellen auf denen das Schiff steht
        public ObservableCollection<Cell> Points = new();

        // Prueft ob alle Teile des Schiffs getroffen wurden
        public bool isSunken() => Points.All(p => p.state == CELLSTATE.HIT);
    }
}
