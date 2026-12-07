using System;
using System.Web.UI;

public partial class Home : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["User_id"] == null)
        {
            Response.Redirect("AdminLogin.aspx");
        }

        if (!IsPostBack)
        {
            lbl_name.Text = Session["User_name"].ToString();

            lbl_type.Text = Session["User_type"].ToString();
        }

    }
    protected void lnkLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        Session.Abandon();

        Response.Redirect("AdminLogin.aspx");
    }

}