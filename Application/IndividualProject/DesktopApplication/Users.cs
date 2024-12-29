using DataAccessLayer;
using EntityClassesLayer;
using EntityClassesLayer.Exceptions;
using LogicLayer.Managers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesktopApplication
{
    public partial class Users : Form
    {
        private UserManager userManager = new UserManager(new UserDBManager());
        public Users()
        {
            InitializeComponent();
        }

        private void userTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (userTable.Columns[e.ColumnIndex].Name == "Information" && e.RowIndex >= 0)
                {
                    // Get the game information from the clicked row
                    int userId = Convert.ToInt32(userTable.Rows[e.RowIndex].Cells[0].Value);

                    // Find the corresponding game object
                    User selectedUser = userManager.GetAllActiveUsers().FirstOrDefault(user => user.getId() == userId);

                    new UserInfo(selectedUser, userManager).ShowDialog();

                    Users_Load(sender, e);
                }
                if (userTable.Columns[e.ColumnIndex].Name == "Promote" && e.RowIndex >= 0)
                {
                    int userId = Convert.ToInt32(userTable.Rows[e.RowIndex].Cells[0].Value);

                    // Find the corresponding game object
                    User selectedUser = userManager.GetAllActiveUsers().FirstOrDefault(user => user.getId() == userId);

                    userManager.InsertInAdminTable(selectedUser);
                    userManager.RemoveFromCustomerTable(selectedUser);

                    MessageBox.Show($"User {selectedUser.GetUsername()} successfully got promoted to an admin.");

                    Users_Load(sender, e);
                }
                if (userTable.Columns[e.ColumnIndex].Name == "Demote" && e.RowIndex >= 0)
                {
                    int userId = Convert.ToInt32(userTable.Rows[e.RowIndex].Cells[0].Value);

                    // Find the corresponding game object
                    User selectedUser = userManager.GetAllActiveUsers().FirstOrDefault(user => user.getId() == userId);

                    userManager.InsertInCustomerTable(selectedUser);
                    userManager.RemoveFromAdminTable(selectedUser);

                    MessageBox.Show($"User {selectedUser.GetUsername()} is not an admin anymore.");

                    Users_Load(sender, e);
                }
            }
            catch (UserExceptions ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void Users_Load(object sender, EventArgs e)
        {
            userTable.Rows.Clear();
            foreach (User user in userManager.GetAllActiveUsers())
            {
                int rowIndex = userTable.Rows.Add(new object[] { user.getId(), user.GetUsername(), user.GetEmail(),user.GetStatus() });

                if (userManager.IsUserAdmin(user))
                {
                    userTable.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightBlue;
                }
                else
                {
                    userTable.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
                }
            }
        }

        private void inactiveUsersCB_CheckedChanged(object sender, EventArgs e)
        {
            if (inactiveUsersCB.Checked) 
            {
                userTable.Rows.Clear();
                foreach (User user in userManager.GetAllInactiveUsers())
                {
                    int rowIndex = userTable.Rows.Add(new object[] { user.getId(), user.GetUsername(), user.GetEmail(),user.GetStatus() });

                    if (userManager.IsUserAdmin(user))
                    {
                        userTable.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightBlue;
                    }
                    else
                    {
                        userTable.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
                    }
                }
            }
            else
            {
                Users_Load(sender,e);
            }

        }
    }
}
