using System;
using System.Linq;
using System.Security.Cryptography;
using System.Windows.Forms;
using Kuis1.Models;
using Kuis1.Security;
using Kuis1.ViewModels;

namespace Kuis1
{
	public partial class FormNotes : Form
	{
		private readonly User _currentUser;
		private readonly INoteRepository _noteRepository;
		private readonly AesGcmService _aesService;

		public FormNotes(User user, INoteRepository noteRepository)
		{
			InitializeComponent();
			_currentUser = user;
			_noteRepository = noteRepository;

			byte[] masterKey = MasterKeyManager.GetOrCreateMasterKey();
			_aesService = new AesGcmService(masterKey);

			LoadNotes();
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			var vm = new NoteViewModel
			{
				Title = txtTitle.Text.Trim(),
				Category = txtCategory.Text.Trim(),
				Content = txtContent.Text
			};

			var errors = ValidationHelper.Validate(vm);
			if (errors.Count > 0)
			{
				MessageBox.Show(string.Join("\n", errors), "Validation Error",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			var enc = _aesService.Encrypt(vm.Content);

			var note = new Note
			{
				UserId = _currentUser.Id,
				Title = vm.Title,
				Category = vm.Category,
				CiphertextBase64 = enc.CiphertextBase64,
				NonceBase64 = enc.NonceBase64,
				TagBase64 = enc.TagBase64,
				CreatedAt = DateTime.Now,
				UpdatedAt = DateTime.Now
			};

			_noteRepository.Insert(note);
			LoadNotes();
		}

		private void LoadNotes()
		{
			var notes = _noteRepository.GetByUserId(_currentUser.Id);
			dgvNotes.DataSource = notes.Select(n => new
			{
				n.Id,
				n.Title,
				n.Category,
				n.CreatedAt,
				n.UpdatedAt
			}).ToList();
		}

		private void dgvNotes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0) return;

			int id = (int)dgvNotes.Rows[e.RowIndex].Cells["Id"].Value;
			var note = _noteRepository.GetById(id);
			if (note == null) return;

			try
			{
				string decrypted = _aesService.Decrypt(
					note.CiphertextBase64,
					note.NonceBase64,
					note.TagBase64);

				txtTitle.Text = note.Title;
				txtCategory.Text = note.Category;
				txtContent.Text = decrypted;
			}
			catch (CryptographicException)
			{
				MessageBox.Show("Failed to decrypt note (data corrupted / invalid tag).",
					"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}