// Employee registration/admin insert example.
// Verify table and column names against your original database before using.
using System;
using System.Data.SqlClient;

public partial class EmployeeRegister : System.Web.UI.Page
{
    private readonly Connection_Class db = new Connection_Class();

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string passwordHash = Helper.HashPassword(txtPassword.Text);
        const string sql = @"INSERT INTO emp_details
            (Username, Password, Designation, Employeerole, Experience, Email,
             Address, Contact, Photo, Status)
            VALUES (@Username, @Password, @Designation, @Role, @Experience,
             @Email, @Address, @Contact, @Photo, @Status)";

        var parameters = new SqlParameter[]
        {
            new SqlParameter("@Username", txtEmployeename.Text.Trim()),
            new SqlParameter("@Password", passwordHash),
            new SqlParameter("@Designation", ddlDesignation.SelectedValue),
            new SqlParameter("@Role", txtEmployeeRole.Text.Trim()),
            new SqlParameter("@Experience", txtExperience.Text.Trim()),
            new SqlParameter("@Email", txtEmail.Text.Trim()),
            new SqlParameter("@Address", txtAddress.Text.Trim()),
            new SqlParameter("@Contact", txtContact.Text.Trim()),
            new SqlParameter("@Photo", DBNull.Value), // Save validated upload path here.
            new SqlParameter("@Status", "Active")
        };
        int rows = db.NonQuery(sql, parameters);
        lblMsg.Text = rows == 1 ? "Employee registered." : "Registration failed.";
    }
}
