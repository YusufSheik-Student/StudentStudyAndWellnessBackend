using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using StudentStudyAndWellnessBackend.Models;

namespace StudentStudyAndWellnessBackend.Services
{
    public class UserService
    {
        private readonly string _connectionString;

        public UserService(string connectionString)
        {
            _connectionString = connectionString;
        }

        // ========================
        // GET ALL USERS
        // ========================
        public List<User> GetAllUsers()
        {
            var users = new List<User>();

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand("SELECT * FROM users", connection);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                users.Add(new User
                {
                    UserId = Convert.ToInt32(reader["user_id"]),
                    Username = reader["username"].ToString(),
                    Email = reader["email"].ToString(),
                    PasswordHash = reader["password_hash"].ToString(),
                    CreatedAt = Convert.ToDateTime(reader["created_at"])
                });
            }

            return users;
        }

        // ========================
        // GET USER BY ID
        // ========================
        public User? GetUserById(int userId)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand("SELECT * FROM users WHERE user_id = @UserId", connection);
            cmd.Parameters.AddWithValue("@UserId", userId);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new User
                {
                    UserId = Convert.ToInt32(reader["user_id"]),
                    Username = reader["username"].ToString(),
                    Email = reader["email"].ToString(),
                    PasswordHash = reader["password_hash"].ToString(),
                    CreatedAt = Convert.ToDateTime(reader["created_at"])
                };
            }

            return null;
        }

        // ========================
        // CREATE NEW USER
        // ========================
        public void AddUser(User user)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand(
                "INSERT INTO users (username, email, password_hash) VALUES (@Username, @Email, @PasswordHash)",
                connection
            );

            cmd.Parameters.AddWithValue("@Username", user.Username);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);

            cmd.ExecuteNonQuery();
        }

        // ========================
        // UPDATE USER
        // ========================
        public void UpdateUser(User user)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand(
                "UPDATE users SET username = @Username, email = @Email, password_hash = @PasswordHash WHERE user_id = @UserId",
                connection
            );

            cmd.Parameters.AddWithValue("@Username", user.Username);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@UserId", user.UserId);

            cmd.ExecuteNonQuery();
        }

        // ========================
        // DELETE USER
        // ========================
        public void DeleteUser(int userId)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand("DELETE FROM users WHERE user_id = @UserId", connection);
            cmd.Parameters.AddWithValue("@UserId", userId);

            cmd.ExecuteNonQuery();
        }

        // ========================
        // GET USER BY EMAIL (LOGIN)
        // ========================
        public User? GetUserByEmail(string email)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand("SELECT * FROM users WHERE email = @Email", connection);
            cmd.Parameters.AddWithValue("@Email", email);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new User
                {
                    UserId = Convert.ToInt32(reader["user_id"]),
                    Username = reader["username"].ToString(),
                    Email = reader["email"].ToString(),
                    PasswordHash = reader["password_hash"].ToString(),
                    CreatedAt = Convert.ToDateTime(reader["created_at"])
                };
            }

            return null;
        }
    }
}
