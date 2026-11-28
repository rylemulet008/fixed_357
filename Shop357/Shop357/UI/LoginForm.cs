using Microsoft.Data.SqlClient;
using Shop357.Data;

namespace Shop357.UI;

/// <summary>
/// The login screen. The layout (panels, labels, text boxes, button) lives in LoginForm.Designer.cs,
/// so you can edit it visually: double-click LoginForm.cs in Solution Explorer, or right-click it and choose View Designer.
/// This file only holds the logic.
/// </summary>
public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();

        // Things the designer cannot set (they come from the program's built-in logo and theme).
        if (Branding.AppIcon != null) Icon = Branding.AppIcon;
        if (Branding.Logo != null) picLogo.Image = Branding.Logo;
        Ui.Style(btnLogin, BtnKind.Primary); // adds the hover colours
        btnLogin.Font = Theme.Bold;
    }

    void btnLogin_Click(object sender, EventArgs e) => DoLogin();

    void DoLogin()
    {
        var username = txtUsername.Text.Trim();
        if (username == "" || txtPassword.Text == "")
        {
            Ui.Warn("Enter your username and password.");
            return;
        }

        try
        {
            var dt = Db.Query(
                "SELECT UserId, Username, FullName, Role FROM Users WHERE Username = @u AND PasswordHash = @p AND IsActive = 1",
                Db.P("@u", username), Db.P("@p", Ui.Hash(txtPassword.Text)));

            if (dt.Rows.Count == 0)
            {
                Ui.Warn("Wrong username or password.");
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            var r = dt.Rows[0];
            Session.UserId = Convert.ToInt32(r["UserId"]);
            Session.Username = Convert.ToString(r["Username"]);
            Session.FullName = Convert.ToString(r["FullName"]);
            Session.Role = Convert.ToString(r["Role"]);
            DialogResult = DialogResult.OK;
        }
        catch (SqlException ex)
        {
            Ui.Error("Cannot connect to the database.\n\n" +
                     "1. Make sure SQL Server Express is running.\n" +
                     "2. Run Database\\Shop357DB.sql in SSMS.\n" +
                     "3. If your instance is not called SQLEXPRESS, change ConnectionString in Data\\Db.cs.\n\n" +
                     "Details: " + ex.Message);
        }
    }
}