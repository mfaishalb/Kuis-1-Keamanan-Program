using System;
using System.Windows.Forms;
using Kuis1.Security;
using Kuis1.ViewModels;
using Kuis1.Models;

namespace Kuis1
{
    public partial class FormRegister : Form
    {
        private readonly IUserRepository _userRepository;

        public FormRegister(IUserRepository userRepository)
        {
            InitializeComponent();
            _userRepository = userRepository;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            var vm = new RegisterViewModel
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text
            };

            var errors = ValidationHelper.Validate(vm);
            if (errors.Count > 0)
            {
                MessageBox.Show(string.Join("\n", errors), "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // cek username sudah ada di DB belum
            if (_userRepository.Exists(vm.Username))
            {
                MessageBox.Show("Username already taken.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var (salt, hash) = PasswordHasher.HashPassword(vm.Password);

            var user = new User
            {
                Username = vm.Username,
                PasswordSalt = salt,
                PasswordHash = hash
            };

            _userRepository.Insert(user);

            MessageBox.Show("Registration successful.", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Close();
        }
    }
}
