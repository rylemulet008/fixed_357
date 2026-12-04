namespace Shop357.UI
{
    partial class DeliveryControl
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            tblMain = new TableLayoutPanel();
            grpPos = new GroupBox();
            _pos = new DataGridView();
            grpHistory = new GroupBox();
            _history = new DataGridView();
            pnlBar = new FlowLayoutPanel();
            btnReceive = new Button();
            btnViewItems = new Button();
            tblMain.SuspendLayout();
            grpPos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_pos).BeginInit();
            grpHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_history).BeginInit();
            pnlBar.SuspendLayout();
            SuspendLayout();
            // 
            // tblMain
            // 
            tblMain.ColumnCount = 1;
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblMain.Controls.Add(grpPos, 0, 0);
            tblMain.Controls.Add(grpHistory, 0, 1);
            tblMain.Dock = DockStyle.Fill;
            tblMain.Location = new Point(0, 54);
            tblMain.Name = "tblMain";
            tblMain.RowCount = 2;
            tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            tblMain.Size = new Size(1538, 817);
            tblMain.TabIndex = 0;
            // 
            // grpPos
            // 
            grpPos.Controls.Add(_pos);
            grpPos.Dock = DockStyle.Fill;
            grpPos.Location = new Point(3, 3);
            grpPos.Name = "grpPos";
            grpPos.Size = new Size(1532, 443);
            grpPos.TabIndex = 0;
            grpPos.TabStop = false;
            grpPos.Text = "Open purchase orders (red = past the expected date)";
            // 
            // _pos
            // 
            _pos.AllowUserToAddRows = false;
            _pos.AllowUserToDeleteRows = false;
            _pos.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(254, 215, 170);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _pos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            _pos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _pos.BackgroundColor = Color.White;
            _pos.BorderStyle = BorderStyle.None;
            _pos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _pos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            _pos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            _pos.ColumnHeadersHeight = 38;
            _pos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.Padding = new Padding(4, 0, 4, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(254, 215, 170);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            _pos.DefaultCellStyle = dataGridViewCellStyle3;
            _pos.Dock = DockStyle.Fill;
            _pos.EnableHeadersVisualStyles = false;
            _pos.GridColor = Color.FromArgb(229, 231, 235);
            _pos.Location = new Point(3, 21);
            _pos.MultiSelect = false;
            _pos.Name = "_pos";
            _pos.ReadOnly = true;
            _pos.RowHeadersVisible = false;
            _pos.RowTemplate.Height = 30;
            _pos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _pos.Size = new Size(1526, 419);
            _pos.TabIndex = 0;
            _pos.DataBindingComplete += _pos_DataBindingComplete;
            _pos.SelectionChanged += _pos_SelectionChanged;
            // 
            // grpHistory
            // 
            grpHistory.Controls.Add(_history);
            grpHistory.Dock = DockStyle.Fill;
            grpHistory.Location = new Point(3, 452);
            grpHistory.Name = "grpHistory";
            grpHistory.Size = new Size(1532, 362);
            grpHistory.TabIndex = 1;
            grpHistory.TabStop = false;
            grpHistory.Text = "Delivery history for the selected purchase order";
            // 
            // _history
            // 
            _history.AllowUserToAddRows = false;
            _history.AllowUserToDeleteRows = false;
            _history.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(254, 215, 170);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _history.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            _history.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _history.BackgroundColor = Color.White;
            _history.BorderStyle = BorderStyle.None;
            _history.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _history.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle5.SelectionForeColor = Color.White;
            _history.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            _history.ColumnHeadersHeight = 38;
            _history.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle6.Padding = new Padding(4, 0, 4, 0);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(254, 215, 170);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            _history.DefaultCellStyle = dataGridViewCellStyle6;
            _history.Dock = DockStyle.Fill;
            _history.EnableHeadersVisualStyles = false;
            _history.GridColor = Color.FromArgb(229, 231, 235);
            _history.Location = new Point(3, 21);
            _history.MultiSelect = false;
            _history.Name = "_history";
            _history.ReadOnly = true;
            _history.RowHeadersVisible = false;
            _history.RowTemplate.Height = 30;
            _history.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _history.Size = new Size(1526, 338);
            _history.TabIndex = 0;
            _history.DataBindingComplete += _history_DataBindingComplete;
            // 
            // pnlBar
            // 
            pnlBar.AutoSize = true;
            pnlBar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlBar.Controls.Add(btnReceive);
            pnlBar.Controls.Add(btnViewItems);
            pnlBar.Dock = DockStyle.Top;
            pnlBar.Location = new Point(0, 0);
            pnlBar.Name = "pnlBar";
            pnlBar.Padding = new Padding(10, 10, 10, 4);
            pnlBar.Size = new Size(1538, 54);
            pnlBar.TabIndex = 1;
            // 
            // btnReceive
            // 
            btnReceive.BackColor = Color.FromArgb(234, 88, 12);
            btnReceive.Cursor = Cursors.Hand;
            btnReceive.FlatAppearance.BorderColor = Color.FromArgb(234, 88, 12);
            btnReceive.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 65, 12);
            btnReceive.FlatAppearance.MouseOverBackColor = Color.FromArgb(194, 65, 12);
            btnReceive.FlatStyle = FlatStyle.Flat;
            btnReceive.ForeColor = Color.White;
            btnReceive.Location = new Point(10, 10);
            btnReceive.Margin = new Padding(0, 0, 8, 6);
            btnReceive.Name = "btnReceive";
            btnReceive.Size = new Size(150, 34);
            btnReceive.TabIndex = 0;
            btnReceive.Text = "Receive Delivery";
            btnReceive.UseVisualStyleBackColor = false;
            btnReceive.Click += btnReceive_Click;
            // 
            // btnViewItems
            // 
            btnViewItems.BackColor = Color.White;
            btnViewItems.Cursor = Cursors.Hand;
            btnViewItems.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnViewItems.FlatAppearance.MouseDownBackColor = Color.FromArgb(229, 231, 235);
            btnViewItems.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnViewItems.FlatStyle = FlatStyle.Flat;
            btnViewItems.ForeColor = Color.FromArgb(17, 24, 39);
            btnViewItems.Location = new Point(168, 10);
            btnViewItems.Margin = new Padding(0, 0, 8, 6);
            btnViewItems.Name = "btnViewItems";
            btnViewItems.Size = new Size(130, 34);
            btnViewItems.TabIndex = 1;
            btnViewItems.Text = "View PO Items";
            btnViewItems.UseVisualStyleBackColor = false;
            btnViewItems.Click += btnViewItems_Click;
            // 
            // DeliveryControl
            // 
            AutoScaleMode = AutoScaleMode.None;
            Controls.Add(tblMain);
            Controls.Add(pnlBar);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "DeliveryControl";
            Size = new Size(1538, 871);
            tblMain.ResumeLayout(false);
            grpPos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_pos).EndInit();
            grpHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_history).EndInit();
            pnlBar.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tblMain;
        private GroupBox grpPos;
        private DataGridView _pos;
        private GroupBox grpHistory;
        private DataGridView _history;
        private FlowLayoutPanel pnlBar;
        private Button btnReceive;
        private Button btnViewItems;
    }
}