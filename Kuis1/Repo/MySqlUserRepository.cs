using System;
using MySql.Data.MySqlClient;
using Kuis1.Models;

namespace Kuis1.Repo
{
	public class MySqlUserRepository : IUserRepository
	{
		private readonly string _connString;

		public MySqlUserRepository(string connString)
		{
			_connString = connString;
		}

		public bool Exists(string username)
		{
			using var conn = new MySqlConnection(_connString);
			conn.Open();

			using var cmd = new MySqlCommand(
				"SELECT COUNT(*) FROM Users WHERE Username = @u", conn);
			cmd.Parameters.AddWithValue("@u", username);

			var count = Convert.ToInt32(cmd.ExecuteScalar());
			return count > 0;
		}

		public void Insert(User user)
		{
			using var conn = new MySqlConnection(_connString);
			conn.Open();

			using var cmd = new MySqlCommand(
				"INSERT INTO Users (Username, PasswordSalt, PasswordHash) " +
				"VALUES (@u, @s, @h);", conn);

			cmd.Parameters.AddWithValue("@u", user.Username);
			cmd.Parameters.AddWithValue("@s", user.PasswordSalt);
			cmd.Parameters.AddWithValue("@h", user.PasswordHash);

			cmd.ExecuteNonQuery();
			user.Id = (int)cmd.LastInsertedId;
		}

		public User? GetByUsername(string username)
		{
			using var conn = new MySqlConnection(_connString);
			conn.Open();

			using var cmd = new MySqlCommand(
				"SELECT Id, Username, PasswordSalt, PasswordHash " +
				"FROM Users WHERE Username = @u LIMIT 1;", conn);
			cmd.Parameters.AddWithValue("@u", username);

			using var rdr = cmd.ExecuteReader();
			if (!rdr.Read()) return null;

			return new User
			{
				Id = rdr.GetInt32("Id"),
				Username = rdr.GetString("Username"),
				PasswordSalt = rdr.GetString("PasswordSalt"),
				PasswordHash = rdr.GetString("PasswordHash")
			};
		}
	}
}
