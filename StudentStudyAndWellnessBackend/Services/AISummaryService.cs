using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using StudentStudyAndWellnessBackend.Models;

namespace StudentStudyAndWellnessBackend.Services
{
    public class AISummaryService
    {
        private readonly string _connectionString;

        public AISummaryService(string connectionString)
        {
            _connectionString = connectionString;
        }

        // ========================
        // GET ALL AI SUMMARIES
        // ========================
        public List<AISummary> GetAllSummaries()
        {
            var summaries = new List<AISummary>();

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand("SELECT * FROM ai_summaries", connection);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                summaries.Add(new AISummary
                {
                    SummaryId = Convert.ToInt32(reader["summary_id"]),
                    SourceType = reader["source_type"].ToString(),
                    SourceId = Convert.ToInt32(reader["source_id"]),
                    SummaryText = reader["summary_text"].ToString(),
                    CreatedAt = Convert.ToDateTime(reader["created_at"])
                });
            }

            return summaries;
        }

        // ========================
        // GET SUMMARIES BY SOURCE (returns list)
        // ========================
        public List<AISummary> GetSummariesBySource(string sourceType, int sourceId)
        {
            var summaries = new List<AISummary>();

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand(
                "SELECT * FROM ai_summaries WHERE source_type = @SourceType AND source_id = @SourceId",
                connection
            );

            cmd.Parameters.AddWithValue("@SourceType", sourceType);
            cmd.Parameters.AddWithValue("@SourceId", sourceId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                summaries.Add(new AISummary
                {
                    SummaryId = Convert.ToInt32(reader["summary_id"]),
                    SourceType = reader["source_type"].ToString(),
                    SourceId = Convert.ToInt32(reader["source_id"]),
                    SummaryText = reader["summary_text"].ToString(),
                    CreatedAt = Convert.ToDateTime(reader["created_at"])
                });
            }

            return summaries;
        }

        // ========================
        // GET SINGLE SUMMARY BY SOURCE (for controller)
        // ========================
        public AISummary? GetSummaryBySource(string sourceType, int sourceId)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand(
                "SELECT * FROM ai_summaries WHERE source_type = @SourceType AND source_id = @SourceId LIMIT 1",
                connection
            );

            cmd.Parameters.AddWithValue("@SourceType", sourceType);
            cmd.Parameters.AddWithValue("@SourceId", sourceId);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new AISummary
                {
                    SummaryId = Convert.ToInt32(reader["summary_id"]),
                    SourceType = reader["source_type"].ToString(),
                    SourceId = Convert.ToInt32(reader["source_id"]),
                    SummaryText = reader["summary_text"].ToString(),
                    CreatedAt = Convert.ToDateTime(reader["created_at"])
                };
            }

            return null;
        }

        // ========================
        // ADD NEW AI SUMMARY
        // ========================
        public void AddSummary(AISummary summary)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand(
                "INSERT INTO ai_summaries (source_type, source_id, summary_text, created_at) " +
                "VALUES (@SourceType, @SourceId, @SummaryText, @CreatedAt)",
                connection
            );

            cmd.Parameters.AddWithValue("@SourceType", summary.SourceType);
            cmd.Parameters.AddWithValue("@SourceId", summary.SourceId);
            cmd.Parameters.AddWithValue("@SummaryText", summary.SummaryText);
            cmd.Parameters.AddWithValue("@CreatedAt", summary.CreatedAt);

            cmd.ExecuteNonQuery();
        }

        // ========================
        // DELETE AI SUMMARY
        // ========================
        public void DeleteSummary(int summaryId)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand("DELETE FROM ai_summaries WHERE summary_id = @SummaryId", connection);
            cmd.Parameters.AddWithValue("@SummaryId", summaryId);

            cmd.ExecuteNonQuery();
        }

        // ========================
        // GET SINGLE SUMMARY BY ID
        // ========================
        public AISummary? GetSummaryById(int summaryId)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand("SELECT * FROM ai_summaries WHERE summary_id = @SummaryId", connection);
            cmd.Parameters.AddWithValue("@SummaryId", summaryId);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new AISummary
                {
                    SummaryId = Convert.ToInt32(reader["summary_id"]),
                    SourceType = reader["source_type"].ToString(),
                    SourceId = Convert.ToInt32(reader["source_id"]),
                    SummaryText = reader["summary_text"].ToString(),
                    CreatedAt = Convert.ToDateTime(reader["created_at"])
                };
            }

            return null;
        }
    }
}
