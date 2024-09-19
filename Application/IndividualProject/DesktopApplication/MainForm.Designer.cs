namespace DesktopApplication
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            sideMenu = new Panel();
            iconButton5 = new FontAwesome.Sharp.IconButton();
            iconButton4 = new FontAwesome.Sharp.IconButton();
            statisticsBTN = new FontAwesome.Sharp.IconButton();
            bookBTN = new FontAwesome.Sharp.IconButton();
            panelLogo = new Panel();
            logoBTN = new PictureBox();
            titleBarPanel = new Panel();
            minimizeBTN = new FontAwesome.Sharp.IconPictureBox();
            maximizeBTN = new FontAwesome.Sharp.IconPictureBox();
            closeBTN = new FontAwesome.Sharp.IconPictureBox();
            titleOfOpenPageLBL = new Label();
            currentPageIcon = new FontAwesome.Sharp.IconPictureBox();
            panel1 = new Panel();
            secondaryFormPanel = new Panel();
            sideMenu.SuspendLayout();
            panelLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)logoBTN).BeginInit();
            titleBarPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)minimizeBTN).BeginInit();
            ((System.ComponentModel.ISupportInitialize)maximizeBTN).BeginInit();
            ((System.ComponentModel.ISupportInitialize)closeBTN).BeginInit();
            ((System.ComponentModel.ISupportInitialize)currentPageIcon).BeginInit();
            SuspendLayout();
            // 
            // sideMenu
            // 
            sideMenu.BackColor = Color.FromArgb(92, 75, 153);
            sideMenu.Controls.Add(iconButton5);
            sideMenu.Controls.Add(iconButton4);
            sideMenu.Controls.Add(statisticsBTN);
            sideMenu.Controls.Add(bookBTN);
            sideMenu.Controls.Add(panelLogo);
            sideMenu.Dock = DockStyle.Left;
            sideMenu.Location = new Point(0, 0);
            sideMenu.Name = "sideMenu";
            sideMenu.Size = new Size(250, 593);
            sideMenu.TabIndex = 0;
            // 
            // iconButton5
            // 
            iconButton5.Dock = DockStyle.Top;
            iconButton5.FlatAppearance.BorderSize = 0;
            iconButton5.FlatStyle = FlatStyle.Flat;
            iconButton5.ForeColor = Color.FromArgb(24, 28, 20);
            iconButton5.IconChar = FontAwesome.Sharp.IconChar.Book;
            iconButton5.IconColor = Color.Gainsboro;
            iconButton5.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton5.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton5.Location = new Point(0, 356);
            iconButton5.Name = "iconButton5";
            iconButton5.Padding = new Padding(10, 0, 10, 0);
            iconButton5.Size = new Size(250, 77);
            iconButton5.TabIndex = 4;
            iconButton5.Text = "iconButton5";
            iconButton5.TextAlign = ContentAlignment.MiddleLeft;
            iconButton5.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton5.UseVisualStyleBackColor = true;
            // 
            // iconButton4
            // 
            iconButton4.Dock = DockStyle.Top;
            iconButton4.FlatAppearance.BorderSize = 0;
            iconButton4.FlatStyle = FlatStyle.Flat;
            iconButton4.ForeColor = SystemColors.ActiveCaptionText;
            iconButton4.IconChar = FontAwesome.Sharp.IconChar.Book;
            iconButton4.IconColor = Color.Gainsboro;
            iconButton4.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton4.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton4.Location = new Point(0, 279);
            iconButton4.Name = "iconButton4";
            iconButton4.Padding = new Padding(10, 0, 10, 0);
            iconButton4.Size = new Size(250, 77);
            iconButton4.TabIndex = 3;
            iconButton4.Text = "iconButton4";
            iconButton4.TextAlign = ContentAlignment.MiddleLeft;
            iconButton4.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton4.UseVisualStyleBackColor = true;
            // 
            // statisticsBTN
            // 
            statisticsBTN.Dock = DockStyle.Top;
            statisticsBTN.FlatAppearance.BorderSize = 0;
            statisticsBTN.FlatStyle = FlatStyle.Flat;
            statisticsBTN.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            statisticsBTN.ForeColor = Color.Gainsboro;
            statisticsBTN.IconChar = FontAwesome.Sharp.IconChar.S;
            statisticsBTN.IconColor = Color.Gainsboro;
            statisticsBTN.IconFont = FontAwesome.Sharp.IconFont.Auto;
            statisticsBTN.ImageAlign = ContentAlignment.MiddleLeft;
            statisticsBTN.Location = new Point(0, 202);
            statisticsBTN.Name = "statisticsBTN";
            statisticsBTN.Padding = new Padding(10, 0, 10, 0);
            statisticsBTN.Size = new Size(250, 77);
            statisticsBTN.TabIndex = 2;
            statisticsBTN.Text = "Statistics";
            statisticsBTN.TextAlign = ContentAlignment.MiddleLeft;
            statisticsBTN.TextImageRelation = TextImageRelation.ImageBeforeText;
            statisticsBTN.UseVisualStyleBackColor = true;
            statisticsBTN.Click += statisticsBTN_Click;
            // 
            // bookBTN
            // 
            bookBTN.Dock = DockStyle.Top;
            bookBTN.FlatAppearance.BorderSize = 0;
            bookBTN.FlatStyle = FlatStyle.Flat;
            bookBTN.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            bookBTN.ForeColor = Color.Gainsboro;
            bookBTN.IconChar = FontAwesome.Sharp.IconChar.Book;
            bookBTN.IconColor = Color.Gainsboro;
            bookBTN.IconFont = FontAwesome.Sharp.IconFont.Auto;
            bookBTN.ImageAlign = ContentAlignment.MiddleLeft;
            bookBTN.Location = new Point(0, 125);
            bookBTN.Name = "bookBTN";
            bookBTN.Padding = new Padding(10, 0, 10, 0);
            bookBTN.Size = new Size(250, 77);
            bookBTN.TabIndex = 1;
            bookBTN.Text = "Books";
            bookBTN.TextAlign = ContentAlignment.MiddleLeft;
            bookBTN.TextImageRelation = TextImageRelation.ImageBeforeText;
            bookBTN.UseVisualStyleBackColor = true;
            bookBTN.Click += bookBTN_Click;
            // 
            // panelLogo
            // 
            panelLogo.Controls.Add(logoBTN);
            panelLogo.Dock = DockStyle.Top;
            panelLogo.Location = new Point(0, 0);
            panelLogo.Name = "panelLogo";
            panelLogo.Padding = new Padding(10, 0, 10, 0);
            panelLogo.Size = new Size(250, 125);
            panelLogo.TabIndex = 0;
            // 
            // logoBTN
            // 
            logoBTN.Image = (Image)resources.GetObject("logoBTN.Image");
            logoBTN.Location = new Point(0, 0);
            logoBTN.Name = "logoBTN";
            logoBTN.Size = new Size(250, 122);
            logoBTN.SizeMode = PictureBoxSizeMode.Zoom;
            logoBTN.TabIndex = 0;
            logoBTN.TabStop = false;
            logoBTN.Click += logoBTN_Click;
            // 
            // titleBarPanel
            // 
            titleBarPanel.BackColor = Color.FromArgb(92, 75, 153);
            titleBarPanel.Controls.Add(minimizeBTN);
            titleBarPanel.Controls.Add(maximizeBTN);
            titleBarPanel.Controls.Add(closeBTN);
            titleBarPanel.Controls.Add(titleOfOpenPageLBL);
            titleBarPanel.Controls.Add(currentPageIcon);
            titleBarPanel.Dock = DockStyle.Top;
            titleBarPanel.Location = new Point(250, 0);
            titleBarPanel.Name = "titleBarPanel";
            titleBarPanel.Size = new Size(800, 86);
            titleBarPanel.TabIndex = 1;
            titleBarPanel.MouseDown += titleBarPanel_MouseDown;
            // 
            // minimizeBTN
            // 
            minimizeBTN.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            minimizeBTN.BackColor = Color.FromArgb(92, 75, 153);
            minimizeBTN.ForeColor = SystemColors.ControlText;
            minimizeBTN.IconChar = FontAwesome.Sharp.IconChar.WindowMinimize;
            minimizeBTN.IconColor = SystemColors.ControlText;
            minimizeBTN.IconFont = FontAwesome.Sharp.IconFont.Auto;
            minimizeBTN.IconSize = 40;
            minimizeBTN.Location = new Point(665, 0);
            minimizeBTN.Name = "minimizeBTN";
            minimizeBTN.Size = new Size(40, 40);
            minimizeBTN.TabIndex = 4;
            minimizeBTN.TabStop = false;
            minimizeBTN.Click += minimizeBTN_Click;
            // 
            // maximizeBTN
            // 
            maximizeBTN.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            maximizeBTN.BackColor = Color.FromArgb(92, 75, 153);
            maximizeBTN.ForeColor = SystemColors.ControlText;
            maximizeBTN.IconChar = FontAwesome.Sharp.IconChar.WindowMaximize;
            maximizeBTN.IconColor = SystemColors.ControlText;
            maximizeBTN.IconFont = FontAwesome.Sharp.IconFont.Auto;
            maximizeBTN.IconSize = 40;
            maximizeBTN.Location = new Point(711, 0);
            maximizeBTN.Name = "maximizeBTN";
            maximizeBTN.Size = new Size(40, 40);
            maximizeBTN.TabIndex = 3;
            maximizeBTN.TabStop = false;
            maximizeBTN.Click += maximizeBTN_Click;
            // 
            // closeBTN
            // 
            closeBTN.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            closeBTN.BackColor = Color.FromArgb(92, 75, 153);
            closeBTN.ForeColor = SystemColors.ControlText;
            closeBTN.IconChar = FontAwesome.Sharp.IconChar.Close;
            closeBTN.IconColor = SystemColors.ControlText;
            closeBTN.IconFont = FontAwesome.Sharp.IconFont.Auto;
            closeBTN.IconSize = 40;
            closeBTN.Location = new Point(757, 0);
            closeBTN.Name = "closeBTN";
            closeBTN.Size = new Size(40, 40);
            closeBTN.TabIndex = 2;
            closeBTN.TabStop = false;
            closeBTN.Click += closeBTN_Click;
            // 
            // titleOfOpenPageLBL
            // 
            titleOfOpenPageLBL.AutoSize = true;
            titleOfOpenPageLBL.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            titleOfOpenPageLBL.ForeColor = Color.Gainsboro;
            titleOfOpenPageLBL.Location = new Point(73, 33);
            titleOfOpenPageLBL.Name = "titleOfOpenPageLBL";
            titleOfOpenPageLBL.Size = new Size(58, 23);
            titleOfOpenPageLBL.TabIndex = 1;
            titleOfOpenPageLBL.Text = "Home";
            // 
            // currentPageIcon
            // 
            currentPageIcon.BackColor = Color.FromArgb(92, 75, 153);
            currentPageIcon.ForeColor = Color.Gainsboro;
            currentPageIcon.IconChar = FontAwesome.Sharp.IconChar.HomeLg;
            currentPageIcon.IconColor = Color.Gainsboro;
            currentPageIcon.IconFont = FontAwesome.Sharp.IconFont.Auto;
            currentPageIcon.IconSize = 40;
            currentPageIcon.Location = new Point(27, 33);
            currentPageIcon.Name = "currentPageIcon";
            currentPageIcon.Size = new Size(40, 40);
            currentPageIcon.TabIndex = 0;
            currentPageIcon.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(92, 75, 153);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(250, 86);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 10);
            panel1.TabIndex = 2;
            // 
            // secondaryFormPanel
            // 
            secondaryFormPanel.Dock = DockStyle.Fill;
            secondaryFormPanel.Location = new Point(250, 96);
            secondaryFormPanel.Name = "secondaryFormPanel";
            secondaryFormPanel.Size = new Size(800, 497);
            secondaryFormPanel.TabIndex = 3;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 219, 195);
            ClientSize = new Size(1050, 593);
            Controls.Add(secondaryFormPanel);
            Controls.Add(panel1);
            Controls.Add(titleBarPanel);
            Controls.Add(sideMenu);
            Name = "MainForm";
            Text = "MainForm";
            sideMenu.ResumeLayout(false);
            panelLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)logoBTN).EndInit();
            titleBarPanel.ResumeLayout(false);
            titleBarPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)minimizeBTN).EndInit();
            ((System.ComponentModel.ISupportInitialize)maximizeBTN).EndInit();
            ((System.ComponentModel.ISupportInitialize)closeBTN).EndInit();
            ((System.ComponentModel.ISupportInitialize)currentPageIcon).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel sideMenu;
        private FontAwesome.Sharp.IconButton bookBTN;
        private Panel panelLogo;
        private FontAwesome.Sharp.IconButton iconButton5;
        private FontAwesome.Sharp.IconButton iconButton4;
        private FontAwesome.Sharp.IconButton statisticsBTN;
        private PictureBox logoBTN;
        private Panel titleBarPanel;
        private FontAwesome.Sharp.IconPictureBox currentPageIcon;
        private Label titleOfOpenPageLBL;
        private Panel panel1;
        private Panel secondaryFormPanel;
        private FontAwesome.Sharp.IconPictureBox closeBTN;
        private FontAwesome.Sharp.IconPictureBox minimizeBTN;
        private FontAwesome.Sharp.IconPictureBox maximizeBTN;
    }
}