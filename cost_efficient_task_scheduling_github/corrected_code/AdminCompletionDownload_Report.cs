// Report/download module outline.
// Report query and download formats must be confirmed from the original application.
using System;
using System.Data;

public partial class Admin_Download : System.Web.UI.Page
{
    private readonly Connection_Class db = new Connection_Class();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("AdminLogin.aspx");
            return;
        }
        if (!IsPostBack) BindCompletedTasks();
    }

    private void BindCompletedTasks()
    {
        const string sql = @"SELECT TaskId, TaskName, AssignedEmployee, DueDate, Status
            FROM Task WHERE Status = 'Completed' ORDER BY DueDate";
        grdCompleted.DataSource = db.Table(sql);
        grdCompleted.DataBind();
    }
}
