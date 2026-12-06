using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;

namespace SingletonLibrary
{
    public sealed class DbManager
    {
        private static DbManager? _instance;
        private static readonly object _lock = new object();
        private readonly object _dbLock = new object();
        private readonly SqliteConnection _connection;
        private readonly Logger _logger;

        public int InstanceId { get; }
        public Logger Logger => _logger;
        public string DatabasePath { get; }

        private DbManager()
        {
            InstanceId = RuntimeHelpers.GetHashCode(this);
            _logger = Logger.GetInstance();
            DatabasePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "pharmacy.db");
            _connection = new SqliteConnection($"Data Source={DatabasePath}");
            _connection.Open();
            InitializeDatabase();
            SeedInitialDataIfEmpty();
            _logger.Log("DbManager", $"Підключення до БД встановлено (Logger ID={_logger.InstanceId})");
        }

        public static DbManager GetInstance()
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new DbManager();
                }
                return _instance;
            }
        }

        private void InitializeDatabase()
        {
            lock (_dbLock)
            {
                using var cmd = _connection.CreateCommand();
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Medicines (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Manufacturer TEXT NOT NULL,
                        Price REAL NOT NULL,
                        Quantity INTEGER NOT NULL,
                        ExpiryDate TEXT NOT NULL
                    );
                    CREATE TABLE IF NOT EXISTS Sales (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        MedicineName TEXT NOT NULL,
                        Quantity INTEGER NOT NULL,
                        TotalPrice REAL NOT NULL,
                        SaleDate TEXT NOT NULL
                    );";
                cmd.ExecuteNonQuery();
            }
            _logger.Log("DbManager", "Таблиці бази даних Medicines та Sales ініціалізовано");
        }

        private void SeedInitialDataIfEmpty()
        {
            bool shouldSeed;
            lock (_dbLock)
            {
                using var cmdMed = _connection.CreateCommand();
                cmdMed.CommandText = "SELECT COUNT(*) FROM Medicines";
                long medCount = Convert.ToInt64(cmdMed.ExecuteScalar());

                using var cmdSale = _connection.CreateCommand();
                cmdSale.CommandText = "SELECT COUNT(*) FROM Sales";
                long saleCount = Convert.ToInt64(cmdSale.ExecuteScalar());

                shouldSeed = medCount == 0 && saleCount == 0;
            }

            if (shouldSeed)
            {
                AddMedicine("Ібупрофен 400 мг", "Дарниця", 85.50, 40, DateTime.Today.AddMonths(18));
                AddMedicine("Парацетамол 500 мг", "Фармак", 42.00, 65, DateTime.Today.AddMonths(24));
                AddMedicine("Цитрамон-Дарниця", "Дарниця", 34.75, 50, DateTime.Today.AddMonths(14));
                AddMedicine("Но-Шпа 40 мг", "Sanofi", 128.00, 25, DateTime.Today.AddMonths(20));
            }
        }

        public void AddMedicine(string name, string manufacturer, double price, int quantity, DateTime expiryDate)
        {
            lock (_dbLock)
            {
                using var cmd = _connection.CreateCommand();
                cmd.CommandText = "INSERT INTO Medicines (Name, Manufacturer, Price, Quantity, ExpiryDate) VALUES (@n, @m, @p, @q, @e)";
                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@m", manufacturer);
                cmd.Parameters.AddWithValue("@p", price);
                cmd.Parameters.AddWithValue("@q", quantity);
                cmd.Parameters.AddWithValue("@e", expiryDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                cmd.ExecuteNonQuery();
            }
            _logger.Log("DbManager", $"Додано медикамент у БД: {name} ({manufacturer}), ціна {price:F2} грн, кількість {quantity}");
        }

        public void UpdateMedicine(int id, string name, string manufacturer, double price, int quantity, DateTime expiryDate)
        {
            lock (_dbLock)
            {
                using var cmd = _connection.CreateCommand();
                cmd.CommandText = "UPDATE Medicines SET Name=@n, Manufacturer=@m, Price=@p, Quantity=@q, ExpiryDate=@e WHERE Id=@id";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@m", manufacturer);
                cmd.Parameters.AddWithValue("@p", price);
                cmd.Parameters.AddWithValue("@q", quantity);
                cmd.Parameters.AddWithValue("@e", expiryDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                cmd.ExecuteNonQuery();
            }
            _logger.Log("DbManager", $"Оновлено медикамент ID={id} у БД: {name} ({manufacturer}), ціна {price:F2} грн, кількість {quantity}");
        }

        public void DeleteMedicine(int id)
        {
            lock (_dbLock)
            {
                using var cmd = _connection.CreateCommand();
                cmd.CommandText = "DELETE FROM Medicines WHERE Id=@id";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            _logger.Log("DbManager", $"Видалено медикамент ID={id} з БД");
        }

        public List<Medicine> GetAllMedicines()
        {
            var list = new List<Medicine>();
            lock (_dbLock)
            {
                using var cmd = _connection.CreateCommand();
                cmd.CommandText = "SELECT Id, Name, Manufacturer, Price, Quantity, ExpiryDate FROM Medicines ORDER BY Id";
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Medicine
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Manufacturer = reader.GetString(2),
                        Price = reader.GetDouble(3),
                        Quantity = reader.GetInt32(4),
                        ExpiryDate = DateTime.ParseExact(reader.GetString(5), "yyyy-MM-dd", CultureInfo.InvariantCulture)
                    });
                }
            }
            _logger.Log("DbManager", $"Отримано список медикаментів з БД (записів: {list.Count})");
            return list;
        }

        public void AddSale(string medicineName, int quantity, double totalPrice)
        {
            lock (_dbLock)
            {
                using var cmd = _connection.CreateCommand();
                cmd.CommandText = "INSERT INTO Sales (MedicineName, Quantity, TotalPrice, SaleDate) VALUES (@n, @q, @t, @d)";
                cmd.Parameters.AddWithValue("@n", medicineName);
                cmd.Parameters.AddWithValue("@q", quantity);
                cmd.Parameters.AddWithValue("@t", totalPrice);
                cmd.Parameters.AddWithValue("@d", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
                cmd.ExecuteNonQuery();
            }
            _logger.Log("DbManager", $"Зареєстровано продаж у БД: {medicineName} x{quantity}, сума {totalPrice:F2} грн");
        }

        public void ReduceMedicineQuantity(int id, int soldQty)
        {
            lock (_dbLock)
            {
                using var cmd = _connection.CreateCommand();
                cmd.CommandText = "UPDATE Medicines SET Quantity = Quantity - @q WHERE Id = @id";
                cmd.Parameters.AddWithValue("@q", soldQty);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            _logger.Log("DbManager", $"Зменшено залишок медикаменту ID={id} на {soldQty} од.");
        }

        public List<Sale> GetAllSales()
        {
            var list = new List<Sale>();
            lock (_dbLock)
            {
                using var cmd = _connection.CreateCommand();
                cmd.CommandText = "SELECT Id, MedicineName, Quantity, TotalPrice, SaleDate FROM Sales ORDER BY Id DESC";
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Sale
                    {
                        Id = reader.GetInt32(0),
                        MedicineName = reader.GetString(1),
                        Quantity = reader.GetInt32(2),
                        TotalPrice = reader.GetDouble(3),
                        SaleDate = reader.GetString(4)
                    });
                }
            }
            _logger.Log("DbManager", $"Отримано історію продажів з БД (записів: {list.Count})");
            return list;
        }
    }
}
