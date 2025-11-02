using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using StudentStudyAndWellnessBackend.Models;

namespace StudentStudyAndWellness.Services
{
    public class NoteService
    {
        private readonly string _connectionString;

        public NoteService(string connectionString)
        {
            _connectionString = connectionString;
        }

        // ========================
        // GET ALL NOTES FOR A USER
        // ========================
        public List<Note> GetNotesByUser(int userId)
        {
            var notes = new List<Note>();

            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand("SELECT * FROM notes WHERE user_id = @UserId", connection);
            cmd.Parameters.AddWithValue("@UserId", userId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                notes.Add(new Note
                {
                    NoteId = Convert.ToInt32(reader["note_id"]),
                    UserId = Convert.ToInt32(reader["user_id"]),
                    Title = reader["title"].ToString(),
                    Content = reader["content"].ToString(),
                    CreatedAt = Convert.ToDateTime(reader["created_at"]),
                    UpdatedAt = Convert.ToDateTime(reader["updated_at"])
                });
            }

            return notes;
        }

        // ========================
        // GET NOTE BY ID
        // ========================
        public Note? GetNoteById(int noteId)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand("SELECT * FROM notes WHERE note_id = @NoteId", connection);
            cmd.Parameters.AddWithValue("@NoteId", noteId);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Note
                {
                    NoteId = Convert.ToInt32(reader["note_id"]),
                    UserId = Convert.ToInt32(reader["user_id"]),
                    Title = reader["title"].ToString(),
                    Content = reader["content"].ToString(),
                    CreatedAt = Convert.ToDateTime(reader["created_at"]),
                    UpdatedAt = Convert.ToDateTime(reader["updated_at"])
                };
            }

            return null;
        }

        // ========================
        // ADD NEW NOTE
        // ========================
        public void AddNote(Note note)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand(
                "INSERT INTO notes (user_id, title, content, created_at, updated_at) " +
                "VALUES (@UserId, @Title, @Content, @CreatedAt, @UpdatedAt)",
                connection
            );

            cmd.Parameters.AddWithValue("@UserId", note.UserId);
            cmd.Parameters.AddWithValue("@Title", note.Title);
            cmd.Parameters.AddWithValue("@Content", note.Content);
            cmd.Parameters.AddWithValue("@CreatedAt", note.CreatedAt);
            cmd.Parameters.AddWithValue("@UpdatedAt", note.UpdatedAt);

            cmd.ExecuteNonQuery();
        }

        // ========================
        // UPDATE NOTE
        // ========================
        public void UpdateNote(Note note)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand(
                "UPDATE notes SET title = @Title, content = @Content, updated_at = @UpdatedAt " +
                "WHERE note_id = @NoteId",
                connection
            );

            cmd.Parameters.AddWithValue("@Title", note.Title);
            cmd.Parameters.AddWithValue("@Content", note.Content);
            cmd.Parameters.AddWithValue("@UpdatedAt", note.UpdatedAt);
            cmd.Parameters.AddWithValue("@NoteId", note.NoteId);

            cmd.ExecuteNonQuery();
        }

        // ========================
        // DELETE NOTE
        // ========================
        public void DeleteNote(int noteId)
        {
            using var connection = new MySqlConnection(_connectionString);
            connection.Open();

            var cmd = new MySqlCommand("DELETE FROM notes WHERE note_id = @NoteId", connection);
            cmd.Parameters.AddWithValue("@NoteId", noteId);

            cmd.ExecuteNonQuery();
        }
    }
}
