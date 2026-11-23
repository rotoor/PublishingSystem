using MySql.Data.MySqlClient;

namespace PublishingSystem;
public partial class OrdersForm : Form
{
    private readonly CrudController orders;
    private readonly CrudController orderItems;
    private long currentOrderId;
    private bool dataInitialized;

    public OrdersForm()
    {
        InitializeComponent();
        orders = new CrudController(ordersGrid, saveOrder, cancelOrder, orderEdit, orderDelete,
            "orders", "OrderId",
            "SELECT o.*, c.CustomerName FROM orders o JOIN customers c ON c.CustomerId=o.CustomerId",
            "o.OrderDate DESC, o.OrderId DESC",
            new EditorField[] {
                new("CustomerId",customer,true), new("OrderDate",orderDate,true),
                new("OrderStatus",status,true), new("ExecutionDate",executionDate),
                new("DeliveryMethod",delivery,true) },
            new Dictionary<string,string> {
                {"OrderId","Код замовлення"}, {"CustomerId","Код покупця"},
                {"CustomerName","Покупець"}, {"OrderDate","Дата замовлення"},
                {"ExecutionDate","Дата виконання"}, {"OrderStatus","Статус"},
                {"DeliveryMethod","Доставка"} });

        orderItems = new CrudController(itemsGrid, saveItem, cancelItem, itemEdit, itemDelete,
            "orderitems", "OrderItemId",
            "SELECT oi.*, b.Title FROM orderitems oi JOIN books b ON b.BookId=oi.BookId",
            "oi.OrderItemId",
            new EditorField[] {
                new("BookId",book,true),new("Quantity",quantity,true),
                new("SalePrice",salePrice,true),new("Discount",discount,true) },
            new Dictionary<string,string> {
                {"OrderItemId","Код позиції"},{"OrderId","Код замовлення"},
                {"BookId","Код книги"},{"Title","Книга"},{"Quantity","Кількість"},
                {"SalePrice","Ціна"},{"Discount","Знижка, %"} });

        // Збереження замовлень і позицій проходить через транзакційний складський сервіс.
        orders.CustomSave = WarehouseService.SaveOrder;
        orders.CustomDelete = WarehouseService.DeleteOrder;
        orderItems.CustomSave = WarehouseService.SaveOrderItem;
        orderItems.CustomDelete = WarehouseService.DeleteOrderItem;

        orders.Filter = () => new QueryFilter(
            "o.OrderDate >= @fromDate AND o.OrderDate < @toDate",
            new List<MySqlParameter> {
                new("@fromDate",dateFrom.Value.Date),
                new("@toDate",dateTo.Value.Date.AddDays(1))});
        orderItems.Filter = () => new QueryFilter("oi.OrderId=@orderId",
            new List<MySqlParameter> {new("@orderId",currentOrderId)});
        orderItems.FixedInsertValues = () =>
        {
            if (currentOrderId == 0) throw new InvalidOperationException("Спочатку виберіть замовлення.");
            return new Dictionary<string,object> {{"OrderId",currentOrderId}};
        };
        orders.SelectionChanged += (_,_) => OnOrderChanged();
        viewBookButton.Click += (_,_) => OpenSelectedBook();
        var reportButton = new Button
        {
            Name = "exportOrderSpecification",
            Text = "Специфікація Word",
            Location = new Point(30, 700),
            Size = new Size(185, 30)
        };
        reportButton.Click += (_, _) =>
        {
            if (orders.IsEditing || orderItems.IsEditing)
            {
                MessageBox.Show("Спочатку збережіть або скасуйте зміни у замовленні.");
                return;
            }
            long? id = orders.SelectedId;
            if (!id.HasValue) { MessageBox.Show("Спочатку виберіть замовлення у верхній таблиці."); return; }
            OfficeReports.SaveAndOpen(() => OfficeReports.GenerateOrderSpecification(id.Value));
        };
        Controls.Add(reportButton);
        showButton.Click += (_,_) => { if (dateTo.Value.Date < dateFrom.Value.Date)
            MessageBox.Show("Кінцева дата раніше початкової."); else orders.Reload(); };
        Shown += (_,_) => { InitializeData(); dataInitialized = true; };
        Activated += (_, _) =>
        {
            if (!dataInitialized || orders.IsEditing || orderItems.IsEditing) return;
            orders.Reload(orders.SelectedId);
            if (currentOrderId != 0) orderItems.Reload(orderItems.SelectedId);
        };
    }

    private void InitializeData()
    {
        try
        {
            ComboLookup.Fill(customer,"customers","CustomerId","CustomerName");
            ComboLookup.Fill(book,"books","BookId","Title");
            status.DropDownStyle = ComboBoxStyle.DropDownList;
            status.Items.AddRange(new object[] {"Нове", "В обробці", "Виконано", "Скасовано"});
            delivery.Items.AddRange(new object[] {"Нова пошта", "Укрпошта", "Самовивіз"});
            dateFrom.Value = new DateTime(2020,1,1);
            dateTo.Value = DateTime.Today.AddYears(1);
            orders.Clear();
            orderItems.Clear();
            orders.Reload();
        }
        catch (Exception ex) { MessageBox.Show("Помилка завантаження: " + ex.Message); }
    }

    private void OpenSelectedBook()
    {
        var bookId = orderItems.SelectedValue("BookId");
        if (bookId == null || bookId == DBNull.Value)
        {
            MessageBox.Show("Спочатку виберіть позицію замовлення.");
            return;
        }
        long id = Convert.ToInt64(bookId);
        WindowManager.Open("books:book:" + id, () => new BooksForm(id));
        // Дані позицій будуть оновлені після повернення до замовлень.
    }

    private void OnOrderChanged()
    {
        long id = orders.SelectedId ?? 0;
        if (currentOrderId == id) return;
        currentOrderId = id;
        orderItems.Clear();
        saveItem.Enabled = id != 0;
        cancelItem.Enabled = id != 0;
        itemsGrid.Enabled = id != 0;
        if (id != 0) orderItems.Reload();
        else itemsGrid.DataSource = null;
    }
}
