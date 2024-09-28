namespace DesktopApplication
{
    partial class AddAudioBook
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
            hoursNUD = new NumericUpDown();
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
            textBox1 = new TextBox();
            minutesNUD = new NumericUpDown();
            label10 = new Label();
            titleTXT = new TextBox();
            ((System.ComponentModel.ISupportInitialize)hoursNUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)minutesNUD).BeginInit();
            SuspendLayout();
            // 
            // descriptionTXT
            // 
            descriptionTXT.Location = new Point(184, 304);
            descriptionTXT.Name = "descriptionTXT";
            descriptionTXT.Size = new Size(434, 163);
            descriptionTXT.TabIndex = 43;
            descriptionTXT.Text = "";
            // 
            // hoursNUD
            // 
            hoursNUD.Location = new Point(483, 238);
            hoursNUD.Name = "hoursNUD";
            hoursNUD.Size = new Size(48, 27);
            hoursNUD.TabIndex = 42;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(92, 304);
            label9.Name = "label9";
            label9.Size = new Size(88, 20);
            label9.TabIndex = 37;
            label9.Text = "Description:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(111, 245);
            label8.Name = "label8";
            label8.Size = new Size(68, 20);
            label8.TabIndex = 36;
            label8.Text = "Narrator:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(407, 240);
            label7.Name = "label7";
            label7.Size = new Size(70, 20);
            label7.TabIndex = 35;
            label7.Text = "Duration:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(409, 200);
            label6.Name = "label6";
            label6.Size = new Size(68, 20);
            label6.TabIndex = 34;
            label6.Text = "Quantity:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(128, 195);
            label5.Name = "label5";
            label5.Size = new Size(51, 20);
            label5.TabIndex = 33;
            label5.Text = "Genre:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(427, 131);
            label4.Name = "label4";
            label4.Size = new Size(44, 20);
            label4.TabIndex = 32;
            label4.Text = "Price:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(92, 128);
            label3.Name = "label3";
            label3.Size = new Size(86, 20);
            label3.TabIndex = 31;
            label3.Text = "Availability:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(420, 63);
            label2.Name = "label2";
            label2.Size = new Size(57, 20);
            label2.TabIndex = 30;
            label2.Text = "Author:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(137, 63);
            label1.Name = "label1";
            label1.Size = new Size(41, 20);
            label1.TabIndex = 29;
            label1.Text = "Title:";
            // 
            // confirmBTN
            // 
            confirmBTN.Location = new Point(323, 506);
            confirmBTN.Name = "confirmBTN";
            confirmBTN.Size = new Size(154, 29);
            confirmBTN.TabIndex = 28;
            confirmBTN.Text = "Confirm";
            confirmBTN.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(185, 242);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(124, 27);
            textBox1.TabIndex = 44;
            // 
            // minutesNUD
            // 
            minutesNUD.Location = new Point(555, 240);
            minutesNUD.Name = "minutesNUD";
            minutesNUD.Size = new Size(48, 27);
            minutesNUD.TabIndex = 45;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(537, 242);
            label10.Name = "label10";
            label10.Size = new Size(12, 20);
            label10.TabIndex = 46;
            label10.Text = ":";
            // 
            // titleTXT
            // 
            titleTXT.Location = new Point(184, 60);
            titleTXT.Name = "titleTXT";
            titleTXT.Size = new Size(125, 27);
            titleTXT.TabIndex = 47;
            // 
            // AddAudioBook
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 677);
            Controls.Add(titleTXT);
            Controls.Add(label10);
            Controls.Add(minutesNUD);
            Controls.Add(textBox1);
            Controls.Add(descriptionTXT);
            Controls.Add(hoursNUD);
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
            Name = "AddAudioBook";
            Text = "AddAudioBook";
            ((System.ComponentModel.ISupportInitialize)hoursNUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)minutesNUD).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox descriptionTXT;
        private NumericUpDown hoursNUD;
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
        private TextBox textBox1;
        private DateTimePicker dateTimePicker1;
        private NumericUpDown minutesNUD;
        private Label label10;
        private TextBox titleTXT;
    }
}