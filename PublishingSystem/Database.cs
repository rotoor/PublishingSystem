using System.Data;
using MySql.Data.MySqlClient;

namespace PublishingSystem;

// Всі форми використовують обліковий запис, обраний у вікні входу.
// Пароль не зберігається у файлах проєкту чи у налаштуваннях.
internal sealed record DatabaseSession(string User, string ConnectionString, bool CanWrite);

internal static class Database
{
    private static DatabaseSession? current;
    public static bool IsAuthenticated => current is not null;
    public static string CurrentUser => current?.User ?? "";
    public static bool CanWrite => current?.CanWrite ?? false;
    public static string ConnectionString => current?.ConnectionString
        ?? throw new InvalidOperationException("Спочатку увійдіть у систему.");

    // При необхідності локальний сервер / порт можна налаштувати через змінну середовища;
    // введені у формі логін і пароль завжди мають пріоритет.
    public static DatabaseSession Authenticate(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Введіть ім'я користувача MySQL.");
        username = username.Trim();
        if (username != "publisher_admin" && username != "publisher_viewer")
            throw new UnauthorizedAccessException(
                "Для входу в програму використовуйте publisher_admin або publisher_viewer. " +
                "Обліковий запис root призначений лише для обслуговування MySQL у DBeaver.");
        var baseConnection = Environment.GetEnvironmentVariable("PUBLISHING_MYSQL_CONNECTION")
            ?? "Server=localhost;Port=3306;Database=publishing_radchuk;";
        var builder = new MySqlConnectionStringBuilder(baseConnection)
        {
            UserID = username,
            Password = password,
            PersistSecurityInfo = false
        };
        // База повинна бути однакова для всіх ролей.
        builder.Database = "publishing_radchuk";
        using var connection = new MySqlConnection(builder.ConnectionString);
        connection.Open();
        using var currentUser = new MySqlCommand("SELECT CURRENT_USER()", connection);
        var verifiedUser = Convert.ToString(currentUser.ExecuteScalar()) ?? username;
        using var showGrants = new MySqlCommand("SHOW GRANTS", connection);
        using var reader = showGrants.ExecuteReader();
        bool read = false;
        bool canInsert = false, canUpdate = false, canDelete = false;
        while (reader.Read())
        {
            string grant = reader.GetString(0).ToUpperInvariant();
            // Враховуємо лише права на базу видавництва або весь сервер.
            bool correctScope = grant.Contains("ON *.*") ||
                grant.Contains("ON `PUBLISHING_RADCHUK`.*") ||
                grant.Contains("ON PUBLISHING_RADCHUK.*") ||
                grant.Contains("ON `PUBLISHING_RADCHUK`.`*");
            if (!correctScope) continue;
            bool all = grant.Contains("ALL PRIVILEGES");
            read |= all || grant.Contains("SELECT");
            canInsert |= all || grant.Contains("INSERT");
            canUpdate |= all || grant.Contains("UPDATE");
            canDelete |= all || grant.Contains("DELETE");
        }
        if (!read)
            throw new UnauthorizedAccessException("Користувач не має права SELECT на publishing_radchuk.");
        bool write = canInsert && canUpdate && canDelete;
        if (username == "publisher_admin" && !write)
            throw new UnauthorizedAccessException("Користувачу publisher_admin бракує прав на зміну бази. " +
                "Надайте SELECT, INSERT, UPDATE, DELETE для publishing_radchuk у MySQL.");
        if (username == "publisher_viewer" && (canInsert || canUpdate || canDelete))
            throw new UnauthorizedAccessException("Користувач publisher_viewer має права на зміну бази. " +
                "У MySQL йому дозволено лише SELECT.");
        return new DatabaseSession(verifiedUser, builder.ConnectionString, write);
    }

    public static void Activate(DatabaseSession session) => current = session;
    public static void RequireWrite()
    {
        if (!CanWrite) throw new UnauthorizedAccessException("Ваш обліковий запис має доступ лише для перегляду.");
    }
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
            foreach (var parameter in parameters) command.Parameters.Add(parameter);
        using var adapter = new MySqlDataAdapter(command);
        var result = new DataTable();
        adapter.Fill(result);
        return result;
    }
    public static long Execute(string sql, IEnumerable<MySqlParameter>? parameters = null)
    {
        RequireWrite();
        using var connection = Open();
        using var command = new MySqlCommand(sql, connection);
        if (parameters != null)
            foreach (var parameter in parameters) command.Parameters.Add(parameter);
        command.ExecuteNonQuery();
        return command.LastInsertedId;
    }
}
