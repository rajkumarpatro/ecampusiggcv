using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admissiondischargereport : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    AdmissionHelper admissionHelper = new AdmissionHelper();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["admin"] != null)
            {
                DataTable dt_admin = Session["admin"] as DataTable;

                admissionHelper.setAllSession(ddl_year);
                admissionHelper.setAdmissionClassType(ddl_admissionclasstype);
                admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
                admissionHelper.setCombinationSubject(ddl_combination, ddl_admissionclass.SelectedValue);
                ddl_combination.Items.Insert(0, new ListItem("Select", "0"));

                for (int i = 1; i <= 8; i++)
                {
                    ddl_semester.Items.Add(new ListItem(i.ToString(), i.ToString()));
                }
            }
            else
            {
                Response.Redirect("adminlogin.aspx");
            }


        }
    }
     
    protected void ddl_admissionclasstype_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);

        if (ddl_admissionclasstype.SelectedValue == "PG")
        {
            div_combination.Visible = false;
        }
        else
        {
            div_combination.Visible = true;
        }
    }

    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setCombinationEnabledSubject(ddl_combination, ddl_admissionclass.SelectedValue);
    }

    private DataTable GetAdmissionDischargeReport()
    {
        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand("SP_ADMISSION_DISCHARGE_REPORT", con))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REGISTRATION_YEAR", Convert.ToInt32(ddl_year.SelectedValue));
            cmd.Parameters.AddWithValue("@REGISTRATION_TYPE", ddl_admissionclasstype.SelectedValue);
            cmd.Parameters.AddWithValue("@COURSE_ID", Convert.ToInt32(ddl_admissionclass.SelectedValue));
            cmd.Parameters.AddWithValue("@COMBINATION", string.IsNullOrEmpty(ddl_combination.SelectedValue) || ddl_combination.SelectedValue == "0" ? DBNull.Value : (object)ddl_combination.SelectedValue);
            cmd.Parameters.AddWithValue("@SEMESTER", Convert.ToInt32(ddl_semester.SelectedValue));

            DataTable dt = new DataTable();
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                da.Fill(dt);

            return dt;
        }
    }
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;

        try
        {
            DataTable dt = GetAdmissionDischargeReport();
            gv_dischargereport.DataSource = dt;
            gv_dischargereport.DataBind();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('" + HttpUtility.JavaScriptStringEncode(ex.Message) + "');", true);
        }
    }

    protected void btn_download_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = GetAdmissionDischargeReport();

            if (dt.Rows.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('No Data Found');", true);
                return;
            }

            if (dt.Columns.Count > 0 && dt.Columns[0].ColumnName != "S.No")
            {
                dt.Columns.Add("S.No", typeof(int)).SetOrdinal(0);

                for (int i = 0; i < dt.Rows.Count; i++)
                    dt.Rows[i]["S.No"] = i + 1;
            }

            string fileName = "Regular_Admission_And_Withdrawal_Register_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xlsx";

            ExcelExportHelper.ExportDataTableToXlsx(Response, dt, "AdmissionWithdrawalRegister", fileName);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('" + HttpUtility.JavaScriptStringEncode(ex.Message) + "');", true);
        }
    }

    public override void VerifyRenderingInServerForm(Control control)
    { 
    }

}