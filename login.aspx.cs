using System;

namespace trail
{
    public partial class login : System.Web.UI.Page
    {
        protected void BtnLogin_Click(object sender, EventArgs e)
        {
            string designation = txtDesignation.Text.Trim();

            if (string.IsNullOrEmpty(designation))
            {
                lblMessage.Text = "Please enter designation.";
                return;
            }

            // store designation in session
            Session["Designation"] = designation;

            Response.Redirect("Dashboard.aspx");
        }
    }
}
