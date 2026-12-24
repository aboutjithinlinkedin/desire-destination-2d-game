using UnityEngine;
using System.Data;
using Mono.Data.Sqlite;
using System.IO;

public class DatabaseManager : MonoBehaviour
{
    private static string dbPath;

    void Awake()
    {
        dbPath = "URI=file:" + Application.persistentDataPath + "/GameDatabase.db";
        CreateDatabase();
    }

    void CreateDatabase()
    {
        string fullPath = Application.persistentDataPath + "/GameDatabase.db";

        if (!File.Exists(fullPath))
        {
            Debug.Log("Creating new database...");
            SqliteConnection.CreateFile(fullPath);
        }

        using (var connection = new SqliteConnection(dbPath))
        {
            connection.Open();
            using (var command = connection.CreateCommand())
            {
                // ✅ Create Users table (no Nickname, no LastLogin)
                command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL UNIQUE,
                    Password TEXT NOT NULL
                );";
                command.ExecuteNonQuery();

                // ✅ Create GameData table
                command.CommandText = @"
                CREATE TABLE IF NOT EXISTS GameData (
                    Username TEXT PRIMARY KEY,
                    PosX REAL,
                    PosY REAL,
                    CurrentLevel TEXT,
                    Playtime INTEGER,
                    LastSaved TEXT
                );";
                command.ExecuteNonQuery();
            }
        }

        Debug.Log("Database ready at: " + fullPath);
    }

    public bool RegisterUser(string username, string password)
    {
        using (var connection = new SqliteConnection(dbPath))
        {
            connection.Open();
            using (var command = connection.CreateCommand())
            {
                // Check if user already exists
                command.CommandText = "SELECT COUNT(*) FROM Users WHERE Username=@username";
                command.Parameters.AddWithValue("@username", username);
                int exists = System.Convert.ToInt32(command.ExecuteScalar());

                if (exists > 0)
                {
                    Debug.Log("Username already taken.");
                    return false;
                }

                // Insert new user
                command.CommandText = "INSERT INTO Users (Username, Password) VALUES (@username, @password)";
                command.Parameters.AddWithValue("@password", password);
                command.ExecuteNonQuery();

                Debug.Log("User registered successfully.");
                return true;
            }
        }
    }

    public bool LoginUser(string username, string password)
    {
        using (var connection = new SqliteConnection(dbPath))
        {
            connection.Open();
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT COUNT(*) FROM Users WHERE Username=@username AND Password=@password";
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@password", password);
                int result = System.Convert.ToInt32(command.ExecuteScalar());

                return result > 0;
            }
        }
    }
}
