using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DocumentPortal
{
    public partial class Search : Page
    {
        protected void BtnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                lblMessage.Text = "Please enter a keyword to search.";
                GridView1.DataSource = null;
                GridView1.DataBind();
                return;
            }

            string connectionString = ConfigurationManager.ConnectionStrings["FileDBConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT Id, PBNo, Department, Designation, Name, Description, FileName, UploadedAt, FilePath
                                 FROM dbo.files
                                 WHERE PBNo LIKE @kw OR Department LIKE @kw OR Designation LIKE @kw 
                                       OR Name LIKE @kw OR Description LIKE @kw OR FileName LIKE @kw";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        GridView1.DataSource = dt;
                        GridView1.DataBind();
                        ViewState["SearchResults"] = dt;
                        lblMessage.Text = dt.Rows.Count + " record(s) found.";
                    }
                    else
                    {
                        GridView1.DataSource = null;
                        GridView1.DataBind();
                        lblMessage.Text = "No records found.";
                    }
                }
            }
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Download")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                hdnRowIndex.Value = rowIndex.ToString();
                pnlVerify.Visible = true;
            }
        }

        protected void btnVerify_Click(object sender, EventArgs e)
        {
            string pbNo = txtVerifyPBNo.Text.Trim();
            string designation = txtVerifyDesignation.Text.Trim();

            if (string.IsNullOrEmpty(pbNo) && string.IsNullOrEmpty(designation))
            {
                lblVerifyMessage.Text = "Please enter PBNo or Designation.";
                return;
            }

            DataTable dt = ViewState["SearchResults"] as DataTable;
            if (dt == null)
            {
                lblVerifyMessage.Text = "No search results found.";
                return;
            }

            int rowIndex = Convert.ToInt32(hdnRowIndex.Value);
            if (rowIndex >= dt.Rows.Count)
            {
                lblVerifyMessage.Text = "Invalid file selected.";
                return;
            }

            string filePB = dt.Rows[rowIndex]["PBNo"].ToString();
            string fileDesig = dt.Rows[rowIndex]["Designation"].ToString();
            string filePath = dt.Rows[rowIndex]["FilePath"].ToString();

            // verification check
            if (pbNo.Equals(filePB, StringComparison.OrdinalIgnoreCase) ||
                designation.Equals(fileDesig, StringComparison.OrdinalIgnoreCase))
            {
                string fullPath = Server.MapPath(filePath);
                if (File.Exists(fullPath))
                {
                    Response.Clear();
                    Response.ContentType = "application/octet-stream";
                    Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(fullPath));
                    Response.TransmitFile(fullPath);
                    Response.End();
                }
                else
                {
                    lblVerifyMessage.Text = "File not found on server.";
                }
            }
            else
            {
                lblVerifyMessage.Text = "Verification failed. PBNo or Designation does not match.";
            }
        }
    }
}
