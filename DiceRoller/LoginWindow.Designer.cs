using System.Windows.Forms;

namespace DiceRoller
{
    partial class LoginWindow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.textUserName = new System.Windows.Forms.TextBox();
            this.buttonAddNewUser = new System.Windows.Forms.Button();
            this.buttonLogin = new System.Windows.Forms.Button();
            this.listUsers = new System.Windows.Forms.ListView();
            this.SuspendLayout();
            // 
            // textUserName
            // 
            this.textUserName.Location = new System.Drawing.Point(3, 3);
            this.textUserName.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.textUserName.Name = "textUserName";
            this.textUserName.Size = new System.Drawing.Size(294, 30);
            this.textUserName.TabIndex = 0;
            // 
            // buttonAddNewUser
            // 
            this.buttonAddNewUser.Location = new System.Drawing.Point(122, 44);
            this.buttonAddNewUser.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.buttonAddNewUser.Name = "buttonAddNewUser";
            this.buttonAddNewUser.Size = new System.Drawing.Size(177, 36);
            this.buttonAddNewUser.TabIndex = 1;
            this.buttonAddNewUser.Text = "Add new user";
            this.buttonAddNewUser.UseVisualStyleBackColor = true;
            this.buttonAddNewUser.Click += new System.EventHandler(this.buttonAddNewUser_Click);
            // 
            // buttonLogin
            // 
            this.buttonLogin.Location = new System.Drawing.Point(122, 328);
            this.buttonLogin.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.buttonLogin.Name = "buttonLogin";
            this.buttonLogin.Size = new System.Drawing.Size(177, 36);
            this.buttonLogin.TabIndex = 4;
            this.buttonLogin.Text = "Login";
            this.buttonLogin.UseVisualStyleBackColor = true;
            this.buttonLogin.Click += new System.EventHandler(this.buttonLogin_Click);
            // 
            // listUsers
            // 
            this.listUsers.HideSelection = false;
            this.listUsers.Location = new System.Drawing.Point(3, 88);
            this.listUsers.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.listUsers.Name = "listUsers";
            this.listUsers.Size = new System.Drawing.Size(294, 231);
            this.listUsers.TabIndex = 5;
            this.listUsers.UseCompatibleStateImageBehavior = false;
            // 
            // LoginWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(312, 381);
            this.Controls.Add(this.listUsers);
            this.Controls.Add(this.buttonLogin);
            this.Controls.Add(this.buttonAddNewUser);
            this.Controls.Add(this.textUserName);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "LoginWindow";
            this.Text = "Login";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private TextBox textUserName;
        private Button buttonAddNewUser;
        private Button buttonLogin;
        private ListView listUsers;
    }
}