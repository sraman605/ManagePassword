using System;
using System.IO;
using System.Windows.Forms;
using PasswordManager.Security;

namespace PasswordManager.Forms
{
    public partial class ForgotPasswordForm : Form
    {
        public bool IsReset { get; private set; }
        public string NewPassword { get; private set; }

        public ForgotPasswordForm()
        {
            InitializeComponent();
            LoadSecurityQuestion();
        }

        private void LoadSecurityQuestion()
        {
            try
            {
                if (File.Exists("security.txt"))
                {
                    var lines = File.ReadAllLines("security.txt");
                    if (lines.Length >= 1)
                    {
                        lblQuestion.Text = EncryptionHelper.Decrypt(lines[0]);
                    }
                }
                else
                {
                    MessageBox.Show("No security question found. Using emergency reset.");
                    lblQuestion.Text = "Emergency Reset - Enter new password:";
                }
            }
            catch
            {
                lblQuestion.Text = "Emergency Reset - Enter new password:";
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAnswer.Text))
            {
                MessageBox.Show("Please enter an answer.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNewPassword.Text))
            {
                MessageBox.Show("Please enter a new password.");
                return;
            }

            try
            {
                if (File.Exists("security.txt"))
                {
                    var lines = File.ReadAllLines("security.txt");
                    if (lines.Length >= 2)
                    {
                        var correctAnswer = EncryptionHelper.Decrypt(lines[1]);
                        if (txtAnswer.Text.Trim().ToLower() != correctAnswer.ToLower())
                        {
                            MessageBox.Show("Incorrect answer to security question.");
                            return;
                        }
                    }
                }

                NewPassword = txtNewPassword.Text;
                IsReset = true;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }
    }
}