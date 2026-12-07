using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Testing : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    AdmissionHelper admissionHelper = new AdmissionHelper();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            admissionHelper.setAdmissionClassType(ddl_admissionclasstype);
            admissionHelper.setAdmissionEnabledClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
            ddl_admissionclass.Items.Insert(0, new ListItem("Select", "0"));
        }
    }

    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setCombinationEnabledSubject(ddl_combinationtest, ddl_admissionclass.SelectedValue);
        //ddl_combination.Items.Insert(0, new ListItem("Select", "0"));
    }
    
  

}