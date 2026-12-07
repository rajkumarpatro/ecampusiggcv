using System;
using System.Web.UI.WebControls;

public partial class Studentindex : System.Web.UI.Page
{ 
    UIHelper uiHelper = new UIHelper();

    protected void Page_Load(object sender, EventArgs e)
    {
         
    }

    protected void RedirectStudent(object sender, EventArgs e)
    {
        LinkButton btn = (LinkButton)sender;
        string userType = btn.CommandArgument;  
        string targetPage = btn.CommandName;     
         
        string encryptedValue = uiHelper.EncryptData(userType);
         
        string urlParam = Server.UrlEncode(encryptedValue);

        if (targetPage == "Login")
        {
            Response.Redirect(string.Format("StudentLogin.aspx?type={0}", urlParam));
        }
        else
        {
            Response.Redirect(string.Format("AdmissionRegistration.aspx?type={0}", urlParam));
        }
    }
     


}
