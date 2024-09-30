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
            panel1 = new Panel();
            label11 = new Label();
            label1 = new Label();
            label2 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // deleteBTN
            // 
            deleteBTN.BackColor = Color.FromArgb(92, 75, 153);
            deleteBTN.FlatStyle = FlatStyle.Flat;
            deleteBTN.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            deleteBTN.ForeColor = SystemColors.ButtonFace;
            deleteBTN.Location = new Point(107, 260);
            deleteBTN.Name = "deleteBTN";
            deleteBTN.Size = new Size(154, 50);
            deleteBTN.TabIndex = 0;
            deleteBTN.Text = "Delete";
            deleteBTN.UseVisualStyleBackColor = false;
            deleteBTN.Click += deleteBTN_Click;
            // 
            // cancelBTN
            // 
            cancelBTN.BackColor = Color.FromArgb(92, 75, 153);
            cancelBTN.FlatStyle = FlatStyle.Flat;
            cancelBTN.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            cancelBTN.ForeColor = SystemColors.ButtonFace;
            cancelBTN.Location = new Point(397, 260);
            cancelBTN.Name = "cancelBTN";
            cancelBTN.Size = new Size(154, 50);
            cancelBTN.TabIndex = 1;
            cancelBTN.Text = "Cancel";
            cancelBTN.UseVisualStyleBackColor = false;
            cancelBTN.Click += cancelBTN_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(92, 75, 153);
            panel1.Controls.Add(label11);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(650, 101);
            panel1.TabIndex = 48;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label11.ForeColor = Color.White;
            label11.Location = new Point(217, 30);
            label11.Name = "label11";
            label11.Size = new Size(213, 38);
            label11.TabIndex = 0;
            label11.Text = "Delete product";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.FromArgb(61, 36, 108);
            label1.Location = new Point(108, 125);
            label1.Name = "label1";
            label1.Size = new Size(443, 28);
            label1.TabIndex = 49;
            label1.Text = "Are you sure you want to delete this product:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.ForeColor = Color.FromArgb(61, 36, 108);
            label2.Location = new Point(289, 173);
            label2.Name = "label2";
            label2.Size = new Size(70, 28);
            label2.TabIndex = 50;
            label2.Text = "label2";
            // 
            // DeleteProduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 219, 195);
            ClientSize = new Size(650, 357);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(cancelBTN);
            Controls.Add(deleteBTN);
            Name = "DeleteProduct";
            Text = "DeleteProduct";
            Load += DeleteProduct_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button deleteBTN;
        private Button cancelBTN;
        private Panel panel1;
        private Label label11;
        private Label label1;
        private Label label2;
    }
}