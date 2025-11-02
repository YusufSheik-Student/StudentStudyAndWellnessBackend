using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using StudentStudyAndWellnessBackend.Models; // Your Models namespace
// DO NOT include 'using System.Threading.Tasks;'

namespace StudentStudyAndWellness.Services
{
    public class TaskService
    {
        private readonly string _connectionString;

        public TaskService(string connectionString)
        {
            _connectionString = connectionString;
        }

        // GET tasks for a specific user
        public List<StudentStudyAndWellnessBackend.Models.Task> GetTasksByUser(int userId)
        {
            var tasks = new List<StudentStudyAndWellnessBackend.Models.Task>();
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand("SELECT * FROM tasks WHERE user_id = @UserId", connection);
            cmd.Parameters.AddWithValue("@UserId", userId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                tasks.Add(new StudentStudyAndWellnessBackend.Models.Task
                {
                    TaskId = Convert.ToInt32(reader["task_id"]),
                    UserId = Convert.ToInt32(reader["user_id"]),
                    Title = reader["title"].ToString() ?? string.Empty,
                    Description = reader["description"] != DBNull.Value ? reader["description"].ToString() : null,
                    DueDate = reader["due_date"] != DBNull.Value ? (DateTime?)reader["due_date"] : null,
                    ReminderTime = reader["reminder_time"] != DBNull.Value ? (DateTime?)reader["reminder_time"] : null,
                    RepeatInterval = reader["repeat_interval"] != DBNull.Value ? reader["repeat_interval"].ToString() : null,
                    Progress = Convert.ToInt32(reader["progress"]),
                    Status = reader["status"].ToString() ?? "Pending"
                });
            }
            return tasks;
        }

        // ADD a new task
        public void AddTask(StudentStudyAndWellnessBackend.Models.Task task)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand(
                "INSERT INTO tasks (user_id, title, description, due_date, reminder_time, repeat_interval, progress, status) " +
                "VALUES (@UserId, @Title, @Desc, @Due, @Reminder, @Repeat, @Progress, @Status)", connection);

            cmd.Parameters.AddWithValue("@UserId", task.UserId);
            cmd.Parameters.AddWithValue("@Title", task.Title);
            cmd.Parameters.AddWithValue("@Desc", task.Description ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Due", task.DueDate ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Reminder", task.ReminderTime ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Repeat", task.RepeatInterval ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Progress", task.Progress);
            cmd.Parameters.AddWithValue("@Status", task.Status);

            cmd.ExecuteNonQuery();
        }
    }
}
