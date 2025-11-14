using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace PasswordManager.Forms
{
    public partial class UserSelectionForm : Form
    {
        public string SelectedUser { get; private set; }
        public bool IsNewUser { get; private set; }

        public UserSelectionForm()
        {
            InitializeComponent();
            LoadUsers();
            txtNewUser.TextChanged += TxtNewUser_TextChanged;
            btnNewUser.Enabled = false;
        }

        private void TxtNewUser_TextChanged(object sender, EventArgs e)
        {
            btnNewUser.Enabled = !string.IsNullOrWhiteSpace(txtNewUser.Text);
        }

        private void LoadUsers()
        {
            var users = Directory.GetFiles(".", "master_*.txt")
                .Select(f => Path.GetFileNameWithoutExtension(f).Replace("master_", ""))
                .ToArray();
            
            cmbUsers.Items.AddRange(users);
            if (users.Length > 0)
                cmbUsers.SelectedIndex = 0;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (cmbUsers.SelectedItem != null)
            {
                SelectedUser = cmbUsers.SelectedItem.ToString();
                IsNewUser = false;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnNewUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewUser.Text))
            {
                MessageBox.Show("Please enter a username.");
                return;
            }

            SelectedUser = txtNewUser.Text;
            IsNewUser = true;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}