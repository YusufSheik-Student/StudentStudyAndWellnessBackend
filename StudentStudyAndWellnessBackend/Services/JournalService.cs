using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using StudentStudyAndWellnessBackend.Models;

namespace StudentStudyAndWellnessBackend.Services
{
    public class JournalService
    {
        private readonly string _connectionString;

        public JournalService(string connectionString)
        {
            _connectionString = connectionString;
        }

        // ========================
        // GET ALL JOURNALS FOR A USER
        // ========================
        public List<Journal> GetJournalsByUser(int userId)
        {
            var journals = new List<Journal>();

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand("SELECT * FROM journals WHERE user_id = @UserId", connection);
            cmd.Parameters.AddWithValue("@UserId", userId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                journals.Add(new Journal
                {
                    JournalId = Convert.ToInt32(reader["journal_id"]),
                    UserId = Convert.ToInt32(reader["user_id"]),
                    EntryText = reader["entry_text"].ToString(),
                    Sentiment = reader["sentiment"].ToString(),
                    MoodScore = Convert.ToDecimal(reader["mood_score"]),
                    CreatedAt = Convert.ToDateTime(reader["created_at"])
                });
            }

            return journals;
        }

        // ========================
        // ADD NEW JOURNAL
        // ========================
        public void AddJournal(Journal journal)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand(
                "INSERT INTO journals (user_id, entry_text, sentiment, mood_score, created_at) " +
                "VALUES (@UserId, @EntryText, @Sentiment, @MoodScore, @CreatedAt)",
                connection
            );

            cmd.Parameters.AddWithValue("@UserId", journal.UserId);
            cmd.Parameters.AddWithValue("@EntryText", journal.EntryText);
            cmd.Parameters.AddWithValue("@Sentiment", journal.Sentiment);
            cmd.Parameters.AddWithValue("@MoodScore", journal.MoodScore);
            cmd.Parameters.AddWithValue("@CreatedAt", journal.CreatedAt);

            cmd.ExecuteNonQuery();
        }

        // ========================
        // DELETE JOURNAL
        // ========================
        public void DeleteJournal(int journalId)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand("DELETE FROM journals WHERE journal_id = @JournalId", connection);
            cmd.Parameters.AddWithValue("@JournalId", journalId);

            cmd.ExecuteNonQuery();
        }

        // ========================
        // GET SINGLE JOURNAL BY ID
        // ========================
        public Journal? GetJournalById(int journalId)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand("SELECT * FROM journals WHERE journal_id = @JournalId", connection);
            cmd.Parameters.AddWithValue("@JournalId", journalId);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Journal
                {
                    JournalId = Convert.ToInt32(reader["journal_id"]),
                    UserId = Convert.ToInt32(reader["user_id"]),
                    EntryText = reader["entry_text"].ToString(),
                    Sentiment = reader["sentiment"].ToString(),
                    MoodScore = Convert.ToDecimal(reader["mood_score"]),
                    CreatedAt = Convert.ToDateTime(reader["created_at"])
                };
            }

            return null;
        }
    }
}
