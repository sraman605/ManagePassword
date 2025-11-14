using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Newtonsoft.Json;
using PasswordManager.Models;
using PasswordManager.Security;

namespace PasswordManager.Forms
{
    public partial class MainForm : Form
    {
        private List<PasswordEntry> passwords = new List<PasswordEntry>();
        private string dataFile = "passwords.json";
        private bool isAuthenticated = false;
        private int selectedIndex = -1;
        private string currentUser = "";

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (AuthenticateUser())
            {
                LoadPasswords();
                this.Text = $"Password Manager - {currentUser}";
            }
            else
            {
                this.Close();
            }
        }

        private bool AuthenticateUser()
        {
            // Show user selection first
            using (var userSelectionForm = new UserSelectionForm())
            {
                if (userSelectionForm.ShowDialog() != DialogResult.OK)
                    return false;

                currentUser = userSelectionForm.SelectedUser;
                dataFile = $"passwords_{currentUser}.json";

                if (userSelectionForm.IsNewUser)
                {
                    using (var registerForm = new RegisterForm())
                    {
                        registerForm.CurrentUser = currentUser;
                        if (registerForm.ShowDialog() == DialogResult.OK && registerForm.IsRegistered)
                        {
                            isAuthenticated = true;
                            return true;
                        }
                    }
                }
                else
                {
                    using (var loginForm = new LoginForm())
                    {
                        loginForm.CurrentUser = currentUser;
                        if (loginForm.ShowDialog() == DialogResult.OK && loginForm.IsAuthenticated)
                        {
                            isAuthenticated = true;
                            return true;
                        }
                    }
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
            btnShowHide.Text = txtPassword.UseSystemPasswordChar ? "👁" : "🙈";
        }

        private void btnCopyPassword_Click(object sender, EventArgs e)
        {
            if (!isAuthenticated)
            {
                MessageBox.Show("Access denied!");
                return;
            }

            if (!string.IsNullOrEmpty(txtPassword.Text))
            {
                Clipboard.SetText(txtPassword.Text);
                MessageBox.Show("Password copied to clipboard!");
            }
            else
            {
                MessageBox.Show("No password to copy.");
            }
        }

        private void btnCopyUsername_Click(object sender, EventArgs e)
        {
            if (!isAuthenticated)
            {
                MessageBox.Show("Access denied!");
                return;
            }

            if (!string.IsNullOrEmpty(txtUsername.Text))
            {
                Clipboard.SetText(txtUsername.Text);
                MessageBox.Show("Username copied to clipboard!");
            }
            else
            {
                MessageBox.Show("No username to copy.");
            }
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            using (var changeForm = new ChangePasswordForm())
            {
                if (changeForm.ShowDialog() == DialogResult.OK)
                {
                    var loginForm = new LoginForm { CurrentUser = currentUser };
                    loginForm.SetMasterPassword(changeForm.NewPassword);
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

            if (selectedIndex >= 0 && selectedIndex < passwords.Count)
            {
                passwords[selectedIndex] = entry;
            }
            else
            {
                passwords.Add(entry);
            }

            RefreshList();
            SavePasswords();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPasswords.SelectedRows.Count > 0)
            {
                var result = MessageBox.Show(
                    $"Delete {dgvPasswords.SelectedRows.Count} selected item(s)?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    var indices = new List<int>();
                    foreach (DataGridViewRow row in dgvPasswords.SelectedRows)
                    {
                        if (row.Index >= 0 && row.Index < passwords.Count)
                            indices.Add(row.Index);
                    }

                    indices.Sort();
                    for (int i = indices.Count - 1; i >= 0; i--)
                    {
                        passwords.RemoveAt(indices[i]);
                    }

                    RefreshList();
                    SavePasswords();
                    ClearFields();
                }
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            txtPassword.Text = GeneratePassword(12);
        }

        private void dgvPasswords_SelectionChanged(object sender, EventArgs e)
        {
            if (!isAuthenticated) return;
            
            if (dgvPasswords.SelectedRows.Count > 0)
            {
                selectedIndex = dgvPasswords.SelectedRows[0].Index;
                if (selectedIndex >= 0 && selectedIndex < passwords.Count)
                {
                    var entry = passwords[selectedIndex];
                    txtWebsite.Text = entry.Website;
                    txtUsername.Text = entry.Username;
                    txtPassword.Text = entry.Password;
                }
            }
            else
            {
                selectedIndex = -1;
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
            dgvPasswords.DataSource = null;
            dgvPasswords.DataSource = passwords;
            
            if (dgvPasswords.Columns.Count > 0)
            {
                dgvPasswords.Columns["Website"].Width = 200;
                dgvPasswords.Columns["Username"].Width = 200;
                dgvPasswords.Columns["Password"].Visible = false;
            }
        }

        private void ClearFields()
        {
            txtWebsite.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            selectedIndex = -1;
        }

        private void SavePasswords()
        {
            try
            {
                var json = JsonConvert.SerializeObject(passwords, Formatting.Indented);
                var encryptedJson = EncryptionHelper.Encrypt(json);
                File.WriteAllText(dataFile, encryptedJson);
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
                    var encryptedJson = File.ReadAllText(dataFile);
                    if (!string.IsNullOrWhiteSpace(encryptedJson))
                    {
                        var json = EncryptionHelper.Decrypt(encryptedJson);
                        passwords = JsonConvert.DeserializeObject<List<PasswordEntry>>(json) ?? new List<PasswordEntry>();
                    }
                    else
                    {
                        passwords = new List<PasswordEntry>();
                    }
                    RefreshList();
                }
            }
            catch (Exception)
            {
                // If decryption fails, start with empty list
                passwords = new List<PasswordEntry>();
                RefreshList();
                
                // Delete corrupted file
                try
                {
                    if (File.Exists(dataFile))
                        File.Delete(dataFile);
                }
                catch { }
            }
        }

        private void btnSwitchUser_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Switch to a different user? Current data will be saved.",
                "Switch User",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                SavePasswords();
                isAuthenticated = false;
                passwords.Clear();
                ClearFields();
                
                if (AuthenticateUser())
                {
                    LoadPasswords();
                    this.Text = $"Password Manager - {currentUser}";
                }
                else
                {
                    this.Close();
                }
            }
        }
    }
}