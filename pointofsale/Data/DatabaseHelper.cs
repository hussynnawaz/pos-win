using Microsoft.Data.Sqlite;
using pointofsale.Models;
using System.Security.Cryptography;
using System.Text;

namespace pointofsale.Data
{
    public static class DatabaseHelper
    {
        private static readonly string DbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "pos.db");
        private static readonly string ConnectionString = $"Data Source={DbPath}";

        public static SqliteConnection GetConnection()
        {
            var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using (var pragma = connection.CreateCommand())
            {
                pragma.CommandText = @"
                    PRAGMA foreign_keys = ON;
                    PRAGMA journal_mode = WAL;
                    PRAGMA busy_timeout = 5000;
                    PRAGMA synchronous = NORMAL;
                    PRAGMA auto_vacuum = INCREMENTAL;
                    PRAGMA cache_size = -8000;
                    PRAGMA temp_store = MEMORY;
                    PRAGMA mmap_size = 268435456;
                    PRAGMA wal_autocheckpoint = 1000;
                    PRAGMA secure_delete = OFF;
                ";
                pragma.ExecuteNonQuery();
            }

            return connection;
        }

        public static void InitializeDatabase()
        {
            using var connection = GetConnection();
            using var transaction = connection.BeginTransaction();

            var command = connection.CreateCommand();
            command.Transaction = transaction;

            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Employees (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL UNIQUE,
                    PasswordHash TEXT NOT NULL,
                    FullName TEXT NOT NULL,
                    Role TEXT NOT NULL DEFAULT 'Cashier',
                    IsActive INTEGER NOT NULL DEFAULT 1,
                    CreatedAt TEXT NOT NULL DEFAULT (datetime('now'))
                );

                CREATE TABLE IF NOT EXISTS Products (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Barcode TEXT UNIQUE,
                    Price REAL NOT NULL,
                    PurchasePrice REAL NOT NULL DEFAULT 0,
                    StockQuantity INTEGER NOT NULL DEFAULT 0,
                    Category TEXT DEFAULT '',
                    IsActive INTEGER NOT NULL DEFAULT 1,
                    CreatedAt TEXT NOT NULL DEFAULT (datetime('now'))
                );

                CREATE TABLE IF NOT EXISTS Sales (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    EmployeeId INTEGER NOT NULL,
                    SubTotal REAL NOT NULL,
                    DiscountAmount REAL NOT NULL DEFAULT 0,
                    TaxAmount REAL NOT NULL DEFAULT 0,
                    Total REAL NOT NULL,
                    PaymentMethod TEXT NOT NULL DEFAULT 'Cash',
                    SaleDate TEXT NOT NULL DEFAULT (datetime('now')),
                    FOREIGN KEY (EmployeeId) REFERENCES Employees(Id) ON DELETE CASCADE ON UPDATE CASCADE
                );

                CREATE TABLE IF NOT EXISTS SaleItems (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    SaleId INTEGER NOT NULL,
                    ProductId INTEGER NOT NULL,
                    ProductName TEXT NOT NULL,
                    Quantity INTEGER NOT NULL,
                    UnitPrice REAL NOT NULL,
                    TotalPrice REAL NOT NULL,
                    FOREIGN KEY (SaleId) REFERENCES Sales(Id) ON DELETE CASCADE ON UPDATE CASCADE,
                    FOREIGN KEY (ProductId) REFERENCES Products(Id) ON DELETE CASCADE ON UPDATE CASCADE
                );

                CREATE TABLE IF NOT EXISTS InventoryLogs (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ProductId INTEGER NOT NULL,
                    ProductName TEXT NOT NULL,
                    QuantityChange INTEGER NOT NULL,
                    Reason TEXT NOT NULL,
                    LogDate TEXT NOT NULL DEFAULT (datetime('now')),
                    FOREIGN KEY (ProductId) REFERENCES Products(Id) ON DELETE CASCADE ON UPDATE CASCADE
                );
            ";

            command.ExecuteNonQuery();

            // Migration: add PurchasePrice column if missing
            try
            {
                var alterCmd = connection.CreateCommand();
                alterCmd.Transaction = transaction;
                alterCmd.CommandText = "ALTER TABLE Products ADD COLUMN PurchasePrice REAL NOT NULL DEFAULT 0";
                alterCmd.ExecuteNonQuery();
            }
            catch { /* column already exists */ }

            // Seed default admin user if no employees exist
            var checkCmd = connection.CreateCommand();
            checkCmd.Transaction = transaction;
            checkCmd.CommandText = "SELECT COUNT(*) FROM Employees";
            var count = Convert.ToInt32(checkCmd.ExecuteScalar());
            if (count == 0)
            {
                var insertCmd = connection.CreateCommand();
                insertCmd.Transaction = transaction;
                insertCmd.CommandText = "INSERT INTO Employees (Username, PasswordHash, FullName, Role) VALUES ($u, $p, $n, $r)";
                insertCmd.Parameters.AddWithValue("$u", "admin");
                insertCmd.Parameters.AddWithValue("$p", HashPassword("admin123"));
                insertCmd.Parameters.AddWithValue("$n", "Administrator");
                insertCmd.Parameters.AddWithValue("$r", "Admin");
                insertCmd.ExecuteNonQuery();
            }

            transaction.Commit();
        }

        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        public static Employee? ValidateUser(string username, string password)
        {
            using var connection = GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Employees WHERE Username = $u AND PasswordHash = $p AND IsActive = 1";
            command.Parameters.AddWithValue("$u", username);
            command.Parameters.AddWithValue("$p", HashPassword(password));

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new Employee
                {
                    Id = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    PasswordHash = reader.GetString(2),
                    FullName = reader.GetString(3),
                    Role = reader.GetString(4),
                    IsActive = reader.GetBoolean(5),
                    CreatedAt = DateTime.Parse(reader.GetString(6))
                };
            }
            return null;
        }

        // Product operations
        public static List<Product> GetAllProducts()
        {
            var products = new List<Product>();
            using var connection = GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, Barcode, Price, PurchasePrice, StockQuantity, Category, IsActive, CreatedAt FROM Products WHERE IsActive = 1 ORDER BY Name";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Product
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Barcode = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    Price = reader.GetDecimal(3),
                    PurchasePrice = reader.IsDBNull(4) ? 0 : reader.GetDecimal(4),
                    StockQuantity = reader.GetInt32(5),
                    Category = reader.IsDBNull(6) ? "" : reader.GetString(6),
                    IsActive = reader.GetBoolean(7),
                    CreatedAt = DateTime.Parse(reader.GetString(8))
                });
            }
            return products;
        }

        public static Product? GetProductByBarcode(string barcode)
        {
            using var connection = GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, Barcode, Price, PurchasePrice, StockQuantity, Category, IsActive, CreatedAt FROM Products WHERE Barcode = $b AND IsActive = 1";
            command.Parameters.AddWithValue("$b", barcode);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new Product
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Barcode = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    Price = reader.GetDecimal(3),
                    PurchasePrice = reader.IsDBNull(4) ? 0 : reader.GetDecimal(4),
                    StockQuantity = reader.GetInt32(5),
                    Category = reader.IsDBNull(6) ? "" : reader.GetString(6),
                    IsActive = reader.GetBoolean(7),
                    CreatedAt = DateTime.Parse(reader.GetString(8))
                };
            }
            return null;
        }

        public static void AddProduct(Product product)
        {
            using var connection = GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = @"INSERT INTO Products (Name, Barcode, Price, PurchasePrice, StockQuantity, Category) 
                                    VALUES ($n, $b, $p, $pp, $s, $c)";
            command.Parameters.AddWithValue("$n", product.Name);
            command.Parameters.AddWithValue("$b", product.Barcode);
            command.Parameters.AddWithValue("$p", product.Price);
            command.Parameters.AddWithValue("$pp", product.PurchasePrice);
            command.Parameters.AddWithValue("$s", product.StockQuantity);
            command.Parameters.AddWithValue("$c", product.Category);
            command.ExecuteNonQuery();
        }

        public static void UpdateProduct(Product product)
        {
            using var connection = GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = @"UPDATE Products SET Name=$n, Barcode=$b, Price=$p, PurchasePrice=$pp, StockQuantity=$s, Category=$c 
                                    WHERE Id=$id";
            command.Parameters.AddWithValue("$n", product.Name);
            command.Parameters.AddWithValue("$b", product.Barcode);
            command.Parameters.AddWithValue("$p", product.Price);
            command.Parameters.AddWithValue("$pp", product.PurchasePrice);
            command.Parameters.AddWithValue("$s", product.StockQuantity);
            command.Parameters.AddWithValue("$c", product.Category);
            command.Parameters.AddWithValue("$id", product.Id);
            command.ExecuteNonQuery();
        }

        public static void DeleteProduct(int id)
        {
            using var connection = GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "UPDATE Products SET IsActive = 0 WHERE Id = $id";
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }

        // Sale operations
        public static int CreateSale(Sale sale)
        {
            using var connection = GetConnection();
            using var transaction = connection.BeginTransaction();

            var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"INSERT INTO Sales (EmployeeId, SubTotal, DiscountAmount, TaxAmount, Total, PaymentMethod) 
                                    VALUES ($e, $sub, $disc, $tax, $total, $pm);
                                    SELECT last_insert_rowid();";
            command.Parameters.AddWithValue("$e", sale.EmployeeId);
            command.Parameters.AddWithValue("$sub", sale.SubTotal);
            command.Parameters.AddWithValue("$disc", sale.DiscountAmount);
            command.Parameters.AddWithValue("$tax", sale.TaxAmount);
            command.Parameters.AddWithValue("$total", sale.Total);
            command.Parameters.AddWithValue("$pm", sale.PaymentMethod);
            var saleId = Convert.ToInt32(command.ExecuteScalar());

            foreach (var item in sale.Items)
            {
                var itemCmd = connection.CreateCommand();
                itemCmd.Transaction = transaction;
                itemCmd.CommandText = @"INSERT INTO SaleItems (SaleId, ProductId, ProductName, Quantity, UnitPrice, TotalPrice) 
                                        VALUES ($sid, $pid, $pn, $qty, $up, $tp)";
                itemCmd.Parameters.AddWithValue("$sid", saleId);
                itemCmd.Parameters.AddWithValue("$pid", item.ProductId);
                itemCmd.Parameters.AddWithValue("$pn", item.ProductName);
                itemCmd.Parameters.AddWithValue("$qty", item.Quantity);
                itemCmd.Parameters.AddWithValue("$up", item.UnitPrice);
                itemCmd.Parameters.AddWithValue("$tp", item.TotalPrice);
                itemCmd.ExecuteNonQuery();

                var stockCmd = connection.CreateCommand();
                stockCmd.Transaction = transaction;
                stockCmd.CommandText = "UPDATE Products SET StockQuantity = StockQuantity - $qty WHERE Id = $pid";
                stockCmd.Parameters.AddWithValue("$qty", item.Quantity);
                stockCmd.Parameters.AddWithValue("$pid", item.ProductId);
                stockCmd.ExecuteNonQuery();
            }

            transaction.Commit();
            return saleId;
        }

        public static List<Sale> GetSalesByDateRange(DateTime start, DateTime end)
        {
            var sales = new List<Sale>();
            using var connection = GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = @"SELECT s.*, e.FullName FROM Sales s 
                                    JOIN Employees e ON s.EmployeeId = e.Id 
                                    WHERE s.SaleDate BETWEEN $start AND $end 
                                    ORDER BY s.SaleDate DESC";
            command.Parameters.AddWithValue("$start", start.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("$end", end.ToString("yyyy-MM-dd HH:mm:ss"));

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var sale = new Sale
                {
                    Id = reader.GetInt32(0),
                    EmployeeId = reader.GetInt32(1),
                    SubTotal = reader.GetDecimal(2),
                    DiscountAmount = reader.GetDecimal(3),
                    TaxAmount = reader.GetDecimal(4),
                    Total = reader.GetDecimal(5),
                    PaymentMethod = reader.GetString(6),
                    SaleDate = DateTime.Parse(reader.GetString(7))
                };
                sale.Items = GetSaleItems(sale.Id);
                sales.Add(sale);
            }
            return sales;
        }

        public static List<SaleItem> GetSaleItems(int saleId)
        {
            var items = new List<SaleItem>();
            using var connection = GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM SaleItems WHERE SaleId = $sid";
            command.Parameters.AddWithValue("$sid", saleId);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                items.Add(new SaleItem
                {
                    Id = reader.GetInt32(0),
                    SaleId = reader.GetInt32(1),
                    ProductId = reader.GetInt32(2),
                    ProductName = reader.GetString(3),
                    Quantity = reader.GetInt32(4),
                    UnitPrice = reader.GetDecimal(5),
                    TotalPrice = reader.GetDecimal(6)
                });
            }
            return items;
        }

        // Inventory log
        public static void LogInventoryChange(int productId, string productName, int quantityChange, string reason)
        {
            using var connection = GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = @"INSERT INTO InventoryLogs (ProductId, ProductName, QuantityChange, Reason) 
                                    VALUES ($pid, $pn, $qty, $r)";
            command.Parameters.AddWithValue("$pid", productId);
            command.Parameters.AddWithValue("$pn", productName);
            command.Parameters.AddWithValue("$qty", quantityChange);
            command.Parameters.AddWithValue("$r", reason);
            command.ExecuteNonQuery();
        }

        public static List<InventoryLog> GetInventoryLogs()
        {
            var logs = new List<InventoryLog>();
            using var connection = GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM InventoryLogs ORDER BY LogDate DESC LIMIT 500";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                logs.Add(new InventoryLog
                {
                    Id = reader.GetInt32(0),
                    ProductId = reader.GetInt32(1),
                    ProductName = reader.GetString(2),
                    QuantityChange = reader.GetInt32(3),
                    Reason = reader.GetString(4),
                    LogDate = DateTime.Parse(reader.GetString(5))
                });
            }
            return logs;
        }

        // Employee operations
        public static List<Employee> GetAllEmployees()
        {
            var employees = new List<Employee>();
            using var connection = GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Employees ORDER BY FullName";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                employees.Add(new Employee
                {
                    Id = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    PasswordHash = reader.GetString(2),
                    FullName = reader.GetString(3),
                    Role = reader.GetString(4),
                    IsActive = reader.GetBoolean(5),
                    CreatedAt = DateTime.Parse(reader.GetString(6))
                });
            }
            return employees;
        }

        public static void AddEmployee(Employee employee)
        {
            using var connection = GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = @"INSERT INTO Employees (Username, PasswordHash, FullName, Role) 
                                    VALUES ($u, $p, $n, $r)";
            command.Parameters.AddWithValue("$u", employee.Username);
            command.Parameters.AddWithValue("$p", HashPassword(employee.PasswordHash));
            command.Parameters.AddWithValue("$n", employee.FullName);
            command.Parameters.AddWithValue("$r", employee.Role);
            command.ExecuteNonQuery();
        }

        public static void UpdateEmployee(Employee employee)
        {
            using var connection = GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = @"UPDATE Employees SET Username=$u, FullName=$n, Role=$r, IsActive=$a WHERE Id=$id";
            command.Parameters.AddWithValue("$u", employee.Username);
            command.Parameters.AddWithValue("$n", employee.FullName);
            command.Parameters.AddWithValue("$r", employee.Role);
            command.Parameters.AddWithValue("$a", employee.IsActive);
            command.Parameters.AddWithValue("$id", employee.Id);
            command.ExecuteNonQuery();
        }

        public static decimal GetDailyTotal(DateTime date)
        {
            using var connection = GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = @"SELECT COALESCE(SUM(Total), 0) FROM Sales 
                                    WHERE date(SaleDate) = date($d)";
            command.Parameters.AddWithValue("$d", date.ToString("yyyy-MM-dd"));
            return Convert.ToDecimal(command.ExecuteScalar());
        }
    }
}
