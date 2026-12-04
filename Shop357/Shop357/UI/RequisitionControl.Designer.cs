namespace Shop357.UI
{
    partial class RequisitionControl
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
            grpPrs = new GroupBox();
            _prs = new DataGridView();
            grpItems = new GroupBox();
            _items = new DataGridView();
            pnlBar = new FlowLayoutPanel();
            lblStatus = new Label();
            _filter = new ComboBox();
            btnNew = new Button();
            btnEdit = new Button();
            btnSubmit = new Button();
            btnApprove = new Button();
            btnReject = new Button();
            btnCancelPr = new Button();
            tblMain.SuspendLayout();
            grpPrs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_prs).BeginInit();
            grpItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_items).BeginInit();
            pnlBar.SuspendLayout();
            SuspendLayout();
            // 
            // tblMain
            // 
            tblMain.ColumnCount = 1;
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblMain.Controls.Add(grpPrs, 0, 0);
            tblMain.Controls.Add(grpItems, 0, 1);
            tblMain.Dock = DockStyle.Fill;
            tblMain.Location = new Point(0, 54);
            tblMain.Name = "tblMain";
            tblMain.RowCount = 2;
            tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tblMain.Size = new Size(1538, 817);
            tblMain.TabIndex = 0;
            // 
            // grpPrs
            // 
            grpPrs.Controls.Add(_prs);
            grpPrs.Dock = DockStyle.Fill;
            grpPrs.Location = new Point(3, 3);
            grpPrs.Name = "grpPrs";
            grpPrs.Size = new Size(1532, 484);
            grpPrs.TabIndex = 0;
            grpPrs.TabStop = false;
            grpPrs.Text = "Purchase requests";
            // 
            // _prs
            // 
            _prs.AllowUserToAddRows = false;
            _prs.AllowUserToDeleteRows = false;
            _prs.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(254, 215, 170);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _prs.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            _prs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _prs.BackgroundColor = Color.White;
            _prs.BorderStyle = BorderStyle.None;
            _prs.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _prs.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            _prs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            _prs.ColumnHeadersHeight = 38;
            _prs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.Padding = new Padding(4, 0, 4, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(254, 215, 170);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            _prs.DefaultCellStyle = dataGridViewCellStyle3;
            _prs.Dock = DockStyle.Fill;
            _prs.EnableHeadersVisualStyles = false;
            _prs.GridColor = Color.FromArgb(229, 231, 235);
            _prs.Location = new Point(3, 21);
            _prs.MultiSelect = false;
            _prs.Name = "_prs";
            _prs.ReadOnly = true;
            _prs.RowHeadersVisible = false;
            _prs.RowTemplate.Height = 30;
            _prs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _prs.Size = new Size(1526, 460);
            _prs.TabIndex = 0;
            _prs.DataBindingComplete += _prs_DataBindingComplete;
            _prs.SelectionChanged += _prs_SelectionChanged;
            // 
            // grpItems
            // 
            grpItems.Controls.Add(_items);
            grpItems.Dock = DockStyle.Fill;
            grpItems.Location = new Point(3, 493);
            grpItems.Name = "grpItems";
            grpItems.Size = new Size(1532, 321);
            grpItems.TabIndex = 1;
            grpItems.TabStop = false;
            grpItems.Text = "Items in the selected request";
            // 
            // _items
            // 
            _items.AllowUserToAddRows = false;
            _items.AllowUserToDeleteRows = false;
            _items.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(254, 215, 170);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _items.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            _items.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _items.BackgroundColor = Color.White;
            _items.BorderStyle = BorderStyle.None;
            _items.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _items.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle5.SelectionForeColor = Color.White;
            _items.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            _items.ColumnHeadersHeight = 38;
            _items.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle6.Padding = new Padding(4, 0, 4, 0);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(254, 215, 170);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            _items.DefaultCellStyle = dataGridViewCellStyle6;
            _items.Dock = DockStyle.Fill;
            _items.EnableHeadersVisualStyles = false;
            _items.GridColor = Color.FromArgb(229, 231, 235);
            _items.Location = new Point(3, 21);
            _items.MultiSelect = false;
            _items.Name = "_items";
            _items.ReadOnly = true;
            _items.RowHeadersVisible = false;
            _items.RowTemplate.Height = 30;
            _items.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _items.Size = new Size(1526, 297);
            _items.TabIndex = 0;
            // 
            // pnlBar
            // 
            pnlBar.AutoSize = true;
            pnlBar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlBar.Controls.Add(lblStatus);
            pnlBar.Controls.Add(_filter);
            pnlBar.Controls.Add(btnNew);
            pnlBar.Controls.Add(btnEdit);
            pnlBar.Controls.Add(btnSubmit);
            pnlBar.Controls.Add(btnApprove);
            pnlBar.Controls.Add(btnReject);
            pnlBar.Controls.Add(btnCancelPr);
            pnlBar.Dock = DockStyle.Top;
            pnlBar.Location = new Point(0, 0);
            pnlBar.Name = "pnlBar";
            pnlBar.Padding = new Padding(10, 10, 10, 4);
            pnlBar.Size = new Size(1538, 54);
            pnlBar.TabIndex = 1;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(10, 19);
            lblStatus.Margin = new Padding(0, 9, 6, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(50, 19);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Status:";
            // 
            // _filter
            // 
            _filter.DropDownStyle = ComboBoxStyle.DropDownList;
            _filter.FormattingEnabled = true;
            _filter.Items.AddRange(new object[] { "All", "Draft", "Pending Approval", "Approved", "Rejected", "Cancelled", "Ordered" });
            _filter.Location = new Point(66, 15);
            _filter.Margin = new Padding(0, 5, 14, 0);
            _filter.Name = "_filter";
            _filter.Size = new Size(150, 25);
            _filter.TabIndex = 1;
            _filter.SelectedIndexChanged += _filter_SelectedIndexChanged;
            // 
            // btnNew
            // 
            btnNew.BackColor = Color.FromArgb(234, 88, 12);
            btnNew.Cursor = Cursors.Hand;
            btnNew.FlatAppearance.BorderColor = Color.FromArgb(234, 88, 12);
            btnNew.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 65, 12);
            btnNew.FlatAppearance.MouseOverBackColor = Color.FromArgb(194, 65, 12);
            btnNew.FlatStyle = FlatStyle.Flat;
            btnNew.ForeColor = Color.White;
            btnNew.Location = new Point(230, 10);
            btnNew.Margin = new Padding(0, 0, 8, 6);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(130, 34);
            btnNew.TabIndex = 2;
            btnNew.Text = "New PR";
            btnNew.UseVisualStyleBackColor = false;
            btnNew.Click += btnNew_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.White;
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnEdit.FlatAppearance.MouseDownBackColor = Color.FromArgb(229, 231, 235);
            btnEdit.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.ForeColor = Color.FromArgb(17, 24, 39);
            btnEdit.Location = new Point(368, 10);
            btnEdit.Margin = new Padding(0, 0, 8, 6);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(130, 34);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Edit / Revise";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.FromArgb(234, 88, 12);
            btnSubmit.Cursor = Cursors.Hand;
            btnSubmit.FlatAppearance.BorderColor = Color.FromArgb(234, 88, 12);
            btnSubmit.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 65, 12);
            btnSubmit.FlatAppearance.MouseOverBackColor = Color.FromArgb(194, 65, 12);
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.ForeColor = Color.White;
            btnSubmit.Location = new Point(506, 10);
            btnSubmit.Margin = new Padding(0, 0, 8, 6);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(150, 34);
            btnSubmit.TabIndex = 4;
            btnSubmit.Text = "Submit for Approval";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnApprove
            // 
            btnApprove.BackColor = Color.FromArgb(234, 88, 12);
            btnApprove.Cursor = Cursors.Hand;
            btnApprove.FlatAppearance.BorderColor = Color.FromArgb(234, 88, 12);
            btnApprove.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 65, 12);
            btnApprove.FlatAppearance.MouseOverBackColor = Color.FromArgb(194, 65, 12);
            btnApprove.FlatStyle = FlatStyle.Flat;
            btnApprove.ForeColor = Color.White;
            btnApprove.Location = new Point(664, 10);
            btnApprove.Margin = new Padding(0, 0, 8, 6);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new Size(130, 34);
            btnApprove.TabIndex = 5;
            btnApprove.Text = "Approve";
            btnApprove.UseVisualStyleBackColor = false;
            btnApprove.Click += btnApprove_Click;
            // 
            // btnReject
            // 
            btnReject.BackColor = Color.White;
            btnReject.Cursor = Cursors.Hand;
            btnReject.FlatAppearance.BorderColor = Color.FromArgb(185, 28, 28);
            btnReject.FlatAppearance.MouseDownBackColor = Color.FromArgb(254, 226, 226);
            btnReject.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226);
            btnReject.FlatStyle = FlatStyle.Flat;
            btnReject.ForeColor = Color.FromArgb(185, 28, 28);
            btnReject.Location = new Point(802, 10);
            btnReject.Margin = new Padding(0, 0, 8, 6);
            btnReject.Name = "btnReject";
            btnReject.Size = new Size(130, 34);
            btnReject.TabIndex = 6;
            btnReject.Text = "Reject";
            btnReject.UseVisualStyleBackColor = false;
            btnReject.Click += btnReject_Click;
            // 
            // btnCancelPr
            // 
            btnCancelPr.BackColor = Color.White;
            btnCancelPr.Cursor = Cursors.Hand;
            btnCancelPr.FlatAppearance.BorderColor = Color.FromArgb(185, 28, 28);
            btnCancelPr.FlatAppearance.MouseDownBackColor = Color.FromArgb(254, 226, 226);
            btnCancelPr.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226);
            btnCancelPr.FlatStyle = FlatStyle.Flat;
            btnCancelPr.ForeColor = Color.FromArgb(185, 28, 28);
            btnCancelPr.Location = new Point(940, 10);
            btnCancelPr.Margin = new Padding(0, 0, 8, 6);
            btnCancelPr.Name = "btnCancelPr";
            btnCancelPr.Size = new Size(130, 34);
            btnCancelPr.TabIndex = 7;
            btnCancelPr.Text = "Cancel PR";
            btnCancelPr.UseVisualStyleBackColor = false;
            btnCancelPr.Click += btnCancelPr_Click;
            // 
            // RequisitionControl
            // 
            AutoScaleMode = AutoScaleMode.None;
            Controls.Add(tblMain);
            Controls.Add(pnlBar);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "RequisitionControl";
            Size = new Size(1538, 871);
            tblMain.ResumeLayout(false);
            grpPrs.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_prs).EndInit();
            grpItems.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_items).EndInit();
            pnlBar.ResumeLayout(false);
            pnlBar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tblMain;
        private GroupBox grpPrs;
        private DataGridView _prs;
        private GroupBox grpItems;
        private DataGridView _items;
        private FlowLayoutPanel pnlBar;
        private Label lblStatus;
        private ComboBox _filter;
        private Button btnNew;
        private Button btnEdit;
        private Button btnSubmit;
        private Button btnApprove;
        private Button btnReject;
        private Button btnCancelPr;
    }
}