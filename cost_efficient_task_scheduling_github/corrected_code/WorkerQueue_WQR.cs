// Worker queue example: show active employees and their assigned task counts.
// Confirm column names and status values with the real schema.
using System;
using System.Data;

public partial class WQR : System.Web.UI.Page
{
    private readonly Connection_Class db = new Connection_Class();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) BindQueue();
    }

    private void BindQueue()
    {
        const string sql = @"SELECT Username, Designation, Status
            FROM emp_details WHERE Status = 'Active' ORDER BY Username";
        grdWQR.DataSource = db.Table(sql);
        grdWQR.DataBind();
    }
}
