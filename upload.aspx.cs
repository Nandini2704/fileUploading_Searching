using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Web;

namespace DocumentPortal
{
    public partial class upload : System.Web.UI.Page
    {
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            string cs = ConfigurationManager.ConnectionStrings["FileDBConnection"].ConnectionString;

            if (!FileUpload1.HasFile)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "⚠️ Please select a file first.";
                return;
            }

            // Validate file type — only PDF
            string fileExtension = Path.GetExtension(FileUpload1.FileName).ToLower();
            string contentType = FileUpload1.PostedFile.ContentType.ToLower();

            if (fileExtension != ".pdf" || !contentType.Contains("pdf"))
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "❌ Only PDF files are allowed.";
                return;
            }

            try
            {
                // Folder path for uploads (create this folder inside your project)
                string folderPath = Server.MapPath("~/Uploads/");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string fileName = Path.GetFileName(FileUpload1.FileName);
                string fullPath = Path.Combine(folderPath, fileName);

                // Save file on server
                FileUpload1.SaveAs(fullPath);

                // Save info to DB
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string query = @"INSERT INTO dbo.files
                                    (PBNo, Department, Designation, Name, Description, FilePath, FileName)
                                    VALUES (@PBNo, @Department, @Designation, @Name, @Description, @FilePath, @FileName)";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@PBNo", txtPBNo.Text.Trim());
                    cmd.Parameters.AddWithValue("@Department", txtDepartment.Text.Trim());
                    cmd.Parameters.AddWithValue("@Designation", txtDesignation.Text.Trim());
                    cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@FilePath", "~/Uploads/" + fileName);
                    cmd.Parameters.AddWithValue("@FileName", fileName);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "✅ PDF uploaded successfully!";
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "❌ Error: " + ex.Message;
            }
        }
    }
}
