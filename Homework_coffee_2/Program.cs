using System;
using Microsoft.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace CoffeeShop
{
    class Program
    {
        static string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=CoffeShop;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n=== МАГАЗИН КОФЕ ===");
                Console.WriteLine("1. Добавление данных");
                Console.WriteLine("2. Редактирование данных");
                Console.WriteLine("3. Удаление данных");
                Console.WriteLine("4. Поиск по описанию (вишня)");
                Console.WriteLine("5. Фильтр по себестоимости");
                Console.WriteLine("6. Фильтр по весу");
                Console.WriteLine("7. Фильтр по странам");
                Console.WriteLine("8. Статистика по странам");
                Console.WriteLine("9. Топовые позиции");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                switch (Console.ReadLine())
                {
                    case "1": AddCoffee(); break;
                    case "2": EditCoffee(); break;
                    case "3": DeleteCoffee(); break;
                    case "4": SearchByDescription(); break;
                    case "5": FilterByCost(); break;
                    case "6": FilterByWeight(); break;
                    case "7": FilterByCountry(); break;
                    case "8": ShowCountryStats(); break;
                    case "9": ShowTopCoffee(); break;
                    case "0": return;
                }
            }
        }

        static void AddCoffee()
        {
            var coffee = new Coffee();
            Console.Write("Название: ");
            coffee.Name = Console.ReadLine();
            Console.Write("Страна: ");
            coffee.Country = Console.ReadLine();
            Console.Write("Тип (Arabica/Robusta/Blend): ");
            coffee.Type = Console.ReadLine();
            Console.Write("Описание: ");
            coffee.Description = Console.ReadLine();
            Console.Write("Вес (г): ");
            coffee.WeightInGrams = int.Parse(Console.ReadLine());
            Console.Write("Себестоимость: ");
            coffee.CostPrice = decimal.Parse(Console.ReadLine());

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var command = new SqlCommand(
                    "INSERT INTO Coffee (Name, Country, Type, Description, WeightInGrams, CostPrice) " +
                    "VALUES (@Name, @Country, @Type, @Description, @Weight, @Cost)", connection);

                command.Parameters.AddWithValue("@Name", coffee.Name);
                command.Parameters.AddWithValue("@Country", coffee.Country);
                command.Parameters.AddWithValue("@Type", coffee.Type);
                command.Parameters.AddWithValue("@Description", (object)coffee.Description ?? DBNull.Value);
                command.Parameters.AddWithValue("@Weight", coffee.WeightInGrams);
                command.Parameters.AddWithValue("@Cost", coffee.CostPrice);

                command.ExecuteNonQuery();
            }
            Console.WriteLine("Данные добавлены!");
        }

        static void EditCoffee()
        {
            Console.Write("Введите ID для редактирования: ");
            var id = int.Parse(Console.ReadLine());

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var command = new SqlCommand(
                    "UPDATE Coffee SET Name=@Name, Country=@Country, Type=@Type, " +
                    "Description=@Description, WeightInGrams=@Weight, CostPrice=@Cost " +
                    "WHERE Id=@Id", connection);

                Console.Write("Новое название: ");
                command.Parameters.AddWithValue("@Name", Console.ReadLine());
                Console.Write("Новая страна: ");
                command.Parameters.AddWithValue("@Country", Console.ReadLine());
                Console.Write("Новый тип: ");
                command.Parameters.AddWithValue("@Type", Console.ReadLine());
                Console.Write("Новое описание: ");
                command.Parameters.AddWithValue("@Description", Console.ReadLine());
                Console.Write("Новый вес: ");
                command.Parameters.AddWithValue("@Weight", int.Parse(Console.ReadLine()));
                Console.Write("Новая себестоимость: ");
                command.Parameters.AddWithValue("@Cost", decimal.Parse(Console.ReadLine()));
                command.Parameters.AddWithValue("@Id", id);

                command.ExecuteNonQuery();
            }
            Console.WriteLine("Данные обновлены!");
        }

        static void DeleteCoffee()
        {
            Console.Write("Введите ID для удаления: ");
            var id = int.Parse(Console.ReadLine());

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var command = new SqlCommand("DELETE FROM Coffee WHERE Id=@Id", connection);
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
            Console.WriteLine("Данные удалены!");
        }

        static void SearchByDescription()
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var command = new SqlCommand(
                    "SELECT * FROM Coffee WHERE Description LIKE '%cherry%'", connection);
                var reader = command.ExecuteReader();
                DisplayResults(reader);
            }
        }

        static void FilterByCost()
        {
            Console.Write("Минимальная стоимость: ");
            var min = decimal.Parse(Console.ReadLine());
            Console.Write("Максимальная стоимость: ");
            var max = decimal.Parse(Console.ReadLine());

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var command = new SqlCommand(
                    "SELECT * FROM Coffee WHERE CostPrice BETWEEN @min AND @max", connection);
                command.Parameters.AddWithValue("@min", min);
                command.Parameters.AddWithValue("@max", max);
                var reader = command.ExecuteReader();
                DisplayResults(reader);
            }
        }

        static void FilterByWeight()
        {
            Console.Write("Минимальный вес: ");
            var min = int.Parse(Console.ReadLine());
            Console.Write("Максимальный вес: ");
            var max = int.Parse(Console.ReadLine());

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var command = new SqlCommand(
                    "SELECT * FROM Coffee WHERE WeightInGrams BETWEEN @min AND @max", connection);
                command.Parameters.AddWithValue("@min", min);
                command.Parameters.AddWithValue("@max", max);
                var reader = command.ExecuteReader();
                DisplayResults(reader);
            }
        }

        static void FilterByCountry()
        {
            Console.Write("Введите страны через запятую: ");
            var countries = Console.ReadLine().Split(',');

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var command = new SqlCommand(
                    $"SELECT * FROM Coffee WHERE Country IN ({string.Join(",", countries.Select(c => $"'{c.Trim()}'"))})",
                    connection);
                var reader = command.ExecuteReader();
                DisplayResults(reader);
            }
        }

        static void ShowCountryStats()
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                Console.WriteLine("\n--- Количество сортов по странам ---");
                var cmd1 = new SqlCommand(
                    "SELECT Country, COUNT(*) as CoffeeCount FROM Coffee GROUP BY Country", connection);
                DisplayResults(cmd1.ExecuteReader());

                Console.WriteLine("\n--- Средний вес по странам ---");
                var cmd2 = new SqlCommand(
                    "SELECT Country, AVG(WeightInGrams) as AvgWeight FROM Coffee GROUP BY Country", connection);
                DisplayResults(cmd2.ExecuteReader());
            }
        }

        static void ShowTopCoffee()
        {
            Console.WriteLine("\n1. Топ-3 стран по количеству сортов");
            Console.WriteLine("2. Топ-3 стран по общему весу");
            Console.WriteLine("3. Топ-3 самых дешевых по стране");
            Console.WriteLine("4. Топ-3 самых дорогих по стране");
            Console.Write("Выберите вариант: ");

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command;

                switch (Console.ReadLine())
                {
                    case "1":
                        command = new SqlCommand(
                            "SELECT TOP 3 Country, COUNT(*) as Count FROM Coffee " +
                            "GROUP BY Country ORDER BY Count DESC", connection);
                        break;
                    case "2":
                        command = new SqlCommand(
                            "SELECT TOP 3 Country, SUM(WeightInGrams) as TotalWeight " +
                            "FROM Coffee GROUP BY Country ORDER BY TotalWeight DESC", connection);
                        break;
                    case "3":
                        Console.Write("Введите страну: ");
                        var country = Console.ReadLine();
                        command = new SqlCommand(
                            "SELECT TOP 3 * FROM Coffee WHERE Country=@Country " +
                            "ORDER BY CostPrice ASC", connection);
                        command.Parameters.AddWithValue("@Country", country);
                        break;
                    case "4":
                        Console.Write("Введите страну: ");
                        country = Console.ReadLine();
                        command = new SqlCommand(
                            "SELECT TOP 3 * FROM Coffee WHERE Country=@Country " +
                            "ORDER BY CostPrice DESC", connection);
                        command.Parameters.AddWithValue("@Country", country);
                        break;
                    default: return;
                }
                DisplayResults(command.ExecuteReader());
            }
        }

        static void DisplayResults(SqlDataReader reader)
        {
            var table = new DataTable();
            table.Load(reader);

            foreach (DataColumn col in table.Columns)
                Console.Write($"{col.ColumnName,-15}");
            Console.WriteLine();

            foreach (DataRow row in table.Rows)
            {
                foreach (var item in row.ItemArray)
                    Console.Write($"{item,-15}");
                Console.WriteLine();
            }
        }
    }

    public class Coffee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public int WeightInGrams { get; set; }
        public decimal CostPrice { get; set; }
    }
}