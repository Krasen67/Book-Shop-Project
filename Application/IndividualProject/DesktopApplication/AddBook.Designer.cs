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
            ((System.ComponentModel.ISupportInitialize)quantityNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pagesNUD).BeginInit();
            SuspendLayout();
            // 
            // titleTXT
            // 
            titleTXT.Location = new Point(151, 99);
            titleTXT.Name = "titleTXT";
            titleTXT.Size = new Size(125, 27);
            titleTXT.TabIndex = 0;
            // 
            // authorTXT
            // 
            authorTXT.Location = new Point(450, 99);
            authorTXT.Name = "authorTXT";
            authorTXT.Size = new Size(135, 27);
            authorTXT.TabIndex = 1;
            // 
            // priceTXT
            // 
            priceTXT.Location = new Point(450, 167);
            priceTXT.Name = "priceTXT";
            priceTXT.Size = new Size(135, 27);
            priceTXT.TabIndex = 3;
            // 
            // confirmBTN
            // 
            confirmBTN.Location = new Point(290, 545);
            confirmBTN.Name = "confirmBTN";
            confirmBTN.Size = new Size(154, 29);
            confirmBTN.TabIndex = 9;
            confirmBTN.Text = "Confirm";
            confirmBTN.UseVisualStyleBackColor = true;
            confirmBTN.Click += confirmBTN_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(104, 102);
            label1.Name = "label1";
            label1.Size = new Size(41, 20);
            label1.TabIndex = 10;
            label1.Text = "Title:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(387, 102);
            label2.Name = "label2";
            label2.Size = new Size(57, 20);
            label2.TabIndex = 11;
            label2.Text = "Author:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(59, 167);
            label3.Name = "label3";
            label3.Size = new Size(86, 20);
            label3.TabIndex = 12;
            label3.Text = "Availability:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(394, 170);
            label4.Name = "label4";
            label4.Size = new Size(44, 20);
            label4.TabIndex = 13;
            label4.Text = "Price:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(95, 234);
            label5.Name = "label5";
            label5.Size = new Size(51, 20);
            label5.TabIndex = 14;
            label5.Text = "Genre:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(376, 239);
            label6.Name = "label6";
            label6.Size = new Size(68, 20);
            label6.TabIndex = 15;
            label6.Text = "Quantity:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(394, 279);
            label7.Name = "label7";
            label7.Size = new Size(50, 20);
            label7.TabIndex = 16;
            label7.Text = "Pages:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(96, 284);
            label8.Name = "label8";
            label8.Size = new Size(50, 20);
            label8.TabIndex = 17;
            label8.Text = "Cover:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(59, 343);
            label9.Name = "label9";
            label9.Size = new Size(88, 20);
            label9.TabIndex = 18;
            label9.Text = "Description:";
            // 
            // availabilityCBX
            // 
            availabilityCBX.FormattingEnabled = true;
            availabilityCBX.Items.AddRange(new object[] { "In Stock", "Out of Stock" });
            availabilityCBX.Location = new Point(151, 162);
            availabilityCBX.Name = "availabilityCBX";
            availabilityCBX.Size = new Size(125, 28);
            availabilityCBX.TabIndex = 19;
            // 
            // genreCBX
            // 
            genreCBX.FormattingEnabled = true;
            genreCBX.Items.AddRange(new object[] { "Fiction", "Mystery", "Romance", "Fantasy", "Science-Fiction", "Historical-Fiction", "Non-Fiction", "Horror", "Biography", "Self-Help" });
            genreCBX.Location = new Point(151, 231);
            genreCBX.Name = "genreCBX";
            genreCBX.Size = new Size(125, 28);
            genreCBX.TabIndex = 20;
            // 
            // quantityNUD
            // 
            quantityNUD.Location = new Point(450, 234);
            quantityNUD.Name = "quantityNUD";
            quantityNUD.Size = new Size(135, 27);
            quantityNUD.TabIndex = 21;
            // 
            // coverCBX
            // 
            coverCBX.FormattingEnabled = true;
            coverCBX.Items.AddRange(new object[] { "Hardcover", "Papercover" });
            coverCBX.Location = new Point(151, 281);
            coverCBX.Name = "coverCBX";
            coverCBX.Size = new Size(125, 28);
            coverCBX.TabIndex = 22;
            // 
            // pagesNUD
            // 
            pagesNUD.Location = new Point(450, 277);
            pagesNUD.Name = "pagesNUD";
            pagesNUD.Size = new Size(135, 27);
            pagesNUD.TabIndex = 23;
            // 
            // descriptionTXT
            // 
            descriptionTXT.Location = new Point(151, 343);
            descriptionTXT.Name = "descriptionTXT";
            descriptionTXT.Size = new Size(434, 163);
            descriptionTXT.TabIndex = 24;
            descriptionTXT.Text = "";
            // 
            // AddBook
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 634);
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
            Load += AddBook_Load;
            ((System.ComponentModel.ISupportInitialize)quantityNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)pagesNUD).EndInit();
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
    }
}