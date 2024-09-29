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
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(212, 101);
            label1.Name = "label1";
            label1.Size = new Size(296, 20);
            label1.TabIndex = 0;
            label1.Text = "Do you want to add a book or audio book?";
            // 
            // addBookBTN
            // 
            addBookBTN.Location = new Point(145, 216);
            addBookBTN.Name = "addBookBTN";
            addBookBTN.Size = new Size(94, 29);
            addBookBTN.TabIndex = 1;
            addBookBTN.Text = "Add book";
            addBookBTN.UseVisualStyleBackColor = true;
            addBookBTN.Click += addBookBTN_Click;
            // 
            // addAudioBookBTN
            // 
            addAudioBookBTN.Location = new Point(434, 216);
            addAudioBookBTN.Name = "addAudioBookBTN";
            addAudioBookBTN.Size = new Size(149, 29);
            addAudioBookBTN.TabIndex = 2;
            addAudioBookBTN.Text = "Add audio book";
            addAudioBookBTN.UseVisualStyleBackColor = true;
            addAudioBookBTN.Click += addAudioBookBTN_Click;
            // 
            // AddProduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(732, 393);
            Controls.Add(addAudioBookBTN);
            Controls.Add(addBookBTN);
            Controls.Add(label1);
            Name = "AddProduct";
            Text = "AddProduct";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button addBookBTN;
        private Button addAudioBookBTN;
    }
}