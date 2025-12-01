using System;
using System.Windows.Forms;
using Kuis1.Security;
using Kuis1.ViewModels;
using Kuis1.Models;

namespace Kuis1
{
    public partial class FormLogin : Form
    {
        private readonly IUserRepository _userRepository;

        public User? LoggedInUser { get; private set; }

        public FormLogin(IUserRepository userRepository)
        {
            InitializeComponent();
            _userRepository = userRepository;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var vm = new LoginViewModel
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

            var user = _userRepository.GetByUsername(vm.Username);
            if (user == null)
            {
                MessageBox.Show("Invalid username or password.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool ok = PasswordHasher.VerifyPassword(
                vm.Password, user.PasswordSalt, user.PasswordHash);

            if (!ok)
            {
                MessageBox.Show("Invalid username or password.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoggedInUser = user;
            DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using var frm = new FormRegister(_userRepository);
            frm.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}