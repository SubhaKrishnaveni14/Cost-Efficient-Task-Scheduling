// Task allocation example: insert a task using parameterized SQL.
// Adjust the controls/table columns to match the original database.
using System;
using System.Data.SqlClient;

public partial class Task_Alloc : System.Web.UI.Page
{
    private readonly Connection_Class db = new Connection_Class();

    protected void btnAllocate_Click(object sender, EventArgs e)
    {
        if (Session["Admin"] == null)
        {
            Response.Redirect("AdminLogin.aspx");
            return;
        }

        const string sql = @"INSERT INTO Task
            (TaskName, TaskDescription, AssignedEmployee, DueDate, Status)
            VALUES (@Name, @Description, @Employee, @DueDate, @Status)";

        int inserted = db.NonQuery(sql,
            new SqlParameter("@Name", txtTaskName.Text.Trim()),
            new SqlParameter("@Description", txtDescription.Text.Trim()),
            new SqlParameter("@Employee", ddlEmployee.SelectedValue),
            new SqlParameter("@DueDate", DateTime.Parse(txtDueDate.Text)),
            new SqlParameter("@Status", "Assigned"));

        lblMsg.Text = inserted > 0 ? "Task allocated successfully." : "Task allocation failed.";
    }
}
