using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for Connection
/// </summary>
public class Connection
{
    public Connection()
    {

    }
    public static string My_Connection()
    {
        return ConfigurationManager.AppSettings["connect"].ToString();
    }
    public static string getDatabase()
    {
        return ConfigurationManager.AppSettings["database"].ToString();
    }
    public static string actionUrl()
    {
        return ConfigurationManager.AppSettings["actionUrl"].ToString();
    }
    public static string workingKey()
    {
        return ConfigurationManager.AppSettings["workingKey"].ToString();
    }
    public static string merchantId()
    {
        return ConfigurationManager.AppSettings["merchantId"].ToString();
    }
    public static string accessCode()
    {
        return ConfigurationManager.AppSettings["accessCode"].ToString();
    }
    public static string OtherFeesAccessCode()
    {
        return ConfigurationManager.AppSettings["otherFeesAccessCode"].ToString();
    }

}
