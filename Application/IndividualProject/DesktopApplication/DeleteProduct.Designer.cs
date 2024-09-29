namespace DesktopApplication
{
    partial class DeleteProduct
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
            deleteBTN = new Button();
            cancelBTN = new Button();
            SuspendLayout();
            // 
            // deleteBTN
            // 
            deleteBTN.Location = new Point(165, 269);
            deleteBTN.Name = "deleteBTN";
            deleteBTN.Size = new Size(154, 50);
            deleteBTN.TabIndex = 0;
            deleteBTN.Text = "Delete";
            deleteBTN.UseVisualStyleBackColor = true;
            deleteBTN.Click += deleteBTN_Click;
            // 
            // cancelBTN
            // 
            cancelBTN.Location = new Point(426, 269);
            cancelBTN.Name = "cancelBTN";
            cancelBTN.Size = new Size(154, 50);
            cancelBTN.TabIndex = 1;
            cancelBTN.Text = "Cancel";
            cancelBTN.UseVisualStyleBackColor = true;
            cancelBTN.Click += cancelBTN_Click;
            // 
            // DeleteProduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cancelBTN);
            Controls.Add(deleteBTN);
            Name = "DeleteProduct";
            Text = "DeleteProduct";
            ResumeLayout(false);
        }

        #endregion

        private Button deleteBTN;
        private Button cancelBTN;
    }
}