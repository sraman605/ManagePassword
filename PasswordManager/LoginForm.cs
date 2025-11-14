using System;
using System.IO;
using System.Windows.Forms;

namespace PasswordManager
{
    public partial class LoginForm : Form
    {
        public bool IsAuthenticated { get; private set; }
        private static string masterPasswordFile = "master.txt";
        private static string defaultPassword = "admin123";

        public LoginForm()
        {
            InitializeComponent();
        }

        public static string GetMasterPassword()
        {
            try
            {
                if (File.Exists(masterPasswordFile))
                {
                    return File.ReadAllText(masterPasswordFile);
                }
            }
            catch { }
            return defaultPassword;
        }

        public static void SetMasterPassword(string newPassword)
        {
            try
            {
                File.WriteAllText(masterPasswordFile, newPassword);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving password: {ex.Message}");
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtMasterPassword.Text == GetMasterPassword())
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
    }
}