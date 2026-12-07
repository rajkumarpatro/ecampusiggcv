using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ApplicationStatus : System.Web.UI.Page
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
                ddl_verifiedby.Items.Clear();
                ddl_verifiedby.Items.Insert(0, new ListItem(dt_admin.Rows[0]["User_fullname"].ToString(), dt_admin.Rows[0]["User_id"].ToString()));
            }
            else
            {
                Response.Redirect("adminlogin.aspx");
            }
            admissionHelper.setAdmissionAllClassWithoutCourseTypeFilter(ddl_admissionclass);
            ddl_part.Items.Clear();
            ddl_part.Items.Insert(0, new ListItem("1", "1"));
            ddl_part.Items.Insert(1, new ListItem("3", "3"));
            ddl_part.Items.Insert(2, new ListItem("5", "5"));
            ddl_part.Items.Insert(3, new ListItem("7", "7"));

            string status = Request.QueryString["st"].ToString();
            string regyear = Request.QueryString["y"].ToString();
            string course = Request.QueryString["c"].ToString();
            string part = Request.QueryString["p"].ToString();

            ddl_admissionclass.SelectedValue = course;
            ddl_searchverify.SelectedValue = status;
            ddl_part.SelectedValue = part;
            lblRegistrationType.Text = admissionHelper.GetRegistrationTypeByCourseID(Convert.ToInt32(course));
            admissionHelper.setCombinationSubject(ddl_combination, ddl_admissionclass.SelectedValue);
            ddl_combination.Items.Insert(0, new ListItem("Select", "0"));
            if (!checkAllowedForVerification(Convert.ToInt32(ddl_verifiedby.SelectedValue), Convert.ToInt32(course)))
            {
                lbl_message.Text = "You are not allowed to check " + ddl_admissionclass.SelectedItem.Text + " list";
                
                btn_download.Visible = false;
                btn_submit.Visible = false;
                return;
            }
            SearchList();
        }
    }
     
    private bool checkAllowedForVerification(int userId, int courseId)
    {
        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            string query = @"SELECT CourseId
                         FROM tbl_User_Course
                         WHERE User_id = @User_id
                         AND CourseId = @CourseId";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@User_id", SqlDbType.Int).Value = userId;
                cmd.Parameters.Add("@CourseId", SqlDbType.Int).Value = courseId;

                DataTable dt = new DataTable();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }

                return dt.Rows.Count > 0;
            }
        }
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        SearchList();
    }

  
    protected void SearchList()
    {
        try
        {
            int courseId = Convert.ToInt32(ddl_admissionclass.SelectedValue);
            int regYear = Convert.ToInt32(Request.QueryString["y"]);
            int semester = Convert.ToInt32(ddl_part.SelectedValue);

            string status = ddl_searchverify.SelectedValue;

            string query = @"
SELECT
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
    CONVERT(VARCHAR(10),A.FEES_DATE,105) AS FEES_DATE,
    A.PAID_AMT,
    A.DOCUMENT_VERIFICATION,
    C.CourseName,
    CONVERT(VARCHAR(10),A.DOCUMENT_VERIFY_DATE,105) AS DOCUMENT_VERIFY_DATE,
    A.MERIT_PERCENTAGE,
    A.EXTRA_PERCENTAGE,
    A.PERCENTAGE,
    A.SCHOOL_COLLEGE
FROM ADMISSION A
INNER JOIN ADMISSION_SEMESTER ASS
ON A.REGISTRATION_ID=ASS.REGISTRATION_ID
INNER JOIN tbl_Course C
ON ASS.COURSE_ID=C.CourseId
WHERE
A.REGISTRATION_YEAR=@REGISTRATION_YEAR
AND A.SEMESTER=@SEMESTER
AND ASS.COURSE_ID=@COURSE_ID
AND A.ADMISSION_CANCEL IS NULL";

            if (ddl_combination.SelectedValue != "0")
            {
                query += " AND A.COMBINATION=@COMBINATION";
            }

            if (status == "Verified")
            {
                query += " AND ISNULL(A.DOCUMENT_VERIFICATION,'NO')='YES'";
            }
            else if (status == "Paid")
            {
                query += @" AND ISNULL(A.DOCUMENT_VERIFICATION,'NO')='YES'
                        AND ISNULL(A.FEES_PAID,'NO')='YES'";
            }
            else if (status == "Unpaid")
            {
                query += @" AND ISNULL(A.DOCUMENT_VERIFICATION,'NO')='YES'
                        AND ISNULL(A.FEES_PAID,'NO')<>'YES'";
            }

            // Date Filter
            DateTime fromDate;
            if (DateTime.TryParseExact(
                txt_from.Text.Trim(),
                "dd-MM-yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out fromDate))
            {
                query += " AND CAST(A.REGISTRATION_DATE AS DATE)>=@FROMDATE";
            }

            DateTime toDate;
            if (DateTime.TryParseExact(
                txt_to.Text.Trim(),
                "dd-MM-yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out toDate))
            {
                query += " AND CAST(A.REGISTRATION_DATE AS DATE)<=@TODATE";
            }

            // Order By
            string orderBy = ddl_orderby.SelectedValue;

            if (string.IsNullOrEmpty(orderBy))
                orderBy = "A.STUDENT_NAME";

            query += " ORDER BY " + orderBy;

            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@REGISTRATION_YEAR", regYear);
                    cmd.Parameters.AddWithValue("@SEMESTER", semester);
                    cmd.Parameters.AddWithValue("@COURSE_ID", courseId);

                    if (ddl_combination.SelectedValue != "0")
                    {
                        cmd.Parameters.AddWithValue("@COMBINATION", ddl_combination.SelectedValue);
                    }

                    if (DateTime.TryParseExact(
                        txt_from.Text.Trim(),
                        "dd-MM-yyyy",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None,
                        out fromDate))
                    {
                        cmd.Parameters.AddWithValue("@FROMDATE", fromDate.Date);
                    }

                    if (DateTime.TryParseExact(
                        txt_to.Text.Trim(),
                        "dd-MM-yyyy",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None,
                        out toDate))
                    {
                        cmd.Parameters.AddWithValue("@TODATE", toDate.Date);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            gv_admission.DataSource = dt;
            gv_admission.DataBind();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                "",
                "alert('" + ex.Message.Replace("'", "") + "');",
                true);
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
        string FileName = "Application Status-" + Request.QueryString["st"].ToString() + ".xls";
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

    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setCombinationSubject(ddl_combination, ddl_admissionclass.SelectedValue);
        ddl_combination.Items.Insert(0, new ListItem("Select", "0"));
    }

}