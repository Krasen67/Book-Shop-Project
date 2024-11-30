namespace DesktopApplication
{
    partial class EditBook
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
            descriptionTXT = new RichTextBox();
            pagesNUD = new NumericUpDown();
            coverCBX = new ComboBox();
            quantityNUD = new NumericUpDown();
            genreCBX = new ComboBox();
            availabilityCBX = new ComboBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            confirmBTN = new Button();
            priceTXT = new TextBox();
            authorTXT = new TextBox();
            titleTXT = new TextBox();
            panel1 = new Panel();
            label11 = new Label();
            label10 = new Label();
            imagePicBox = new FontAwesome.Sharp.IconPictureBox();
            ((System.ComponentModel.ISupportInitialize)pagesNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)quantityNUD).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)imagePicBox).BeginInit();
            SuspendLayout();
            // 
            // descriptionTXT
            // 
            descriptionTXT.Location = new Point(141, 539);
            descriptionTXT.Name = "descriptionTXT";
            descriptionTXT.Size = new Size(434, 163);
            descriptionTXT.TabIndex = 43;
            descriptionTXT.Text = "";
            // 
            // pagesNUD
            // 
            pagesNUD.Location = new Point(428, 474);
            pagesNUD.Name = "pagesNUD";
            pagesNUD.Size = new Size(135, 27);
            pagesNUD.TabIndex = 42;
            // 
            // coverCBX
            // 
            coverCBX.FormattingEnabled = true;
            coverCBX.Items.AddRange(new object[] { "Hardcover", "Papercover" });
            coverCBX.Location = new Point(141, 473);
            coverCBX.Name = "coverCBX";
            coverCBX.Size = new Size(125, 28);
            coverCBX.TabIndex = 41;
            // 
            // quantityNUD
            // 
            quantityNUD.Location = new Point(428, 421);
            quantityNUD.Name = "quantityNUD";
            quantityNUD.Size = new Size(135, 27);
            quantityNUD.TabIndex = 40;
            // 
            // genreCBX
            // 
            genreCBX.FormattingEnabled = true;
            genreCBX.Items.AddRange(new object[] { "Fiction", "Mystery", "Romance", "Fantasy", "Science-Fiction", "Historical-Fiction", "Non-Fiction", "Horror", "Biography", "Self-Help" });
            genreCBX.Location = new Point(141, 425);
            genreCBX.Name = "genreCBX";
            genreCBX.Size = new Size(125, 28);
            genreCBX.TabIndex = 39;
            // 
            // availabilityCBX
            // 
            availabilityCBX.FormattingEnabled = true;
            availabilityCBX.Items.AddRange(new object[] { "In stock", "Out of stock" });
            availabilityCBX.Location = new Point(141, 361);
            availabilityCBX.Name = "availabilityCBX";
            availabilityCBX.Size = new Size(125, 28);
            availabilityCBX.TabIndex = 38;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label9.ForeColor = Color.FromArgb(61, 36, 108);
            label9.Location = new Point(29, 539);
            label9.Name = "label9";
            label9.Size = new Size(107, 23);
            label9.TabIndex = 37;
            label9.Text = "Description:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(61, 36, 108);
            label8.Location = new Point(73, 474);
            label8.Name = "label8";
            label8.Size = new Size(62, 23);
            label8.TabIndex = 36;
            label8.Text = "Cover:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(61, 36, 108);
            label7.Location = new Point(361, 474);
            label7.Name = "label7";
            label7.Size = new Size(61, 23);
            label7.TabIndex = 35;
            label7.Text = "Pages:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(61, 36, 108);
            label6.Location = new Point(337, 421);
            label6.Name = "label6";
            label6.Size = new Size(85, 23);
            label6.TabIndex = 34;
            label6.Text = "Quantity:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(61, 36, 108);
            label5.Location = new Point(73, 425);
            label5.Name = "label5";
            label5.Size = new Size(62, 23);
            label5.TabIndex = 33;
            label5.Text = "Genre:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(61, 36, 108);
            label4.Location = new Point(372, 363);
            label4.Name = "label4";
            label4.Size = new Size(54, 23);
            label4.TabIndex = 32;
            label4.Text = "Price:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(61, 36, 108);
            label3.Location = new Point(29, 361);
            label3.Name = "label3";
            label3.Size = new Size(106, 23);
            label3.TabIndex = 31;
            label3.Text = "Availability:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(61, 36, 108);
            label2.Location = new Point(350, 298);
            label2.Name = "label2";
            label2.Size = new Size(72, 23);
            label2.TabIndex = 30;
            label2.Text = "Author:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(61, 36, 108);
            label1.Location = new Point(84, 298);
            label1.Name = "label1";
            label1.Size = new Size(51, 23);
            label1.TabIndex = 29;
            label1.Text = "Title:";
            // 
            // confirmBTN
            // 
            confirmBTN.BackColor = Color.FromArgb(92, 75, 153);
            confirmBTN.FlatStyle = FlatStyle.Flat;
            confirmBTN.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            confirmBTN.ForeColor = SystemColors.ButtonFace;
            confirmBTN.Location = new Point(253, 727);
            confirmBTN.Name = "confirmBTN";
            confirmBTN.Size = new Size(154, 39);
            confirmBTN.TabIndex = 28;
            confirmBTN.Text = "Confirm";
            confirmBTN.UseVisualStyleBackColor = false;
            confirmBTN.Click += confirmBTN_Click;
            // 
            // priceTXT
            // 
            priceTXT.Location = new Point(428, 360);
            priceTXT.Name = "priceTXT";
            priceTXT.Size = new Size(135, 27);
            priceTXT.TabIndex = 27;
            // 
            // authorTXT
            // 
            authorTXT.Location = new Point(428, 298);
            authorTXT.Name = "authorTXT";
            authorTXT.Size = new Size(135, 27);
            authorTXT.TabIndex = 26;
            // 
            // titleTXT
            // 
            titleTXT.Location = new Point(141, 295);
            titleTXT.Name = "titleTXT";
            titleTXT.Size = new Size(125, 27);
            titleTXT.TabIndex = 25;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(92, 75, 153);
            panel1.Controls.Add(label11);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(643, 101);
            panel1.TabIndex = 48;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label11.ForeColor = Color.White;
            label11.Location = new Point(247, 28);
            label11.Name = "label11";
            label11.Size = new Size(143, 38);
            label11.TabIndex = 0;
            label11.Text = "Edit book";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label10.ForeColor = Color.FromArgb(61, 36, 108);
            label10.Location = new Point(196, 191);
            label10.Name = "label10";
            label10.Size = new Size(65, 23);
            label10.TabIndex = 49;
            label10.Text = "Image:";
            // 
            // imagePicBox
            // 
            imagePicBox.BackColor = Color.FromArgb(92, 75, 153);
            imagePicBox.ForeColor = SystemColors.ControlText;
            imagePicBox.IconChar = FontAwesome.Sharp.IconChar.None;
            imagePicBox.IconColor = SystemColors.ControlText;
            imagePicBox.IconFont = FontAwesome.Sharp.IconFont.Auto;
            imagePicBox.IconSize = 135;
            imagePicBox.Location = new Point(267, 140);
            imagePicBox.Name = "imagePicBox";
            imagePicBox.Size = new Size(159, 135);
            imagePicBox.SizeMode = PictureBoxSizeMode.Zoom;
            imagePicBox.TabIndex = 50;
            imagePicBox.TabStop = false;
            imagePicBox.Click += imagePicBox_Click;
            // 
            // EditBook
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 219, 195);
            ClientSize = new Size(643, 779);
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
            Name = "EditBook";
            Text = "EditBook";
            Load += EditBook_Load;
            ((System.ComponentModel.ISupportInitialize)pagesNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)quantityNUD).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)imagePicBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox descriptionTXT;
        private NumericUpDown pagesNUD;
        private ComboBox coverCBX;
        private NumericUpDown quantityNUD;
        private ComboBox genreCBX;
        private ComboBox availabilityCBX;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button confirmBTN;
        private TextBox priceTXT;
        private TextBox authorTXT;
        private TextBox titleTXT;
        private Panel panel1;
        private Label label11;
        private Label label10;
        private FontAwesome.Sharp.IconPictureBox imagePicBox;
    }
}