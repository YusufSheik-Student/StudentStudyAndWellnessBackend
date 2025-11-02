using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using StudentStudyAndWellnessBackend.Models;

namespace StudentStudyAndWellnessBackend.Services
{
    public class FlashcardService
    {
        private readonly string _connectionString;

        public FlashcardService(string connectionString)
        {
            _connectionString = connectionString;
        }

        // ========================
        // GET ALL FLASHCARDS BY SUMMARY
        // ========================
        public List<Flashcard> GetFlashcardsBySummary(int summaryId)
        {
            var flashcards = new List<Flashcard>();

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand("SELECT * FROM flashcards WHERE summary_id = @SummaryId", connection);
            cmd.Parameters.AddWithValue("@SummaryId", summaryId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                flashcards.Add(new Flashcard
                {
                    FlashcardId = Convert.ToInt32(reader["flashcard_id"]),
                    SummaryId = Convert.ToInt32(reader["summary_id"]),
                    Question = reader["question"].ToString(),
                    Answer = reader["answer"].ToString(),
                    TopicTag = reader["topic_tag"].ToString()
                });
            }

            return flashcards;
        }

        // ========================
        // GET FLASHCARD BY ID
        // ========================
        public Flashcard? GetFlashcardById(int flashcardId)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand("SELECT * FROM flashcards WHERE flashcard_id = @FlashcardId", connection);
            cmd.Parameters.AddWithValue("@FlashcardId", flashcardId);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Flashcard
                {
                    FlashcardId = Convert.ToInt32(reader["flashcard_id"]),
                    SummaryId = Convert.ToInt32(reader["summary_id"]),
                    Question = reader["question"].ToString(),
                    Answer = reader["answer"].ToString(),
                    TopicTag = reader["topic_tag"].ToString()
                };
            }

            return null;
        }

        // ========================
        // ADD NEW FLASHCARD
        // ========================
        public void AddFlashcard(Flashcard flashcard)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand(
                "INSERT INTO flashcards (summary_id, question, answer, topic_tag) " +
                "VALUES (@SummaryId, @Question, @Answer, @TopicTag)",
                connection
            );

            cmd.Parameters.AddWithValue("@SummaryId", flashcard.SummaryId);
            cmd.Parameters.AddWithValue("@Question", flashcard.Question);
            cmd.Parameters.AddWithValue("@Answer", flashcard.Answer);
            cmd.Parameters.AddWithValue("@TopicTag", flashcard.TopicTag);

            cmd.ExecuteNonQuery();
        }

        // ========================
        // UPDATE FLASHCARD
        // ========================
        public void UpdateFlashcard(Flashcard flashcard)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand(
                "UPDATE flashcards SET question = @Question, answer = @Answer, topic_tag = @TopicTag " +
                "WHERE flashcard_id = @FlashcardId",
                connection
            );

            cmd.Parameters.AddWithValue("@Question", flashcard.Question);
            cmd.Parameters.AddWithValue("@Answer", flashcard.Answer);
            cmd.Parameters.AddWithValue("@TopicTag", flashcard.TopicTag);
            cmd.Parameters.AddWithValue("@FlashcardId", flashcard.FlashcardId);

            cmd.ExecuteNonQuery();
        }

        // ========================
        // DELETE FLASHCARD
        // ========================
        public void DeleteFlashcard(int flashcardId)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand("DELETE FROM flashcards WHERE flashcard_id = @FlashcardId", connection);
            cmd.Parameters.AddWithValue("@FlashcardId", flashcardId);

            cmd.ExecuteNonQuery();
        }
    }
}
