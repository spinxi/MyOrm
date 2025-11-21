using Microsoft.Data.Sqlite;

namespace MyOrmLibrary;

public class MyDatabase
{
    private readonly string _connectionString;

    public MyDatabase(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void Insert<T>(T item)
    {
        string sql = SqlBuilder.GetInsertSql(item);

        // 2. Change SQLiteConnection to SqliteConnection (lowercase 'lite')
        using (var connection = new SqliteConnection(_connectionString))
        {
            connection.Open();

            // 3. Change SQLiteCommand to SqliteCommand
            using (var command = new SqliteCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }
        }
    }

    public void ExecuteSql(string sql)
    {
        using (var connection = new SqliteConnection(_connectionString))
        {
            connection.Open();
            using (var command = new SqliteCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }
        }
    }
}