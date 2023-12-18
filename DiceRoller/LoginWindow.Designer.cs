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
            this.newUsernameBox = new System.Windows.Forms.TextBox();
            this.addNewUserButton = new System.Windows.Forms.Button();
            this.usernameSelectBox = new System.Windows.Forms.ListBox();
            this.loginButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // newUsernameBox
            // 
            this.newUsernameBox.Location = new System.Drawing.Point(2, 3);
            this.newUsernameBox.Name = "newUsernameBox";
            this.newUsernameBox.Size = new System.Drawing.Size(197, 27);
            this.newUsernameBox.TabIndex = 0;
            // 
            // addNewUserButton
            // 
            this.addNewUserButton.Location = new System.Drawing.Point(205, 3);
            this.addNewUserButton.Name = "addNewUserButton";
            this.addNewUserButton.Size = new System.Drawing.Size(118, 29);
            this.addNewUserButton.TabIndex = 1;
            this.addNewUserButton.Text = "Add new user";
            this.addNewUserButton.UseVisualStyleBackColor = true;
            // 
            // usernameSelectBox
            // 
            this.usernameSelectBox.FormattingEnabled = true;
            this.usernameSelectBox.ItemHeight = 20;
            this.usernameSelectBox.Location = new System.Drawing.Point(59, 38);
            this.usernameSelectBox.Name = "usernameSelectBox";
            this.usernameSelectBox.ScrollAlwaysVisible = true;
            this.usernameSelectBox.Size = new System.Drawing.Size(189, 104);
            this.usernameSelectBox.TabIndex = 3;
            // 
            // loginButton
            // 
            this.loginButton.Location = new System.Drawing.Point(122, 148);
            this.loginButton.Name = "loginButton";
            this.loginButton.Size = new System.Drawing.Size(59, 29);
            this.loginButton.TabIndex = 4;
            this.loginButton.Text = "Login";
            this.loginButton.UseVisualStyleBackColor = true;
            // 
            // LoginWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(334, 181);
            this.Controls.Add(this.loginButton);
            this.Controls.Add(this.usernameSelectBox);
            this.Controls.Add(this.addNewUserButton);
            this.Controls.Add(this.newUsernameBox);
            this.Name = "LoginWindow";
            this.Text = "LoginWindow";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private TextBox newUsernameBox;
        private Button addNewUserButton;
        private ListBox usernameSelectBox;
        private Button loginButton;
    }
}