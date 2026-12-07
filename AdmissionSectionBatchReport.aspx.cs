using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdmissionSectionBatchReport : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    AdmissionHelper admissionHelper = new AdmissionHelper();
    sql_operations op = new sql_operations();
    SendMsg msg = new SendMsg();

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
             
                admissionHelper.setAllSession(ddl_year);
                GetAllSection();
                GetBatchbySection(Convert.ToInt32(ddl_section.SelectedValue));
             
            
        }
    }
    private void GetAllSection()
    {
        ddl_section.Items.Clear();
        DataTable dt = admissionHelper.getSection();
        ddl_section.DataSource = dt;
        ddl_section.DataValueField = "SECTION_ID";
        ddl_section.DataTextField = "SECTION";
        ddl_section.DataBind();
    }

    protected void ddl_section_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetBatchbySection(Convert.ToInt32(ddl_section.SelectedValue));
    }

    private void GetBatchbySection(int sectionId)
    {
        ddl_batch.Items.Clear();
        var batch = admissionHelper.getBatchbySection(sectionId);
        if (batch != null)
        {
            DataTable dt = batch;
            ddl_batch.DataSource = dt;
            ddl_batch.DataValueField = "BATCH_ID";
            ddl_batch.DataTextField = "BATCH";
            ddl_batch.DataBind();
            ddl_batch.Items.Insert(0, new ListItem("All", "0"));
        }

    }
    //private bool checkAllowedForVerification(int userId, int CourseId)
    //{
    //    sp = new SqlParameter[2];
    //    sp[0] = new SqlParameter("@User_id", SqlDbType.Int);
    //    sp[0].Value = userId;

    //    sp[1] = new SqlParameter("@CourseId", SqlDbType.Int);
    //    sp[1].Value = CourseId;
    //    var exist = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, "SELECT CourseId FROM tbl_User_Course WHERE User_id=@User_id AND CourseId=@CourseId", sp);
    //    if (exist.Rows.Count > 0)
    //        return true;

    //    return false;
    //}
    private bool checkAllowedForVerification(int userId, int courseId)
    {
        string query = "SELECT COUNT(*) FROM tbl_User_Course WHERE User_id=@uid AND CourseId=@cid";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@cid", courseId);

            con.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        SearchList();
    }

    //  protected void SearchList()
    //  {
    //      try
    //      {
    //          string str_where = "";
    //          if(ddl_batch.SelectedValue!="0")
    //          {
    //              str_where = " AND A.BATCH_ID="+Convert.ToInt32(ddl_batch.SelectedValue);
    //          }
    //          string str_query = "";

    //          str_query = @"SELECT A.SECTION_ID,A.BATCH_ID,S.SECTION, B.BATCH,
    //          A.REGISTRATION_ID, A.COMBINATION, A.COMBINATION_SUBJECTS, A.REGISTRATION_YEAR, 
    //          A.STUDENT_NAME, A.FATHERNAME, A.GENDER, A.CATEGORY, A.MOBILENO, 
    //          A.ADMISSION_NUMBER, A.FEES_PAID, CONVERT(VARCHAR(10),A.FEES_DATE, 105) FEES_DATE, A.PAID_AMT, 
    //          A.DOCUMENT_VERIFICATION, C.CourseName
    //      FROM 
    //          ADMISSION A
    //      INNER JOIN 
    //          tbl_Course C ON A.COURSE_ID = C.CourseId
    //INNER JOIN TBL_SECTION S ON A.SECTION_ID=S.SECTION_ID
    //INNER JOIN TBL_BATCH B ON A.BATCH_ID = B.BATCH_ID AND B.SECTION_ID=S.SECTION_ID
    //      WHERE A.FEES_PAID IS NOT NULL AND A.REGISTRATION_YEAR="+Convert.ToInt32(ddl_year.SelectedValue)+" AND A.SECTION_ID="+Convert.ToInt32(ddl_section.SelectedValue)+" "+str_where+" ORDER BY " + ddl_orderby.SelectedValue;



    //          DataTable dt_admission = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);
    //          gv_admission.DataSource = dt_admission;
    //          gv_admission.DataBind();
    //      }
    //      catch (Exception ee)
    //      {
    //          ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert(Error in Search)", true);
    //      }
    //  }

    protected void SearchList()
    {
        try
        {
            string query = @"
        SELECT 
            A.SECTION_ID,
            A.BATCH_ID,
            S.SECTION,
            B.BATCH,
            A.REGISTRATION_ID,
            A.COMBINATION,
            A.COMBINATION_SUBJECTS,
            A.REGISTRATION_YEAR,
            A.STUDENT_NAME,
            A.FATHERNAME,
            A.GENDER,
            A.CATEGORY,
            A.MOBILENO,
            A.ADMISSION_NUMBER,
            A.FEES_PAID,
            CONVERT(VARCHAR(10), A.FEES_DATE, 105) AS FEES_DATE,
            A.PAID_AMT,
            A.DOCUMENT_VERIFICATION,
            C.CourseName
        FROM ADMISSION A
        INNER JOIN tbl_Course C ON A.COURSE_ID = C.CourseId
        INNER JOIN TBL_SECTION S ON A.SECTION_ID = S.SECTION_ID
        INNER JOIN TBL_BATCH B ON A.BATCH_ID = B.BATCH_ID 
            AND B.SECTION_ID = S.SECTION_ID
        WHERE 
            A.FEES_PAID IS NOT NULL
            AND A.REGISTRATION_YEAR = @Year
            AND A.SECTION_ID = @Section";

            // Batch condition optional
            if (ddl_batch.SelectedValue != "0")
            {
                query += " AND A.BATCH_ID = @BatchId";
            }

            // Order By (Dropdown se aa raha hai, isliye validate karna better hota hai)
            query += " ORDER BY " + ddl_orderby.SelectedValue;


            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // Parameters
                    cmd.Parameters.AddWithValue("@Year", Convert.ToInt32(ddl_year.SelectedValue));
                    cmd.Parameters.AddWithValue("@Section", Convert.ToInt32(ddl_section.SelectedValue));

                    if (ddl_batch.SelectedValue != "0")
                    {
                        cmd.Parameters.AddWithValue("@BatchId", Convert.ToInt32(ddl_batch.SelectedValue));
                    }

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gv_admission.DataSource = dt;
                        gv_admission.DataBind();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(
                this,
                this.GetType(),
                "",
                "alert('Error in Search')",
                true
            );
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
        string FileName = "SectionBatchReport-"+ ddl_section.SelectedItem.Text + "-" + ddl_batch.SelectedItem.Text + ".xls";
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