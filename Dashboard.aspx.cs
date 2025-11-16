using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace trail
{
    public partial class Dashboard : Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["FileDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string designation = Session["Designation"] as string;

                if (designation == null)
                {
                    Response.Redirect("login.aspx");
                }

                BindFiles(designation);
            }
        }

        private void BindFiles(string designation)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "SELECT FileName, Description FROM files WHERE Designation = @Designation";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Designation", designation);

                con.Open();
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                con.Close();

                rptFiles.DataSource = dt;
                rptFiles.DataBind();
            }
        }

        protected void rptFiles_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Download")
            {
                string fileName = e.CommandArgument.ToString();
                string filePath = Server.MapPath("~/Uploads/" + fileName);

                if (File.Exists(filePath))
                {
                    Response.ContentType = "application/pdf";
                    Response.AppendHeader("Content-Disposition", "attachment; filename=" + fileName);
                    Response.TransmitFile(filePath);
                    Response.End();
                }
            }
        }
    }
}
