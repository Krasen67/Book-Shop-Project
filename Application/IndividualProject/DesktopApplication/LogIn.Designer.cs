namespace DesktopApplication
{
    partial class LogIn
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
            label2 = new Label();
            loginBTN = new Button();
            label1 = new Label();
            passwordTXT = new TextBox();
            usernameTXT = new TextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(124, 129, 173);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(loginBTN);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(passwordTXT);
            panel1.Controls.Add(usernameTXT);
            panel1.Location = new Point(119, 77);
            panel1.Name = "panel1";
            panel1.Size = new Size(577, 284);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.ForeColor = Color.FromArgb(61, 36, 108);
            label2.Location = new Point(120, 160);
            label2.Name = "label2";
            label2.Size = new Size(106, 28);
            label2.TabIndex = 4;
            label2.Text = "Password:";
            // 
            // loginBTN
            // 
            loginBTN.BackColor = Color.FromArgb(92, 75, 153);
            loginBTN.FlatStyle = FlatStyle.Flat;
            loginBTN.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            loginBTN.ForeColor = Color.Snow;
            loginBTN.Location = new Point(215, 230);
            loginBTN.Name = "loginBTN";
            loginBTN.Size = new Size(158, 34);
            loginBTN.TabIndex = 3;
            loginBTN.Text = "Log in";
            loginBTN.UseVisualStyleBackColor = false;
            loginBTN.Click += loginBTN_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.FromArgb(61, 36, 108);
            label1.Location = new Point(115, 79);
            label1.Name = "label1";
            label1.Size = new Size(111, 28);
            label1.TabIndex = 2;
            label1.Text = "Username:";
            // 
            // passwordTXT
            // 
            passwordTXT.Location = new Point(232, 161);
            passwordTXT.Name = "passwordTXT";
            passwordTXT.Size = new Size(125, 27);
            passwordTXT.TabIndex = 1;
            passwordTXT.Text = "123";
            passwordTXT.UseSystemPasswordChar = true;
            // 
            // usernameTXT
            // 
            usernameTXT.Location = new Point(232, 83);
            usernameTXT.MaximumSize = new Size(200, 200);
            usernameTXT.Name = "usernameTXT";
            usernameTXT.Size = new Size(125, 27);
            usernameTXT.TabIndex = 0;
            usernameTXT.Text = "Krasen";
            // 
            // LogIn
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(46, 67, 116);
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "LogIn";
            Text = "LogIn";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label2;
        private Button loginBTN;
        private Label label1;
        private TextBox passwordTXT;
        private TextBox usernameTXT;
    }
}