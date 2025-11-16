using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace DocumentPortal
{
    public partial class Dashboard : System.Web.UI.Page
    {
        string connString = ConfigurationManager.ConnectionStrings["FileDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadAllFiles();
            }
        }

        private void LoadAllFiles()
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                string query = "SELECT  FileName, Description, FilePath FROM files";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                GridViewFiles.DataSource = dt;
                GridViewFiles.DataBind();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                lblMessage.Text = "Enter a description to search.";
                LoadAllFiles();
                return;
            }

            using (SqlConnection con = new SqlConnection(connString))
            {
                string query = "SELECT  FileName, Description, FilePath FROM files WHERE Description LIKE @keyword";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                GridViewFiles.DataSource = dt;
                GridViewFiles.DataBind();

                lblMessage.Text = dt.Rows.Count == 0 ? "No matching files found." : "";
            }
        }
    }
}
