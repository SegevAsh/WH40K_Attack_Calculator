using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using System.IO;

namespace DiceRoller
{
    internal static class Database
    {
        public struct User
        {
            public int Id;
            public string Username;
        }

        public struct WinLossRecord
        {
            public int UserId;
            public DateTime Date;
            public int Wins;
            public int Losses;
        }

        static string connectionString = "Data Source=mydatabase.db;Version=3;";

        public static void InitialiseDatabase()
        {
            if (!File.Exists("mydatabase.db"))
            {
                SQLiteConnection.CreateFile("mydatabase.db");
                connectionString = "Data Source=mydatabase.db;Version=3;";
                SQLiteConnection connection = new SQLiteConnection(connectionString);
                connection.Open();

                // Create tables
                string createTableQuery = "CREATE TABLE IF NOT EXISTS Users (Id INTEGER PRIMARY KEY AUTOINCREMENT, Username TEXT)";
                SQLiteCommand command = new SQLiteCommand(createTableQuery, connection);
                command.ExecuteNonQuery();

                createTableQuery = "CREATE TABLE IF NOT EXISTS WinLossRecords (UserId INTEGER, Date TEXT, Wins INT, Losses INT)";
                command = new SQLiteCommand(createTableQuery, connection);
                command.ExecuteNonQuery();
                connection.Close();
            }
        }

        public static void InsertUser(string userName)
        {
            SQLiteConnection connection = new SQLiteConnection(connectionString);
            connection.Open();

            string sql = "insert into Users (Username) values (@userName)";
            SQLiteCommand command = new SQLiteCommand(sql, connection);
            command.Parameters.AddWithValue("@userName", userName);
            command.ExecuteNonQuery();
            connection.Close();
        }

        public static List<User> Getusers()
        {
            SQLiteConnection connection = new SQLiteConnection(connectionString);
            connection.Open();

            string sql = "select * from users";
            SQLiteCommand command = new SQLiteCommand(sql, connection);
            SQLiteDataReader reader = command.ExecuteReader();

            List<User> users = new List<User>();
            User user;
            while (reader.Read())
            {
                user = new User();
                user.Id = Convert.ToInt32(reader["Id"]);
                user.Username = (string)reader["Username"];
                users.Add(user);
            }

            return users;
        }

        public static void AddGameRecord()
        {

        }
    }
}
