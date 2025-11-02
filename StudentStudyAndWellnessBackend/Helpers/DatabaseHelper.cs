using System;
using MySql.Data.MySqlClient;
using Microsoft.Extensions.Configuration;

namespace StudentStudyAndWellness.Helpers
{
    public class DatabaseHelper
    {
        public string ConnectionString { get; } // public getter for services

        public DatabaseHelper()
        {
            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            ConnectionString = config.GetConnectionString("StudentWellnessDB");

            if (string.IsNullOrEmpty(ConnectionString))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Error: Connection string 'StudentWellnessDB' not found.");
                Console.ResetColor();
            }
        }

        public void TestConnection()
        {
            try
            {
                using var connection = new MySqlConnection(ConnectionString);
                connection.Open();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✅ Connection successful!");
                Console.ResetColor();

                var command = new MySqlCommand("SHOW TABLES;", connection);
                var reader = command.ExecuteReader();
                Console.WriteLine("\n📋 Tables:");
                while (reader.Read())
                    Console.WriteLine($" - {reader.GetString(0)}");
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ Error connecting to MySQL: {ex.Message}");
                Console.ResetColor();
            }
        }
    }
}
