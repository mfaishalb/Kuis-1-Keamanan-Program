using System;
using System.Windows.Forms;
using Kuis1.Models;
using Kuis1.Repo;

namespace Kuis1
{
	internal static class Program
	{
		public static IUserRepository UserRepository =
			new MySqlUserRepository(Db.ConnectionString);

		public static INoteRepository NoteRepository =
			new MySqlNoteRepository(Db.ConnectionString);

		[STAThread]
		static void Main()
		{
			ApplicationConfiguration.Initialize();

			using var loginForm = new FormLogin(UserRepository);
			if (loginForm.ShowDialog() == DialogResult.OK && loginForm.LoggedInUser != null)
			{
				var mainForm = new FormNotes(loginForm.LoggedInUser, NoteRepository);
				Application.Run(mainForm);
			}
		}
	}
}