using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchiffeVersenken.Models
{
    public enum GamePhase
    {
        Placement,
        Playing,
        Ready,
        Waiting,
        Won,
        Lost
    }

    public class GameModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public ObservableCollection<FieldModel> OwnFields { get; set; }
        public ObservableCollection<FieldModel> EnemyFields { get; set; }

        public int RemainingTiles = 30;

        private GamePhase _phase = GamePhase.Waiting;
        public GamePhase Phase { 
            get => _phase; 
            set
            {
                if(_phase != value)
                {
                    _phase = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Phase)));
                }
            }
            
        }

        public List<int> ShipsToPlace  = new() { 5, 4, 4, 3, 3, 3, 2, 2, 2, 2 };

        public List<FieldModel> CurrentShip { get; } = new();

        public GameModel()
        {
            OwnFields = CreateBoard();
            EnemyFields = CreateBoard();
        }

        public ObservableCollection<FieldModel> CreateBoard()
        {
            var list = new ObservableCollection<FieldModel>();
            for (int r = 0; r < 10; r++)
                for (int c = 0; c < 10; c++)
                    list.Add(new FieldModel(r, c));
            return list;
        }
    }
}
