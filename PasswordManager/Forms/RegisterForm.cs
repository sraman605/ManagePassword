using System;
using System.Windows.Forms;
using PasswordManager.Security;

namespace PasswordManager.Forms
{
    public partial class RegisterForm : Form
    {
        public bool IsRegistered { get; private set; }
        public string CurrentUser { get; set; }

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter a password.");
                return;
            }

            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.");
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            if (cmbQuestion.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a security question.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAnswer.Text))
            {
                MessageBox.Show("Please enter an answer to the security question.");
                return;
            }

            try
            {
                var loginForm = new LoginForm { CurrentUser = CurrentUser };
                loginForm.SetMasterPassword(txtPassword.Text);
                
                var securityFile = string.IsNullOrEmpty(CurrentUser) ? "security.txt" : $"security_{CurrentUser}.txt";
                var encryptedQuestion = EncryptionHelper.Encrypt(cmbQuestion.Text);
                var encryptedAnswer = EncryptionHelper.Encrypt(txtAnswer.Text);
                System.IO.File.WriteAllLines(securityFile, new[] { encryptedQuestion, encryptedAnswer });

                IsRegistered = true;
                MessageBox.Show("Registration successful!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Registration failed: {ex.Message}");
            }
        }
    }
}