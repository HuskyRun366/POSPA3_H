using LinqToDB;
using LinqToDB.Data;
using LinqToDB.DataProvider.SQLite;
using Microsoft.Data.Sqlite;

namespace PA3N_Client.Data
{
    public class GameDb : DataConnection
    {
        private static readonly string ConnectionString = "Data Source=minesweeper.db";

        public GameDb()
            : base(SQLiteTools.GetDataProvider(ProviderName.SQLiteMS),
                   new SqliteConnection(ConnectionString))
        {
        }

        public ITable<SavedGame> SavedGames => this.GetTable<SavedGame>();

        /// <summary>
        /// Erstellt die Tabelle falls sie noch nicht existiert.
        /// </summary>
        public static void EnsureCreated()
        {
            using var db = new GameDb();
            try
            {
                db.CreateTable<SavedGame>();
            }
            catch
            {
                // Tabelle existiert bereits
            }
        }
    }
}
