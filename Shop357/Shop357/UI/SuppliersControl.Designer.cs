namespace Shop357.UI
{
    partial class SuppliersControl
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
            _grid = new DataGridView();
            pnlBar = new FlowLayoutPanel();
            btnAdd = new Button();
            btnEdit = new Button();
            btnToggle = new Button();
            ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
            pnlBar.SuspendLayout();
            SuspendLayout();
            // 
            // _grid
            // 
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(254, 215, 170);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(17, 24, 39);
            _grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.BackgroundColor = Color.White;
            _grid.BorderStyle = BorderStyle.None;
            _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            _grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            _grid.ColumnHeadersHeight = 38;
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.Padding = new Padding(4, 0, 4, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(254, 215, 170);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            _grid.DefaultCellStyle = dataGridViewCellStyle3;
            _grid.Dock = DockStyle.Fill;
            _grid.EnableHeadersVisualStyles = false;
            _grid.GridColor = Color.FromArgb(229, 231, 235);
            _grid.Location = new Point(0, 54);
            _grid.MultiSelect = false;
            _grid.Name = "_grid";
            _grid.ReadOnly = true;
            _grid.RowHeadersVisible = false;
            _grid.RowTemplate.Height = 30;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.Size = new Size(1538, 817);
            _grid.TabIndex = 0;
            _grid.DoubleClick += _grid_DoubleClick;
            // 
            // pnlBar
            // 
            pnlBar.AutoSize = true;
            pnlBar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlBar.Controls.Add(btnAdd);
            pnlBar.Controls.Add(btnEdit);
            pnlBar.Controls.Add(btnToggle);
            pnlBar.Dock = DockStyle.Top;
            pnlBar.Location = new Point(0, 0);
            pnlBar.Name = "pnlBar";
            pnlBar.Padding = new Padding(10, 10, 10, 4);
            pnlBar.Size = new Size(1538, 54);
            pnlBar.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(234, 88, 12);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderColor = Color.FromArgb(234, 88, 12);
            btnAdd.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 65, 12);
            btnAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(194, 65, 12);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(10, 10);
            btnAdd.Margin = new Padding(0, 0, 8, 6);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(130, 34);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add Supplier";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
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
            btnEdit.Location = new Point(148, 10);
            btnEdit.Margin = new Padding(0, 0, 8, 6);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(130, 34);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Edit Supplier";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnToggle
            // 
            btnToggle.BackColor = Color.White;
            btnToggle.Cursor = Cursors.Hand;
            btnToggle.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnToggle.FlatAppearance.MouseDownBackColor = Color.FromArgb(229, 231, 235);
            btnToggle.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnToggle.FlatStyle = FlatStyle.Flat;
            btnToggle.ForeColor = Color.FromArgb(17, 24, 39);
            btnToggle.Location = new Point(286, 10);
            btnToggle.Margin = new Padding(0, 0, 8, 6);
            btnToggle.Name = "btnToggle";
            btnToggle.Size = new Size(150, 34);
            btnToggle.TabIndex = 2;
            btnToggle.Text = "Activate / Deactivate";
            btnToggle.UseVisualStyleBackColor = false;
            btnToggle.Click += btnToggle_Click;
            // 
            // SuppliersControl
            // 
            AutoScaleMode = AutoScaleMode.None;
            Controls.Add(_grid);
            Controls.Add(pnlBar);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "SuppliersControl";
            Size = new Size(1538, 871);
            ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
            pnlBar.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView _grid;
        private FlowLayoutPanel pnlBar;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnToggle;
    }
}