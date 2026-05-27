using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace RealEstateAccounting
{
    // Модель объекта недвижимости
    public class RealEstateObject
    {
        public int Id { get; set; }
        public string Address { get; set; }
        public string Type { get; set; } // Квартира, Дом, Коммерция
        public double Area { get; set; }
        public string Owner { get; set; }
        public double CadastralValue { get; set; }
    }

    // Работа с БД (синглтон)
    public static class DBInfo
    {
        private static string dbFile = "realestate.db";
        private static string connectionString = $"Data Source={dbFile};Version=3;";

        static DBInfo()
        {
            if (!File.Exists(dbFile))
            {
                CreateDatabase();
            }
        }

        private static void CreateDatabase()
        {
            SQLiteConnection.CreateFile(dbFile);
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                // Таблица пользователей
                string sqlUsers = @"CREATE TABLE Users (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Login TEXT NOT NULL UNIQUE,
                                    Password TEXT NOT NULL,
                                    Role TEXT NOT NULL)";
                // Таблица недвижимости
                string sqlProperties = @"CREATE TABLE Properties (
                                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                        Address TEXT NOT NULL,
                                        Type TEXT NOT NULL,
                                        Area REAL NOT NULL,
                                        Owner TEXT NOT NULL,
                                        CadastralValue REAL NOT NULL)";

                using (var cmd = new SQLiteCommand(sqlUsers, conn)) cmd.ExecuteNonQuery();
                using (var cmd = new SQLiteCommand(sqlProperties, conn)) cmd.ExecuteNonQuery();

                // Вставка тестовых данных
                string insertUsers = @"INSERT INTO Users (Login, Password, Role) VALUES 
                                     ('admin', 'admin', 'Administrator'),
                                     ('user', 'user', 'User')";
                using (var cmd = new SQLiteCommand(insertUsers, conn)) cmd.ExecuteNonQuery();

                string insertProps = @"INSERT INTO Properties (Address, Type, Area, Owner, CadastralValue) VALUES 
                                    ('ул. Ленина, д.10, кв.5', 'Квартира', 45.5, 'Иванов И.И.', 2500000),
                                    ('ул. Гагарина, д.2, кв.18', 'Квартира', 68.2, 'Петрова А.С.', 4100000),
                                    ('Советский пр., д.5', 'Частный дом', 120.0, 'Сидоров В.В.', 8900000),
                                    ('ул. Мира, д.8, оф.301', 'Коммерция', 85.7, 'ООО Ромашка', 12500000),
                                    ('пер. Строителей, д.1', 'Частный дом', 95.3, 'Кузнецова Е.Н.', 6200000)";
                using (var cmd = new SQLiteCommand(insertProps, conn)) cmd.ExecuteNonQuery();
            }
        }

        // Проверка авторизации
        public static bool Authenticate(string login, string password, out string role)
        {
            role = null;
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT Role FROM Users WHERE Login = @login AND Password = @password";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@password", password);
                    var result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        role = result.ToString();
                        return true;
                    }
                }
            }
            return false;
        }

        // Получить все объекты
        public static List<RealEstateObject> GetAllProperties()
        {
            var list = new List<RealEstateObject>();
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT Id, Address, Type, Area, Owner, CadastralValue FROM Properties";
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new RealEstateObject
                        {
                            Id = reader.GetInt32(0),
                            Address = reader.GetString(1),
                            Type = reader.GetString(2),
                            Area = reader.GetDouble(3),
                            Owner = reader.GetString(4),
                            CadastralValue = reader.GetDouble(5)
                        });
                    }
                }
            }
            return list;
        }

        // Фильтрация (по адресу, типу, владельцу)
        public static List<RealEstateObject> FilterProperties(string searchText, string typeFilter)
        {
            var list = new List<RealEstateObject>();
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT Id, Address, Type, Area, Owner, CadastralValue FROM Properties WHERE (Address LIKE @search OR Owner LIKE @search)";
                if (!string.IsNullOrEmpty(typeFilter) && typeFilter != "Все")
                    sql += " AND Type = @type";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@search", $"%{searchText}%");
                    if (!string.IsNullOrEmpty(typeFilter) && typeFilter != "Все")
                        cmd.Parameters.AddWithValue("@type", typeFilter);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new RealEstateObject
                            {
                                Id = reader.GetInt32(0),
                                Address = reader.GetString(1),
                                Type = reader.GetString(2),
                                Area = reader.GetDouble(3),
                                Owner = reader.GetString(4),
                                CadastralValue = reader.GetDouble(5)
                            });
                        }
                    }
                }
            }
            return list;
        }

        // Добавление нового объекта
        public static void AddProperty(RealEstateObject obj)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"INSERT INTO Properties (Address, Type, Area, Owner, CadastralValue) 
                             VALUES (@addr, @type, @area, @owner, @value)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@addr", obj.Address);
                    cmd.Parameters.AddWithValue("@type", obj.Type);
                    cmd.Parameters.AddWithValue("@area", obj.Area);
                    cmd.Parameters.AddWithValue("@owner", obj.Owner);
                    cmd.Parameters.AddWithValue("@value", obj.CadastralValue);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Редактирование объекта
        public static void UpdateProperty(RealEstateObject obj)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"UPDATE Properties SET 
                             Address = @addr, 
                             Type = @type, 
                             Area = @area, 
                             Owner = @owner, 
                             CadastralValue = @value 
                             WHERE Id = @id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", obj.Id);
                    cmd.Parameters.AddWithValue("@addr", obj.Address);
                    cmd.Parameters.AddWithValue("@type", obj.Type);
                    cmd.Parameters.AddWithValue("@area", obj.Area);
                    cmd.Parameters.AddWithValue("@owner", obj.Owner);
                    cmd.Parameters.AddWithValue("@value", obj.CadastralValue);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Удаление объекта
        public static void DeleteProperty(int id)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM Properties WHERE Id = @id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}