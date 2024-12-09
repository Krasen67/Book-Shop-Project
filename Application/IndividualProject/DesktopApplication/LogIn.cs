using DataAccessLayer;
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
    public partial class LogIn : Form
    {
        private CredentialService accountService=new CredentialService(new CredentialServiceDBManager());
        private UserManager userManager=new UserManager(new UserDBManager());
        public LogIn()
        {
            InitializeComponent();
        }

        private void loginBTN_Click(object sender, EventArgs e)
        {
            string username=usernameTXT.Text;
            string password=passwordTXT.Text;

            if (userManager.IsUserAdmin(userManager.GetUserByUsername(username)))
            {
                bool usernameExists = accountService.CheckUsernameExistance(username);
                bool passwordCorrect = accountService.CheckHashedPassword(password, accountService.GetPasswordByUsername(username));


                if (usernameExists && passwordCorrect)
                {
                    this.Hide();
                    new MainForm().ShowDialog();
                }
                else if (!usernameExists && !passwordCorrect)
                {
                    MessageBox.Show("Incorrect credentials!");
                }
                else if (!usernameExists)
                {
                    MessageBox.Show("Incorrect username!");
                }
                else if (!passwordCorrect)
                {
                    MessageBox.Show("Incorrect password!");
                }
            }
            else
            {
                MessageBox.Show("This user is not an admin!");
            }


            usernameTXT.Clear();
            passwordTXT.Clear();
        }
    }
}
