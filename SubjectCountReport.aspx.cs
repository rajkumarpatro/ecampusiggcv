using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class SubjectCountReport : System.Web.UI.Page
{
    AdmissionHelper admissionHelper = new AdmissionHelper();
    UIHelper uiHelper = new UIHelper();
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
            admissionHelper.setAllAdmissionPart(ddl_semester);
            admissionHelper.setAllSession(ddl_session);
            uiHelper.setSujectType(ddl_type);
        }
    }

    public DataTable GetSubjectTypeReport(int semester, int registrationYear, int typeId)
    {
        DataTable resultTable = new DataTable();

        string connectionString = Connection.My_Connection();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            using (SqlCommand cmd = new SqlCommand("SP_SUBJECT_TYPE_REPORT", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Add parameters
                cmd.Parameters.AddWithValue("@SEMESTER", semester);
                cmd.Parameters.AddWithValue("@REGISTRATION_YEAR", registrationYear);
                cmd.Parameters.AddWithValue("@TYPE_ID", typeId);

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(resultTable);
                }
            }
        }
        return resultTable;
    }


    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            int sem = Convert.ToInt32(ddl_semester.SelectedValue);
            int type = Convert.ToInt32(ddl_type.SelectedValue);
            int session = Convert.ToInt32(ddl_session.SelectedValue);
            gv_report.DataSource = GetSubjectTypeReport(sem, session, type);
            gv_report.DataBind();
        }
        catch (Exception ex)
        {

            lbl_error.Text = "Error while generate report "+ex.Message;
        }
        
    }

    protected void btn_download_Click(object sender, EventArgs e)
    {
        if (gv_report.Rows.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('No Data Found');", true);
            return;
        }

        DataTable dt = new DataTable();

        foreach (TableCell cell in gv_report.HeaderRow.Cells)
            dt.Columns.Add(HttpUtility.HtmlDecode(cell.Text.Trim()));
         
        for (int r = 0; r < gv_report.Rows.Count; r++)
        {
            GridViewRow row = gv_report.Rows[r];
            DataRow dr = dt.NewRow();

            for (int i = 0; i < row.Cells.Count; i++)
                dr[i] = (i == 0) ? (r + 1).ToString() : HttpUtility.HtmlDecode(row.Cells[i].Text.Trim());

            dt.Rows.Add(dr);
        }

        string fileName = "Regular_SubjectCountReport_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xlsx";

        ExcelExportHelper.ExportDataTableToXlsx(Response, dt, "SubjectCountReport", fileName);
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }
     
}