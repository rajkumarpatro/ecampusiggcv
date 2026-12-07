using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdmissionCategoryReport : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    AdmissionHelper admissionHelper = new AdmissionHelper();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            admissionHelper.setAllSession(ddl_session);            
        }
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        GetStudentData();
    }

    protected void ddl_session_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetStudentData();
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
        string FileName = "Admission Category Report-" + ddl_session.SelectedValue + ".xls";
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

    protected void GetStudentData()
    {
        try
        {
            sp = new SqlParameter[1];

            sp[0] = new SqlParameter("@REGISTRATION_YEAR", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(ddl_session.SelectedValue);

            DataTable dt_details = new DataTable();

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand("SP_CATEGORY_WISE_ADMISSION_SUMMARY", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                     
                    if (sp != null)
                    {
                        foreach (SqlParameter parameter in sp)
                        {
                            cmd.Parameters.AddWithValue(
                                parameter.ParameterName,
                                parameter.Value ?? DBNull.Value
                            );
                        }
                    }

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt_details);
                    }
                }
            }
            gv_admission.DataSource = dt_details;
            gv_admission.DataBind();
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in Fill Grid<br>" + ee.Message + "')", true);
        }
    }
}