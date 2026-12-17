using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IsimSehir.Utils
{
    internal class connect
    {
        public static SQLiteConnection connection = new SQLiteConnection(
            "Data Source=" + System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "isimsehirdb.db") + ";Version=3;");

        // Creates the database on first run, so a fresh clone works without any setup.
        public static void EnsureDatabase()
        {
            connection.Open();
            try
            {
                using (SQLiteCommand cmd = new SQLiteCommand(
                    "create table if not exists users(username text primary key, password text not null, onlinestatus text)", connection))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                connection.Close();
            }
        }

    }
}
