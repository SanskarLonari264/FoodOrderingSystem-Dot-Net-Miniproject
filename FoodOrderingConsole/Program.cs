using Microsoft.Data.SqlClient;

class Program
{
    static string connectionString =
        "Server=(localdb)\\MSSQLLocalDB;Database=FoodOrderingDB;Trusted_Connection=True;TrustServerCertificate=True;";

    static void Main()
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("==========================================");
            Console.WriteLine("       FOOD ORDERING SYSTEM");
            Console.WriteLine("   CONSOLE MANAGEMENT & REPORTS");
            Console.WriteLine("==========================================");
            Console.WriteLine();
            Console.WriteLine("1. View Menu");
            Console.WriteLine("2. Add Food");
            Console.WriteLine("3. Edit Food");
            Console.WriteLine("4. Delete Food");
            Console.WriteLine();
            Console.WriteLine("5. View All Orders");
            Console.WriteLine("6. View Order Details");
            Console.WriteLine("7. Update Order Status");
            Console.WriteLine();
            Console.WriteLine("8. Total Orders");
            Console.WriteLine("9. Total Sales");
            Console.WriteLine("10. Today's Sales");
            Console.WriteLine("11. Daily Sales Report");
            Console.WriteLine();
            Console.WriteLine("12. Exit");
            Console.WriteLine();
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    ViewMenu();
                    break;

                case "2":
                    AddFood();
                    break;

                case "3":
                    EditFood();
                    break;

                case "4":
                    DeleteFood();
                    break;

                case "5":
                    ViewAllOrders();
                    break;

                case "6":
                    ViewOrderDetails();
                    break;

                case "7":
                    UpdateOrderStatus();
                    break;

                case "8":
                    TotalOrders();
                    break;

                case "9":
                    TotalSales();
                    break;

                case "10":
                    TodaysSales();
                    break;

                case "11":
                    DailySalesReport();
                    break;

