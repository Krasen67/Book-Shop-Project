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
        public LogIn()
        {
            InitializeComponent();
        }

        private void loginBTN_Click(object sender, EventArgs e)
        {
            string username=usernameTXT.Text;
            string password=passwordTXT.Text;

            bool usernameExists = accountService.CheckUsernameExistance(username);
            bool passwordCorrect = accountService.CheckHashedPassword(password, accountService.GetPasswordByUsername(username));


            if (usernameExists && passwordCorrect)
            {
                MessageBox.Show("Successful login!");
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

            usernameTXT.Clear();
            passwordTXT.Clear();
        }
    }
}
