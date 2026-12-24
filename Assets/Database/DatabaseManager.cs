using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using Mono.Data.Sqlite;

public class DatabaseManager : MonoBehaviour
{
    private static string dbPath;

    private void Awake()
    {
        dbPath = "URI=file:" + Application.persistentDataPath + "/GameDatabase.db";
        CreateDatabase();
    }

    private static void CreateDatabase()
    {
        string fullPath = Application.persistentDataPath + "/GameDatabase.db";
        if (!System.IO.File.Exists(fullPath))
            SqliteConnection.CreateFile(fullPath);

        using (var connection = new SqliteConnection(dbPath))
        {
            connection.Open();
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "PRAGMA secure_delete = ON;";
                command.ExecuteNonQuery();
                command.CommandText = @"CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL UNIQUE,
                    Password TEXT NOT NULL
                );";
                command.ExecuteNonQuery();
                command.CommandText = @"CREATE TABLE IF NOT EXISTS GameData (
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
    }

    public bool RegisterUser(string username, string password)
    {
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            return false;

        string encoded = PasswordSecurity.HashPassword(password);
        using (var connection = new SqliteConnection(dbPath))
        {
            connection.Open();
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "INSERT OR IGNORE INTO Users (Username, Password) VALUES (@username, @password)";
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@password", encoded);
                return command.ExecuteNonQuery() == 1;
            }
        }
    }

    public bool LoginUser(string username, string password)
    {
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            return false;

        using (var connection = new SqliteConnection(dbPath))
        {
            connection.Open();
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT Password FROM Users WHERE Username = @username";
                command.Parameters.AddWithValue("@username", username);
                string stored = command.ExecuteScalar() as string;
                if (stored == null) return false;

                if (PasswordSecurity.IsEncoded(stored))
                    return PasswordSecurity.VerifyPassword(password, stored);

                // Existing prototype accounts used plaintext. Upgrade after a successful login.
                if (!PasswordSecurity.FixedTimeEquals(password, stored)) return false;
                string encoded = PasswordSecurity.HashPassword(password);
                command.Parameters.Clear();
                command.CommandText = "PRAGMA secure_delete = ON;";
                command.ExecuteNonQuery();
                command.CommandText = "UPDATE Users SET Password = @encoded WHERE Username = @username AND Password = @previous";
                command.Parameters.AddWithValue("@encoded", encoded);
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@previous", stored);
                return command.ExecuteNonQuery() == 1;
            }
        }
    }
}

internal static class PasswordSecurity
{
    private const string Prefix = "pbkdf2-sha256$";
    private const int Iterations = 600000;
    private const int SaltBytes = 16;
    private const int HashBytes = 32;

    public static bool IsEncoded(string value)
    {
        return value != null && value.StartsWith(Prefix, StringComparison.Ordinal);
    }

    public static string HashPassword(string password)
    {
        byte[] salt = new byte[SaltBytes];
        using (var random = RandomNumberGenerator.Create()) random.GetBytes(salt);
        byte[] hash = Derive(password, salt, Iterations);
        return Prefix + Iterations + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
    }

    public static bool VerifyPassword(string password, string encoded)
    {
        if (!IsEncoded(encoded)) return false;
        string[] parts = encoded.Split('$');
        int iterations;
        if (parts.Length != 4 || !int.TryParse(parts[1], out iterations) ||
            iterations < 100000 || iterations > 2000000) return false;
        try
        {
            byte[] salt = Convert.FromBase64String(parts[2]);
            byte[] expected = Convert.FromBase64String(parts[3]);
            if (salt.Length != SaltBytes || expected.Length != HashBytes) return false;
            return FixedTimeEquals(Derive(password, salt, iterations), expected);
        }
        catch (FormatException) { return false; }
    }

    private static byte[] Derive(string password, byte[] salt, int iterations)
    {
        using (var derivation = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
            return derivation.GetBytes(HashBytes);
    }

    public static bool FixedTimeEquals(string a, string b)
    {
        return FixedTimeEquals(Encoding.UTF8.GetBytes(a), Encoding.UTF8.GetBytes(b));
    }

    private static bool FixedTimeEquals(byte[] a, byte[] b)
    {
        if (a.Length != b.Length) return false;
        int difference = 0;
        for (int i = 0; i < a.Length; i++) difference |= a[i] ^ b[i];
        return difference == 0;
    }
}
