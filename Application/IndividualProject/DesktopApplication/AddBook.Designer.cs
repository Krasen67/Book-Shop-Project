namespace DesktopApplication
{
    partial class AddBook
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
            titleTXT = new TextBox();
            authorTXT = new TextBox();
            priceTXT = new TextBox();
            confirmBTN = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            availabilityCBX = new ComboBox();
            genreCBX = new ComboBox();
            quantityNUD = new NumericUpDown();
            coverCBX = new ComboBox();
            pagesNUD = new NumericUpDown();
            descriptionTXT = new RichTextBox();
            panel1 = new Panel();
            label11 = new Label();
            label10 = new Label();
            imagePicBox = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)quantityNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pagesNUD).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)imagePicBox).BeginInit();
            SuspendLayout();
            // 
            // titleTXT
            // 
            titleTXT.Location = new Point(139, 274);
            titleTXT.Name = "titleTXT";
            titleTXT.Size = new Size(125, 27);
            titleTXT.TabIndex = 0;
            // 
            // authorTXT
            // 
            authorTXT.Location = new Point(438, 274);
            authorTXT.Name = "authorTXT";
            authorTXT.Size = new Size(135, 27);
            authorTXT.TabIndex = 1;
            // 
            // priceTXT
            // 
            priceTXT.Location = new Point(438, 326);
            priceTXT.Name = "priceTXT";
            priceTXT.Size = new Size(135, 27);
            priceTXT.TabIndex = 3;
            // 
            // confirmBTN
            // 
            confirmBTN.BackColor = Color.FromArgb(92, 75, 153);
            confirmBTN.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            confirmBTN.ForeColor = SystemColors.ButtonFace;
            confirmBTN.Location = new Point(261, 675);
            confirmBTN.Name = "confirmBTN";
            confirmBTN.Size = new Size(171, 41);
            confirmBTN.TabIndex = 9;
            confirmBTN.Text = "Confirm";
            confirmBTN.UseVisualStyleBackColor = false;
            confirmBTN.Click += confirmBTN_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(61, 36, 108);
            label1.Location = new Point(82, 278);
            label1.Name = "label1";
            label1.Size = new Size(51, 23);
            label1.TabIndex = 10;
            label1.Text = "Title:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(61, 36, 108);
            label2.Location = new Point(360, 278);
            label2.Name = "label2";
            label2.Size = new Size(72, 23);
            label2.TabIndex = 11;
            label2.Text = "Author:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(61, 36, 108);
            label3.Location = new Point(27, 330);
            label3.Name = "label3";
            label3.Size = new Size(106, 23);
            label3.TabIndex = 12;
            label3.Text = "Availability:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(61, 36, 108);
            label4.Location = new Point(378, 327);
            label4.Name = "label4";
            label4.Size = new Size(54, 23);
            label4.TabIndex = 13;
            label4.Text = "Price:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(61, 36, 108);
            label5.Location = new Point(71, 382);
            label5.Name = "label5";
            label5.Size = new Size(62, 23);
            label5.TabIndex = 14;
            label5.Text = "Genre:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(61, 36, 108);
            label6.Location = new Point(347, 378);
            label6.Name = "label6";
            label6.Size = new Size(85, 23);
            label6.TabIndex = 15;
            label6.Text = "Quantity:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(61, 36, 108);
            label7.Location = new Point(371, 430);
            label7.Name = "label7";
            label7.Size = new Size(61, 23);
            label7.TabIndex = 16;
            label7.Text = "Pages:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(61, 36, 108);
            label8.Location = new Point(71, 430);
            label8.Name = "label8";
            label8.Size = new Size(62, 23);
            label8.TabIndex = 17;
            label8.Text = "Cover:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label9.ForeColor = Color.FromArgb(61, 36, 108);
            label9.Location = new Point(27, 489);
            label9.Name = "label9";
            label9.Size = new Size(107, 23);
            label9.TabIndex = 18;
            label9.Text = "Description:";
            // 
            // availabilityCBX
            // 
            availabilityCBX.FormattingEnabled = true;
            availabilityCBX.Items.AddRange(new object[] { "In stock", "Out of stock" });
            availabilityCBX.Location = new Point(139, 326);
            availabilityCBX.Name = "availabilityCBX";
            availabilityCBX.Size = new Size(125, 28);
            availabilityCBX.TabIndex = 19;
            // 
            // genreCBX
            // 
            genreCBX.FormattingEnabled = true;
            genreCBX.Items.AddRange(new object[] { "Mystery", "Romance", "Fantasy", "Horror", "Biography", "Adventure" });
            genreCBX.Location = new Point(139, 377);
            genreCBX.Name = "genreCBX";
            genreCBX.Size = new Size(125, 28);
            genreCBX.TabIndex = 20;
            // 
            // quantityNUD
            // 
            quantityNUD.Location = new Point(438, 376);
            quantityNUD.Name = "quantityNUD";
            quantityNUD.Size = new Size(135, 27);
            quantityNUD.TabIndex = 21;
            // 
            // coverCBX
            // 
            coverCBX.FormattingEnabled = true;
            coverCBX.Items.AddRange(new object[] { "Hardcover", "Papercover" });
            coverCBX.Location = new Point(139, 427);
            coverCBX.Name = "coverCBX";
            coverCBX.Size = new Size(125, 28);
            coverCBX.TabIndex = 22;
            // 
            // pagesNUD
            // 
            pagesNUD.Location = new Point(438, 430);
            pagesNUD.Name = "pagesNUD";
            pagesNUD.Size = new Size(135, 27);
            pagesNUD.TabIndex = 23;
            // 
            // descriptionTXT
            // 
            descriptionTXT.Location = new Point(139, 489);
            descriptionTXT.Name = "descriptionTXT";
            descriptionTXT.Size = new Size(434, 163);
            descriptionTXT.TabIndex = 24;
            descriptionTXT.Text = "";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(92, 75, 153);
            panel1.Controls.Add(label11);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(654, 101);
            panel1.TabIndex = 48;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label11.ForeColor = Color.White;
            label11.Location = new Point(248, 29);
            label11.Name = "label11";
            label11.Size = new Size(146, 38);
            label11.TabIndex = 0;
            label11.Text = "Add book";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label10.ForeColor = Color.FromArgb(61, 36, 108);
            label10.Location = new Point(199, 181);
            label10.Name = "label10";
            label10.Size = new Size(65, 23);
            label10.TabIndex = 49;
            label10.Text = "Image:";
            // 
            // imagePicBox
            // 
            imagePicBox.BackColor = Color.FromArgb(92, 75, 153);
            imagePicBox.Location = new Point(280, 139);
            imagePicBox.Name = "imagePicBox";
            imagePicBox.Size = new Size(152, 109);
            imagePicBox.SizeMode = PictureBoxSizeMode.Zoom;
            imagePicBox.TabIndex = 50;
            imagePicBox.TabStop = false;
            imagePicBox.Click += imagePicBox_Click;
            // 
            // AddBook
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 219, 195);
            ClientSize = new Size(654, 743);
            Controls.Add(imagePicBox);
            Controls.Add(label10);
            Controls.Add(panel1);
            Controls.Add(descriptionTXT);
            Controls.Add(pagesNUD);
            Controls.Add(coverCBX);
            Controls.Add(quantityNUD);
            Controls.Add(genreCBX);
            Controls.Add(availabilityCBX);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(confirmBTN);
            Controls.Add(priceTXT);
            Controls.Add(authorTXT);
            Controls.Add(titleTXT);
            Name = "AddBook";
            Text = "AddBook";
            ((System.ComponentModel.ISupportInitialize)quantityNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)pagesNUD).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)imagePicBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox titleTXT;
        private TextBox authorTXT;
        private TextBox priceTXT;
        private Button confirmBTN;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private ComboBox availabilityCBX;
        private ComboBox genreCBX;
        private NumericUpDown quantityNUD;
        private ComboBox coverCBX;
        private NumericUpDown pagesNUD;
        private RichTextBox descriptionTXT;
        private Panel panel1;
        private Label label11;
        private Label label10;
        private PictureBox imagePicBox;
    }
}