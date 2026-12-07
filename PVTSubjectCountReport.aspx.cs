using System;
using System.Data.SqlClient;
using System.Data;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.IO;
using System.Drawing;

public partial class PVTSubjectCountReport : System.Web.UI.Page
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
            using (SqlCommand cmd = new SqlCommand("SP_PVT_SUBJECT_TYPE_REPORT", conn))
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

    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }

    protected void btn_download_Click(object sender, EventArgs e)
    {
        if (gv_report.Rows.Count > 0)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=SubjectCountReport.xls");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            using (StringWriter sw = new StringWriter())
            {
                HtmlTextWriter hw = new HtmlTextWriter(sw);

                //To Export all pages
                gv_report.AllowPaging = false;
                //this.BindGrid();

                gv_report.HeaderRow.BackColor = Color.White;
                foreach (TableCell cell in gv_report.HeaderRow.Cells)
                {
                    cell.BackColor = gv_report.HeaderStyle.BackColor;
                }
                foreach (GridViewRow row in gv_report.Rows)
                {
                    row.BackColor = Color.White;
                    foreach (TableCell cell in row.Cells)
                    {
                        if (row.RowIndex % 2 == 0)
                        {
                            cell.BackColor = gv_report.AlternatingRowStyle.BackColor;
                        }
                        else
                        {
                            cell.BackColor = gv_report.RowStyle.BackColor;
                        }
                        cell.CssClass = "textmode";
                    }
                }

                gv_report.RenderControl(hw);

                //style to format numbers to string
                string style = @"<style> .textmode { } </style>";
                Response.Write(style);
                Response.Output.Write(sw.ToString());
                Response.Flush();
                Response.End();
            }
        }
    }
}