using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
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

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
         
        string conn = Connection.My_Connection();

        using (SqlConnection con = new SqlConnection(conn))
        using (SqlCommand cmd = new SqlCommand("SP_ADMISSION_DISCHARGE_REPORT", con))
        {
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@REGISTRATION_YEAR", Convert.ToInt32(ddl_year.SelectedValue));
            cmd.Parameters.AddWithValue("@REGISTRATION_TYPE", ddl_admissionclasstype.SelectedValue);
            cmd.Parameters.AddWithValue("@COURSE_ID", Convert.ToInt32(ddl_admissionclass.SelectedValue));
            cmd.Parameters.AddWithValue("@COMBINATION", string.IsNullOrEmpty(ddl_combination.SelectedValue) ? DBNull.Value : (object)ddl_combination.SelectedValue);
            cmd.Parameters.AddWithValue("@SEMESTER", Convert.ToInt32(ddl_semester.SelectedValue));

            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                gv_dischargereport.DataSource = dt;
                gv_dischargereport.DataBind();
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

    protected void btn_download_Click(object sender, EventArgs e)
    { 
        Response.Clear();
        Response.Buffer = true;
        Response.AddHeader("content-disposition", "attachment;filename=Admission_And_Withdrawal_Register.xls");
        Response.Charset = "";
        Response.ContentType = "application/vnd.ms-excel";

        using (System.IO.StringWriter sw = new System.IO.StringWriter())
        {
            using (HtmlTextWriter hw = new HtmlTextWriter(sw))
            { 
                gv_dischargereport.HeaderStyle.BackColor = System.Drawing.Color.LightGray;

                gv_dischargereport.RenderControl(hw);

                Response.Output.Write(sw.ToString());
                Response.Flush();
                Response.End();
            }
        }
    }
     
    public override void VerifyRenderingInServerForm(Control control)
    { 
    }

}