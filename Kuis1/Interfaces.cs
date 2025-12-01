using System.Collections.Generic;
using Kuis1.Models;

namespace Kuis1
{
	public interface IUserRepository
	{
		bool Exists(string username);
		void Insert(User user);
		User? GetByUsername(string username);
	}

	public interface INoteRepository
	{
		void Insert(Note note);
		List<Note> GetByUserId(int userId);
		Note? GetById(int id);
		void Delete(int id);
	}
}