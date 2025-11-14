namespace PasswordManager.Forms
{
    partial class UserSelectionForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cmbUsers;
        private System.Windows.Forms.TextBox txtNewUser;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnNewUser;
        private System.Windows.Forms.Label lblExistingUser;
        private System.Windows.Forms.Label lblNewUser;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cmbUsers = new System.Windows.Forms.ComboBox();
            this.txtNewUser = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnNewUser = new System.Windows.Forms.Button();
            this.lblExistingUser = new System.Windows.Forms.Label();
            this.lblNewUser = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblExistingUser
            // 
            this.lblExistingUser.AutoSize = true;
            this.lblExistingUser.Location = new System.Drawing.Point(20, 20);
            this.lblExistingUser.Name = "lblExistingUser";
            this.lblExistingUser.Size = new System.Drawing.Size(80, 13);
            this.lblExistingUser.Text = "Existing Users:";
            // 
            // cmbUsers
            // 
            this.cmbUsers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUsers.Location = new System.Drawing.Point(20, 40);
            this.cmbUsers.Name = "cmbUsers";
            this.cmbUsers.Size = new System.Drawing.Size(200, 21);
            // 
            // btnLogin
            // 
            this.btnLogin.Location = new System.Drawing.Point(230, 38);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(75, 23);
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // lblNewUser
            // 
            this.lblNewUser.AutoSize = true;
            this.lblNewUser.Location = new System.Drawing.Point(20, 80);
            this.lblNewUser.Name = "lblNewUser";
            this.lblNewUser.Size = new System.Drawing.Size(60, 13);
            this.lblNewUser.Text = "New User:";
            // 
            // txtNewUser
            // 
            this.txtNewUser.Location = new System.Drawing.Point(20, 100);
            this.txtNewUser.Name = "txtNewUser";
            this.txtNewUser.Size = new System.Drawing.Size(200, 20);
            // 
            // btnNewUser
            // 
            this.btnNewUser.Location = new System.Drawing.Point(230, 98);
            this.btnNewUser.Name = "btnNewUser";
            this.btnNewUser.Size = new System.Drawing.Size(75, 23);
            this.btnNewUser.Text = "Create";
            this.btnNewUser.UseVisualStyleBackColor = true;
            this.btnNewUser.Click += new System.EventHandler(this.btnNewUser_Click);
            // 
            // UserSelectionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(330, 140);
            this.Controls.Add(this.lblExistingUser);
            this.Controls.Add(this.cmbUsers);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.lblNewUser);
            this.Controls.Add(this.txtNewUser);
            this.Controls.Add(this.btnNewUser);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UserSelectionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Select User";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}