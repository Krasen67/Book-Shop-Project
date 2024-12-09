namespace DesktopApplication
{
    partial class UserInfo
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
            panel1 = new Panel();
            label11 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            roleTXT = new TextBox();
            emailTXT = new TextBox();
            usernameTXT = new TextBox();
            addressTXT = new TextBox();
            confirmBTN = new Button();
            removeBTN = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(92, 75, 153);
            panel1.Controls.Add(label11);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(647, 101);
            panel1.TabIndex = 49;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label11.ForeColor = Color.White;
            label11.Location = new Point(223, 28);
            label11.Name = "label11";
            label11.Size = new Size(241, 38);
            label11.TabIndex = 0;
            label11.Text = "User information";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(61, 36, 108);
            label4.Location = new Point(373, 244);
            label4.Name = "label4";
            label4.Size = new Size(50, 23);
            label4.TabIndex = 56;
            label4.Text = "Role:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(61, 36, 108);
            label3.Location = new Point(57, 244);
            label3.Name = "label3";
            label3.Size = new Size(79, 23);
            label3.TabIndex = 55;
            label3.Text = "Address:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(61, 36, 108);
            label2.Location = new Point(364, 180);
            label2.Name = "label2";
            label2.Size = new Size(59, 23);
            label2.TabIndex = 54;
            label2.Text = "Email:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(61, 36, 108);
            label1.Location = new Point(42, 176);
            label1.Name = "label1";
            label1.Size = new Size(94, 23);
            label1.TabIndex = 53;
            label1.Text = "Username:";
            // 
            // roleTXT
            // 
            roleTXT.Location = new Point(429, 241);
            roleTXT.Name = "roleTXT";
            roleTXT.Size = new Size(135, 27);
            roleTXT.TabIndex = 52;
            // 
            // emailTXT
            // 
            emailTXT.Location = new Point(429, 179);
            emailTXT.Name = "emailTXT";
            emailTXT.Size = new Size(135, 27);
            emailTXT.TabIndex = 51;
            // 
            // usernameTXT
            // 
            usernameTXT.Location = new Point(142, 176);
            usernameTXT.Name = "usernameTXT";
            usernameTXT.Size = new Size(125, 27);
            usernameTXT.TabIndex = 50;
            // 
            // addressTXT
            // 
            addressTXT.Location = new Point(142, 240);
            addressTXT.Name = "addressTXT";
            addressTXT.Size = new Size(125, 27);
            addressTXT.TabIndex = 57;
            // 
            // confirmBTN
            // 
            confirmBTN.BackColor = Color.FromArgb(92, 75, 153);
            confirmBTN.FlatStyle = FlatStyle.Flat;
            confirmBTN.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            confirmBTN.ForeColor = SystemColors.ButtonFace;
            confirmBTN.Location = new Point(129, 358);
            confirmBTN.Name = "confirmBTN";
            confirmBTN.Size = new Size(154, 39);
            confirmBTN.TabIndex = 60;
            confirmBTN.Text = "Confirm";
            confirmBTN.UseVisualStyleBackColor = false;
            confirmBTN.Click += confirmBTN_Click;
            // 
            // removeBTN
            // 
            removeBTN.BackColor = Color.FromArgb(192, 0, 0);
            removeBTN.FlatStyle = FlatStyle.Flat;
            removeBTN.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            removeBTN.ForeColor = SystemColors.ButtonFace;
            removeBTN.Location = new Point(419, 358);
            removeBTN.Name = "removeBTN";
            removeBTN.Size = new Size(154, 39);
            removeBTN.TabIndex = 61;
            removeBTN.Text = "Remove User";
            removeBTN.UseVisualStyleBackColor = false;
            removeBTN.Click += removeBTN_Click;
            // 
            // UserInfo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 219, 195);
            ClientSize = new Size(647, 455);
            Controls.Add(removeBTN);
            Controls.Add(confirmBTN);
            Controls.Add(addressTXT);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(roleTXT);
            Controls.Add(emailTXT);
            Controls.Add(usernameTXT);
            Controls.Add(panel1);
            Name = "UserInfo";
            Text = "UserInfo";
            Load += UserInfo_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label11;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox roleTXT;
        private TextBox emailTXT;
        private TextBox usernameTXT;
        private TextBox addressTXT;
        private Button confirmBTN;
        private Button removeBTN;
    }
}