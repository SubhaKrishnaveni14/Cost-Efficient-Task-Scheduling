// Employee task submission outline.
// Validate task ownership, uploaded file type/size, and use a generated filename.
// Confirm Task and submission table fields from the original schema.
using System;
using System.IO;

public partial class Task_Download : System.Web.UI.Page
{
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Session["Employee"] == null)
        {
            Response.Redirect("EmployeeLogin.aspx");
            return;
        }

        if (!fileUpload.HasFile)
        {
            lblMsg.Text = "Select a file to submit.";
            return;
        }

        const int maxBytes = 10 * 1024 * 1024; // 10 MB example limit
        if (fileUpload.PostedFile.ContentLength <= 0 ||
            fileUpload.PostedFile.ContentLength > maxBytes)
        {
            lblMsg.Text = "File size is not allowed.";
            return;
        }

        string extension = Path.GetExtension(fileUpload.FileName).ToLowerInvariant();
        string[] allowed = { ".pdf", ".docx", ".txt", ".csv", ".zip" };
        if (Array.IndexOf(allowed, extension) < 0)
        {
            lblMsg.Text = "File type is not allowed.";
            return;
        }

        string safeName = Guid.NewGuid().ToString("N") + extension;
        string folder = Server.MapPath("~/Uploads/");
        Directory.CreateDirectory(folder);
        fileUpload.SaveAs(Path.Combine(folder, safeName));

        // TODO: Save task ID, employee, generated filename, and submission timestamp
        // to a database using a parameterized INSERT; verify employee owns task.
        lblMsg.Text = "Upload saved. Database record step must be completed.";
    }
}
