using EntityClassesLayer;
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
    public partial class UserInfo : Form
    {
        private User user;
        private UserManager userManager;
        public UserInfo(User user, UserManager userManager)
        {
            this.user = user;
            this.userManager = userManager;
            InitializeComponent();
        }

        private void confirmBTN_Click(object sender, EventArgs e)
        {
            string username = usernameTXT.Text;
            string email = emailTXT.Text;
            string address = addressTXT.Text;

            User user = new User(username, email, null, address,"Active");

            userManager.UpdateUserDetails(user);
            this.Close();
        }

        private void UserInfo_Load(object sender, EventArgs e)
        {
            usernameTXT.Text = user.GetUsername();
            emailTXT.Text = user.GetEmail();
            addressTXT.Text = user.GetAddress();

            if (userManager.IsUserAdmin(user))
            {
                roleTXT.Text = "Admin";
            }
            else
            {
                roleTXT.Text = "Customer";
            }
        }

        private void removeBTN_Click(object sender, EventArgs e)
        {
            userManager.DeleteUser(user);
            this.Close();
        }
    }
}
