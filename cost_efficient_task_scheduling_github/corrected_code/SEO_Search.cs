// Search page outline. Bind the search term with SQL parameters in the real implementation.
using System;
using System.Data.SqlClient;

public partial class SEO : System.Web.UI.Page
{
    private readonly Connection_Class db = new Connection_Class();

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        string term = txtSearch.Text.Trim();
        if (term.Length == 0)
        {
            lblMsg.Text = "Enter a search term.";
            return;
        }

        // TODO: Replace table/column names after schema verification.
        const string sql = "SELECT TaskId, TaskName, Status FROM Task WHERE TaskName LIKE @term";
        grdSearch.DataSource = db.Table(sql, new SqlParameter("@term", "%" + term + "%"));
        grdSearch.DataBind();
    }
}
