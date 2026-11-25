using MySql.Data.MySqlClient;

namespace PublishingSystem;

// Складські операції виконуються у транзакціях. Кожний рух є окремим записом журналу.
internal static class WarehouseService
{
    private static MySqlCommand Command(MySqlConnection connection, MySqlTransaction tx,
        string sql, params (string Name, object? Value)[] parameters)
    {
        var cmd = new MySqlCommand(sql, connection, tx);
        foreach (var (name, value) in parameters)
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return cmd;
    }

    private static long Number(MySqlConnection connection, MySqlTransaction tx, string sql,
        params (string Name, object? Value)[] parameters)
    {
        using var cmd = Command(connection, tx, sql, parameters);
        return Convert.ToInt64(cmd.ExecuteScalar() ?? 0L);
    }

    private static void Run(MySqlConnection connection, MySqlTransaction tx, string sql,
        params (string Name, object? Value)[] parameters)
    {
        using var cmd = Command(connection, tx, sql, parameters);
        cmd.ExecuteNonQuery();
    }

    // Назви таблиць тут є константами із нашого коду, а не введенням користувача.
    private static long Insert(MySqlConnection con, MySqlTransaction tx,
        string table, Dictionary<string, object> values)
    {
        var keys = values.Keys.ToList();
        string columns = string.Join(", ", keys.Select(k => "`" + k + "`"));
        string args = string.Join(", ", keys.Select((_, i) => "@p" + i));
        using var cmd = new MySqlCommand($"INSERT INTO `{table}` ({columns}) VALUES ({args})", con, tx);
        for (int i = 0; i < keys.Count; i++) cmd.Parameters.AddWithValue("@p" + i, values[keys[i]]);
        cmd.ExecuteNonQuery();
        return cmd.LastInsertedId;
    }

