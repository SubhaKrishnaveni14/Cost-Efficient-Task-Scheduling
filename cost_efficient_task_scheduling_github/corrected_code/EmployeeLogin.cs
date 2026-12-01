// Employee login example. Verify table/column names and password-hash format.
// Use parameterized query; do not compare plaintext passwords.
using System;
using System.Data.SqlClient;

public partial class EmployeeLogin : System.Web.UI.Page
{
    private readonly Connection_Class db = new Connection_Class();

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        const string sql = "SELECT Password FROM emp_details WHERE Username = @username";
        object stored = db.Scalar(sql, new SqlParameter("@username", txtUsername.Text.Trim()));

        if (stored != null && Helper.VerifyPassword(txtPassword.Text, stored.ToString()))
        {
            Session["Employee"] = txtUsername.Text.Trim();
            Response.Redirect("EmployeeHome.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
        else
        {
            lblMsg.Text = "Invalid username or password.";
        }
    }
}
