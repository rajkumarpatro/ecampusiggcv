using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PVTSubjectCountReportDetails : System.Web.UI.Page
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
                using (SqlCommand cmd = new SqlCommand("SP_PVT_SUBJECT_TYPE_REPORT_DETAILS", con))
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

    public override void VerifyRenderingInServerForm(Control control)
    {
        //required to avoid the runtime error "  
        //Control 'GridView1' of type 'GridView' must be placed inside a form tag with runat=server."  
    }

    protected void btn_download_Click(object sender, EventArgs e)
    {
        Response.Clear();
        Response.Buffer = true;
        Response.ClearContent();
        Response.ClearHeaders();
        Response.Charset = "";
        string FileName = Request.QueryString["courseName"].ToString() + "-" + Request.QueryString["semester"].ToString() + "-" + Request.QueryString["subjectName"].ToString() + ".xls";
        StringWriter strwritter = new StringWriter();
        HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        Response.ContentType = "application/vnd.ms-excel";
        Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);
        gv_admission.GridLines = GridLines.Both;
        gv_admission.HeaderStyle.Font.Bold = true;
        gv_admission.RenderControl(htmltextwrtter);
        Response.Write(strwritter.ToString());
        Response.End();
    }
}