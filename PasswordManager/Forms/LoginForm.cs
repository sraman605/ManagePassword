using System;
using System.IO;
using System.Windows.Forms;
using PasswordManager.Security;

namespace PasswordManager.Forms
{
    public partial class LoginForm : Form
    {
        public bool IsAuthenticated { get; private set; }
        public string CurrentUser { get; set; }
        private static string defaultPassword = "admin123";
        
        private string GetMasterPasswordFile()
        {
            return string.IsNullOrEmpty(CurrentUser) ? "master.txt" : $"master_{CurrentUser}.txt";
        }

        public LoginForm()
        {
            InitializeComponent();
        }

        public static string GetMasterPassword()
        {
            return defaultPassword;
        }

        private bool VerifyPassword(string inputPassword)
        {
            try
            {
                var masterFile = GetMasterPasswordFile();
                if (File.Exists(masterFile))
                {
                    var storedHash = File.ReadAllText(masterFile);
                    var inputHash = EncryptionHelper.HashPassword(inputPassword);
                    return storedHash == inputHash;
                }
                return inputPassword == defaultPassword;
            }
            catch
            {
                return inputPassword == defaultPassword;
            }
        }

        public void SetMasterPassword(string newPassword)
        {
            try
            {
                var hashedPassword = EncryptionHelper.HashPassword(newPassword);
                File.WriteAllText(GetMasterPasswordFile(), hashedPassword);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving password: {ex.Message}");
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (VerifyPassword(txtMasterPassword.Text))
            {
                IsAuthenticated = true;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid password!");
                txtMasterPassword.Clear();
            }
        }

        private void lnkForgotPassword_LinkClicked(object sender, System.Windows.Forms.LinkLabelLinkClickedEventArgs e)
        {
            using (var forgotForm = new ForgotPasswordForm())
            {
                if (forgotForm.ShowDialog() == DialogResult.OK && forgotForm.IsReset)
                {
                    SetMasterPassword(forgotForm.NewPassword);
                    MessageBox.Show("Password reset successfully! Please login with your new password.");
                }
            }
        }

        private void lnkRegister_LinkClicked(object sender, System.Windows.Forms.LinkLabelLinkClickedEventArgs e)
        {
            if (File.Exists("master.txt"))
            {
                MessageBox.Show("A user account already exists. Use 'Forgot Password?' to reset.");
                return;
            }

            using (var registerForm = new RegisterForm())
            {
                if (registerForm.ShowDialog() == DialogResult.OK && registerForm.IsRegistered)
                {
                    MessageBox.Show("Registration successful! Please login with your new password.");
                }
            }
        }


    }
}