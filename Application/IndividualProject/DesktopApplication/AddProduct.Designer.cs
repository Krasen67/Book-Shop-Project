namespace DesktopApplication
{
    partial class AddProduct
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
            label1 = new Label();
            addBookBTN = new Button();
            addAudioBookBTN = new Button();
            panel1 = new Panel();
            label11 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.FromArgb(61, 36, 108);
            label1.Location = new Point(87, 127);
            label1.Name = "label1";
            label1.Size = new Size(581, 38);
            label1.TabIndex = 0;
            label1.Text = "Do you want to add a book or audio book?";
            // 
            // addBookBTN
            // 
            addBookBTN.BackColor = Color.FromArgb(92, 75, 153);
            addBookBTN.FlatStyle = FlatStyle.Flat;
            addBookBTN.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            addBookBTN.ForeColor = SystemColors.ButtonFace;
            addBookBTN.Location = new Point(147, 269);
            addBookBTN.Name = "addBookBTN";
            addBookBTN.Size = new Size(133, 46);
            addBookBTN.TabIndex = 1;
            addBookBTN.Text = "Add book";
            addBookBTN.UseVisualStyleBackColor = false;
            addBookBTN.Click += addBookBTN_Click;
            // 
            // addAudioBookBTN
            // 
            addAudioBookBTN.BackColor = Color.FromArgb(92, 75, 153);
            addAudioBookBTN.FlatStyle = FlatStyle.Flat;
            addAudioBookBTN.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            addAudioBookBTN.ForeColor = SystemColors.ButtonFace;
            addAudioBookBTN.Location = new Point(443, 269);
            addAudioBookBTN.Name = "addAudioBookBTN";
            addAudioBookBTN.Size = new Size(178, 46);
            addAudioBookBTN.TabIndex = 2;
            addAudioBookBTN.Text = "Add audio book";
            addAudioBookBTN.UseVisualStyleBackColor = false;
            addAudioBookBTN.Click += addAudioBookBTN_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(92, 75, 153);
            panel1.Controls.Add(label11);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(732, 101);
            panel1.TabIndex = 48;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label11.ForeColor = Color.White;
            label11.Location = new Point(276, 25);
            label11.Name = "label11";
            label11.Size = new Size(182, 38);
            label11.TabIndex = 0;
            label11.Text = "Add product";
            // 
            // AddProduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 219, 195);
            ClientSize = new Size(732, 393);
            Controls.Add(panel1);
            Controls.Add(addAudioBookBTN);
            Controls.Add(addBookBTN);
            Controls.Add(label1);
            Name = "AddProduct";
            Text = "AddProduct";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button addBookBTN;
        private Button addAudioBookBTN;
        private Panel panel1;
        private Label label11;
    }
}