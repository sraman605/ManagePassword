using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace PasswordManager
{
    public partial class Form1 : Form
    {
        private List<PasswordEntry> passwords = new List<PasswordEntry>();
        private string dataFile = "passwords.json";
        private bool isAuthenticated = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (AuthenticateUser())
            {
                LoadPasswords();
            }
            else
            {
                this.Close();
            }
        }

        private bool AuthenticateUser()
        {
            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK && loginForm.IsAuthenticated)
                {
                    isAuthenticated = true;
                    return true;
                }
            }
            return false;
        }

        private void btnShowHide_Click(object sender, EventArgs e)
        {
            if (!isAuthenticated)
            {
                MessageBox.Show("Access denied!");
                return;
            }

            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
            btnShowHide.Text = txtPassword.UseSystemPasswordChar ? "Show" : "Hide";
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            using (var changeForm = new ChangePasswordForm())
            {
                if (changeForm.ShowDialog() == DialogResult.OK)
                {
                    LoginForm.SetMasterPassword(changeForm.NewPassword);
                    MessageBox.Show("Master password changed successfully!");
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtWebsite.Text) || 
                string.IsNullOrWhiteSpace(txtUsername.Text) || 
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            var entry = new PasswordEntry
            {
                Website = txtWebsite.Text,
                Username = txtUsername.Text,
                Password = txtPassword.Text
            };

            passwords.Add(entry);
            RefreshList();
            SavePasswords();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstPasswords.SelectedIndex >= 0)
            {
                passwords.RemoveAt(lstPasswords.SelectedIndex);
                RefreshList();
                SavePasswords();
                ClearFields();
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            txtPassword.Text = GeneratePassword(12);
        }

        private void lstPasswords_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isAuthenticated) return;
            
            if (lstPasswords.SelectedIndex >= 0)
            {
                var entry = passwords[lstPasswords.SelectedIndex];
                txtWebsite.Text = entry.Website;
                txtUsername.Text = entry.Username;
                txtPassword.Text = entry.Password;
            }
        }

        private string GeneratePassword(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private void RefreshList()
        {
            lstPasswords.DataSource = null;
            lstPasswords.DataSource = passwords;
        }

        private void ClearFields()
        {
            txtWebsite.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
        }

        private void SavePasswords()
        {
            try
            {
                var json = JsonConvert.SerializeObject(passwords, Formatting.Indented);
                File.WriteAllText(dataFile, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving: {ex.Message}");
            }
        }

        private void LoadPasswords()
        {
            try
            {
                if (File.Exists(dataFile))
                {
                    var json = File.ReadAllText(dataFile);
                    passwords = JsonConvert.DeserializeObject<List<PasswordEntry>>(json) ?? new List<PasswordEntry>();
                    RefreshList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading: {ex.Message}");
            }
        }
    }
}
