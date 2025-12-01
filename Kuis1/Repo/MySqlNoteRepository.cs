using System;
using System.Collections.Generic;
using System.Data;
using Kuis1.Models;
using MySql.Data.MySqlClient;

namespace Kuis1.Repo
{
	public class MySqlNoteRepository : INoteRepository
	{
		private readonly string _connString;

		public MySqlNoteRepository(string connString)
		{
			_connString = connString;
		}

		public void Insert(Note note)
		{
			using var conn = new MySqlConnection(_connString);
			conn.Open();

			using var cmd = new MySqlCommand(
				"INSERT INTO Notes " +
				"(UserId, Title, Category, CiphertextBase64, NonceBase64, TagBase64, CreatedAt, UpdatedAt) " +
				"VALUES (@uid, @t, @c, @ct, @n, @tag, @ca, @ua);", conn);

			cmd.Parameters.AddWithValue("@uid", note.UserId);
			cmd.Parameters.AddWithValue("@t", note.Title);
			cmd.Parameters.AddWithValue("@c", note.Category);
			cmd.Parameters.AddWithValue("@ct", note.CiphertextBase64);
			cmd.Parameters.AddWithValue("@n", note.NonceBase64);
			cmd.Parameters.AddWithValue("@tag", note.TagBase64);
			cmd.Parameters.AddWithValue("@ca", note.CreatedAt);
			cmd.Parameters.AddWithValue("@ua", note.UpdatedAt);

			cmd.ExecuteNonQuery();
			note.Id = (int)cmd.LastInsertedId;
		}

		public List<Note> GetByUserId(int userId)
		{
			var list = new List<Note>();

			using var conn = new MySqlConnection(_connString);
			conn.Open();

			using var cmd = new MySqlCommand(
				"SELECT Id, UserId, Title, Category, CiphertextBase64, " +
				"NonceBase64, TagBase64, CreatedAt, UpdatedAt " +
				"FROM Notes WHERE UserId = @uid ORDER BY CreatedAt DESC;", conn);

			cmd.Parameters.AddWithValue("@uid", userId);

			using var rdr = cmd.ExecuteReader();
			while (rdr.Read())
			{
				list.Add(new Note
				{
					Id = rdr.GetInt32("Id"),
					UserId = rdr.GetInt32("UserId"),
					Title = rdr.GetString("Title"),
					Category = rdr.IsDBNull("Category") ? "" : rdr.GetString("Category"),
					CiphertextBase64 = rdr.GetString("CiphertextBase64"),
					NonceBase64 = rdr.GetString("NonceBase64"),
					TagBase64 = rdr.GetString("TagBase64"),
					CreatedAt = rdr.GetDateTime("CreatedAt"),
					UpdatedAt = rdr.GetDateTime("UpdatedAt")
				});
			}

			return list;
		}

		public Note? GetById(int id)
		{
			using var conn = new MySqlConnection(_connString);
			conn.Open();

			using var cmd = new MySqlCommand(
				"SELECT Id, UserId, Title, Category, CiphertextBase64, " +
				"NonceBase64, TagBase64, CreatedAt, UpdatedAt " +
				"FROM Notes WHERE Id = @id LIMIT 1;", conn);

			cmd.Parameters.AddWithValue("@id", id);

			using var rdr = cmd.ExecuteReader();
			if (!rdr.Read()) return null;

			return new Note
			{
				Id = rdr.GetInt32("Id"),
				UserId = rdr.GetInt32("UserId"),
				Title = rdr.GetString("Title"),
				Category = rdr.IsDBNull("Category") ? "" : rdr.GetString("Category"),
				CiphertextBase64 = rdr.GetString("CiphertextBase64"),
				NonceBase64 = rdr.GetString("NonceBase64"),
				TagBase64 = rdr.GetString("TagBase64"),
				CreatedAt = rdr.GetDateTime("CreatedAt"),
				UpdatedAt = rdr.GetDateTime("UpdatedAt")
			};
		}

		public void Delete(int id)
		{
			using var conn = new MySqlConnection(_connString);
			conn.Open();

			using var cmd = new MySqlCommand(
				"DELETE FROM Notes WHERE Id = @id;", conn);

			cmd.Parameters.AddWithValue("@id", id);
			cmd.ExecuteNonQuery();
		}
	}
}