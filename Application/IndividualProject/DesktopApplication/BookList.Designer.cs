namespace DesktopApplication
{
    partial class BookList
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panel1 = new Panel();
            productTable = new DataGridView();
            Username = new DataGridViewTextBoxColumn();
            FirstName = new DataGridViewTextBoxColumn();
            LastName = new DataGridViewTextBoxColumn();
            Info = new DataGridViewButtonColumn();
            Delete = new DataGridViewButtonColumn();
            textBox1 = new TextBox();
            button1 = new Button();
            comboBox1 = new ComboBox();
            button3 = new Button();
            label1 = new Label();
            addProductBTN = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)productTable).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(productTable);
            panel1.Location = new Point(5, 218);
            panel1.Name = "panel1";
            panel1.Size = new Size(864, 307);
            panel1.TabIndex = 0;
            // 
            // productTable
            // 
            productTable.AllowUserToAddRows = false;
            productTable.AllowUserToDeleteRows = false;
            productTable.AllowUserToResizeColumns = false;
            productTable.AllowUserToResizeRows = false;
            productTable.BackgroundColor = Color.White;
            productTable.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(92, 75, 153);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(92, 75, 153);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(92, 75, 153);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            productTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            productTable.ColumnHeadersHeight = 35;
            productTable.Columns.AddRange(new DataGridViewColumn[] { Username, FirstName, LastName, Info, Delete });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            productTable.DefaultCellStyle = dataGridViewCellStyle2;
            productTable.Dock = DockStyle.Fill;
            productTable.EnableHeadersVisualStyles = false;
            productTable.GridColor = SystemColors.Window;
            productTable.Location = new Point(0, 0);
            productTable.Name = "productTable";
            productTable.ReadOnly = true;
            productTable.RowHeadersVisible = false;
            productTable.RowHeadersWidth = 51;
            productTable.RowTemplate.Height = 25;
            productTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            productTable.Size = new Size(864, 307);
            productTable.TabIndex = 2;
            productTable.CellContentClick += productTable_CellContentClick;
            // 
            // Username
            // 
            Username.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Username.FillWeight = 50F;
            Username.HeaderText = "Id";
            Username.MinimumWidth = 6;
            Username.Name = "Username";
            Username.ReadOnly = true;
            Username.Width = 53;
            // 
            // FirstName
            // 
            FirstName.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            FirstName.FillWeight = 50F;
            FirstName.HeaderText = "Title";
            FirstName.MinimumWidth = 6;
            FirstName.Name = "FirstName";
            FirstName.ReadOnly = true;
            FirstName.Width = 73;
            // 
            // LastName
            // 
            LastName.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            LastName.FillWeight = 50F;
            LastName.HeaderText = "Author";
            LastName.MinimumWidth = 6;
            LastName.Name = "LastName";
            LastName.ReadOnly = true;
            LastName.Width = 93;
            // 
            // Info
            // 
            Info.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Info.FillWeight = 50F;
            Info.HeaderText = "More information";
            Info.MinimumWidth = 6;
            Info.Name = "Info";
            Info.ReadOnly = true;
            Info.Text = "Info";
            Info.UseColumnTextForButtonValue = true;
            // 
            // Delete
            // 
            Delete.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Delete.FillWeight = 50F;
            Delete.HeaderText = "Delete";
            Delete.MinimumWidth = 6;
            Delete.Name = "Delete";
            Delete.ReadOnly = true;
            Delete.Text = "Delete";
            Delete.UseColumnTextForButtonValue = true;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(153, 185);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(159, 27);
            textBox1.TabIndex = 1;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(92, 75, 153);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button1.ForeColor = SystemColors.ButtonFace;
            button1.Location = new Point(318, 183);
            button1.Name = "button1";
            button1.Size = new Size(106, 29);
            button1.TabIndex = 2;
            button1.Text = "Search";
            button1.UseVisualStyleBackColor = false;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(739, 138);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(125, 28);
            comboBox1.TabIndex = 3;
            // 
            // button3
            // 
            button3.Location = new Point(770, 180);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 5;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.FromArgb(61, 36, 108);
            label1.Location = new Point(5, 186);
            label1.Name = "label1";
            label1.Size = new Size(142, 23);
            label1.TabIndex = 6;
            label1.Text = "Search by name:";
            // 
            // addProductBTN
            // 
            addProductBTN.BackColor = Color.FromArgb(92, 75, 153);
            addProductBTN.FlatStyle = FlatStyle.Flat;
            addProductBTN.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            addProductBTN.ForeColor = SystemColors.ButtonFace;
            addProductBTN.Location = new Point(464, 183);
            addProductBTN.Name = "addProductBTN";
            addProductBTN.Size = new Size(148, 29);
            addProductBTN.TabIndex = 7;
            addProductBTN.Text = "Add a product";
            addProductBTN.UseVisualStyleBackColor = false;
            addProductBTN.Click += addProductBTN_Click;
            // 
            // BookList
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 219, 195);
            ClientSize = new Size(876, 537);
            Controls.Add(addProductBTN);
            Controls.Add(label1);
            Controls.Add(button3);
            Controls.Add(comboBox1);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Controls.Add(panel1);
            Name = "BookList";
            Text = "BookList";
            Load += BookList_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)productTable).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private DataGridView productTable;
        private TextBox textBox1;
        private Button button1;
        private ComboBox comboBox1;
        private Button button3;
        private Label label1;
        private Button addProductBTN;
        private DataGridViewTextBoxColumn Username;
        private DataGridViewTextBoxColumn FirstName;
        private DataGridViewTextBoxColumn LastName;
        private DataGridViewButtonColumn Info;
        private DataGridViewButtonColumn Delete;
    }
}