                case "12":
                    Console.WriteLine("Thank you!");
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    Pause();
                    break;
            }
        }
    }

    // =====================================================
    // 1. VIEW MENU
    // =====================================================

    static void ViewMenu()
    {
        Console.Clear();

        Console.WriteLine("==========================================");
        Console.WriteLine("              FOOD MENU");
        Console.WriteLine("==========================================");

        using SqlConnection con = new SqlConnection(connectionString);

        string query = @"
            SELECT MenuItemId, Name, Description,
                   Price, Category, IsAvailable
            FROM MenuItems
            ORDER BY Category, Name";

        using SqlCommand cmd = new SqlCommand(query, con);

        con.Open();

        using SqlDataReader reader = cmd.ExecuteReader();

        Console.WriteLine();

        while (reader.Read())
        {
            Console.WriteLine("------------------------------------------");

            Console.WriteLine(
                $"ID       : {reader["MenuItemId"]}");

            Console.WriteLine(
                $"Food     : {reader["Name"]}");

            Console.WriteLine(
                $"Category : {reader["Category"]}");

            Console.WriteLine(
                $"Price    : ₹{reader["Price"]}");

            Console.WriteLine(
                $"Available: {(Convert.ToBoolean(reader["IsAvailable"]) ? "Yes" : "No")}");

            Console.WriteLine(
                $"Description: {reader["Description"]}");
        }

        Console.WriteLine("------------------------------------------");

        Pause();
    }

    // =====================================================
    // 2. ADD FOOD
    // =====================================================

    static void AddFood()
    {
        Console.Clear();

        Console.WriteLine("==========================================");
        Console.WriteLine("              ADD FOOD");
        Console.WriteLine("==========================================");

        Console.Write("Food Name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Description: ");
        string description = Console.ReadLine() ?? "";

        Console.Write("Price: ");
        decimal price = Convert.ToDecimal(Console.ReadLine());

        Console.Write("Category: ");
        string category = Console.ReadLine() ?? "";

        using SqlConnection con = new SqlConnection(connectionString);

        string query = @"
            INSERT INTO MenuItems
            (Name, Description, Price, Category, IsAvailable)
            VALUES
            (@Name, @Description, @Price, @Category, 1)";

        using SqlCommand cmd = new SqlCommand(query, con);

        cmd.Parameters.AddWithValue("@Name", name);
        cmd.Parameters.AddWithValue("@Description", description);
        cmd.Parameters.AddWithValue("@Price", price);
        cmd.Parameters.AddWithValue("@Category", category);

        con.Open();

        cmd.ExecuteNonQuery();

        Console.WriteLine();
        Console.WriteLine("Food added successfully!");

        Pause();
    }

    // =====================================================
    // 3. EDIT FOOD
    // =====================================================

    static void EditFood()
    {
        Console.Clear();

        Console.WriteLine("==========================================");
        Console.WriteLine("              EDIT FOOD");
        Console.WriteLine("==========================================");

        Console.Write("Enter Food ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        Console.Write("New Food Name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("New Description: ");
        string description = Console.ReadLine() ?? "";

        Console.Write("New Price: ");
        decimal price = Convert.ToDecimal(Console.ReadLine());

        Console.Write("New Category: ");
        string category = Console.ReadLine() ?? "";

        using SqlConnection con = new SqlConnection(connectionString);

        string query = @"
            UPDATE MenuItems
            SET Name = @Name,
                Description = @Description,
                Price = @Price,
                Category = @Category
            WHERE MenuItemId = @Id";

        using SqlCommand cmd = new SqlCommand(query, con);

        cmd.Parameters.AddWithValue("@Id", id);
        cmd.Parameters.AddWithValue("@Name", name);
        cmd.Parameters.AddWithValue("@Description", description);
        cmd.Parameters.AddWithValue("@Price", price);
        cmd.Parameters.AddWithValue("@Category", category);

        con.Open();

        int rows = cmd.ExecuteNonQuery();

        Console.WriteLine();

        if (rows > 0)
            Console.WriteLine("Food updated successfully!");
        else
            Console.WriteLine("Food ID not found.");

        Pause();
    }

    // =====================================================
    // 4. DELETE FOOD
    // =====================================================

    static void DeleteFood()
    {
        Console.Clear();

        Console.WriteLine("==========================================");
        Console.WriteLine("             DELETE FOOD");
        Console.WriteLine("==========================================");

        Console.Write("Enter Food ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        using SqlConnection con = new SqlConnection(connectionString);

        string query = @"
            UPDATE MenuItems
            SET IsAvailable = 0
            WHERE MenuItemId = @Id";

        using SqlCommand cmd = new SqlCommand(query, con);

        cmd.Parameters.AddWithValue("@Id", id);

        con.Open();

        int rows = cmd.ExecuteNonQuery();

        Console.WriteLine();

        if (rows > 0)
            Console.WriteLine("Food disabled successfully!");
        else
            Console.WriteLine("Food ID not found.");

        Pause();
    }

    // =====================================================
    // 5. VIEW ALL ORDERS
    // =====================================================

    static void ViewAllOrders()
    {
        Console.Clear();

        Console.WriteLine("==========================================");
        Console.WriteLine("              ALL ORDERS");
        Console.WriteLine("==========================================");

        using SqlConnection con = new SqlConnection(connectionString);

        string query = @"
            SELECT OrderId,
                   OrderDate,
                   CustomerName,
                   Status,
                   TotalAmount
            FROM Orders
            ORDER BY OrderDate DESC";

        using SqlCommand cmd = new SqlCommand(query, con);

        con.Open();

        using SqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            Console.WriteLine("------------------------------------------");

            Console.WriteLine(
                $"Order ID     : {reader["OrderId"]}");

            Console.WriteLine(
                $"Customer     : {reader["CustomerName"]}");

            Console.WriteLine(
                $"Date         : {Convert.ToDateTime(reader["OrderDate"]):dd-MM-yyyy hh:mm tt}");

            Console.WriteLine(
                $"Status       : {reader["Status"]}");

            Console.WriteLine(
                $"Total Amount : ₹{reader["TotalAmount"]}");
        }

        Console.WriteLine("------------------------------------------");

        Pause();
    }

    // =====================================================
    // 6. VIEW ORDER DETAILS
    // =====================================================

    static void ViewOrderDetails()
    {
        Console.Clear();

        Console.WriteLine("==========================================");
        Console.WriteLine("            ORDER DETAILS");
        Console.WriteLine("==========================================");

        Console.Write("Enter Order ID: ");
        int orderId = Convert.ToInt32(Console.ReadLine());

        using SqlConnection con = new SqlConnection(connectionString);

        con.Open();

        string orderQuery = @"
            SELECT OrderId,
                   OrderDate,
                   CustomerName,
                   Status,
                   TotalAmount
            FROM Orders
            WHERE OrderId = @OrderId";

        using SqlCommand orderCmd =
            new SqlCommand(orderQuery, con);

        orderCmd.Parameters.AddWithValue("@OrderId", orderId);

        using SqlDataReader orderReader =
            orderCmd.ExecuteReader();

        if (!orderReader.Read())
        {
            Console.WriteLine("Order not found.");
            orderReader.Close();
            Pause();
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"Order ID : {orderReader["OrderId"]}");
        Console.WriteLine($"Customer : {orderReader["CustomerName"]}");
        Console.WriteLine(
            $"Date     : {Convert.ToDateTime(orderReader["OrderDate"]):dd-MM-yyyy hh:mm tt}");
        Console.WriteLine($"Status   : {orderReader["Status"]}");
        Console.WriteLine(
            $"Total    : ₹{orderReader["TotalAmount"]}");

        orderReader.Close();

        Console.WriteLine();
        Console.WriteLine("Ordered Items");
        Console.WriteLine("------------------------------------------");

        string itemQuery = @"
            SELECT M.Name,
                   OI.Quantity,
                   OI.Price,
                   (OI.Quantity * OI.Price) AS ItemTotal
            FROM OrderItems OI
            INNER JOIN MenuItems M
                ON OI.MenuItemId = M.MenuItemId
            WHERE OI.OrderId = @OrderId";

        using SqlCommand itemCmd =
            new SqlCommand(itemQuery, con);

        itemCmd.Parameters.AddWithValue("@OrderId", orderId);

        using SqlDataReader itemReader =
            itemCmd.ExecuteReader();

        while (itemReader.Read())
        {
            Console.WriteLine(
                $"{itemReader["Name"]} | Qty: {itemReader["Quantity"]} | " +
                $"Price: ₹{itemReader["Price"]} | " +
                $"Total: ₹{itemReader["ItemTotal"]}");
        }

        Pause();
    }

    // =====================================================
    // 7. UPDATE ORDER STATUS
    // =====================================================

    static void UpdateOrderStatus()
    {
        Console.Clear();

        Console.WriteLine("==========================================");
        Console.WriteLine("          UPDATE ORDER STATUS");
        Console.WriteLine("==========================================");

        Console.Write("Enter Order ID: ");
        int orderId = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine();
        Console.WriteLine("1. Pending");
        Console.WriteLine("2. Confirmed");
        Console.WriteLine("3. Preparing");
        Console.WriteLine("4. Out for Delivery");
        Console.WriteLine("5. Delivered");

        Console.Write("Choose status: ");

        string choice = Console.ReadLine() ?? "";

        string status = choice switch
        {
            "1" => "Pending",
            "2" => "Confirmed",
            "3" => "Preparing",
            "4" => "Out for Delivery",
            "5" => "Delivered",
            _ => ""
        };

        if (status == "")
        {
            Console.WriteLine("Invalid status.");
            Pause();
            return;
        }

        using SqlConnection con = new SqlConnection(connectionString);

        string query = @"
            UPDATE Orders
            SET Status = @Status
            WHERE OrderId = @OrderId";

        using SqlCommand cmd = new SqlCommand(query, con);

        cmd.Parameters.AddWithValue("@OrderId", orderId);
        cmd.Parameters.AddWithValue("@Status", status);

        con.Open();

        int rows = cmd.ExecuteNonQuery();

        Console.WriteLine();

        if (rows > 0)
            Console.WriteLine("Order status updated successfully!");
        else
            Console.WriteLine("Order ID not found.");

        Pause();
    }

    // =====================================================
    // 8. TOTAL ORDERS
    // =====================================================

    static void TotalOrders()
    {
        Console.Clear();

        Console.WriteLine("==========================================");
        Console.WriteLine("             TOTAL ORDERS");
        Console.WriteLine("==========================================");

        using SqlConnection con = new SqlConnection(connectionString);

        string query = "SELECT COUNT(*) FROM Orders";

        using SqlCommand cmd = new SqlCommand(query, con);

        con.Open();

        int total = Convert.ToInt32(cmd.ExecuteScalar());

        Console.WriteLine();
        Console.WriteLine($"Total Orders: {total}");

        Pause();
    }

    // =====================================================
    // 9. TOTAL SALES
    // =====================================================

    static void TotalSales()
    {
        Console.Clear();

        Console.WriteLine("==========================================");
        Console.WriteLine("              TOTAL SALES");
        Console.WriteLine("==========================================");

        using SqlConnection con = new SqlConnection(connectionString);

        string query = @"
            SELECT ISNULL(SUM(TotalAmount), 0)
            FROM Orders";

        using SqlCommand cmd = new SqlCommand(query, con);

        con.Open();

        decimal total =
            Convert.ToDecimal(cmd.ExecuteScalar());

        Console.WriteLine();
        Console.WriteLine($"Total Sales: ₹{total:0.00}");

        Pause();
    }

    // =====================================================
    // 10. TODAY'S SALES
    // =====================================================

    static void TodaysSales()
    {
        Console.Clear();

        Console.WriteLine("==========================================");
        Console.WriteLine("             TODAY'S SALES");
        Console.WriteLine("==========================================");

        using SqlConnection con = new SqlConnection(connectionString);

        string query = @"
            SELECT ISNULL(SUM(TotalAmount), 0)
            FROM Orders
            WHERE CAST(OrderDate AS DATE) = CAST(GETDATE() AS DATE)";

        using SqlCommand cmd = new SqlCommand(query, con);

        con.Open();

        decimal sales =
            Convert.ToDecimal(cmd.ExecuteScalar());

        Console.WriteLine();
        Console.WriteLine(
            $"Today's Sales: ₹{sales:0.00}");

        Pause();
    }

    // =====================================================
    // 11. DAILY SALES REPORT
    // =====================================================

    static void DailySalesReport()
    {
        Console.Clear();

        Console.WriteLine("==========================================");
        Console.WriteLine("           DAILY SALES REPORT");
        Console.WriteLine("==========================================");

        using SqlConnection con = new SqlConnection(connectionString);

        string query = @"
            SELECT
                CAST(OrderDate AS DATE) AS OrderDay,
                COUNT(OrderId) AS TotalOrders,
                ISNULL(SUM(TotalAmount), 0) AS TotalSales
            FROM Orders
            GROUP BY CAST(OrderDate AS DATE)
            ORDER BY OrderDay DESC";

        using SqlCommand cmd = new SqlCommand(query, con);

        con.Open();

        using SqlDataReader reader = cmd.ExecuteReader();

        Console.WriteLine();

        Console.WriteLine(
            "Date          Orders          Sales");

        Console.WriteLine(
            "------------------------------------------");

        while (reader.Read())
        {
            DateTime date =
                Convert.ToDateTime(reader["OrderDay"]);

            int orders =
                Convert.ToInt32(reader["TotalOrders"]);

            decimal sales =
                Convert.ToDecimal(reader["TotalSales"]);

            Console.WriteLine(
                $"{date:dd-MM-yyyy}     {orders}              ₹{sales:0.00}");
        }

        Console.WriteLine(
            "------------------------------------------");

        Pause();
    }

    // =====================================================
    // PAUSE
    // =====================================================

    static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}