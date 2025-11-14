using System;
using System.Windows.Forms;
using PasswordManager.Security;

namespace PasswordManager.Forms
{
    public partial class SecurityQuestionForm : Form
    {
        public string Question { get; private set; }
        public string Answer { get; private set; }

        public SecurityQuestionForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbQuestion.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a security question.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAnswer.Text))
            {
                MessageBox.Show("Please enter an answer.");
                return;
            }

            Question = cmbQuestion.Text;
            Answer = txtAnswer.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}