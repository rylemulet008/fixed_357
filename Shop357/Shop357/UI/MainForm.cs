using Shop357.Data;

namespace Shop357.UI;

/// <summary>Main window: dark sidebar on the left, page title + current page on the right.</summary>
public partial class MainForm : Form
{
    public bool LoggedOut;

    static readonly Font NavFont = new Font("Segoe UI", 10.5f);
    static readonly Font NavFontBold = new Font("Segoe UI", 10.5f, FontStyle.Bold);

    readonly Dictionary<string, Control> _pages = new Dictionary<string, Control>();
    readonly Dictionary<string, Button> _navButtons = new Dictionary<string, Button>();
    string _current = "";

    public MainForm()
    {
        InitializeComponent();

        if (Branding.AppIcon != null) Icon = Branding.AppIcon;

        var logo = Branding.Picture(130);
        if (logo != null)
        {
            picLogo.Image = logo.Image;
        }
        else
        {
            picLogo.Visible = false;
            pnlBrand.Height = 92;
            pnlBrand.Controls.Add(new Label
            {
                Text = "Parts & Accessories Shop",
                ForeColor = Color.FromArgb(156, 163, 175),
                Font = Theme.Small,
                AutoSize = true,
                Location = new Point(20, 56),
            });
            pnlBrand.Controls.Add(new Label
            {
                Text = "357 MOTORCYCLE",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(18, 26),
            });
        }

        lblUserName.Text = Session.FullName;
        lblUserRole.Text = Session.Role;

        Ui.Style(btnNotifications, BtnKind.Normal);
        Ui.Style(btnLogout, BtnKind.Normal);

        pageDashboard.Navigate = GoTo;

        RegisterPage("Dashboard", pageDashboard, btnDashboard);
        RegisterPage("Inventory", pageInventory, btnInventory);
        RegisterPage("Requisition", pageRequisition, btnRequisition);
        RegisterPage("Purchasing", pagePurchasing, btnPurchasing);
        RegisterPage("Delivery", pageDelivery, btnDelivery);
        RegisterPage("Suppliers", pageSuppliers, btnSuppliers);
        RegisterPage("Reports", pageReports, btnReports);

        if (Session.IsOwner)
        {
            RegisterPage("Users", pageUsers, btnUsers);
        }
        else
        {
            btnUsers.Visible = false;
            pageUsers.Visible = false;
        }
    }

    void RegisterPage(string name, Control page, Button navButton)
    {
        _pages[name] = page;
        _navButtons[name] = navButton;
    }

    /// <summary>Opens a page by name (also used by the dashboard tiles).</summary>
    void GoTo(string name)
    {
        if (!_pages.ContainsKey(name)) return;
        _current = name;

        foreach (var kv in _pages) kv.Value.Visible = kv.Key == name;

        foreach (var kv in _navButtons)
        {
            bool on = kv.Key == name;
            kv.Value.BackColor = on ? Theme.Accent : Theme.Sidebar;
            kv.Value.ForeColor = on ? Color.White : Color.FromArgb(209, 213, 219);
            kv.Value.FlatAppearance.MouseOverBackColor = on ? Theme.Accent : Theme.SidebarHover;
            kv.Value.Font = on ? NavFontBold : NavFont;
        }

        lblTitle.Text = name;
        RefreshCurrent();
    }

    void RefreshCurrent()
    {
        try
        {
            if (_pages.TryGetValue(_current, out var page) && page is IRefreshable r)
                r.RefreshData();
            RefreshBadges();
        }
        catch (Exception ex)
        {
            Ui.Error("Could not load this screen.\n\n" + ex.Message);
        }
    }

    void RefreshBadges()
    {
        try
        {
            int unread = NotificationsForm.UnreadCount();
            btnNotifications.Text = unread > 0 ? $"Notifications ({unread})" : "Notifications";
            if (unread > 0) Ui.Style(btnNotifications, BtnKind.Primary);
            else Ui.Style(btnNotifications, BtnKind.Normal);

            int low = Db.ScalarInt("SELECT COUNT(*) FROM Products WHERE IsActive = 1 AND Quantity <= MinStock");
            lblAlert.Text = low > 0 ? $"Low-stock alert: {low} item(s) at or below minimum" : "";
        }
        catch
        {
            // Ignore: the timer should never crash the app if the database is briefly unreachable.
        }
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        GoTo("Dashboard");
        timerRefresh.Start();
    }

    private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
    {
        timerRefresh.Stop();
    }

    private void btnDashboard_Click(object sender, EventArgs e) => GoTo("Dashboard");
    private void btnInventory_Click(object sender, EventArgs e) => GoTo("Inventory");
    private void btnRequisition_Click(object sender, EventArgs e) => GoTo("Requisition");
    private void btnPurchasing_Click(object sender, EventArgs e) => GoTo("Purchasing");
    private void btnDelivery_Click(object sender, EventArgs e) => GoTo("Delivery");
    private void btnSuppliers_Click(object sender, EventArgs e) => GoTo("Suppliers");
    private void btnReports_Click(object sender, EventArgs e) => GoTo("Reports");
    private void btnUsers_Click(object sender, EventArgs e) => GoTo("Users");

    private void btnNotifications_Click(object sender, EventArgs e)
    {
        using var f = new NotificationsForm();
        f.ShowDialog(this);
        RefreshBadges();
    }

    private void btnLogout_Click(object sender, EventArgs e)
    {
        if (!Ui.Confirm("Log out now?")) return;
        LoggedOut = true;
        Session.Clear();
        Close();
    }

    private void timerRefresh_Tick(object sender, EventArgs e)
    {
        RefreshBadges();
    }
}