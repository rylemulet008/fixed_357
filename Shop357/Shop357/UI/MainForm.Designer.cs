namespace Shop357.UI
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            pnlMain = new Panel();
            pnlHost = new Panel();
            pageDashboard = new DashboardControl();
            pageInventory = new InventoryControl();
            pageRequisition = new RequisitionControl();
            pagePurchasing = new PurchasingControl();
            pageDelivery = new DeliveryControl();
            pageSuppliers = new SuppliersControl();
            pageReports = new ReportsControl();
            pageUsers = new UsersControl();
            pnlTitle = new Panel();
            lblTitle = new Label();
            lblAlert = new Label();
            pnlSide = new Panel();
            pnlNav = new FlowLayoutPanel();
            btnDashboard = new Button();
            btnInventory = new Button();
            btnRequisition = new Button();
            btnPurchasing = new Button();
            btnDelivery = new Button();
            btnSuppliers = new Button();
            btnReports = new Button();
            btnUsers = new Button();
            pnlUser = new FlowLayoutPanel();
            lblUserName = new Label();
            lblUserRole = new Label();
            btnNotifications = new Button();
            btnLogout = new Button();
            pnlBrand = new Panel();
            picLogo = new PictureBox();
            timerRefresh = new System.Windows.Forms.Timer(components);
            pnlMain.SuspendLayout();
            pnlHost.SuspendLayout();
            pnlTitle.SuspendLayout();
            pnlSide.SuspendLayout();
            pnlNav.SuspendLayout();
            pnlUser.SuspendLayout();
            pnlBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // pnlMain
            // 
            pnlMain.Controls.Add(pnlHost);
            pnlMain.Controls.Add(pnlTitle);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(220, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(1044, 681);
            pnlMain.TabIndex = 0;
            // 
            // pnlHost
            // 
            pnlHost.BackColor = Color.FromArgb(243, 244, 246);
            pnlHost.Controls.Add(pageDashboard);
            pnlHost.Controls.Add(pageInventory);
            pnlHost.Controls.Add(pageRequisition);
            pnlHost.Controls.Add(pagePurchasing);
            pnlHost.Controls.Add(pageDelivery);
            pnlHost.Controls.Add(pageSuppliers);
            pnlHost.Controls.Add(pageReports);
            pnlHost.Controls.Add(pageUsers);
            pnlHost.Dock = DockStyle.Fill;
            pnlHost.Location = new Point(0, 68);
            pnlHost.Name = "pnlHost";
            pnlHost.Padding = new Padding(20);
            pnlHost.Size = new Size(1044, 613);
            pnlHost.TabIndex = 0;
            // 
            // pageDashboard
            // 
            pageDashboard.BackColor = Color.White;
            pageDashboard.Dock = DockStyle.Fill;
            pageDashboard.ForeColor = Color.FromArgb(17, 24, 39);
            pageDashboard.Location = new Point(20, 20);
            pageDashboard.Name = "pageDashboard";
            pageDashboard.Size = new Size(1004, 573);
            pageDashboard.TabIndex = 0;
            // 
            // pageInventory
            // 
            pageInventory.BackColor = Color.White;
            pageInventory.Dock = DockStyle.Fill;
            pageInventory.ForeColor = Color.FromArgb(17, 24, 39);
            pageInventory.Location = new Point(20, 20);
            pageInventory.Name = "pageInventory";
            pageInventory.Size = new Size(1004, 573);
            pageInventory.TabIndex = 1;
            pageInventory.Visible = false;
            // 
            // pageRequisition
            // 
            pageRequisition.BackColor = Color.White;
            pageRequisition.Dock = DockStyle.Fill;
            pageRequisition.ForeColor = Color.FromArgb(17, 24, 39);
            pageRequisition.Location = new Point(20, 20);
            pageRequisition.Name = "pageRequisition";
            pageRequisition.Size = new Size(1004, 573);
            pageRequisition.TabIndex = 2;
            pageRequisition.Visible = false;
            // 
            // pagePurchasing
            // 
            pagePurchasing.BackColor = Color.White;
            pagePurchasing.Dock = DockStyle.Fill;
            pagePurchasing.ForeColor = Color.FromArgb(17, 24, 39);
            pagePurchasing.Location = new Point(20, 20);
            pagePurchasing.Name = "pagePurchasing";
            pagePurchasing.Size = new Size(1004, 573);
            pagePurchasing.TabIndex = 3;
            pagePurchasing.Visible = false;
            // 
            // pageDelivery
            // 
            pageDelivery.BackColor = Color.White;
            pageDelivery.Dock = DockStyle.Fill;
            pageDelivery.ForeColor = Color.FromArgb(17, 24, 39);
            pageDelivery.Location = new Point(20, 20);
            pageDelivery.Name = "pageDelivery";
            pageDelivery.Size = new Size(1004, 573);
            pageDelivery.TabIndex = 4;
            pageDelivery.Visible = false;
            // 
            // pageSuppliers
            // 
            pageSuppliers.BackColor = Color.White;
            pageSuppliers.Dock = DockStyle.Fill;
            pageSuppliers.ForeColor = Color.FromArgb(17, 24, 39);
            pageSuppliers.Location = new Point(20, 20);
            pageSuppliers.Name = "pageSuppliers";
            pageSuppliers.Size = new Size(1004, 573);
            pageSuppliers.TabIndex = 5;
            pageSuppliers.Visible = false;
            // 
            // pageReports
            // 
            pageReports.BackColor = Color.White;
            pageReports.Dock = DockStyle.Fill;
            pageReports.ForeColor = Color.FromArgb(17, 24, 39);
            pageReports.Location = new Point(20, 20);
            pageReports.Name = "pageReports";
            pageReports.Size = new Size(1004, 573);
            pageReports.TabIndex = 6;
            pageReports.Visible = false;
            // 
            // pageUsers
            // 
            pageUsers.BackColor = Color.White;
            pageUsers.Dock = DockStyle.Fill;
            pageUsers.ForeColor = Color.FromArgb(17, 24, 39);
            pageUsers.Location = new Point(20, 20);
            pageUsers.Name = "pageUsers";
            pageUsers.Size = new Size(1004, 573);
            pageUsers.TabIndex = 7;
            pageUsers.Visible = false;
            // 
            // pnlTitle
            // 
            pnlTitle.BackColor = Color.White;
            pnlTitle.Controls.Add(lblTitle);
            pnlTitle.Controls.Add(lblAlert);
            pnlTitle.Dock = DockStyle.Top;
            pnlTitle.Location = new Point(0, 0);
            pnlTitle.Name = "pnlTitle";
            pnlTitle.Size = new Size(1044, 68);
            pnlTitle.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(24, 0, 0, 0);
            lblTitle.Size = new Size(584, 68);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Dashboard";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAlert
            // 
            lblAlert.Dock = DockStyle.Right;
            lblAlert.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAlert.ForeColor = Color.FromArgb(185, 28, 28);
            lblAlert.Location = new Point(584, 0);
            lblAlert.Name = "lblAlert";
            lblAlert.Padding = new Padding(0, 0, 24, 0);
            lblAlert.Size = new Size(460, 68);
            lblAlert.TabIndex = 1;
            lblAlert.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlSide
            // 
            pnlSide.BackColor = Color.FromArgb(31, 41, 55);
            pnlSide.Controls.Add(pnlNav);
            pnlSide.Controls.Add(pnlUser);
            pnlSide.Controls.Add(pnlBrand);
            pnlSide.Dock = DockStyle.Left;
            pnlSide.Location = new Point(0, 0);
            pnlSide.Name = "pnlSide";
            pnlSide.Size = new Size(220, 681);
            pnlSide.TabIndex = 1;
            // 
            // pnlNav
            // 
            pnlNav.BackColor = Color.FromArgb(31, 41, 55);
            pnlNav.Controls.Add(btnDashboard);
            pnlNav.Controls.Add(btnInventory);
            pnlNav.Controls.Add(btnRequisition);
            pnlNav.Controls.Add(btnPurchasing);
            pnlNav.Controls.Add(btnDelivery);
            pnlNav.Controls.Add(btnSuppliers);
            pnlNav.Controls.Add(btnReports);
            pnlNav.Controls.Add(btnUsers);
            pnlNav.Dock = DockStyle.Fill;
            pnlNav.FlowDirection = FlowDirection.TopDown;
            pnlNav.Location = new Point(0, 148);
            pnlNav.Name = "pnlNav";
            pnlNav.Padding = new Padding(0, 8, 0, 0);
            pnlNav.Size = new Size(220, 373);
            pnlNav.TabIndex = 0;
            pnlNav.WrapContents = false;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(31, 41, 55);
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 65, 81);
            btnDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 65, 81);
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = Color.FromArgb(209, 213, 219);
            btnDashboard.Location = new Point(0, 8);
            btnDashboard.Margin = new Padding(0);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(220, 42);
            btnDashboard.TabIndex = 0;
            btnDashboard.Tag = "Dashboard";
            btnDashboard.Text = "   Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnInventory
            // 
            btnInventory.BackColor = Color.FromArgb(31, 41, 55);
            btnInventory.Cursor = Cursors.Hand;
            btnInventory.FlatAppearance.BorderSize = 0;
            btnInventory.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 65, 81);
            btnInventory.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 65, 81);
            btnInventory.FlatStyle = FlatStyle.Flat;
            btnInventory.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnInventory.ForeColor = Color.FromArgb(209, 213, 219);
            btnInventory.Location = new Point(0, 50);
            btnInventory.Margin = new Padding(0);
            btnInventory.Name = "btnInventory";
            btnInventory.Size = new Size(220, 42);
            btnInventory.TabIndex = 1;
            btnInventory.Tag = "Inventory";
            btnInventory.Text = "   Inventory";
            btnInventory.TextAlign = ContentAlignment.MiddleLeft;
            btnInventory.UseVisualStyleBackColor = false;
            btnInventory.Click += btnInventory_Click;
            // 
            // btnRequisition
            // 
            btnRequisition.BackColor = Color.FromArgb(31, 41, 55);
            btnRequisition.Cursor = Cursors.Hand;
            btnRequisition.FlatAppearance.BorderSize = 0;
            btnRequisition.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 65, 81);
            btnRequisition.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 65, 81);
            btnRequisition.FlatStyle = FlatStyle.Flat;
            btnRequisition.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRequisition.ForeColor = Color.FromArgb(209, 213, 219);
            btnRequisition.Location = new Point(0, 92);
            btnRequisition.Margin = new Padding(0);
            btnRequisition.Name = "btnRequisition";
            btnRequisition.Size = new Size(220, 42);
            btnRequisition.TabIndex = 2;
            btnRequisition.Tag = "Requisition";
            btnRequisition.Text = "   Requisition";
            btnRequisition.TextAlign = ContentAlignment.MiddleLeft;
            btnRequisition.UseVisualStyleBackColor = false;
            btnRequisition.Click += btnRequisition_Click;
            // 
            // btnPurchasing
            // 
            btnPurchasing.BackColor = Color.FromArgb(31, 41, 55);
            btnPurchasing.Cursor = Cursors.Hand;
            btnPurchasing.FlatAppearance.BorderSize = 0;
            btnPurchasing.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 65, 81);
            btnPurchasing.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 65, 81);
            btnPurchasing.FlatStyle = FlatStyle.Flat;
            btnPurchasing.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPurchasing.ForeColor = Color.FromArgb(209, 213, 219);
            btnPurchasing.Location = new Point(0, 134);
            btnPurchasing.Margin = new Padding(0);
            btnPurchasing.Name = "btnPurchasing";
            btnPurchasing.Size = new Size(220, 42);
            btnPurchasing.TabIndex = 3;
            btnPurchasing.Tag = "Purchasing";
            btnPurchasing.Text = "   Purchasing";
            btnPurchasing.TextAlign = ContentAlignment.MiddleLeft;
            btnPurchasing.UseVisualStyleBackColor = false;
            btnPurchasing.Click += btnPurchasing_Click;
            // 
            // btnDelivery
            // 
            btnDelivery.BackColor = Color.FromArgb(31, 41, 55);
            btnDelivery.Cursor = Cursors.Hand;
            btnDelivery.FlatAppearance.BorderSize = 0;
            btnDelivery.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 65, 81);
            btnDelivery.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 65, 81);
            btnDelivery.FlatStyle = FlatStyle.Flat;
            btnDelivery.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelivery.ForeColor = Color.FromArgb(209, 213, 219);
            btnDelivery.Location = new Point(0, 176);
            btnDelivery.Margin = new Padding(0);
            btnDelivery.Name = "btnDelivery";
            btnDelivery.Size = new Size(220, 42);
            btnDelivery.TabIndex = 4;
            btnDelivery.Tag = "Delivery";
            btnDelivery.Text = "   Delivery";
            btnDelivery.TextAlign = ContentAlignment.MiddleLeft;
            btnDelivery.UseVisualStyleBackColor = false;
            btnDelivery.Click += btnDelivery_Click;
            // 
            // btnSuppliers
            // 
            btnSuppliers.BackColor = Color.FromArgb(31, 41, 55);
            btnSuppliers.Cursor = Cursors.Hand;
            btnSuppliers.FlatAppearance.BorderSize = 0;
            btnSuppliers.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 65, 81);
            btnSuppliers.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 65, 81);
            btnSuppliers.FlatStyle = FlatStyle.Flat;
            btnSuppliers.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSuppliers.ForeColor = Color.FromArgb(209, 213, 219);
            btnSuppliers.Location = new Point(0, 218);
            btnSuppliers.Margin = new Padding(0);
            btnSuppliers.Name = "btnSuppliers";
            btnSuppliers.Size = new Size(220, 42);
            btnSuppliers.TabIndex = 5;
            btnSuppliers.Tag = "Suppliers";
            btnSuppliers.Text = "   Suppliers";
            btnSuppliers.TextAlign = ContentAlignment.MiddleLeft;
            btnSuppliers.UseVisualStyleBackColor = false;
            btnSuppliers.Click += btnSuppliers_Click;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.FromArgb(31, 41, 55);
            btnReports.Cursor = Cursors.Hand;
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 65, 81);
            btnReports.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 65, 81);
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReports.ForeColor = Color.FromArgb(209, 213, 219);
            btnReports.Location = new Point(0, 260);
            btnReports.Margin = new Padding(0);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(220, 42);
            btnReports.TabIndex = 6;
            btnReports.Tag = "Reports";
            btnReports.Text = "   Reports";
            btnReports.TextAlign = ContentAlignment.MiddleLeft;
            btnReports.UseVisualStyleBackColor = false;
            btnReports.Click += btnReports_Click;
            // 
            // btnUsers
            // 
            btnUsers.BackColor = Color.FromArgb(31, 41, 55);
            btnUsers.Cursor = Cursors.Hand;
            btnUsers.FlatAppearance.BorderSize = 0;
            btnUsers.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 65, 81);
            btnUsers.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 65, 81);
            btnUsers.FlatStyle = FlatStyle.Flat;
            btnUsers.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUsers.ForeColor = Color.FromArgb(209, 213, 219);
            btnUsers.Location = new Point(0, 302);
            btnUsers.Margin = new Padding(0);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(220, 42);
            btnUsers.TabIndex = 7;
            btnUsers.Tag = "Users";
            btnUsers.Text = "   Users";
            btnUsers.TextAlign = ContentAlignment.MiddleLeft;
            btnUsers.UseVisualStyleBackColor = false;
            btnUsers.Click += btnUsers_Click;
            // 
            // pnlUser
            // 
            pnlUser.BackColor = Color.FromArgb(31, 41, 55);
            pnlUser.Controls.Add(lblUserName);
            pnlUser.Controls.Add(lblUserRole);
            pnlUser.Controls.Add(btnNotifications);
            pnlUser.Controls.Add(btnLogout);
            pnlUser.Dock = DockStyle.Bottom;
            pnlUser.FlowDirection = FlowDirection.TopDown;
            pnlUser.Location = new Point(0, 521);
            pnlUser.Name = "pnlUser";
            pnlUser.Padding = new Padding(16, 12, 16, 12);
            pnlUser.Size = new Size(220, 160);
            pnlUser.TabIndex = 1;
            pnlUser.WrapContents = false;
            // 
            // lblUserName
            // 
            lblUserName.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserName.ForeColor = Color.White;
            lblUserName.Location = new Point(19, 12);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(188, 24);
            lblUserName.TabIndex = 0;
            lblUserName.Text = "Full name";
            // 
            // lblUserRole
            // 
            lblUserRole.ForeColor = Color.FromArgb(156, 163, 175);
            lblUserRole.Location = new Point(19, 36);
            lblUserRole.Name = "lblUserRole";
            lblUserRole.Size = new Size(188, 26);
            lblUserRole.TabIndex = 1;
            lblUserRole.Text = "Role";
            // 
            // btnNotifications
            // 
            btnNotifications.BackColor = Color.White;
            btnNotifications.Cursor = Cursors.Hand;
            btnNotifications.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnNotifications.FlatAppearance.MouseDownBackColor = Color.FromArgb(229, 231, 235);
            btnNotifications.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnNotifications.FlatStyle = FlatStyle.Flat;
            btnNotifications.ForeColor = Color.FromArgb(17, 24, 39);
            btnNotifications.Location = new Point(16, 62);
            btnNotifications.Margin = new Padding(0, 0, 0, 8);
            btnNotifications.Name = "btnNotifications";
            btnNotifications.Size = new Size(188, 36);
            btnNotifications.TabIndex = 2;
            btnNotifications.Text = "Notifications";
            btnNotifications.UseVisualStyleBackColor = false;
            btnNotifications.Click += btnNotifications_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.White;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnLogout.FlatAppearance.MouseDownBackColor = Color.FromArgb(229, 231, 235);
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.FromArgb(17, 24, 39);
            btnLogout.Location = new Point(16, 106);
            btnLogout.Margin = new Padding(0, 0, 0, 8);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(188, 36);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Log out";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // pnlBrand
            // 
            pnlBrand.BackColor = Color.FromArgb(31, 41, 55);
            pnlBrand.Controls.Add(picLogo);
            pnlBrand.Dock = DockStyle.Top;
            pnlBrand.Location = new Point(0, 0);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Size = new Size(220, 148);
            pnlBrand.TabIndex = 2;
            // 
            // picLogo
            // 
            picLogo.Location = new Point(45, 10);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(130, 130);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // timerRefresh
            // 
            timerRefresh.Interval = 30000;
            timerRefresh.Tick += timerRefresh_Tick;
            // 
            // MainForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1264, 681);
            Controls.Add(pnlMain);
            Controls.Add(pnlSide);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.FromArgb(17, 24, 39);
            MinimumSize = new Size(1100, 700);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "357 Motorcycle Parts and Accessories Shop - Procurement and Inventory System";
            FormClosed += MainForm_FormClosed;
            Load += MainForm_Load;
            pnlMain.ResumeLayout(false);
            pnlHost.ResumeLayout(false);
            pnlTitle.ResumeLayout(false);
            pnlSide.ResumeLayout(false);
            pnlNav.ResumeLayout(false);
            pnlUser.ResumeLayout(false);
            pnlBrand.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMain;
        private Panel pnlHost;
        private DashboardControl pageDashboard;
        private InventoryControl pageInventory;
        private RequisitionControl pageRequisition;
        private PurchasingControl pagePurchasing;
        private DeliveryControl pageDelivery;
        private SuppliersControl pageSuppliers;
        private ReportsControl pageReports;
        private UsersControl pageUsers;
        private Panel pnlTitle;
        private Label lblTitle;
        private Label lblAlert;
        private Panel pnlSide;
        private FlowLayoutPanel pnlNav;
        private Button btnDashboard;
        private Button btnInventory;
        private Button btnRequisition;
        private Button btnPurchasing;
        private Button btnDelivery;
        private Button btnSuppliers;
        private Button btnReports;
        private Button btnUsers;
        private FlowLayoutPanel pnlUser;
        private Label lblUserName;
        private Label lblUserRole;
        private Button btnNotifications;
        private Button btnLogout;
        private Panel pnlBrand;
        private PictureBox picLogo;
        private System.Windows.Forms.Timer timerRefresh;
    }
}