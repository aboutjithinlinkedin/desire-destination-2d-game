using UnityEngine;
using Mono.Data.Sqlite;
using System.Data;
using System;

public class SaveGameManager : MonoBehaviour
{
    private static string dbPath = "URI=file:" + Application.persistentDataPath + "/GameDatabase.db";

    // Save the game data for the user
    public static void SaveGame(string username, Vector2 position, string level, int playtime)
    {
        using (var conn = new SqliteConnection(dbPath))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT OR REPLACE INTO GameData
                    (Username, PosX, PosY, CurrentLevel, Playtime, LastSaved)
                    VALUES (@username, @posX, @posY, @level, @playtime, @saved);";

                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@posX", position.x);
                cmd.Parameters.AddWithValue("@posY", position.y);
                cmd.Parameters.AddWithValue("@level", level);
                cmd.Parameters.AddWithValue("@playtime", playtime);
                cmd.Parameters.AddWithValue("@saved", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                cmd.ExecuteNonQuery();
            }
        }

        Debug.Log("Game saved for user: " + username);
    }

    // Load the game data for the user
    public static (Vector2, string, int) LoadGame(string username)
    {
        using (var conn = new SqliteConnection(dbPath))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT PosX, PosY, CurrentLevel, Playtime FROM GameData WHERE Username = @username;";
                cmd.Parameters.AddWithValue("@username", username);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        float x = reader.GetFloat(0);
                        float y = reader.GetFloat(1);
                        string level = reader.GetString(2);
                        int playtime = reader.GetInt32(3);
                        return (new Vector2(x, y), level, playtime);
                    }
                }
            }
        }

        Debug.Log("No save data found for user: " + username);
        return (Vector2.zero, "TERRAIN 1", 0); // fallback default
    }

    // Get the last saved date/time for the user (optional for profile display)
    public static string GetLastSaved(string username)
    {
        using (var conn = new SqliteConnection(dbPath))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT LastSaved FROM GameData WHERE Username = @username;";
                cmd.Parameters.AddWithValue("@username", username);

                object result = cmd.ExecuteScalar();
                return result != null ? result.ToString() : "Never";
            }
        }
    }
}
