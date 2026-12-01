// Task list example for admin/employee views.
// Restrict rows by logged-in user for employee pages.
using System;
using System.Data;
using System.Data.SqlClient;

public partial class Task_View : System.Web.UI.Page
{
    private readonly Connection_Class db = new Connection_Class();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) BindTasks();
    }

    private void BindTasks()
    {
        const string sql = @"SELECT TaskId, TaskName, TaskDescription, AssignedEmployee,
            DueDate, Status FROM Task ORDER BY DueDate";
        grdTasks.DataSource = db.Table(sql);
        grdTasks.DataBind();
    }
}
