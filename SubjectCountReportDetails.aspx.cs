using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class SubjectCountReportDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["admin"] == null)
            {
                Response.Redirect("adminlogin.aspx");
                return;
            }

            string courseName = Request.QueryString["courseName"];
            string semester = Request.QueryString["semester"];
            string typeName = Request.QueryString["typeName"];
            string subjectName = Request.QueryString["subjectName"];

            lblMsg.Text = courseName + " Sem-" + semester + ", " + typeName + " - " + subjectName;

            SearchList();
        }
    }
    protected void SearchList()
    {
        try
        { 
            int courseId = Convert.ToInt32(Request.QueryString["courseId"]);
            int semester = Convert.ToInt32(Request.QueryString["semester"]);
            int typeId = Convert.ToInt32(Request.QueryString["typeId"]);
            int subjectId = Convert.ToInt32(Request.QueryString["subjectId"]);
            int regYear = Convert.ToInt32(Request.QueryString["regyear"]);
             
            SqlParameter[] param = new SqlParameter[]
            {
            new SqlParameter("@COURSE_ID", courseId),
            new SqlParameter("@SEMESTER", semester),
            new SqlParameter("@TYPE_ID", typeId),
            new SqlParameter("@SUBJECT_ID", subjectId),
            new SqlParameter("@REGISTRATION_YEAR", regYear)
            };
             
            DataTable dt_admission = new DataTable();

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand("SP_SUBJECT_TYPE_REPORT_DETAILS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                     
                    if (param != null)
                    {
                        cmd.Parameters.AddRange(param);
                    }

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt_admission);
                    }
                }
            }
             
            gv_admission.DataSource = dt_admission;
            gv_admission.DataBind();
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in Search')", true);
        }
    }

    protected void btn_download_Click(object sender, EventArgs e)
    {
        if (gv_admission.Rows.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('No Data Found');", true);
            return;
        }

        DataTable dt = new DataTable();

        foreach (TableCell cell in gv_admission.HeaderRow.Cells)
            dt.Columns.Add(HttpUtility.HtmlDecode(cell.Text.Trim()));

       
        for (int r = 0; r < gv_admission.Rows.Count; r++)
        {
            GridViewRow row = gv_admission.Rows[r];
            DataRow dr = dt.NewRow();

            for (int i = 0; i < row.Cells.Count; i++)
                dr[i] = (i == 0) ? (r + 1).ToString() : HttpUtility.HtmlDecode(row.Cells[i].Text.Trim());

            dt.Rows.Add(dr);
        }

        string courseName = Request.QueryString["courseName"] ?? "Course";
        string semester = Request.QueryString["semester"] ?? "Semester";
        string subjectName = Request.QueryString["subjectName"] ?? "Subject";

        string fileName = string.Format("{0}-{1}-{2}_{3}.xlsx",
            courseName, semester, subjectName, DateTime.Now.ToString("yyyyMMdd_HHmm"));

        ExcelExportHelper.ExportDataTableToXlsx(Response, dt, "AdmissionReport", fileName);
    }
    
    public override void VerifyRenderingInServerForm(Control control)
    {
        //required to avoid the runtime error "  
        //Control 'GridView1' of type 'GridView' must be placed inside a form tag with runat=server."  
    }

}