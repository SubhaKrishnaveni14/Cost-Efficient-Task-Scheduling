// Admin employee grid examples: bind, edit, cancel, update.
// Replace table and control names as needed in the matching .aspx markup.
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class AdminEmployee : System.Web.UI.Page
{
    private readonly Connection_Class db = new Connection_Class();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) BindEmployees();
    }

    private void BindEmployees()
    {
        const string sql = @"SELECT Eid, Username, Designation, Employeerole,
            Experience, Email, Address, Contact, Status FROM emp_details";
        grdEmployee.DataSource = db.Table(sql);
        grdEmployee.DataBind();
    }

    protected void grdEmployee_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdEmployee.EditIndex = e.NewEditIndex;
        BindEmployees();
    }

    protected void grdEmployee_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdEmployee.EditIndex = -1;
        BindEmployees();
    }

    protected void grdEmployee_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdEmployee.PageIndex = e.NewPageIndex;
        BindEmployees();
    }

    // Use parameterized SQL in RowUpdating after mapping the actual edit controls.
}
