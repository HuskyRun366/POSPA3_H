using LinqToDB.Mapping;

namespace PA3N_Client.Data
{
    [Table("SavedGames")]
    public class SavedGame
    {
        [PrimaryKey, Identity]
        public int Id { get; set; }

        [Column, NotNull]
        public string Name { get; set; } = string.Empty;

        [Column]
        public int GameNumber { get; set; }

        [Column]
        public int Size { get; set; }

        [Column]
        public int Mines { get; set; }

        /// <summary>
        /// Spielfeld als kommaseparierter String gespeichert (z.B. "-1,0,3,-1,2,...")
        /// </summary>
        [Column, NotNull]
        public string FieldData { get; set; } = string.Empty;
    }
}