    private static void Update(MySqlConnection con, MySqlTransaction tx,
        string table, string idColumn, long id, Dictionary<string, object> values)
    {
        var keys = values.Keys.ToList();
        string changes = string.Join(", ", keys.Select((k, i) => "`" + k + "`=@p" + i));
        using var cmd = new MySqlCommand($"UPDATE `{table}` SET {changes} WHERE `{idColumn}`=@id", con, tx);
        for (int i = 0; i < keys.Count; i++) cmd.Parameters.AddWithValue("@p" + i, values[keys[i]]);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private static void LockBook(MySqlConnection con, MySqlTransaction tx, long bookId)
    {
        long book = Number(con, tx,
            "SELECT BookId FROM books WHERE BookId=@id FOR UPDATE", ("@id", bookId));
        if (book == 0) throw new InvalidOperationException("Книгу не знайдено.");
    }

    private static long Stock(MySqlConnection con, MySqlTransaction tx, long bookId) =>
        Number(con, tx, "SELECT COALESCE(SUM(QuantityChange),0) FROM stockmovements WHERE BookId=@bookId",
            ("@bookId", bookId));

    private static long Reserved(MySqlConnection con, MySqlTransaction tx, long bookId) =>
        Number(con, tx, "SELECT COALESCE(SUM(oi.Quantity),0) FROM orderitems oi " +
            "JOIN orders o ON o.OrderId=oi.OrderId WHERE oi.BookId=@bookId AND o.OrderStatus='В обробці'",
            ("@bookId", bookId));

    private static void ValidateReservations(MySqlConnection con, MySqlTransaction tx, long bookId)
    {
        LockBook(con, tx, bookId);
        long available = Stock(con, tx, bookId);
        long reserved = Reserved(con, tx, bookId);
        if (available < reserved)
            throw new InvalidOperationException($"Книга №{bookId}: на складі {available}, " +
                $"зарезервовано {reserved}. Недостатньо примірників. " +
                "Перевірте залишки або замовте новий тираж.");
    }

    // Примітка потрібна лише для ручних коригувань. Для надходжень та
    // відвантажень джерело вже визначається через PrintRunId / OrderItemId.
    private static void Movement(MySqlConnection con, MySqlTransaction tx, long bookId,
        int change, string type, long? printRunId = null, long? orderItemId = null,
        DateTime? date = null, string? note = null)
    {
        if (change == 0) throw new InvalidOperationException("Кількість не може дорівнювати нулю.");
        if (type == "ADJUSTMENT" && string.IsNullOrWhiteSpace(note))
            throw new InvalidOperationException("Вкажіть причину коригування.");
        // Автоматичні операції ніколи не дублюють тип/номер документа у Note.
        if (type != "ADJUSTMENT") note = null;
        Run(con, tx, "INSERT INTO stockmovements " +
            "(BookId,MovementDate,QuantityChange,MovementType,PrintRunId,OrderItemId,Note) " +
            "VALUES (@book,@date,@qty,@type,@run,@item,@note)",
            ("@book", bookId), ("@date", date ?? DateTime.Now), ("@qty", change),
            ("@type", type), ("@run", printRunId), ("@item", orderItemId), ("@note", note));
    }

    private sealed record Line(long ItemId, long BookId, int Quantity);

    private static List<Line> OrderLines(MySqlConnection con, MySqlTransaction tx, long orderId)
    {
        using var cmd = Command(con, tx,
            "SELECT OrderItemId,BookId,Quantity FROM orderitems " +
            "WHERE OrderId=@id ORDER BY BookId,OrderItemId FOR UPDATE", ("@id", orderId));
        using var reader = cmd.ExecuteReader();
        var result = new List<Line>();
        while (reader.Read()) result.Add(new Line(Convert.ToInt64(reader.GetValue(0)), Convert.ToInt64(reader.GetValue(1)), Convert.ToInt32(reader.GetValue(2))));
        return result;
    }

    private static string OrderStatus(MySqlConnection con, MySqlTransaction tx, long orderId)
    {
        using var cmd = Command(con, tx,
            "SELECT OrderStatus FROM orders WHERE OrderId=@id FOR UPDATE", ("@id", orderId));
        object? value = cmd.ExecuteScalar();
        if (value == null) throw new InvalidOperationException("Замовлення не знайдено.");
        return Convert.ToString(value)!;
    }

    public static long SaveOrder(Dictionary<string, object> values, long? id)
    {
        Database.RequireWrite();
        string nextStatus = Convert.ToString(values["OrderStatus"]) ?? "";
        if (nextStatus is not ("Нове" or "В обробці" or "Виконано" or "Скасовано"))
            throw new InvalidOperationException("Оберіть правильний статус замовлення.");
        using var con = Database.Open();
        using var tx = con.BeginTransaction();
        long saved;
        if (id == null)
        {
            if (nextStatus == "Виконано")
                throw new InvalidOperationException("Спочатку створіть замовлення та додайте його позиції.");
            saved = Insert(con, tx, "orders", values);
        }
        else
        {
            saved = id.Value;
            string oldStatus = OrderStatus(con, tx, saved);
            if (oldStatus == "Виконано")
                throw new InvalidOperationException("Виконане замовлення вже відвантажено і закрито. " +
                    "Змінити його не можна: операцію зафіксовано в журналі складу.");
            if (nextStatus == "Виконано" && values["ExecutionDate"] == DBNull.Value)
                values["ExecutionDate"] = DateTime.Now;
            var lines = OrderLines(con, tx, saved);
            Update(con, tx, "orders", "OrderId", saved, values);
            if (nextStatus == "В обробці" && oldStatus != "В обробці")
            {
                foreach (long bookId in lines.Select(l => l.BookId).Distinct().OrderBy(x => x))
                    ValidateReservations(con, tx, bookId);
            }
            if (nextStatus == "Виконано" && oldStatus != "Виконано")
            {
                if (lines.Count == 0)
                    throw new InvalidOperationException("Не можна виконати замовлення без позицій.");
                foreach (var group in lines.GroupBy(l => l.BookId).OrderBy(g => g.Key))
                {
                    LockBook(con, tx, group.Key);
                    long onHand = Stock(con, tx, group.Key);
                    long reservedByOthers = Reserved(con, tx, group.Key); // тепер цей заказ уже не в резерві
                    long needed = group.Sum(l => (long)l.Quantity);
                    if (onHand < needed + reservedByOthers)
                        throw new InvalidOperationException($"Недостатньо книги №{group.Key}: " +
                            $"залишок {onHand}, потрібно {needed}, інші резерви {reservedByOthers}.");
                }
                DateTime when = values["ExecutionDate"] == DBNull.Value
                    ? DateTime.Now : Convert.ToDateTime(values["ExecutionDate"]);
                foreach (var line in lines)
                    Movement(con, tx, line.BookId, -line.Quantity, "SHIPMENT",
                        orderItemId: line.ItemId, date: when);
            }
        }
        tx.Commit();
        return saved;
    }

    public static void DeleteOrder(long id)
    {
        Database.RequireWrite();
        using var con = Database.Open();
        using var tx = con.BeginTransaction();
        if (OrderStatus(con, tx, id) == "Виконано")
            throw new InvalidOperationException("Виконане замовлення не можна видаляти.");
        Run(con, tx, "DELETE FROM orderitems WHERE OrderId=@id", ("@id", id));
        Run(con, tx, "DELETE FROM orders WHERE OrderId=@id", ("@id", id));
        tx.Commit();
    }

    public static long SaveOrderItem(Dictionary<string, object> values, long? id)
    {
        Database.RequireWrite();
        long orderId;
        if (id == null) orderId = Convert.ToInt64(values["OrderId"]);
        else
        {
            using var con0 = Database.Open();
            using var cmd0 = new MySqlCommand("SELECT OrderId FROM orderitems WHERE OrderItemId=@id", con0);
            cmd0.Parameters.AddWithValue("@id", id.Value);
            orderId = Convert.ToInt64(cmd0.ExecuteScalar() ?? 0L);
            if (orderId == 0) throw new InvalidOperationException("Позицію замовлення не знайдено.");
        }
        using var con = Database.Open();
        using var tx = con.BeginTransaction();
        string status = OrderStatus(con, tx, orderId);
        if (status is "Виконано" or "Скасовано")
            throw new InvalidOperationException("Позиції виконаного або скасованого замовлення змінювати не можна.");
        long? previousBookId = null;
        if (id.HasValue)
        {
            using var oldCmd = Command(con, tx,
                "SELECT BookId FROM orderitems WHERE OrderItemId=@id AND OrderId=@orderId FOR UPDATE",
                ("@id", id.Value), ("@orderId", orderId));
            object? old = oldCmd.ExecuteScalar();
            if (old == null) throw new InvalidOperationException("Позицію не знайдено.");
            previousBookId = Convert.ToInt64(old);
        }
        int quantity = Convert.ToInt32(values["Quantity"]);
        if (quantity <= 0) throw new InvalidOperationException("Кількість повинна бути більшою за нуль.");
        long saved = id.HasValue ? id.Value : Insert(con, tx, "orderitems", values);
        if (id.HasValue) Update(con, tx, "orderitems", "OrderItemId", saved, values);
        if (status == "В обробці")
        {
            var books = new[] { previousBookId, (long?)Convert.ToInt64(values["BookId"]) }
                .Where(x => x.HasValue).Select(x => x!.Value).Distinct().OrderBy(x => x);
            foreach (long bookId in books) ValidateReservations(con, tx, bookId);
        }
        tx.Commit();
        return saved;
    }

    public static void DeleteOrderItem(long id)
    {
        Database.RequireWrite();
        using var con = Database.Open();
        using var tx = con.BeginTransaction();
        long orderId = Number(con, tx,
            "SELECT OrderId FROM orderitems WHERE OrderItemId=@id", ("@id", id));
        if (orderId == 0) throw new InvalidOperationException("Позицію не знайдено.");
        string status = OrderStatus(con, tx, orderId);
        if (status is "Виконано" or "Скасовано")
            throw new InvalidOperationException("Позиції виконаного або скасованого замовлення видаляти не можна.");
        Run(con, tx, "DELETE FROM orderitems WHERE OrderItemId=@id", ("@id", id));
        tx.Commit();
    }

    public static long SavePrintRun(Dictionary<string, object> values, long? id)
    {
        Database.RequireWrite();
        int qty = Convert.ToInt32(values["CopiesCount"]);
        if (qty <= 0) throw new InvalidOperationException("Кількість примірників повинна бути більшою за нуль.");
        object received = values["ReceiveDate"];
        bool isReceived = received != DBNull.Value;
        if (isReceived && Convert.ToDateTime(received).Date < Convert.ToDateTime(values["OrderDate"]).Date)
            throw new InvalidOperationException("Дата отримання не може передувати даті замовлення тиражу.");
        using var con = Database.Open();
        using var tx = con.BeginTransaction();
        long saved;
        if (id == null)
            saved = Insert(con, tx, "printruns", values);
        else
        {
            saved = id.Value;
            using var cmd = Command(con, tx,
                "SELECT BookId,CopiesCount,ReceiveDate FROM printruns WHERE PrintRunId=@id FOR UPDATE", ("@id", saved));
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) throw new InvalidOperationException("Тираж не знайдено.");
            long oldBookId = Convert.ToInt64(reader.GetValue(0));
            int oldQty = reader.GetInt32(1);
            DateTime? oldReceiveDate = reader.IsDBNull(2) ? null : reader.GetDateTime(2);
            reader.Close();
            if (oldReceiveDate.HasValue && (
                oldBookId != Convert.ToInt64(values["BookId"]) ||
                oldQty != qty || !isReceived ||
                oldReceiveDate.Value.Date != Convert.ToDateTime(received).Date))
                throw new InvalidOperationException("Отриманий тираж уже враховано на складі. " +
                    "Зміну кількості або книги оформіть коригуванням на складі.");
            Update(con, tx, "printruns", "PrintRunId", saved, values);
            if (oldReceiveDate.HasValue) isReceived = false; // повторне надходження не створюємо
        }
        if (isReceived)
        {
            long bookId = Convert.ToInt64(values["BookId"]);
            LockBook(con, tx, bookId);
            Movement(con, tx, bookId, qty, "RECEIPT",
                printRunId: saved, date: Convert.ToDateTime(received));
        }
        tx.Commit();
        return saved;
    }

