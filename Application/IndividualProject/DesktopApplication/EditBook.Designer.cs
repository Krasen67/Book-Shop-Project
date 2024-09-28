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
            ((System.ComponentModel.ISupportInitialize)pagesNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)quantityNUD).BeginInit();
            SuspendLayout();
            // 
            // descriptionTXT
            // 
            descriptionTXT.Location = new Point(183, 376);
            descriptionTXT.Name = "descriptionTXT";
            descriptionTXT.Size = new Size(434, 163);
            descriptionTXT.TabIndex = 43;
            descriptionTXT.Text = "";
            // 
            // pagesNUD
            // 
            pagesNUD.Location = new Point(482, 310);
            pagesNUD.Name = "pagesNUD";
            pagesNUD.Size = new Size(135, 27);
            pagesNUD.TabIndex = 42;
            // 
            // coverCBX
            // 
            coverCBX.FormattingEnabled = true;
            coverCBX.Items.AddRange(new object[] { "Hardcover", "Papercover" });
            coverCBX.Location = new Point(183, 314);
            coverCBX.Name = "coverCBX";
            coverCBX.Size = new Size(125, 28);
            coverCBX.TabIndex = 41;
            // 
            // quantityNUD
            // 
            quantityNUD.Location = new Point(482, 267);
            quantityNUD.Name = "quantityNUD";
            quantityNUD.Size = new Size(135, 27);
            quantityNUD.TabIndex = 40;
            // 
            // genreCBX
            // 
            genreCBX.FormattingEnabled = true;
            genreCBX.Items.AddRange(new object[] { "Fiction", "Mystery", "Romance", "Fantasy", "Science-Fiction", "Historical-Fiction", "Non-Fiction", "Horror", "Biography", "Self-Help" });
            genreCBX.Location = new Point(183, 264);
            genreCBX.Name = "genreCBX";
            genreCBX.Size = new Size(125, 28);
            genreCBX.TabIndex = 39;
            // 
            // availabilityCBX
            // 
            availabilityCBX.FormattingEnabled = true;
            availabilityCBX.Items.AddRange(new object[] { "In Stock", "Out of Stock" });
            availabilityCBX.Location = new Point(183, 195);
            availabilityCBX.Name = "availabilityCBX";
            availabilityCBX.Size = new Size(125, 28);
            availabilityCBX.TabIndex = 38;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(91, 376);
            label9.Name = "label9";
            label9.Size = new Size(88, 20);
            label9.TabIndex = 37;
            label9.Text = "Description:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(128, 317);
            label8.Name = "label8";
            label8.Size = new Size(50, 20);
            label8.TabIndex = 36;
            label8.Text = "Cover:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(426, 312);
            label7.Name = "label7";
            label7.Size = new Size(50, 20);
            label7.TabIndex = 35;
            label7.Text = "Pages:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(408, 272);
            label6.Name = "label6";
            label6.Size = new Size(68, 20);
            label6.TabIndex = 34;
            label6.Text = "Quantity:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(127, 267);
            label5.Name = "label5";
            label5.Size = new Size(51, 20);
            label5.TabIndex = 33;
            label5.Text = "Genre:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(426, 203);
            label4.Name = "label4";
            label4.Size = new Size(44, 20);
            label4.TabIndex = 32;
            label4.Text = "Price:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(91, 200);
            label3.Name = "label3";
            label3.Size = new Size(86, 20);
            label3.TabIndex = 31;
            label3.Text = "Availability:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(419, 135);
            label2.Name = "label2";
            label2.Size = new Size(57, 20);
            label2.TabIndex = 30;
            label2.Text = "Author:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(136, 135);
            label1.Name = "label1";
            label1.Size = new Size(41, 20);
            label1.TabIndex = 29;
            label1.Text = "Title:";
            // 
            // confirmBTN
            // 
            confirmBTN.Location = new Point(322, 578);
            confirmBTN.Name = "confirmBTN";
            confirmBTN.Size = new Size(154, 29);
            confirmBTN.TabIndex = 28;
            confirmBTN.Text = "Confirm";
            confirmBTN.UseVisualStyleBackColor = true;
            confirmBTN.Click += confirmBTN_Click;
            // 
            // priceTXT
            // 
            priceTXT.Location = new Point(482, 200);
            priceTXT.Name = "priceTXT";
            priceTXT.Size = new Size(135, 27);
            priceTXT.TabIndex = 27;
            // 
            // authorTXT
            // 
            authorTXT.Location = new Point(482, 132);
            authorTXT.Name = "authorTXT";
            authorTXT.Size = new Size(135, 27);
            authorTXT.TabIndex = 26;
            // 
            // titleTXT
            // 
            titleTXT.Location = new Point(183, 132);
            titleTXT.Name = "titleTXT";
            titleTXT.Size = new Size(125, 27);
            titleTXT.TabIndex = 25;
            // 
            // EditBook
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 657);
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
    }
}