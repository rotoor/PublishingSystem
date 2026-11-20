using System.Data;
using MySql.Data.MySqlClient;

namespace PublishingSystem;

// Налаштування для локальної БД із наявного проєкту. Для реальної експлуатації
// використовуйте окремий обліковий запис MySQL, а пароль тримайте поза Git.
internal static class Database
{
    private const string DefaultConnectionString =
        "Server=localhost;Port=3306;Database=publishing_radchuk;Uid=root;Pwd=;";

    internal static string ConnectionString =>
        Environment.GetEnvironmentVariable("PUBLISHING_MYSQL_CONNECTION")
        ?? DefaultConnectionString;

    public static MySqlConnection Open()
    {
        var connection = new MySqlConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    public static DataTable Query(string sql, IEnumerable<MySqlParameter>? parameters = null)
    {
        using var connection = Open();
        using var command = new MySqlCommand(sql, connection);
        if (parameters != null)
            foreach (var p in parameters) command.Parameters.Add(p);
        using var adapter = new MySqlDataAdapter(command);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    public static long Execute(string sql, IEnumerable<MySqlParameter>? parameters = null)
    {
        using var connection = Open();
        using var command = new MySqlCommand(sql, connection);
        if (parameters != null)
            foreach (var p in parameters) command.Parameters.Add(p);
        command.ExecuteNonQuery();
        return command.LastInsertedId;
    }
}