    public static void DeletePrintRun(long id)
    {
        Database.RequireWrite();
        using var con = Database.Open();
        using var tx = con.BeginTransaction();
        using var cmd = Command(con, tx,
            "SELECT ReceiveDate FROM printruns WHERE PrintRunId=@id FOR UPDATE", ("@id", id));
        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) throw new InvalidOperationException("Тираж не знайдено.");
        bool received = !reader.IsDBNull(0);
        reader.Close();
        if (received) throw new InvalidOperationException("Отриманий тираж не можна видаляти: він уже врахований на складі.");
        Run(con, tx, "DELETE FROM printruns WHERE PrintRunId=@id", ("@id", id));
        tx.Commit();
    }

    public static void Adjustment(long bookId, int change, string note)
    {
        Database.RequireWrite();
        if (change == 0) throw new ArgumentException("Вкажіть ненульову кількість.");
        if (string.IsNullOrWhiteSpace(note)) throw new ArgumentException("Вкажіть причину коригування.");
        using var con = Database.Open();
        using var tx = con.BeginTransaction();
        LockBook(con, tx, bookId);
        long oldStock = Stock(con, tx, bookId);
        long newStock = oldStock + change;
        long reserved = Reserved(con, tx, bookId);
        if (change < 0 && newStock < reserved)
            throw new InvalidOperationException($"Недостатньо примірників: новий залишок {newStock}, резерв {reserved}.");
        Movement(con, tx, bookId, change, "ADJUSTMENT", note: note.Trim());
        tx.Commit();
    }

    public static void SetMinimumStock(long bookId, int minimum)
    {
        Database.RequireWrite();
        if (minimum < 0) throw new ArgumentException("Мінімальний запас не може бути від’ємним.");
        using var con = Database.Open();
        using var cmd = new MySqlCommand("UPDATE books SET MinimumStock=@minimum WHERE BookId=@bookId", con);
        cmd.Parameters.AddWithValue("@minimum", minimum);
        cmd.Parameters.AddWithValue("@bookId", bookId);
        cmd.ExecuteNonQuery();
    }
}
