namespace Shop357.UI
{
    partial class LoginForm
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
            pnlLeft = new Panel();
            picLogo = new PictureBox();
            lblSystem = new Label();
            pnlRight = new Panel();
            lblWelcome = new Label();
            lblSubtitle = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnLogin = new Button();
            lblHint = new Label();
            pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlRight.SuspendLayout();
            SuspendLayout();
            //
            // pnlLeft
            //
            pnlLeft.BackColor = Color.FromArgb(31, 41, 55);
            pnlLeft.Controls.Add(picLogo);
            pnlLeft.Controls.Add(lblSystem);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(280, 420);
            pnlLeft.TabIndex = 1;
            //
            // picLogo
            //
            picLogo.BackColor = Color.Transparent;
            picLogo.Location = new Point(20, 56);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(240, 240);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            //
            // lblSystem
            //
            lblSystem.AutoSize = false;
            lblSystem.ForeColor = Color.FromArgb(156, 163, 175);
            lblSystem.Location = new Point(0, 312);
            lblSystem.Name = "lblSystem";
            lblSystem.Size = new Size(280, 28);
            lblSystem.TabIndex = 1;
            lblSystem.Text = "Procurement and Inventory System";
            lblSystem.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pnlRight
            //
            pnlRight.BackColor = Color.White;
            pnlRight.Controls.Add(lblWelcome);
            pnlRight.Controls.Add(lblSubtitle);
            pnlRight.Controls.Add(lblUsername);
            pnlRight.Controls.Add(txtUsername);
            pnlRight.Controls.Add(lblPassword);
            pnlRight.Controls.Add(txtPassword);
            pnlRight.Controls.Add(btnLogin);
            pnlRight.Controls.Add(lblHint);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(280, 0);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(440, 420);
            pnlRight.TabIndex = 0;
            //
            // lblWelcome
            //
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(17, 24, 39);
            lblWelcome.Location = new Point(40, 40);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(185, 32);
            lblWelcome.TabIndex = 4;
            lblWelcome.Text = "Welcome back";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblSubtitle.Location = new Point(42, 86);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(120, 19);
            lblSubtitle.TabIndex = 5;
            lblSubtitle.Text = "Log in to continue";
            //
            // lblUsername
            //
            lblUsername.AutoSize = true;
            lblUsername.ForeColor = Color.FromArgb(107, 114, 128);
            lblUsername.Location = new Point(42, 130);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(68, 19);
            lblUsername.TabIndex = 6;
            lblUsername.Text = "Username";
            //
            // txtUsername
            //
            txtUsername.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(42, 154);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(330, 27);
            txtUsername.TabIndex = 0;
            //
            // lblPassword
            //
            lblPassword.AutoSize = true;
            lblPassword.ForeColor = Color.FromArgb(107, 114, 128);
            lblPassword.Location = new Point(42, 200);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(65, 19);
            lblPassword.TabIndex = 7;
            lblPassword.Text = "Password";
            //
            // txtPassword
            //
            txtPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(42, 224);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(330, 27);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            //
            // btnLogin
            //
            btnLogin.BackColor = Color.FromArgb(234, 88, 12);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderColor = Color.FromArgb(234, 88, 12);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(42, 282);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(330, 44);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Log in";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            //
            // lblHint
            //
            lblHint.AutoSize = true;
            lblHint.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHint.ForeColor = Color.FromArgb(107, 114, 128);
            lblHint.Location = new Point(42, 346);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(260, 30);
            lblHint.TabIndex = 8;
            lblHint.Text = "First time? Run Database\\Shop357DB.sql in SSMS,\r\nthen log in with owner / owner123.";
            //
            // LoginForm
            //
            AcceptButton = btnLogin;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            ClientSize = new Size(720, 420);
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            ForeColor = Color.FromArgb(17, 24, 39);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "357 Motorcycle Parts - Log in";
            pnlLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLeft;
        private PictureBox picLogo;
        private Label lblSystem;
        private Panel pnlRight;
        private Label lblWelcome;
        private Label lblSubtitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblHint;
    }
}