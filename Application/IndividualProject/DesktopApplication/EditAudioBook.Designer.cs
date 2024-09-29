namespace DesktopApplication
{
    partial class EditAudioBook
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
            label10 = new Label();
            minutesNUD = new NumericUpDown();
            narratorTXT = new TextBox();
            descriptionTXT = new RichTextBox();
            hoursNUD = new NumericUpDown();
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
            ((System.ComponentModel.ISupportInitialize)minutesNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)hoursNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)quantityNUD).BeginInit();
            SuspendLayout();
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(530, 333);
            label10.Name = "label10";
            label10.Size = new Size(12, 20);
            label10.TabIndex = 67;
            label10.Text = ":";
            // 
            // minutesNUD
            // 
            minutesNUD.Location = new Point(548, 331);
            minutesNUD.Name = "minutesNUD";
            minutesNUD.Size = new Size(50, 27);
            minutesNUD.TabIndex = 66;
            // 
            // narratorTXT
            // 
            narratorTXT.Location = new Point(175, 338);
            narratorTXT.Name = "narratorTXT";
            narratorTXT.Size = new Size(125, 27);
            narratorTXT.TabIndex = 65;
            // 
            // descriptionTXT
            // 
            descriptionTXT.Location = new Point(175, 397);
            descriptionTXT.Name = "descriptionTXT";
            descriptionTXT.Size = new Size(434, 163);
            descriptionTXT.TabIndex = 64;
            descriptionTXT.Text = "";
            // 
            // hoursNUD
            // 
            hoursNUD.Location = new Point(474, 331);
            hoursNUD.Name = "hoursNUD";
            hoursNUD.Size = new Size(50, 27);
            hoursNUD.TabIndex = 63;
            // 
            // quantityNUD
            // 
            quantityNUD.Location = new Point(474, 288);
            quantityNUD.Name = "quantityNUD";
            quantityNUD.Size = new Size(135, 27);
            quantityNUD.TabIndex = 62;
            // 
            // genreCBX
            // 
            genreCBX.FormattingEnabled = true;
            genreCBX.Items.AddRange(new object[] { "Fiction", "Mystery", "Romance", "Fantasy", "Science-Fiction", "Historical-Fiction", "Non-Fiction", "Horror", "Biography", "Self-Help" });
            genreCBX.Location = new Point(175, 285);
            genreCBX.Name = "genreCBX";
            genreCBX.Size = new Size(125, 28);
            genreCBX.TabIndex = 61;
            // 
            // availabilityCBX
            // 
            availabilityCBX.FormattingEnabled = true;
            availabilityCBX.Items.AddRange(new object[] { "In Stock", "Out of Stock" });
            availabilityCBX.Location = new Point(175, 216);
            availabilityCBX.Name = "availabilityCBX";
            availabilityCBX.Size = new Size(125, 28);
            availabilityCBX.TabIndex = 60;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(83, 397);
            label9.Name = "label9";
            label9.Size = new Size(88, 20);
            label9.TabIndex = 59;
            label9.Text = "Description:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(101, 338);
            label8.Name = "label8";
            label8.Size = new Size(68, 20);
            label8.TabIndex = 58;
            label8.Text = "Narrator:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(398, 333);
            label7.Name = "label7";
            label7.Size = new Size(70, 20);
            label7.TabIndex = 57;
            label7.Text = "Duration:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(400, 293);
            label6.Name = "label6";
            label6.Size = new Size(68, 20);
            label6.TabIndex = 56;
            label6.Text = "Quantity:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(119, 288);
            label5.Name = "label5";
            label5.Size = new Size(51, 20);
            label5.TabIndex = 55;
            label5.Text = "Genre:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(418, 224);
            label4.Name = "label4";
            label4.Size = new Size(44, 20);
            label4.TabIndex = 54;
            label4.Text = "Price:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(83, 221);
            label3.Name = "label3";
            label3.Size = new Size(86, 20);
            label3.TabIndex = 53;
            label3.Text = "Availability:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(411, 156);
            label2.Name = "label2";
            label2.Size = new Size(57, 20);
            label2.TabIndex = 52;
            label2.Text = "Author:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(128, 156);
            label1.Name = "label1";
            label1.Size = new Size(41, 20);
            label1.TabIndex = 51;
            label1.Text = "Title:";
            // 
            // confirmBTN
            // 
            confirmBTN.Location = new Point(314, 599);
            confirmBTN.Name = "confirmBTN";
            confirmBTN.Size = new Size(154, 29);
            confirmBTN.TabIndex = 50;
            confirmBTN.Text = "Confirm";
            confirmBTN.UseVisualStyleBackColor = true;
            confirmBTN.Click += confirmBTN_Click;
            // 
            // priceTXT
            // 
            priceTXT.Location = new Point(474, 221);
            priceTXT.Name = "priceTXT";
            priceTXT.Size = new Size(135, 27);
            priceTXT.TabIndex = 49;
            // 
            // authorTXT
            // 
            authorTXT.Location = new Point(474, 153);
            authorTXT.Name = "authorTXT";
            authorTXT.Size = new Size(135, 27);
            authorTXT.TabIndex = 48;
            // 
            // titleTXT
            // 
            titleTXT.Location = new Point(175, 153);
            titleTXT.Name = "titleTXT";
            titleTXT.Size = new Size(125, 27);
            titleTXT.TabIndex = 47;
            // 
            // EditAudioBook
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 666);
            Controls.Add(label10);
            Controls.Add(minutesNUD);
            Controls.Add(narratorTXT);
            Controls.Add(descriptionTXT);
            Controls.Add(hoursNUD);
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
            Name = "EditAudioBook";
            Text = "EditAudioBook";
            Load += EditAudioBook_Load;
            ((System.ComponentModel.ISupportInitialize)minutesNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)hoursNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)quantityNUD).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label10;
        private NumericUpDown minutesNUD;
        private TextBox narratorTXT;
        private RichTextBox descriptionTXT;
        private NumericUpDown hoursNUD;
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