using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Web.UI;

public partial class admissionform_print : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    SendMsg msg = new SendMsg();
    public string registrationDate = "";
    public string father = "";
    public string studentName = "";
    public string admissionclass = "";
    public string rid = "";
    public string subjects = "";
    public string registrationType = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["student"] == null)
            {
                Response.Redirect("index.aspx");
                return;
            }

            DataTable dtStudent = Session["student"] as DataTable;

            if (dtStudent == null || dtStudent.Rows.Count == 0)
            {
                Response.Redirect("index.aspx");
                return;
            }

            DataRow row = dtStudent.Rows[0];

            // 1. Get Registration ID (QueryString or Session)
            string rid = string.Empty;

            if (Request.QueryString["rid"] != null)
            {
                rid = uiHelper.Decrypt(Request.QueryString["rid"]);
            }
            else if (dtStudent.Columns.Contains("REGISTRATION_ID"))
            {
                rid = row["REGISTRATION_ID"].ToString();
            }

            // 2. Get Student Type (Regular / Private)
            string studentType = "REGULAR"; // Default

            if (Request.QueryString["StudentType"] != null)
            {
                studentType = Request.QueryString["StudentType"].ToString();
            }
            else if (dtStudent.Columns.Contains("STUDENT_TYPE") && row["STUDENT_TYPE"] != DBNull.Value)
            {
                studentType = row["STUDENT_TYPE"].ToString();
            }
            else if (Session["StudentType"] != null)
            {
                studentType = Session["StudentType"].ToString();
            }

            // 3. Fetch details dynamically
            if (!string.IsNullOrEmpty(rid))
            {
                Getdetails(rid, studentType);
                this.Title = "Registration Id - " + rid;
            }
        }
    }
    protected void Getdetails(string rid, string studentType = "REGULAR")
    {
        try
        {
            string regType = studentType.Trim().ToUpper();
            bool isPrivate = (regType == "PVT" || regType == "PRIVATE");

            // 1. Dynamic Stored Procedure for Student Details
            string spDetailsName = isPrivate
                ? "SP_PVT_ADMISSION_DETAILS_BY_REGISTRATION_ID"
                : "SP_ADMISSION_DETAILS_BY_REGISTRATION_ID";

            DataTable dt_details = new DataTable();

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(spDetailsName, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@REGISTRATION_ID", SqlDbType.Int) { Value = Convert.ToInt32(rid) });

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt_details);
                    }
                }
            }

            if (dt_details.Rows.Count > 0)
            {
                DataRow dr = dt_details.Rows[0];

                if (string.IsNullOrEmpty(dr["PHOTOPATH"].ToString()))
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "photoAlert", "alert('Form Not Completed, Please upload photo first')", true);
                }

                lbl_subjects.Text = dt_details.Columns.Contains("COMBINATION_SUBJECTS") ? dr["COMBINATION_SUBJECTS"].ToString() : "";
                lbl_father.Text = dt_details.Columns.Contains("FATHERNAME") ? dr["FATHERNAME"].ToString() : "";
                lbl_studentName.Text = dt_details.Columns.Contains("STUDENT_NAME") ? dr["STUDENT_NAME"].ToString() : "";
                lbl_admissionclass.Text = dt_details.Columns.Contains("CourseName") ? dr["CourseName"].ToString() : "";
                lbl_studenttype.Text = dt_details.Columns.Contains("STUDENT_TYPE") ? dr["STUDENT_TYPE"].ToString().ToUpper() : studentType.ToUpper();
                lbl_id.Text = dt_details.Columns.Contains("REGISTRATION_ID") ? dr["REGISTRATION_ID"].ToString() : rid;
                lbl_abcid.Text = dt_details.Columns.Contains("ABC_ID") ? dr["ABC_ID"].ToString() : "";
                lbl_part.Text = dt_details.Columns.Contains("SEMESTER") ? dr["SEMESTER"].ToString() : "";
                lbl_dob_words.Text = dt_details.Columns.Contains("PHYSICALLY") ? dr["PHYSICALLY"].ToString() : "";
                lbl_district.Text = dt_details.Columns.Contains("DIST_NAME") ? dr["DIST_NAME"].ToString() : "";
                lbl_minority.Text = dt_details.Columns.Contains("MINORITY") ? dr["MINORITY"].ToString() : "";
                lbl_domicile.Text = dt_details.Columns.Contains("DOMICILE") ? dr["DOMICILE"].ToString() : "";
                lbl_religion.Text = dt_details.Columns.Contains("RELIGION") ? dr["RELIGION"].ToString() : "";
                lbl_category.Text = dt_details.Columns.Contains("CATEGORY") ? dr["CATEGORY"].ToString() : "";
                lbl_bpl.Text = dt_details.Columns.Contains("BPL") ? dr["BPL"].ToString() : "";
                lbl_gender.Text = dt_details.Columns.Contains("GENDER") ? dr["GENDER"].ToString() : "";
                lbl_dob.Text = dt_details.Columns.Contains("DOB") ? dr["DOB"].ToString() : "";
                lbl_marital.Text = dt_details.Columns.Contains("MARITAL_STATUS") ? dr["MARITAL_STATUS"].ToString() : "";
                lbl_bloodgroup.Text = dt_details.Columns.Contains("BLOOD_GROUP") ? dr["BLOOD_GROUP"].ToString() : "";
                lbl_mother.Text = dt_details.Columns.Contains("MOTHERNAME") ? dr["MOTHERNAME"].ToString() : "";
                lbl_address.Text = dt_details.Columns.Contains("ADDRESS") ? dr["ADDRESS"].ToString() : "";
                lbl_localaddress.Text = dt_details.Columns.Contains("LOCAL_ADDRESS") ? dr["LOCAL_ADDRESS"].ToString() : "";
                lbl_emailid.Text = dt_details.Columns.Contains("E_MAIL") ? dr["E_MAIL"].ToString() : "";
                lbl_mobile.Text = dt_details.Columns.Contains("MOBILENO") ? dr["MOBILENO"].ToString() : "";
                lbl_aadharnumber.Text = dt_details.Columns.Contains("ADHARNUMBER") ? dr["ADHARNUMBER"].ToString() : "";
                lbl_study_medium.Text = dt_details.Columns.Contains("STUDY_MEDIUM") ? dr["STUDY_MEDIUM"].ToString() : "";

                string photoPathFromDb = (dt_details.Columns.Contains("PHOTOPATH") && dr["PHOTOPATH"] != DBNull.Value)? dr["PHOTOPATH"].ToString(): string.Empty;
                img_photo.ImageUrl = GetValidPhotoUrl(photoPathFromDb);
            }

            // 2. Dynamic Stored Procedure for Passing Exams
            string spPassingName = isPrivate
                ? "SP_GET_PVT_PASSING_EXAMS_BY_REGISTRATION_ID"
                : "SP_GET_PASSING_EXAMS_BY_REGISTRATION_ID";

            DataTable dt_passing = new DataTable();

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(spPassingName, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@REGISTRATION_ID", rid);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt_passing);
                    }
                }
            }

            // ================= SUBJECTS =================
            int regId = Convert.ToInt32(rid);
            int sem = 0;

            if (dt_details.Rows.Count > 0 && dt_details.Columns.Contains("SEMESTER"))
            {
                int.TryParse(dt_details.Rows[0]["SEMESTER"].ToString(), out sem);
            }

            // Pass studentType to GetSelectedSubject 
            GetSelectedSubject(regId, sem, studentType);
            if (dt_passing.Rows.Count > 0)
            {
                gv_passing_exam.Visible = true;
                gv_passing_exam.DataSource = dt_passing;
                gv_passing_exam.DataBind();
            }
            else
            {
                gv_passing_exam.Visible = false;
            }

            // COURSE GRID
            DataTable dt_course = new DataTable();

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                string query_course = @"
                SELECT 
                    A.COURSE_ID, 
                    C.CourseName 
                FROM ADMISSION_COURSE AS A 
                INNER JOIN tbl_Course C 
                    ON A.COURSE_ID = C.CourseId 
                WHERE REGISTRATION_ID = @REGISTRATION_ID 
                ORDER BY CourseName";

                using (SqlCommand cmd = new SqlCommand(query_course, con))
                {
                    cmd.Parameters.AddWithValue("@REGISTRATION_ID", rid);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt_course);
                    }
                }
            }

            gv_course.DataSource = dt_course;
            gv_course.DataBind();
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(
                this,
                this.GetType(),
                "errorAlert",
                "alert('Error : " + ee.Message.Replace("'", "") + "')",
                true
            );
        }
    }
    private string GetValidPhotoUrl(string basePhotoPath)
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
     
    private void GetSelectedSubject(int registrationId, int semester, string studentType)
    {
        try
        {
            DataTable dt = new DataTable();
            bool isPrivate = (!string.IsNullOrEmpty(studentType) && studentType.ToUpper().Contains("PRIVATE"));

            string spName = isPrivate ? "SP_GET_PVT_SELECTED_SUBJECTS" : "SP_GET_SELECTED_SUBJECTS";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            using (SqlCommand cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@REGISTRATION_ID", SqlDbType.Int).Value = registrationId;
                cmd.Parameters.Add("@SEMESTER", SqlDbType.Int).Value = semester;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            if (dt.Rows.Count > 0)
            {
                grid_subjects.Visible = true;
                grid_subjects.DataSource = dt;
                grid_subjects.DataBind();
                lblSubjects.Visible = true;
            }
            else
            {
                grid_subjects.Visible = false;
                lblSubjects.Visible = false;
            }
        }
        catch (Exception ex)
        {
            grid_subjects.Visible = false;
            lblSubjects.Visible = false;
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "SubjectError", "alert('Error loading subjects: " + ex.Message.Replace("'", "\\'") + "')", true);
        }
    }

    protected void btn_back_Click(object sender, EventArgs e)
    {
        Response.Redirect("ExamStudent.aspx");
    }

}
