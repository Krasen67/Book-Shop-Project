using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media;
using FontAwesome.Sharp;

namespace DesktopApplication
{
    public partial class MainForm : Form
    {
        private IconButton currentBTN;
        private Panel leftBorderBTN;
        private Form currentChildForm;
        public MainForm()
        {
            InitializeComponent();
            leftBorderBTN = new Panel();
            leftBorderBTN.Size = new Size(7, 77);
            sideMenu.Controls.Add(leftBorderBTN);

            //Form
            this.Text = string.Empty;
            this.ControlBox = false;
            this.DoubleBuffered = true;
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
        }




        private void ActivateButton(object senderBTN, System.Drawing.Color color)
        {
            if (senderBTN != null)
            {
                DisableButton();
                //Button
                currentBTN = (IconButton)senderBTN;
                currentBTN.BackColor = System.Drawing.Color.FromArgb(92, 75, 153);
                currentBTN.ForeColor = color;
                currentBTN.TextAlign = ContentAlignment.MiddleCenter;
                currentBTN.IconColor = color;
                currentBTN.TextImageRelation = TextImageRelation.TextBeforeImage;
                currentBTN.ImageAlign = ContentAlignment.MiddleRight;

                //Left border button
                leftBorderBTN.BackColor = color;
                leftBorderBTN.Location = new Point(0, currentBTN.Location.Y);
                leftBorderBTN.Visible = true;
                leftBorderBTN.BringToFront();

                //CurrentPageIcon
                currentPageIcon.IconChar = currentBTN.IconChar;
                currentPageIcon.IconColor = color;
            }
        }

        private void DisableButton()
        {
            if (currentBTN != null)
            {
                currentBTN.BackColor = System.Drawing.Color.FromArgb(92, 75, 153);
                currentBTN.ForeColor = System.Drawing.Color.Gainsboro;
                currentBTN.TextAlign = ContentAlignment.MiddleLeft;
                currentBTN.IconColor = System.Drawing.Color.Gainsboro;
                currentBTN.TextImageRelation = TextImageRelation.ImageBeforeText;
                currentBTN.ImageAlign = ContentAlignment.MiddleLeft;
            }

        }


        private void bookBTN_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, System.Drawing.Color.FromArgb(255, 219, 195));
            OpenChildForm(new BookList());
        }

        private void statisticsBTN_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, System.Drawing.Color.FromArgb(255, 219, 195));
            OpenChildForm(new StatisticsForm());
        }

        private void logoBTN_Click(object sender, EventArgs e)
        {
            currentChildForm.Close();

            //Restart method
            DisableButton();
            leftBorderBTN.Visible = false;
            currentPageIcon.IconChar = IconChar.Home;
            currentPageIcon.IconColor = System.Drawing.Color.Gainsboro;
            titleOfOpenPageLBL.Text = "Home";


        }

        //Drag form
        [DllImport("user32.dll", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.dll", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int LParam);


        private void titleBarPanel_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(Handle, 0x112, 0xf012, 0);
        }

        private void OpenChildForm(Form childForm)
        {
            if (currentChildForm != null)
            {
                //open only one form
                currentChildForm.Close();
            }
            currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            secondaryFormPanel.Controls.Add(childForm);
            secondaryFormPanel.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            titleOfOpenPageLBL.Text = childForm.Text;
        }

        private void closeBTN_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void maximizeBTN_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
            {
                WindowState = FormWindowState.Maximized;
            }
            else
            {
                WindowState = FormWindowState.Normal;
            }
        }

        private void minimizeBTN_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void userBTN_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, System.Drawing.Color.FromArgb(255, 219, 195));
            OpenChildForm(new Users());
        }

        private void LogOutBTN_Click(object sender, EventArgs e)
        {
            this.Hide();
            new LogIn().ShowDialog();
        }
    }
}
