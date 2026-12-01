// ASP.NET Web Forms code-behind example. Requires AdminLogin.aspx controls:
// txtUsername, txtPassword, lblMsg, btnSignIn and a Web.config authentication setup.
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

public partial class AdminLogin : Page
{
    private readonly Connection_Class db = new Connection_Class();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) txtUsername.Focus();
    }

    protected void btnSignIn_Click(object sender, EventArgs e)
    {
        // Replace AdminUsers/column names with your verified database schema.
        const string sql = "SELECT PasswordHash FROM AdminUsers WHERE Username = @username";
        object result = db.Scalar(sql, new SqlParameter("@username", txtUsername.Text.Trim()));

        if (result != null && Helper.VerifyPassword(txtPassword.Text, result.ToString()))
        {
            Session["Admin"] = txtUsername.Text.Trim();
            Response.Redirect("AdminWelcome.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
        else
        {
            lblMsg.Text = "Invalid username or password.";
        }
    }
}
