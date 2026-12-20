using Microsoft.Data.Sqlite;
using System.Security.Cryptography;
using System.Text;

namespace student_portal;

internal static class Database
{
    private static readonly string DatabasePath = Path.Combine(AppContext.BaseDirectory, "studentportal.db");
    private static string ConnectionString => $"Data Source={DatabasePath}";

    public static void Initialize()
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL UNIQUE,
                PasswordHash TEXT NOT NULL,
                FullName TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS SubjectUnits (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Code TEXT NOT NULL,
                Name TEXT NOT NULL,
                Unit INTEGER NOT NULL,
                Lecturer TEXT NOT NULL
            );
            """;
        command.ExecuteNonQuery();

        command.CommandText = "SELECT COUNT(*) FROM Users";
        if (Convert.ToInt32(command.ExecuteScalar()) == 0)
        {
            command.CommandText = "INSERT INTO Users (Username, PasswordHash, FullName) VALUES ('student', $password, 'Demo Student')";
            command.Parameters.AddWithValue("$password", HashPassword("student123"));
            command.ExecuteNonQuery();
            command.Parameters.Clear();
        }

        command.CommandText = "SELECT COUNT(*) FROM SubjectUnits";
        if (Convert.ToInt32(command.ExecuteScalar()) == 0)
        {
            command.CommandText = "INSERT INTO SubjectUnits (Code, Name, Unit, Lecturer) VALUES " +
                "('CS101', 'Introduction to Programming', 3, 'Dr. Smith')," +
                "('DB201', 'Database Systems', 3, 'Prof. Jones')," +
                "('NW301', 'Computer Networks', 2, 'Dr. Brown')";
            command.ExecuteNonQuery();
        }
    }

    public static string? Login(string username, string password)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT FullName FROM Users WHERE Username = $username AND PasswordHash = $password";
        command.Parameters.AddWithValue("$username", username.Trim());
        command.Parameters.AddWithValue("$password", HashPassword(password));
        return command.ExecuteScalar() as string;
    }

    public static List<SubjectUnit> GetSubjectUnits()
    {
        var result = new List<SubjectUnit>();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Code, Name, Unit, Lecturer FROM SubjectUnits ORDER BY Code";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new SubjectUnit(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetInt32(3), reader.GetString(4)));
        }
        return result;
    }

    public static void SaveSubjectUnit(SubjectUnit subject)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO SubjectUnits (Code, Name, Unit, Lecturer) VALUES ($code, $name, $unit, $lecturer)";
        AddParameters(command, subject);
        command.ExecuteNonQuery();
    }

    public static void UpdateSubjectUnit(SubjectUnit subject)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE SubjectUnits SET Code=$code, Name=$name, Unit=$unit, Lecturer=$lecturer WHERE Id=$id";
        command.Parameters.AddWithValue("$id", subject.Id);
        AddParameters(command, subject);
        command.ExecuteNonQuery();
    }

    public static void DeleteSubjectUnit(int id)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM SubjectUnits WHERE Id=$id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }

    private static void AddParameters(SqliteCommand command, SubjectUnit subject)
    {
        command.Parameters.AddWithValue("$code", subject.Code);
        command.Parameters.AddWithValue("$name", subject.Name);
        command.Parameters.AddWithValue("$unit", subject.Unit);
        command.Parameters.AddWithValue("$lecturer", subject.Lecturer);
    }

    private static string HashPassword(string password)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password)));
    }
}

internal sealed record SubjectUnit(int Id, string Code, string Name, int Unit, string Lecturer);