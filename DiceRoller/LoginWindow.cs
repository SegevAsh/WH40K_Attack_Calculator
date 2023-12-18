using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DiceRoller
{
    public partial class LoginWindow : Form
    {
        public LoginWindow()
        {
            InitializeComponent();

            listUsers.View = View.Details;
            // The value '0' hides the column
            listUsers.Columns.Add("ID", 0, HorizontalAlignment.Left);
            listUsers.Columns.Add("Name", -2, HorizontalAlignment.Left);
            RefreshList();
        }

        private void buttonAddNewUser_Click(object sender, EventArgs e)
        {
            if (textUserName.Text != "")
            {
                Database.InsertUser(textUserName.Text);
                textUserName.Text = "";
                RefreshList();
            }
        }

        private void RefreshList()
        {
            listUsers.Items.Clear();
            List<Database.User> users = Database.Getusers();
            foreach (Database.User user in users)
            {
                ListViewItem item = new ListViewItem(user.Id.ToString());
                item.SubItems.Add(user.Username);
                listUsers.Items.Add(item);
            }
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {

        }
    }
}
