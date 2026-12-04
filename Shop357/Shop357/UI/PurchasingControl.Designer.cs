namespace Shop357.UI
{
    partial class PurchasingControl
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
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            _tabs = new TabControl();
            tabQuotes = new TabPage();
            tblQuotes = new TableLayoutPanel();
            grpPrs = new GroupBox();
            _prs = new DataGridView();
            grpQuotes = new GroupBox();
            _quotes = new DataGridView();
            pnlBar1 = new FlowLayoutPanel();
            btnAddQuote = new Button();
            btnDelQuote = new Button();
            btnCompare = new Button();
            btnCreatePo = new Button();
            tabOrders = new TabPage();
            _pos = new DataGridView();
            pnlBar2 = new FlowLayoutPanel();
            btnViewItems = new Button();
            btnPaid = new Button();
            btnClosePo = new Button();
            _tabs.SuspendLayout();
            tabQuotes.SuspendLayout();
            tblQuotes.SuspendLayout();
            grpPrs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_prs).BeginInit();
            grpQuotes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_quotes).BeginInit();
            pnlBar1.SuspendLayout();
            tabOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_pos).BeginInit();
            pnlBar2.SuspendLayout();
            SuspendLayout();
            // 
            // _tabs
            // 
            _tabs.Controls.Add(tabQuotes);
            _tabs.Controls.Add(tabOrders);
            _tabs.Dock = DockStyle.Fill;
            _tabs.ItemSize = new Size(170, 34);
            _tabs.Location = new Point(0, 0);
            _tabs.Name = "_tabs";
            _tabs.Padding = new Point(18, 6);
            _tabs.SelectedIndex = 0;
            _tabs.Size = new Size(1538, 871);
            _tabs.SizeMode = TabSizeMode.Fixed;
            _tabs.TabIndex = 0;
            _tabs.SelectedIndexChanged += _tabs_SelectedIndexChanged;
            // 
            // tabQuotes
            // 
            tabQuotes.Controls.Add(tblQuotes);
            tabQuotes.Controls.Add(pnlBar1);
            tabQuotes.Location = new Point(4, 38);
            tabQuotes.Name = "tabQuotes";
            tabQuotes.Size = new Size(1530, 829);
            tabQuotes.TabIndex = 0;
            tabQuotes.Text = "Quotations";
            tabQuotes.UseVisualStyleBackColor = true;
            // 
            // tblQuotes
            // 
            tblQuotes.ColumnCount = 1;
            tblQuotes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblQuotes.Controls.Add(grpPrs, 0, 0);
            tblQuotes.Controls.Add(grpQuotes, 0, 1);
            tblQuotes.Dock = DockStyle.Fill;
            tblQuotes.Location = new Point(0, 54);
            tblQuotes.Name = "tblQuotes";
            tblQuotes.RowCount = 2;
            tblQuotes.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            tblQuotes.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            tblQuotes.Size = new Size(1530, 775);
            tblQuotes.TabIndex = 0;
            // 
            // grpPrs
            // 
            grpPrs.Controls.Add(_prs);
            grpPrs.Dock = DockStyle.Fill;
            grpPrs.Location = new Point(3, 3);
            grpPrs.Name = "grpPrs";
            grpPrs.Size = new Size(1524, 342);
            grpPrs.TabIndex = 0;
            grpPrs.TabStop = false;
            grpPrs.Text = "Approved purchase requests (waiting for a purchase order)";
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
            _prs.Size = new Size(1518, 318);
            _prs.TabIndex = 0;
            _prs.SelectionChanged += _prs_SelectionChanged;
            // 
            // grpQuotes
            // 
            grpQuotes.Controls.Add(_quotes);
            grpQuotes.Dock = DockStyle.Fill;
            grpQuotes.Location = new Point(3, 351);
            grpQuotes.Name = "grpQuotes";
            grpQuotes.Size = new Size(1524, 421);
            grpQuotes.TabIndex = 1;
            grpQuotes.TabStop = false;
            grpQuotes.Text = "Supplier quotations for the selected request (record at least 2)";
            // 
            // _quotes
            // 
            _quotes.AllowUserToAddRows = false;
            _quotes.AllowUserToDeleteRows = false;
            _quotes.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(254, 215, 170);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _quotes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            _quotes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _quotes.BackgroundColor = Color.White;
            _quotes.BorderStyle = BorderStyle.None;
            _quotes.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _quotes.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle5.SelectionForeColor = Color.White;
            _quotes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            _quotes.ColumnHeadersHeight = 38;
            _quotes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle6.Padding = new Padding(4, 0, 4, 0);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(254, 215, 170);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            _quotes.DefaultCellStyle = dataGridViewCellStyle6;
            _quotes.Dock = DockStyle.Fill;
            _quotes.EnableHeadersVisualStyles = false;
            _quotes.GridColor = Color.FromArgb(229, 231, 235);
            _quotes.Location = new Point(3, 21);
            _quotes.MultiSelect = false;
            _quotes.Name = "_quotes";
            _quotes.ReadOnly = true;
            _quotes.RowHeadersVisible = false;
            _quotes.RowTemplate.Height = 30;
            _quotes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _quotes.Size = new Size(1518, 397);
            _quotes.TabIndex = 0;
            // 
            // pnlBar1
            // 
            pnlBar1.AutoSize = true;
            pnlBar1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlBar1.Controls.Add(btnAddQuote);
            pnlBar1.Controls.Add(btnDelQuote);
            pnlBar1.Controls.Add(btnCompare);
            pnlBar1.Controls.Add(btnCreatePo);
            pnlBar1.Dock = DockStyle.Top;
            pnlBar1.Location = new Point(0, 0);
            pnlBar1.Name = "pnlBar1";
            pnlBar1.Padding = new Padding(10, 10, 10, 4);
            pnlBar1.Size = new Size(1530, 54);
            pnlBar1.TabIndex = 1;
            // 
            // btnAddQuote
            // 
            btnAddQuote.BackColor = Color.FromArgb(234, 88, 12);
            btnAddQuote.Cursor = Cursors.Hand;
            btnAddQuote.FlatAppearance.BorderColor = Color.FromArgb(234, 88, 12);
            btnAddQuote.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 65, 12);
            btnAddQuote.FlatAppearance.MouseOverBackColor = Color.FromArgb(194, 65, 12);
            btnAddQuote.FlatStyle = FlatStyle.Flat;
            btnAddQuote.ForeColor = Color.White;
            btnAddQuote.Location = new Point(10, 10);
            btnAddQuote.Margin = new Padding(0, 0, 8, 6);
            btnAddQuote.Name = "btnAddQuote";
            btnAddQuote.Size = new Size(130, 34);
            btnAddQuote.TabIndex = 0;
            btnAddQuote.Text = "Add Quotation";
            btnAddQuote.UseVisualStyleBackColor = false;
            btnAddQuote.Click += btnAddQuote_Click;
            // 
            // btnDelQuote
            // 
            btnDelQuote.BackColor = Color.White;
            btnDelQuote.Cursor = Cursors.Hand;
            btnDelQuote.FlatAppearance.BorderColor = Color.FromArgb(185, 28, 28);
            btnDelQuote.FlatAppearance.MouseDownBackColor = Color.FromArgb(254, 226, 226);
            btnDelQuote.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226);
            btnDelQuote.FlatStyle = FlatStyle.Flat;
            btnDelQuote.ForeColor = Color.FromArgb(185, 28, 28);
            btnDelQuote.Location = new Point(148, 10);
            btnDelQuote.Margin = new Padding(0, 0, 8, 6);
            btnDelQuote.Name = "btnDelQuote";
            btnDelQuote.Size = new Size(140, 34);
            btnDelQuote.TabIndex = 1;
            btnDelQuote.Text = "Delete Quotation";
            btnDelQuote.UseVisualStyleBackColor = false;
            btnDelQuote.Click += btnDelQuote_Click;
            // 
            // btnCompare
            // 
            btnCompare.BackColor = Color.White;
            btnCompare.Cursor = Cursors.Hand;
            btnCompare.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnCompare.FlatAppearance.MouseDownBackColor = Color.FromArgb(229, 231, 235);
            btnCompare.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnCompare.FlatStyle = FlatStyle.Flat;
            btnCompare.ForeColor = Color.FromArgb(17, 24, 39);
            btnCompare.Location = new Point(296, 10);
            btnCompare.Margin = new Padding(0, 0, 8, 6);
            btnCompare.Name = "btnCompare";
            btnCompare.Size = new Size(160, 34);
            btnCompare.TabIndex = 2;
            btnCompare.Text = "Compare Quotations";
            btnCompare.UseVisualStyleBackColor = false;
            btnCompare.Click += btnCompare_Click;
            // 
            // btnCreatePo
            // 
            btnCreatePo.BackColor = Color.FromArgb(234, 88, 12);
            btnCreatePo.Cursor = Cursors.Hand;
            btnCreatePo.FlatAppearance.BorderColor = Color.FromArgb(234, 88, 12);
            btnCreatePo.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 65, 12);
            btnCreatePo.FlatAppearance.MouseOverBackColor = Color.FromArgb(194, 65, 12);
            btnCreatePo.FlatStyle = FlatStyle.Flat;
            btnCreatePo.ForeColor = Color.White;
            btnCreatePo.Location = new Point(464, 10);
            btnCreatePo.Margin = new Padding(0, 0, 8, 6);
            btnCreatePo.Name = "btnCreatePo";
            btnCreatePo.Size = new Size(190, 34);
            btnCreatePo.TabIndex = 3;
            btnCreatePo.Text = "Create PO from Selected";
            btnCreatePo.UseVisualStyleBackColor = false;
            btnCreatePo.Click += btnCreatePo_Click;
            // 
            // tabOrders
            // 
            tabOrders.Controls.Add(_pos);
            tabOrders.Controls.Add(pnlBar2);
            tabOrders.Location = new Point(4, 38);
            tabOrders.Name = "tabOrders";
            tabOrders.Size = new Size(192, 58);
            tabOrders.TabIndex = 1;
            tabOrders.Text = "Purchase Orders";
            tabOrders.UseVisualStyleBackColor = true;
            // 
            // _pos
            // 
            _pos.AllowUserToAddRows = false;
            _pos.AllowUserToDeleteRows = false;
            _pos.AllowUserToResizeRows = false;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(254, 215, 170);
            dataGridViewCellStyle7.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _pos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            _pos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _pos.BackgroundColor = Color.White;
            _pos.BorderStyle = BorderStyle.None;
            _pos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _pos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle8.ForeColor = Color.White;
            dataGridViewCellStyle8.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle8.SelectionForeColor = Color.White;
            _pos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            _pos.ColumnHeadersHeight = 38;
            _pos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.White;
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle9.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle9.Padding = new Padding(4, 0, 4, 0);
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(254, 215, 170);
            dataGridViewCellStyle9.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            _pos.DefaultCellStyle = dataGridViewCellStyle9;
            _pos.Dock = DockStyle.Fill;
            _pos.EnableHeadersVisualStyles = false;
            _pos.GridColor = Color.FromArgb(229, 231, 235);
            _pos.Location = new Point(0, 134);
            _pos.MultiSelect = false;
            _pos.Name = "_pos";
            _pos.ReadOnly = true;
            _pos.RowHeadersVisible = false;
            _pos.RowTemplate.Height = 30;
            _pos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _pos.Size = new Size(192, 0);
            _pos.TabIndex = 0;
            // 
            // pnlBar2
            // 
            pnlBar2.AutoSize = true;
            pnlBar2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlBar2.Controls.Add(btnViewItems);
            pnlBar2.Controls.Add(btnPaid);
            pnlBar2.Controls.Add(btnClosePo);
            pnlBar2.Dock = DockStyle.Top;
            pnlBar2.Location = new Point(0, 0);
            pnlBar2.Name = "pnlBar2";
            pnlBar2.Padding = new Padding(10, 10, 10, 4);
            pnlBar2.Size = new Size(192, 134);
            pnlBar2.TabIndex = 1;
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
            btnViewItems.Location = new Point(10, 10);
            btnViewItems.Margin = new Padding(0, 0, 8, 6);
            btnViewItems.Name = "btnViewItems";
            btnViewItems.Size = new Size(130, 34);
            btnViewItems.TabIndex = 0;
            btnViewItems.Text = "View Items";
            btnViewItems.UseVisualStyleBackColor = false;
            btnViewItems.Click += btnViewItems_Click;
            // 
            // btnPaid
            // 
            btnPaid.BackColor = Color.White;
            btnPaid.Cursor = Cursors.Hand;
            btnPaid.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnPaid.FlatAppearance.MouseDownBackColor = Color.FromArgb(229, 231, 235);
            btnPaid.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnPaid.FlatStyle = FlatStyle.Flat;
            btnPaid.ForeColor = Color.FromArgb(17, 24, 39);
            btnPaid.Location = new Point(10, 50);
            btnPaid.Margin = new Padding(0, 0, 8, 6);
            btnPaid.Name = "btnPaid";
            btnPaid.Size = new Size(130, 34);
            btnPaid.TabIndex = 1;
            btnPaid.Text = "Mark as Paid";
            btnPaid.UseVisualStyleBackColor = false;
            btnPaid.Click += btnPaid_Click;
            // 
            // btnClosePo
            // 
            btnClosePo.BackColor = Color.White;
            btnClosePo.Cursor = Cursors.Hand;
            btnClosePo.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnClosePo.FlatAppearance.MouseDownBackColor = Color.FromArgb(229, 231, 235);
            btnClosePo.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnClosePo.FlatStyle = FlatStyle.Flat;
            btnClosePo.ForeColor = Color.FromArgb(17, 24, 39);
            btnClosePo.Location = new Point(10, 90);
            btnClosePo.Margin = new Padding(0, 0, 8, 6);
            btnClosePo.Name = "btnClosePo";
            btnClosePo.Size = new Size(130, 34);
            btnClosePo.TabIndex = 2;
            btnClosePo.Text = "Close PO";
            btnClosePo.UseVisualStyleBackColor = false;
            btnClosePo.Click += btnClosePo_Click;
            // 
            // PurchasingControl
            // 
            AutoScaleMode = AutoScaleMode.None;
            Controls.Add(_tabs);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "PurchasingControl";
            Size = new Size(1538, 871);
            _tabs.ResumeLayout(false);
            tabQuotes.ResumeLayout(false);
            tabQuotes.PerformLayout();
            tblQuotes.ResumeLayout(false);
            grpPrs.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_prs).EndInit();
            grpQuotes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_quotes).EndInit();
            pnlBar1.ResumeLayout(false);
            tabOrders.ResumeLayout(false);
            tabOrders.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)_pos).EndInit();
            pnlBar2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl _tabs;
        private TabPage tabQuotes;
        private TableLayoutPanel tblQuotes;
        private GroupBox grpPrs;
        private DataGridView _prs;
        private GroupBox grpQuotes;
        private DataGridView _quotes;
        private FlowLayoutPanel pnlBar1;
        private Button btnAddQuote;
        private Button btnDelQuote;
        private Button btnCompare;
        private Button btnCreatePo;
        private TabPage tabOrders;
        private DataGridView _pos;
        private FlowLayoutPanel pnlBar2;
        private Button btnViewItems;
        private Button btnPaid;
        private Button btnClosePo;
    }
}