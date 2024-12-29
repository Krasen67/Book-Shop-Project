namespace DesktopApplication
{
    partial class Users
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
            userTable = new DataGridView();
            inactiveUsersCB = new CheckBox();
            id = new DataGridViewTextBoxColumn();
            Username = new DataGridViewTextBoxColumn();
            LastName = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            Information = new DataGridViewButtonColumn();
            Promote = new DataGridViewButtonColumn();
            Demote = new DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)userTable).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Location = new Point(78, 196);
            panel1.Name = "panel1";
            panel1.Size = new Size(1450, 630);
            panel1.TabIndex = 0;
            // 
            // userTable
            // 
            userTable.AllowUserToAddRows = false;
            userTable.AllowUserToDeleteRows = false;
            userTable.AllowUserToResizeColumns = false;
            userTable.AllowUserToResizeRows = false;
            userTable.BackgroundColor = Color.White;
            userTable.ClipboardCopyMode = DataGridViewClipboardCopyMode.Disable;
            userTable.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(92, 75, 153);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(92, 75, 153);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(92, 75, 153);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            userTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            userTable.ColumnHeadersHeight = 35;
            userTable.Columns.AddRange(new DataGridViewColumn[] { id, Username, LastName, Status, Information, Promote, Demote });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            userTable.DefaultCellStyle = dataGridViewCellStyle2;
            userTable.EnableHeadersVisualStyles = false;
            userTable.GridColor = SystemColors.Window;
            userTable.Location = new Point(90, 196);
            userTable.Name = "userTable";
            userTable.ReadOnly = true;
            userTable.RowHeadersVisible = false;
            userTable.RowHeadersWidth = 51;
            userTable.RowTemplate.Height = 25;
            userTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            userTable.Size = new Size(1435, 630);
            userTable.TabIndex = 3;
            userTable.CellContentClick += userTable_CellContentClick;
            // 
            // inactiveUsersCB
            // 
            inactiveUsersCB.AutoSize = true;
            inactiveUsersCB.Location = new Point(485, 166);
            inactiveUsersCB.Name = "inactiveUsersCB";
            inactiveUsersCB.Size = new Size(159, 24);
            inactiveUsersCB.TabIndex = 4;
            inactiveUsersCB.Text = "Show inactive users";
            inactiveUsersCB.UseVisualStyleBackColor = true;
            inactiveUsersCB.CheckedChanged += inactiveUsersCB_CheckedChanged;
            // 
            // id
            // 
            id.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            id.FillWeight = 50F;
            id.HeaderText = "Id";
            id.MinimumWidth = 6;
            id.Name = "id";
            id.ReadOnly = true;
            id.Width = 53;
            // 
            // Username
            // 
            Username.FillWeight = 50F;
            Username.HeaderText = "Username";
            Username.MinimumWidth = 6;
            Username.Name = "Username";
            Username.ReadOnly = true;
            Username.Width = 300;
            // 
            // LastName
            // 
            LastName.FillWeight = 50F;
            LastName.HeaderText = "Email";
            LastName.MinimumWidth = 6;
            LastName.Name = "LastName";
            LastName.ReadOnly = true;
            LastName.Width = 300;
            // 
            // Status
            // 
            Status.HeaderText = "Status";
            Status.MinimumWidth = 6;
            Status.Name = "Status";
            Status.ReadOnly = true;
            Status.Width = 125;
            // 
            // Information
            // 
            Information.HeaderText = "Info";
            Information.MinimumWidth = 6;
            Information.Name = "Information";
            Information.ReadOnly = true;
            Information.Text = "Information";
            Information.UseColumnTextForButtonValue = true;
            Information.Width = 125;
            // 
            // Promote
            // 
            Promote.FillWeight = 50F;
            Promote.HeaderText = "Promote";
            Promote.MinimumWidth = 6;
            Promote.Name = "Promote";
            Promote.ReadOnly = true;
            Promote.Text = "Promote";
            Promote.UseColumnTextForButtonValue = true;
            Promote.Width = 400;
            // 
            // Demote
            // 
            Demote.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Demote.HeaderText = "Demote";
            Demote.MinimumWidth = 6;
            Demote.Name = "Demote";
            Demote.ReadOnly = true;
            Demote.Text = "Demote";
            Demote.UseColumnTextForButtonValue = true;
            // 
            // Users
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 219, 195);
            ClientSize = new Size(1611, 972);
            Controls.Add(inactiveUsersCB);
            Controls.Add(userTable);
            Controls.Add(panel1);
            Name = "Users";
            Text = "Users";
            Load += Users_Load;
            ((System.ComponentModel.ISupportInitialize)userTable).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private DataGridView userTable;
        private CheckBox inactiveUsersCB;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn Username;
        private DataGridViewTextBoxColumn LastName;
        private DataGridViewTextBoxColumn Status;
        private DataGridViewButtonColumn Information;
        private DataGridViewButtonColumn Promote;
        private DataGridViewButtonColumn Demote;
    }
}