using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdmissionRegistrationPart2 : System.Web.UI.Page
{
    SqlParameter[] sp = null; 
    UIHelper uiHelper = new UIHelper(); 
    AdmissionHelper admissionHelper = new AdmissionHelper();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["rid"] != null)
            { 
                lbl_id.Text = uiHelper.Decrypt(Request.QueryString["rid"]); 

                if (Request.QueryString["sem"] != null)
                {
                    hf_semester.Text = Request.QueryString["sem"];
                    hf_admissionclass.Text= Request.QueryString["cid"];
                    SetSemesterSubjects();
                    BindSemesterSubjects();
                    GetCourseName();
                } 
                uiHelper.setPassingYear(ddl_year_10th);
                uiHelper.setPassingYear(ddl_year_12th);
                uiHelper.setPassingYear(ddl_year_lastsem);

                uiHelper.GetDistrict(ddl_district);
                uiHelper.GetDistrict(ddl_localdistrict);

                ddl_district.SelectedValue = "10";
                ddl_localdistrict.SelectedValue = "10";
                 
                int registrationId = 0;

                if (int.TryParse(lbl_id.Text, out registrationId))
                {
                    GetStudentDetailsByRegistrationId(registrationId);
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock( this, this.GetType(), "",  "alert('Invalid Registration ID');", true );
                }
            }
            else
            {
                Response.Redirect("admissionindex.aspx");
            }
        }
    }
    
    protected void GetStudentDetailsByRegistrationId(int registrationId)
    {
        try
        {
            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                con.Open();

                // ================= MAIN DETAILS =================

                SqlCommand cmd = new SqlCommand("SP_ADMISSION_PART_TWO_BY_REGISTRATION_ID", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    lbl_name.Text = dr["STUDENT_NAME"] != DBNull.Value ? dr["STUDENT_NAME"].ToString() : "";
                    txt_aadharnumber.Text = dr["ADHARNUMBER"] != DBNull.Value ? dr["ADHARNUMBER"].ToString() : "";
                    txt_emailid.Text = dr["E_MAIL"] != DBNull.Value ? dr["E_MAIL"].ToString() : "";
                    txt_mobile.Text = dr["MOBILENO"] != DBNull.Value ? dr["MOBILENO"].ToString() : "";
                    txt_address.Text = dr["ADDRESS"] != DBNull.Value ? dr["ADDRESS"].ToString() : "";
                    txt_localaddress.Text = dr["LOCAL_ADDRESS"] != DBNull.Value ? dr["LOCAL_ADDRESS"].ToString() : "";

                    // ===== MEDIUM ===== 
                    string medium = dr["STUDY_MEDIUM"] != DBNull.Value ? dr["STUDY_MEDIUM"].ToString().Trim() : "";

                    if (ddl_medium.Items.FindByValue(medium) != null)
                    {
                        ddl_medium.SelectedValue = medium;
                    }
                }

                // ================= PASSING EXAM DETAILS ================= 
                SqlCommand examCmd = new SqlCommand(@" SELECT * FROM ADMISSION_PASSING_EXAM WHERE REGISTRATION_ID=@REGISTRATION_ID  ORDER BY ORDER_TO_SHOW", con);

                examCmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                DataTable dtExam = new DataTable();
                SqlDataAdapter daExam = new SqlDataAdapter(examCmd);
                daExam.Fill(dtExam);

                foreach (DataRow row in dtExam.Rows)
                {
                    int order = Convert.ToInt32(row["ORDER_TO_SHOW"]);

                    // ================= 10TH ================= 
                    if (order == 1)
                    {
                        txt_exam_10th.Text = row["PASSING_EXAM"].ToString();

                        if (ddl_year_10th.Items.FindByValue(row["PASSING_YEAR"].ToString()) != null)
                        {
                            ddl_year_10th.SelectedValue = row["PASSING_YEAR"].ToString();
                            if (ddl_board_10th.Items.FindByValue(row["BOARD_UNIVERSITY"].ToString()) != null)
                            {
                                ddl_board_10th.SelectedValue = row["BOARD_UNIVERSITY"].ToString();
                            }

                            txt_school_10th.Text = row["SCHOOL_COLLEGE"].ToString();
                            txt_obt_10th.Text = row["MARKS"].ToString();
                            txt_total_10th.Text = row["TOTALMARKS"].ToString();
                            txt_percent_10th.Text = row["PERCENTAGE"].ToString();
                        }

                        // ================= 12TH =================

                        else if (order == 2)
                        {
                            txt_exam_12th.Text = row["PASSING_EXAM"].ToString();

                            if (ddl_year_12th.Items.FindByValue(row["PASSING_YEAR"].ToString()) != null)
                            {
                                ddl_year_12th.SelectedValue = row["PASSING_YEAR"].ToString();
                            }

                            if (ddl_board_12th.Items.FindByValue(row["BOARD_UNIVERSITY"].ToString()) != null)
                            {
                                ddl_board_12th.SelectedValue = row["BOARD_UNIVERSITY"].ToString();
                            }

                            txt_school_12th.Text = row["SCHOOL_COLLEGE"].ToString();
                            txt_obt_12th.Text = row["MARKS"].ToString();
                            txt_total_12th.Text = row["TOTALMARKS"].ToString();
                            txt_percent_12th.Text = row["PERCENTAGE"].ToString();
                        }

                        // ================= LAST SEM =================

                        else if (order == 3)
                        {
                            txt_exam_lastsem.Text = row["PASSING_EXAM"].ToString();

                            if (ddl_year_lastsem.Items.FindByValue(row["PASSING_YEAR"].ToString()) != null)
                            {
                                ddl_year_lastsem.SelectedValue = row["PASSING_YEAR"].ToString();
                            }

                            if (ddl_university_lastsem.Items.FindByValue(row["BOARD_UNIVERSITY"].ToString()) != null)
                            {
                                ddl_university_lastsem.SelectedValue = row["BOARD_UNIVERSITY"].ToString();
                            }

                            if (ddl_college_lastsem.Items.FindByValue(row["SCHOOL_COLLEGE"].ToString()) != null)
                            {
                                ddl_college_lastsem.SelectedValue = row["SCHOOL_COLLEGE"].ToString();
                            }

                            txt_obtained_lastsem.Text = row["MARKS"].ToString();
                            txt_total_lastsem.Text = row["TOTALMARKS"].ToString();
                            txt_percent_lastsem.Text = row["PERCENTAGE"].ToString();
                        }
                    }

                    // ================= SUBJECTS LOAD =================

                    SqlCommand subCmd = new SqlCommand(@"
                SELECT SUBJECT_ID, TYPE_ID FROM ADMISSION_SEMESTER_SUBJECT WHERE REGISTRATION_SEMESTER_ID =
                ( SELECT TOP 1 REGISTRATION_SEMESTER_ID FROM ADMISSION_SEMESTER WHERE REGISTRATION_ID=@REGISTRATION_ID ORDER BY REGISTRATION_SEMESTER_ID DESC )", con);

                    subCmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

                    DataTable dtSub = new DataTable();
                    SqlDataAdapter daSub = new SqlDataAdapter(subCmd);
                    daSub.Fill(dtSub);

                    foreach (DataRow subRow in dtSub.Rows)
                    {
                        int typeId = Convert.ToInt32(subRow["TYPE_ID"]);
                        string subjectId = subRow["SUBJECT_ID"].ToString();

                        // ===== GE ===== 
                        if (typeId == 1)
                        {
                            if (ddl_GE.Items.FindByValue(subjectId) != null)
                            {
                                ddl_GE.SelectedValue = subjectId;
                                ddl_DSE.Enabled = false;
                            }
                        }

                        // ===== DSE =====

                        else if (typeId == 2)
                        {
                            if (ddl_DSE.Items.FindByValue(subjectId) != null)
                            {
                                ddl_DSE.SelectedValue = subjectId;
                                ddl_GE.Enabled = false;
                            }
                        }

                        // ===== SEC =====

                        else if (typeId == 4)
                        {
                            if (ddl_SEC.Items.FindByValue(subjectId) != null)
                            {
                                ddl_SEC.SelectedValue = subjectId;
                            }
                        }

                        // ===== AEC =====

                        else if (typeId == 5)
                        {
                            if (ddl_AEC.Items.FindByValue(subjectId) != null)
                            {
                                ddl_AEC.SelectedValue = subjectId;
                            }
                        }

                        // ===== VAC =====

                        else if (typeId == 6)
                        {
                            if (ddl_VAC.Items.FindByValue(subjectId) != null)
                            {
                                ddl_VAC.SelectedValue = subjectId;
                            }
                        }

                        // ===== DSC =====

                        else if (typeId == 7)
                        {
                            if (ddl_DSC.Items.FindByValue(subjectId) != null)
                            {
                                ddl_DSC.SelectedValue = subjectId;
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            string msg = ex.Message;

            if (ex.InnerException != null)
            {
                msg += " " + ex.InnerException.Message;
            }

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('" + msg.Replace("'", "").Replace("\r", "").Replace("\n", " ") + "')", true);
        }
    }
     

    private int GetRegistrationSemesterId( SqlConnection con, SqlTransaction trans, int registrationId)
    {
        SqlCommand cmd = new SqlCommand(
                                            @"SELECT TOP 1 REGISTRATION_SEMESTER_ID FROM ADMISSION_SEMESTER
                                          WHERE REGISTRATION_ID=@REGISTRATION_ID ORDER BY REGISTRATION_SEMESTER_ID DESC",
                                        con, trans);

        cmd.Parameters.AddWithValue( "@REGISTRATION_ID", registrationId);

        return Convert.ToInt32( cmd.ExecuteScalar());
    }

    private void GetCourseName()
    {
        string cid = hf_admissionclass.Text;

        SqlConnection con = new SqlConnection(Connection.My_Connection());

        SqlCommand cmd = new SqlCommand("SELECT CourseName FROM tbl_Course WHERE CourseId = @CourseId", con);

        cmd.Parameters.AddWithValue("@CourseId", cid);

        con.Open();

        object result = cmd.ExecuteScalar();

        if (result != null)
        {
            lblCourseName.Text = result.ToString();
        }

        con.Close();
    }


    protected void btn_submit_Click(object sender, EventArgs e)
    {
        if (ValidateMyPage() == 1)
        {
            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                con.Open();
                SqlTransaction trans = null;

                try
                {
                    trans = con.BeginTransaction();
                    int registrationId = Convert.ToInt32(lbl_id.Text);

                    // 1. UPDATE MAIN ADMISSION TABLE 
                    SqlCommand cmd = new SqlCommand("SP_UPDATE_ADMISSION_PART2", con, trans);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                    cmd.Parameters.AddWithValue("@ADHARNUMBER", txt_aadharnumber.Text.Trim());
                    cmd.Parameters.AddWithValue("@E_MAIL", txt_emailid.Text.Trim());
                    cmd.Parameters.AddWithValue("@MOBILENO", txt_mobile.Text.Trim());
                    cmd.Parameters.AddWithValue("@STUDY_MEDIUM", ddl_medium.SelectedValue);
                    cmd.Parameters.AddWithValue("@ADDRESS", txt_address.Text.Trim());
                    cmd.Parameters.AddWithValue("@DIST_ID", Convert.ToInt32(ddl_district.SelectedValue));
                    cmd.Parameters.AddWithValue("@LOCAL_ADDRESS", txt_localaddress.Text.Trim());
                    cmd.Parameters.AddWithValue("@LOCAL_DIST_ID", Convert.ToInt32(ddl_localdistrict.SelectedValue));

                    cmd.ExecuteNonQuery();

                    // 2. DELETE OLD EXAMS 
                    SqlCommand deleteCmd = new SqlCommand(@"DELETE FROM ADMISSION_PASSING_EXAM WHERE REGISTRATION_ID=@REGISTRATION_ID", con, trans);
                    deleteCmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                    deleteCmd.ExecuteNonQuery();

                    // Safe Conversion ke liye variables (agar textboxes khali hon toh error nahi aayegi)
                    double obt10 = string.IsNullOrEmpty(txt_obt_10th.Text) ? 0 : Convert.ToDouble(txt_obt_10th.Text);
                    int total10 = string.IsNullOrEmpty(txt_total_10th.Text) ? 0 : Convert.ToInt32(txt_total_10th.Text);
                    double per10 = string.IsNullOrEmpty(txt_percent_10th.Text) ? 0 : Convert.ToDouble(txt_percent_10th.Text);

                    double obt12 = string.IsNullOrEmpty(txt_obt_12th.Text) ? 0 : Convert.ToDouble(txt_obt_12th.Text);
                    int total12 = string.IsNullOrEmpty(txt_total_12th.Text) ? 0 : Convert.ToInt32(txt_total_12th.Text);
                    double per12 = string.IsNullOrEmpty(txt_percent_12th.Text) ? 0 : Convert.ToDouble(txt_percent_12th.Text);

                    double obtLast = string.IsNullOrEmpty(txt_obtained_lastsem.Text) ? 0 : Convert.ToDouble(txt_obtained_lastsem.Text);
                    int totalLast = string.IsNullOrEmpty(txt_total_lastsem.Text) ? 0 : Convert.ToInt32(txt_total_lastsem.Text);
                    double perLast = string.IsNullOrEmpty(txt_percent_lastsem.Text) ? 0 : Convert.ToDouble(txt_percent_lastsem.Text);

                    // Dropdowns text safe retrieval (Null check lagaya hai)
                    string board10 = ddl_board_10th.SelectedItem != null ? ddl_board_10th.SelectedItem.Text : "";
                    string board12 = ddl_board_12th.SelectedItem != null ? ddl_board_12th.SelectedItem.Text : "";
                    string uniLast = ddl_university_lastsem.SelectedItem != null ? ddl_university_lastsem.SelectedItem.Text : "";
                    string collLast = ddl_college_lastsem.SelectedItem != null ? ddl_college_lastsem.SelectedItem.Text : "";

                    // 3. INSERT 10TH 
                    InsertPassingExam(con, trans, registrationId, txt_exam_10th.Text.Trim(),
                        Convert.ToInt32(ddl_year_10th.SelectedValue), board10, txt_school_10th.Text.Trim(), "", "CG",
                        obt10, total10, per10, 1);

                    // 4. INSERT 12TH 
                    InsertPassingExam(con, trans, registrationId, txt_exam_12th.Text.Trim(),
                        Convert.ToInt32(ddl_year_12th.SelectedValue), board12, txt_school_12th.Text.Trim(), "", "CG",
                        obt12, total12, per12, 2);

                    // 5. INSERT LAST SEM 
                    InsertPassingExam(con, trans, registrationId, txt_exam_lastsem.Text.Trim(),
                        Convert.ToInt32(ddl_year_lastsem.SelectedValue), uniLast, collLast, "", "CG",
                        obtLast, totalLast, perLast, 3);

                    int registrationSemesterId = GetRegistrationSemesterId(con, trans, registrationId);
                    SaveSelectedSubjects(con, trans, registrationSemesterId);

                    // 6. COMMIT TRANSACTION (Data database mein save ho jayega)
                    trans.Commit();

                     
                    string encryptedId = uiHelper.Decrypt(lbl_id.Text); 
                    string redirectUrl = "admissionphoto.aspx?rid=" + uiHelper.encrypt(lbl_id.Text);

                    string script = "alert('Data Saved Successfully'); window.location='" + redirectUrl + "';";
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "SuccessRedirect", script, true);
                }
                catch (Exception ex)
                { 
                    try
                    {
                        if (trans != null)
                        {
                            trans.Rollback();
                        }
                    }
                    catch { }
                     
                    string errorMsg = ex.Message.Replace("'", "\\'").Replace("\r\n", " ").Replace("\n", " ");
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ErrorAlert", "alert('Error: " + errorMsg + "');", true);
                }
            }
        }
        else
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ValidationAlert", "alert('Validation Failed. Please check input fields.');", true);
        }
    }

    private void InsertPassingExam( SqlConnection con, SqlTransaction trans, int registrationId, 
    string passingExam, int passingYear, string boardUniversity, string schoolCollege, string rollNo, string stateName, 
    double marks, int totalMarks, double percentage, int orderToShow)
    {
        SqlCommand cmd = new SqlCommand( "SP_INSERT_PASSING_EXAM", con, trans);

        cmd.CommandType = CommandType.StoredProcedure; 
        cmd.Parameters.AddWithValue( "@REGISTRATION_ID", registrationId); 
        cmd.Parameters.AddWithValue( "@PASSING_EXAM", passingExam); 
        cmd.Parameters.AddWithValue( "@PASSING_YEAR", passingYear); 
        cmd.Parameters.AddWithValue( "@BOARD_UNIVERSITY", boardUniversity); 
        cmd.Parameters.AddWithValue( "@SCHOOL_COLLEGE", schoolCollege); 
        cmd.Parameters.AddWithValue( "@B_State", stateName); 
        cmd.Parameters.AddWithValue( "@ROLLNO", rollNo); 
        cmd.Parameters.AddWithValue( "@MARKS", marks); 
        cmd.Parameters.AddWithValue( "@TOTALMARKS", totalMarks); 
        cmd.Parameters.AddWithValue( "@PERCENTAGE", percentage); 
        cmd.Parameters.AddWithValue( "@ORDER_TO_SHOW", orderToShow); 
        cmd.ExecuteNonQuery();
    }

    protected int ValidateMyPage()
    {
        try
        { 
            if (!string.IsNullOrEmpty(txt_obt_10th.Text) && !string.IsNullOrEmpty(txt_total_10th.Text))
            {
                if (Convert.ToDouble(txt_obt_10th.Text) > Convert.ToDouble(txt_total_10th.Text))
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert10", "alert('10th obtained marks cannot be greater than total marks')", true);
                    return 0;
                }
            }
             
            if (!string.IsNullOrEmpty(txt_obt_12th.Text) && !string.IsNullOrEmpty(txt_total_12th.Text))
            {
                if (Convert.ToDouble(txt_obt_12th.Text) > Convert.ToDouble(txt_total_12th.Text))
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert12", "alert('12th obtained marks cannot be greater than total marks')", true);
                    return 0;
                }
            }
             
            if (!string.IsNullOrEmpty(txt_obtained_lastsem.Text) && !string.IsNullOrEmpty(txt_total_lastsem.Text))
            {
                if (Convert.ToDouble(txt_obtained_lastsem.Text) > Convert.ToDouble(txt_total_lastsem.Text))
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertSem", "alert('Last Sem obtained marks cannot be greater than total marks')", true);
                    return 0;
                }
            }

            return 1;
        }
        catch
        {
            return 0;
        }
    }

    private string CalculatePercentage(string obtainedMarksText, string totalMarksText, TextBox txtObtained, TextBox txtPercent, string levelName)
    {
        try
        {
            double obtained = 0;
            double total = 0;

            double.TryParse(obtainedMarksText, out obtained);
            double.TryParse(totalMarksText, out total);

            if (total > 0)
            { 
                if (obtained > total)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert_" + levelName, "alert('" + levelName + " obtained marks cannot be greater than total marks');", true);

                    if (txtObtained != null) txtObtained.Text = "";
                    if (txtPercent != null) txtPercent.Text = "0";
                    return "0";
                }

                double percentage = (obtained / total) * 100;
                return Math.Round(percentage, 2).ToString("0.00");
            }
        }
        catch
        {
             
        }

        return "0";
    }
     

    protected void txt_obt_10th_TextChanged(object sender, EventArgs e)
    {
        txt_percent_10th.Text = CalculatePercentage(txt_obt_10th.Text, txt_total_10th.Text, txt_obt_10th, txt_percent_10th, "10th");
    }

    protected void txt_total_10th_TextChanged(object sender, EventArgs e)
    {
        txt_percent_10th.Text = CalculatePercentage(txt_obt_10th.Text, txt_total_10th.Text, txt_obt_10th, txt_percent_10th, "10th");
    }

    protected void txt_obt_12th_TextChanged(object sender, EventArgs e)
    {
        txt_percent_12th.Text = CalculatePercentage(txt_obt_12th.Text, txt_total_12th.Text, txt_obt_12th, txt_percent_12th, "12th");
    }

    protected void txt_total_12th_TextChanged(object sender, EventArgs e)
    {
        txt_percent_12th.Text = CalculatePercentage(txt_obt_12th.Text, txt_total_12th.Text, txt_obt_12th, txt_percent_12th, "12th");
    }

    protected void CalculatePercentageLastSem(object sender, EventArgs e)
    {
        txt_percent_lastsem.Text = CalculatePercentage(txt_obtained_lastsem.Text, txt_total_lastsem.Text, txt_obtained_lastsem, txt_percent_lastsem, "Last Sem");
    }

    protected void btn_reset_Click(object sender, EventArgs e)
    {
        Response.Redirect("AdmissionRegistration.aspx?rid=" + uiHelper.encrypt(lbl_id.Text));
    }
      
    protected void ddl_university_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_university_lastsem.SelectedItem.Text == "Hemchand Yadav Vishwavidyalaya Durg")
        {
            ddl_college_lastsem.SelectedIndex = 0;
        }
        else
        {
            ddl_college_lastsem.SelectedIndex = 1;
        }
    }

    protected void chk_same_as_permanent_CheckedChanged(object sender, EventArgs e)
    {
        txt_localaddress.Text =
            txt_address.Text;

        ddl_localdistrict.SelectedValue =
            ddl_district.SelectedValue;
    }

    //----------------- get subject -----------------\\

    private void InsertSemesterSubject( SqlConnection conn, SqlTransaction transaction, int registrationSemesterId, int subjectId, int typeId)
    {
        SqlCommand cmd =
            new SqlCommand(
            @"INSERT INTO ADMISSION_SEMESTER_SUBJECT ( REGISTRATION_SEMESTER_ID, SUBJECT_ID, TYPE_ID)
            VALUES (@REGISTRATION_SEMESTER_ID, @SUBJECT_ID,  @TYPE_ID)",
            conn, transaction);

        cmd.Parameters.AddWithValue( "@REGISTRATION_SEMESTER_ID", registrationSemesterId); 
        cmd.Parameters.AddWithValue( "@SUBJECT_ID", subjectId); 
        cmd.Parameters.AddWithValue( "@TYPE_ID", typeId);

        cmd.ExecuteNonQuery();
    }

    private void SaveSelectedSubjects( SqlConnection conn, SqlTransaction transaction, int registrationSemesterId)
    {
        if (ddl_GE.SelectedIndex > 0)
        {
            InsertSemesterSubject( conn, transaction, registrationSemesterId, Convert.ToInt32( ddl_GE.SelectedValue), 1);
        }

        if (ddl_DSE.SelectedIndex > 0)
        {
            InsertSemesterSubject( conn, transaction, registrationSemesterId, Convert.ToInt32( ddl_DSE.SelectedValue), 2);
        }

        if (ddl_SEC.SelectedIndex > 0)
        {
            InsertSemesterSubject( conn, transaction, registrationSemesterId, Convert.ToInt32( ddl_SEC.SelectedValue), 4);
        }

        if (ddl_AEC.SelectedIndex > 0)
        {
            InsertSemesterSubject( conn, transaction, registrationSemesterId, Convert.ToInt32( ddl_AEC.SelectedValue), 5);
        }

        if (ddl_VAC.SelectedIndex > 0)
        {
            InsertSemesterSubject( conn, transaction, registrationSemesterId, Convert.ToInt32( ddl_VAC.SelectedValue), 6);
        }

        if (ddl_DSC.SelectedIndex > 0)
        {
            InsertSemesterSubject( conn, transaction, registrationSemesterId, Convert.ToInt32( ddl_DSC.SelectedValue), 7);
        }
    }
     
    protected void ddl_semester_SelectedIndexChanged(object sender, EventArgs e)
    {
        SetSemesterSubjects();
        BindSemesterSubjects();
    }

    protected void ddl_DSE_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (hf_semester.Text == "3")
        {
            if (ddl_DSE.SelectedIndex > 0)
            {
                ViewState["GE_DSE"] = "DSE";

                ddl_GE.Enabled = false;
                div_mssC.Visible = true;
                lblmsg.Text = "You selected DSE, so you cannot choose GE.";
            }
            else
            {
                ddl_GE.Enabled = true;

                lblmsg.Text = "";
            }
        }
    }

    protected void ddl_GE_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (hf_semester.Text == "3")
        {
            if (ddl_GE.SelectedIndex > 0)
            {
                ViewState["GE_DSE"] = "GE";

                ddl_DSE.Enabled = false;

                div_mssC.Visible = true;
                lblmsg.Text = "You selected GE, so you cannot choose DSE.";
            }
            else
            {
                ddl_DSE.Enabled = true;

                lblmsg.Text = "";
            }
        }
    }
   
    protected void SetSemesterSubjects()
    {
        div_GE.Visible = false;
        div_DSE.Visible = false;
        div_VAC.Visible = false;
        div_SEC.Visible = false;
        div_AEC.Visible = false;
        div_DSC.Visible = false;

        string sem = hf_semester.Text;

        switch (sem)
        {
            case "1":

                div_GE.Visible = true;
                div_VAC.Visible = true;
                div_DSC.Visible = true;

                break;

            case "2":

                div_GE.Visible = true;
                div_SEC.Visible = true;
                div_DSC.Visible = true;

                break;

            case "3":

                div_DSC.Visible = true;

                if (ViewState["GE_DSE"] != null)
                {
                    if (ViewState["GE_DSE"].ToString() == "DSE")
                    {
                        div_DSE.Visible = true;
                        div_GE.Visible = false;
                    }
                    else if (ViewState["GE_DSE"].ToString() == "GE")
                    {
                        div_GE.Visible = true;
                        div_DSE.Visible = false;
                    }
                }
                else
                {
                    div_GE.Visible = true;
                    div_DSE.Visible = true;
                }

                div_VAC.Visible = true;

                break;

            case "4":

                div_DSC.Visible = true;

                if (ViewState["GE_DSE"] != null &&
                    ViewState["GE_DSE"].ToString() == "DSE")
                {
                    div_DSE.Visible = true;
                }
                else
                {
                    div_GE.Visible = true;
                }

                div_SEC.Visible = true;

                break;

            case "5":

                div_DSC.Visible = true;

                if (ViewState["GE_DSE"] != null &&
                    ViewState["GE_DSE"].ToString() == "DSE")
                {
                    div_DSE.Visible = true;
                }
                else
                {
                    div_GE.Visible = true;
                }

                div_SEC.Visible = true;
                div_VAC.Visible = true;

                break;

            case "6":

                div_DSC.Visible = true;

                if (ViewState["GE_DSE"] != null &&
                    ViewState["GE_DSE"].ToString() == "DSE")
                {
                    div_DSE.Visible = true;
                }
                else
                {
                    div_GE.Visible = true;
                }

                div_SEC.Visible = true;

                break;
        }
    }

    private void BindSemesterSubjects()
    {
        try
        {
            int semester = Convert.ToInt32(hf_semester.Text);
            int courseId = Convert.ToInt32(hf_admissionclass.Text);

            string query = @"
        SELECT
            TS.SUBJECT_ID,
            TS.SUBJECT_NAME,
            STD.TYPE_ID
        FROM ADMISSION_TYPE_SUBJECT STD
        INNER JOIN ADMISSION_SUBJECT TS
            ON STD.SUBJECT_ID = TS.SUBJECT_ID
        WHERE STD.COURSE_ID = @COURSE_ID
        AND STD.PART = @PART
        ORDER BY TS.SUBJECT_NAME";

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue( "@COURSE_ID", courseId); 
                    cmd.Parameters.AddWithValue( "@PART", semester);

                    SqlDataAdapter da = new SqlDataAdapter(cmd); 
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    BindSubjectDropDown(ddl_GE, dt, 1);
                    BindSubjectDropDown(ddl_DSE, dt, 2);
                    BindSubjectDropDown(ddl_SEC, dt, 4);
                    BindSubjectDropDown(ddl_AEC, dt, 5);
                    BindSubjectDropDown(ddl_VAC, dt, 6);
                    BindSubjectDropDown(ddl_DSC, dt, 7);
                }
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }

    private void BindSubjectDropDown( DropDownList ddl, DataTable dt, int typeId)
    {
        ddl.Items.Clear();

        var rows = dt.AsEnumerable()
            .Where(x => Convert.ToInt32(x["TYPE_ID"]) == typeId);

        if (rows.Any())
        {
            ddl.DataSource = rows.CopyToDataTable();
            ddl.DataTextField = "SUBJECT_NAME";
            ddl.DataValueField = "SUBJECT_ID";
            ddl.DataBind();
        }

        ddl.Items.Insert(0,
            new ListItem("Select", "0"));
    }





    //protected void GetStudentDetailsByRegistrationId(int registrationId)
    //{
    //    try
    //    {
    //        sp = new SqlParameter[1];

    //        sp[0] = new SqlParameter( "@REGISTRATION_ID", SqlDbType.Int ); 
    //        sp[0].Value = registrationId;

    //        DataTable dt_details = new DataTable();

    //        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
    //        {
    //            using (SqlCommand cmd = new SqlCommand( "SP_ADMISSION_PART_TWO_BY_REGISTRATION_ID", con))
    //            {
    //                cmd.CommandType = CommandType.StoredProcedure; 
    //                cmd.Parameters.AddRange(sp); 
    //                con.Open(); 
    //                SqlDataAdapter da = new SqlDataAdapter(cmd); 
    //                da.Fill(dt_details);
    //            }
    //        }

    //        if (dt_details.Rows.Count > 0)
    //        {
    //            lbl_name.Text = dt_details.Rows[0]["STUDENT_NAME"].ToString(); 
    //            txt_aadharnumber.Text = dt_details.Rows[0]["ADHARNUMBER"].ToString(); 
    //            txt_emailid.Text = dt_details.Rows[0]["E_MAIL"].ToString(); 
    //            txt_mobile.Text = dt_details.Rows[0]["MOBILENO"].ToString(); 
    //            txt_address.Text = dt_details.Rows[0]["ADDRESS"].ToString(); 
    //            txt_localaddress.Text = dt_details.Rows[0]["LOCAL_ADDRESS"].ToString(); 
    //            ddl_medium.SelectedValue = dt_details.Rows[0]["STUDY_MEDIUM"].ToString();
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        ScriptManager.RegisterClientScriptBlock( this, this.GetType(), "", "alert('" + ex.Message + "')", true );
    //    }
    //}

    //protected void btn_submit_Click(object sender, EventArgs e)
    //{
    //    if (ValidateMyPage() == 1)
    //    {
    //        try
    //        {
    //            using (SqlConnection con =
    //                new SqlConnection(Connection.My_Connection()))
    //            {
    //                con.Open();

    //                SqlTransaction trans = con.BeginTransaction();

    //                try
    //                {
    //                    SqlCommand cmd = new SqlCommand(
    //                        "SP_UPDATE_ADMISSION_PART2",
    //                        con,
    //                        trans
    //                    );

    //                    cmd.CommandType = CommandType.StoredProcedure;
    //                    cmd.Parameters.AddWithValue("@REGISTRATION_ID", Convert.ToInt32(lbl_id.Text));
    //                    cmd.Parameters.AddWithValue("@ADHARNUMBER", txt_aadharnumber.Text.Trim());
    //                    cmd.Parameters.AddWithValue("@E_MAIL", txt_emailid.Text.Trim());
    //                    cmd.Parameters.AddWithValue("@MOBILENO", txt_mobile.Text.Trim());
    //                    cmd.Parameters.AddWithValue("@STUDY_MEDIUM", ddl_medium.SelectedValue);
    //                    cmd.Parameters.AddWithValue("@ADDRESS", txt_address.Text.Trim());
    //                    cmd.Parameters.AddWithValue("@DIST_ID", Convert.ToInt32(ddl_district.SelectedValue));
    //                    cmd.Parameters.AddWithValue("@LOCAL_ADDRESS", txt_localaddress.Text.Trim());
    //                    cmd.Parameters.AddWithValue("@LOCAL_DIST_ID", Convert.ToInt32(ddl_localdistrict.SelectedValue));

    //                    // 10TH

    //                    cmd.Parameters.AddWithValue("@EXAM10", txt_exam_10th.Text.Trim());
    //                    cmd.Parameters.AddWithValue("@YEAR10", Convert.ToInt32(ddl_year_10th.SelectedValue));
    //                    cmd.Parameters.AddWithValue("@BOARD10", ddl_board_10th.SelectedItem.Text);
    //                    cmd.Parameters.AddWithValue("@SCHOOL10", txt_school_10th.Text.Trim());
    //                    cmd.Parameters.AddWithValue("@MARKS10", Convert.ToDecimal(txt_obt_10th.Text));
    //                    cmd.Parameters.AddWithValue("@TOTAL10", Convert.ToInt32(txt_total_10th.Text));
    //                    cmd.Parameters.AddWithValue("@PERCENT10", Convert.ToDecimal(txt_percent_10th.Text));

    //                    // 12TH

    //                    cmd.Parameters.AddWithValue("@EXAM12", txt_exam_12th.Text.Trim());
    //                    cmd.Parameters.AddWithValue("@YEAR12", Convert.ToInt32(ddl_year_12th.SelectedValue));
    //                    cmd.Parameters.AddWithValue("@BOARD12", ddl_board_12th.SelectedItem.Text);
    //                    cmd.Parameters.AddWithValue("@SCHOOL12", txt_school_12th.Text.Trim());
    //                    cmd.Parameters.AddWithValue("@MARKS12", Convert.ToDecimal(txt_obt_12th.Text));
    //                    cmd.Parameters.AddWithValue("@TOTAL12", Convert.ToInt32(txt_total_12th.Text));
    //                    cmd.Parameters.AddWithValue("@PERCENT12", Convert.ToDecimal(txt_percent_12th.Text));

    //                    // LAST SEM

    //                    cmd.Parameters.AddWithValue("@EXAMLASTSEM", txt_exam_lastsem.Text.Trim());
    //                    cmd.Parameters.AddWithValue("@YEARLASTSEM", Convert.ToInt32(ddl_year_lastsem.SelectedValue));
    //                    cmd.Parameters.AddWithValue("@UNIVERSITYLASTSEM", ddl_university_lastsem.SelectedItem.Text);
    //                    cmd.Parameters.AddWithValue("@COLLEGELASTSEM", ddl_college_lastsem.Text.Trim());
    //                    cmd.Parameters.AddWithValue("@MARKSLASTSEM", Convert.ToDecimal(txt_obtained_lastsem.Text));
    //                    cmd.Parameters.AddWithValue("@TOTALLASTSEM", Convert.ToInt32(txt_total_lastsem.Text));
    //                    cmd.Parameters.AddWithValue("@PERCENTLASTSEM", Convert.ToDecimal(txt_percent_lastsem.Text));

    //                    cmd.ExecuteNonQuery();

    //                    trans.Commit();

    //                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Data Saved Successfully');", true);

    //                    Response.Redirect("admissionphoto.aspx?rid=" + uiHelper.encrypt(lbl_id.Text));
    //                }
    //                catch (Exception ex)
    //                {
    //                    trans.Rollback();

    //                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('" + ex.Message.Replace("'", "") + "')", true);
    //                }
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "error", "alert('" + ex.Message.Replace("'", "").Replace("\r", "").Replace("\n", "") + "');", true);
    //        }
    //    }
    //}
}
