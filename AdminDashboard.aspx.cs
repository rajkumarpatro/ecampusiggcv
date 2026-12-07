using System;
using System.Data;
using System.Data.SqlClient;

public partial class AdminDashboard : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    AdmissionHelper admissionHelper = new AdmissionHelper();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["admin"] != null)
            {
                DataTable dt_admin = Session["admin"] as DataTable;
            }
            else
            {
                Response.Redirect("adminlogin.aspx");
            }

            admissionHelper.setAllSession(ddl_session);
            GetClassWiseAdmited();
        }
    }

    protected void GetClassWiseAdmited()
    {
        try
        {
            DataTable dt_admission = new DataTable();

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.StoredProcedure;
                     
                    if (ddl_registrationType.SelectedValue == "PG" && ddl_semester.SelectedValue == "1")
                    {
                        cmd.CommandText = "SP_PG_ADMISSION_SUMMARY";
                    }
                    else
                    {
                        cmd.CommandText = "SP_ADMISSION_SUMMARY";
                    }
                     
                    cmd.Parameters.AddWithValue("@REGISTRATION_YEAR", Convert.ToInt32(ddl_session.SelectedValue));
                    cmd.Parameters.AddWithValue("@REGISTRATION_TYPE", ddl_registrationType.SelectedValue);
                    cmd.Parameters.AddWithValue("@SEMESTER", Convert.ToInt32(ddl_semester.SelectedValue));

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt_admission);
                    }
                }
            }

            gv_classwiseadmited.DataSource = dt_admission;
            gv_classwiseadmited.DataBind();

            if (dt_admission.Rows.Count > 0 && gv_classwiseadmited.FooterRow != null)
            {
                // Cells[2]: Total Label
                gv_classwiseadmited.FooterRow.Cells[2].Text = "Total";

                // Column-wise Totals
                gv_classwiseadmited.FooterRow.Cells[3].Text = dt_admission.Compute("SUM(Merit)", "").ToString();     // Cells[3]: MERIT
                gv_classwiseadmited.FooterRow.Cells[4].Text = dt_admission.Compute("SUM(VERIFIED)", "").ToString();  // Cells[4]: DOCUMENT VERIFICATION
                gv_classwiseadmited.FooterRow.Cells[5].Text = dt_admission.Compute("SUM(REG)", "").ToString();       // Cells[5]: REGISTRATIONS
                gv_classwiseadmited.FooterRow.Cells[6].Text = dt_admission.Compute("SUM(ADMITTED)", "").ToString();  // Cells[6]: ADMITTED
                gv_classwiseadmited.FooterRow.Cells[7].Text = dt_admission.Compute("SUM(NOTPAID)", "").ToString();   // Cells[7]: NOTPAID
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }

    protected void ddl_session_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetClassWiseAdmited();
    }

    protected void ddl_registrationType_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetClassWiseAdmited();
    }

    protected void ddl_semester_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetClassWiseAdmited();
    }
}