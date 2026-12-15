using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
public partial class Student : System.Web.UI.MasterPage
{
    UIHelper uiHelper = new UIHelper();
    public string studentName = "";
    public string courseName = "";
    public string photoPath = "";
    // Page-level variable declaration
    public string student_type = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["student"] != null)
        {
            DataTable dtStudent = Session["student"] as DataTable;

            if (dtStudent != null && dtStudent.Rows.Count > 0)
            {
                if (dtStudent.Columns.Contains("STUDENT_NAME"))
                {
                    studentName = dtStudent.Rows[0]["STUDENT_NAME"].ToString();
                }
                else
                {
                    studentName = "Student";
                }

                string regId = "";
                if (dtStudent.Columns.Contains("REGISTRATION_ID"))
                {
                    regId = dtStudent.Rows[0]["REGISTRATION_ID"].ToString();
                    lbl_regId.Text = dtStudent.Rows[0]["REGISTRATION_ID"].ToString();
                }
                
                if (dtStudent.Columns.Contains("STUDENT_TYPE"))
                {
                    student_type = dtStudent.Rows[0]["STUDENT_TYPE"].ToString();
                }
                else if (dtStudent.Columns.Contains("REGISTRATION_TYPE"))
                {
                    student_type = dtStudent.Rows[0]["REGISTRATION_TYPE"].ToString();
                }

                bool isPrivate = false;
                if (!string.IsNullOrEmpty(student_type))
                {
                    string cleanType = student_type.Trim().ToUpper();
                    isPrivate = (cleanType == "PVT" || cleanType == "PRIVATE");
                }
                string prefix = isPrivate ? "PVT" : "P";

                string basePhotoPath = "";
                if (dtStudent.Columns.Contains("PHOTOPATH"))
                {
                    basePhotoPath = dtStudent.Rows[0]["PHOTOPATH"].ToString();
                }

                if (string.IsNullOrWhiteSpace(basePhotoPath))
                {
                    basePhotoPath = "Admission/" + prefix + regId + ".jpg";
                }
                GetBasicDetails(Convert.ToInt32(lbl_regId.Text), isPrivate);
                photoPath = GetMasterPhotoUrl(basePhotoPath);
            }
        }
        else
        {
            Response.Redirect("StudentLogin.aspx");
        }
    }

    private void GetBasicDetails(int regId, bool isPrivate)
    {
        string admissionTable = isPrivate ? "PVT_ADMISSION" : "ADMISSION";
        string semesterTable = isPrivate ? "PVT_ADMISSION_SEMESTER" : "ADMISSION_SEMESTER"; // Zaroorat ke hisaab se check kar lein

        string query = string.Format(@"
        SELECT TOP 1 A.REGISTRATION_ID,
               A.COURSE_ID,
               A.SEMESTER,
               C.CourseName,
               A.REGISTRATION_TYPE,
               A.COMBINATION,
               A.COMBINATION_SUBJECTS,
               ASS.REGISTRATION_SEMESTER_ID
        FROM {0} A
        INNER JOIN {1} ASS ON A.REGISTRATION_ID = ASS.REGISTRATION_ID AND A.SEMESTER = ASS.SEMESTER
        INNER JOIN tbl_Course C ON A.COURSE_ID = C.CourseId
        WHERE A.REGISTRATION_ID = @REGISTRATION_ID
        ORDER BY ASS.REGISTRATION_SEMESTER_ID DESC", admissionTable, semesterTable);

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, con))
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            cmd.Parameters.Add("@REGISTRATION_ID", SqlDbType.Int).Value = regId;

            using (DataTable dt = new DataTable())
            {
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    lbl_semester.Text = dr["SEMESTER"].ToString();
                    lblCourseName.Text = dr["CourseName"].ToString();
                }
            }
        }
    }

    protected void lnkLogout_Click(object sender, EventArgs e)
    {
        string studentType = student_type ?? "";
        studentType = studentType.Trim();

        string cleanType = "";

        if (studentType.IndexOf("private", StringComparison.OrdinalIgnoreCase) >= 0 ||
            studentType.IndexOf("pvt", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            cleanType = "private";
        }
        else if (studentType.IndexOf("regular", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            cleanType = "regular";
        }

        Session.Clear();
        Session.Abandon();

        if (!string.IsNullOrEmpty(cleanType))
        {
            string encryptedType = uiHelper.EncryptData(cleanType);
            string urlParam = Server.UrlEncode(encryptedType);

            Response.Redirect("StudentLogin.aspx?type=" + urlParam, false);
        }
        else
        {
            Response.Redirect("StudentLogin.aspx", false);
        }

        Context.ApplicationInstance.CompleteRequest();
    }
    private string GetMasterPhotoUrl(string basePhotoPath)
    {
        if (string.IsNullOrWhiteSpace(basePhotoPath))
        {
            return ResolveUrl("~/images/no-img-avatar.png");
        }

        string cleanPath = basePhotoPath.TrimStart('~', '/', '\\');
        string physicalPath = Server.MapPath("~/" + cleanPath);

        if (File.Exists(physicalPath))
        {
            return ResolveUrl("~/" + cleanPath) + "?v=" + DateTime.Now.Ticks;
        }

        return "https://ecampus.iggcv.com/" + cleanPath + "?v=" + DateTime.Now.Ticks;
    }
    protected void btnLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        Session.Abandon();

        if (Request.QueryString["type"] != null)
        {
            string currentEncryptedType = Request.QueryString["type"].ToString();
            Response.Redirect("StudentLogin.aspx?type=" + Server.UrlEncode(currentEncryptedType));
        }
        else
        {
            Response.Redirect("StudentLogin.aspx");
        }
    }

    public static string workMode()
    {
        return "Test Mode";
    }


}