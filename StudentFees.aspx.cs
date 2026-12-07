using System;
using System.Data;
using System.Data.SqlClient;

public partial class StudentFees : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    AdmissionHelper admissionHelper = new AdmissionHelper();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
             
        }  
    }

  
}