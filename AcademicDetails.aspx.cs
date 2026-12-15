using System; 
using System.Data;
using System.Data.SqlClient; 
using System.Web.UI;
using System.Web.UI.WebControls; 

public partial class AcademicDetails : System.Web.UI.Page
{  
    UIHelper uiHelper = new UIHelper();
    SemestersubjectsHelper semestersubjectshelper = new SemestersubjectsHelper();
    AdmissionHelper admissionHelper = new AdmissionHelper(); 

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            uiHelper.setPassingYear(ddl_year_10th);
            uiHelper.setPassingYear(ddl_year_12th);
            uiHelper.setPassingYear(ddl_year_lastsem);
             
            if (Session["student"] == null)
            {
                Response.Redirect("StudentLogin.aspx");
                return;
            }  
            DataTable dtStudent = Session["student"] as DataTable;  
            DataRow row = dtStudent.Rows[0];

            if (dtStudent.Columns.Contains("REGISTRATION_ID")) lbl_id.Text = row["REGISTRATION_ID"].ToString();
             
            if (dtStudent.Columns.Contains("REGISTRATION_TYPE")) lbl_RegistrationType.Text = row["REGISTRATION_TYPE"].ToString();
             
            if (dtStudent.Columns.Contains("SEMESTER")) hf_semester.Text = row["SEMESTER"].ToString();
             
            if (dtStudent.Columns.Contains("COURSE_ID"))
            {
                hf_admissionclass.Text = row["COURSE_ID"].ToString();
                lbl_Courseid.Text = row["COURSE_ID"].ToString();
            }

            if (dtStudent.Columns.Contains("COMBINATION")) lblCOMBINATION.Text = row["COMBINATION"].ToString(); 

            if (dtStudent.Columns.Contains("COMBINATION_SUBJECTS")) lblCOMBINATION_SUBJECTS.Text = row["COMBINATION_SUBJECTS"].ToString(); 

            // --- 1. DETERMINE REGISTRATION ID EARLY ---
            int registrationId = 0;
            int.TryParse(lbl_id.Text, out registrationId);

            // --- 3. DETERMINE STUDENT TYPE SAFELY --- 
            if (Request.QueryString["StudentType"] != null)
            { 
                lbl_StudentType.Text = Request.QueryString["StudentType"].ToString();
            }
            else if (dtStudent.Columns.Contains("STUDENT_TYPE") && row["STUDENT_TYPE"] != DBNull.Value)
            { 
                lbl_StudentType.Text = row["STUDENT_TYPE"].ToString();
            } 
            else if (Session["StudentType"] != null)
            { 
                lbl_StudentType.Text = Session["StudentType"].ToString();
            }

            // --- 2. REFRESH CORE ACADEMIC METADATA FROM DB (AVOID STALE SESSION) ---
            if (registrationId > 0)
            {
                RefreshCoreStudentMetadata(registrationId);
            }

            // --- 3. LOAD COMBINATION GROUP BEFORE LOADING SUBJECT DROPDOWNS ---
            if (!string.IsNullOrEmpty(lblCOMBINATION.Text) && !string.IsNullOrEmpty(lbl_Courseid.Text))
            {
                DataTable dtComb = GetCombinationDetails(lblCOMBINATION.Text, lbl_Courseid.Text);

                if (dtComb != null && dtComb.Rows.Count > 0)
                {
                    if (dtComb.Columns.Contains("COMBINATION_ID"))
                    {
                        lbl_Combinationid.Text = dtComb.Rows[0]["COMBINATION_ID"].ToString();
                    }

                    if (dtComb.Columns.Contains("COMBINATION_GROUP"))
                    {
                        lbl_Combinationgroup.Text = dtComb.Rows[0]["COMBINATION_GROUP"].ToString();
                    }
                }
            }

            if (registrationId > 0)
            {
                GetStudentDetailsByRegistrationId(registrationId);
            }

            SetSemesterSubjects();
            GetCourseName();
            //BindSemesterSubjects();
            if (Convert.ToInt32(lbl_RegistrationSemesterId.Text) == 0)
            {
                DropdownData();
            }
            // --- 4. FILL ACADEMIC DETAILS ---
            if (Convert.ToInt32(lbl_id.Text) > 0)
            {
                FillAcademicDetails(Convert.ToInt32(lbl_id.Text), lbl_StudentType.Text);
            }

            if (!string.IsNullOrEmpty(lbl_RegistrationType.Text))
            {
                Checkvisible(lbl_RegistrationType.Text);
            }

            // --- 5. PRIVATE FEES CALCULATION ---
            string regType = lbl_StudentType.Text.Trim().ToUpper();
            lbl_IsPvt.Text = regType; 
            if (lbl_IsPvt.Text == "PVT" || lbl_IsPvt.Text == "PRIVATE")
            {
                GetPrivateStudentFees();
            }

            btn_disabledorEnabled(lbl_StudentType.Text);
        }
    }
    
    private void RefreshCoreStudentMetadata(int registrationId)
    {
        try
        {
            string regType = (lbl_StudentType.Text ?? "").Trim().ToUpper();
            bool isPrivate = (regType == "PVT" || regType == "PRIVATE");

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                con.Open();
                if (string.IsNullOrEmpty(regType))
                {
                    using (SqlCommand checkPvtCmd = new SqlCommand("SELECT COUNT(*) FROM PVT_ADMISSION WHERE REGISTRATION_ID=@REG_ID", con))
                    {
                        checkPvtCmd.Parameters.Add("@REG_ID", SqlDbType.Int).Value = registrationId;
                        isPrivate = Convert.ToInt32(checkPvtCmd.ExecuteScalar()) > 0;
                    }
                }

                string tableName = isPrivate ? "PVT_ADMISSION" : "ADMISSION";
                string query = string.Format("SELECT REGISTRATION_TYPE, SEMESTER, COURSE_ID, COMBINATION, COMBINATION_SUBJECTS FROM {0} WHERE REGISTRATION_ID = @REG_ID", tableName);
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@REG_ID", SqlDbType.Int).Value = registrationId;
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            if (dr["REGISTRATION_TYPE"] != DBNull.Value) lbl_RegistrationType.Text = dr["REGISTRATION_TYPE"].ToString();
                            if (dr["SEMESTER"] != DBNull.Value) hf_semester.Text = dr["SEMESTER"].ToString();
                            if (dr["COURSE_ID"] != DBNull.Value)
                            {
                                hf_admissionclass.Text = dr["COURSE_ID"].ToString();
                                lbl_Courseid.Text = dr["COURSE_ID"].ToString();
                            }
                            if (dr["COMBINATION"] != DBNull.Value) lblCOMBINATION.Text = dr["COMBINATION"].ToString();
                            if (dr["COMBINATION_SUBJECTS"] != DBNull.Value) lblCOMBINATION_SUBJECTS.Text = dr["COMBINATION_SUBJECTS"].ToString();
                        }
                    }
                }
            }
        }
        catch
        {
            // Fallback to existing session values if DB read fails
        }
    }

    public void btn_disabledorEnabled(string studentType)
    {
        if (string.IsNullOrEmpty(lbl_id.Text)) return;

        string stType = (studentType == null ? string.Empty : studentType).Trim().ToUpper();
        bool isPrivate = stType.Contains("PVT") || stType.Contains("PRIVATE");

        string tableName = isPrivate ? "PVT_ADMISSION" : "ADMISSION";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            string query = "SELECT COUNT(*) FROM " + tableName + " WHERE REGISTRATION_ID = @RegId AND FEES_PAID = 'YES'";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@RegId", lbl_id.Text.Trim());

                con.Open();

                int count = (int)cmd.ExecuteScalar();

                if (count > 0)
                {
                    btn_submit.Enabled = false;
                    btn_reset.Enabled = false;
                    btn_Subjectreset.Enabled = false;
                }
                else
                {
                    btn_submit.Enabled = true;
                    btn_reset.Enabled = true;
                    btn_Subjectreset.Enabled = true;
                }
            }
        }
    }
      
    public DataTable GetCombinationDetails(string combination, string courseId) 
    {
        DataTable dt = new DataTable();
        string query = @"SELECT COMBINATION_ID, COMBINATION_GROUP FROM TBL_COMBINATION WHERE COMBINATION = @Combination AND COURSE_ID = @CourseId";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Combination", combination);
                cmd.Parameters.AddWithValue("@CourseId", courseId);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }
        return dt;
    }

    protected void Checkvisible(string lbl_Registration_Type)
    {
        if (lbl_RegistrationType.Text == "UG")
        {
            UGS.Visible = true;
            txt_exam_lastsem.Visible = true;
            selectsujectVisible.Visible = true;
        }
        else if(lbl_RegistrationType.Text == "PG" && hf_semester.Text.Trim() != "1")
        {
            PGS.Visible = false;
            UGS.Visible = true;
        }
        else
        {
            PGS.Visible = true;

        }

        if (lbl_RegistrationType.Text == "PG" && hf_semester.Text.Trim() == "1")
        {
            txt_exam_lastsemPG.Visible = true;
             
        } 
        else
        {
            txt_exam_lastsem.Visible = true;
        }

        if (hf_semester.Text.Trim() == "1" && lbl_RegistrationType.Text == "UG")
        {
            lbl_Current1.Visible = true;
            divLastSemester.Visible = false;
        }
        else if(hf_semester.Text.Trim() == "3" && lbl_RegistrationType.Text == "UG")
        { 
            Sub_select_1st_sem.Visible = true;
            Sub_select_2nd_sem.Visible = true; 
        }
        else if (hf_semester.Text.Trim() == "5" && lbl_RegistrationType.Text == "UG")
        { 
            Sub_select_1st_sem.Visible = true;
            Sub_select_2nd_sem.Visible = true;
            Sub_select_3rd_sem.Visible = true;
            Sub_select_4th_sem.Visible = true; 
        }
        else
        {
            divLastSemester.Visible = true;
        }
    }

    protected void GetStudentDetailsByRegistrationId(int registrationId)
    {
        try
        {
            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                con.Open();

                // 1. Private Student Check
                string regType = lbl_StudentType.Text;
                bool isPrivate = (regType == "PVT" || regType == "PRIVATE");

                if (string.IsNullOrEmpty(regType))
                {
                    using (SqlCommand checkPvtCmd = new SqlCommand("SELECT COUNT(*) FROM PVT_ADMISSION WHERE REGISTRATION_ID=@REG_ID", con))
                    {
                        checkPvtCmd.Parameters.AddWithValue("@REG_ID", registrationId);
                        isPrivate = Convert.ToInt32(checkPvtCmd.ExecuteScalar()) > 0;
                    }
                }

                // 2. Dynamic Tables Selection
                string spAdmissionPartTwo = isPrivate ? "SP_PVT_ADMISSION_PART_TWO_BY_REGISTRATION_ID" : "SP_ADMISSION_PART_TWO_BY_REGISTRATION_ID";
                string tblPassingExam = isPrivate ? "PVT_ADMISSION_PASSING_EXAM" : "ADMISSION_PASSING_EXAM";
                string tblAdmissionSemester = isPrivate ? "PVT_ADMISSION_SEMESTER" : "ADMISSION_SEMESTER";
                string tblSemesterSubject = isPrivate ? "PVT_ADMISSION_SEMESTER_SUBJECT" : "ADMISSION_SEMESTER_SUBJECT";
                string tblAllSemesterSubject = isPrivate ? "PVT_ADMISSION_ALL_SEMESTER_SUBJECTS" : "ADMISSION_ALL_SEMESTER_SUBJECTS";

                // 3. Main Student Info Load
                using (SqlCommand cmd = new SqlCommand(spAdmissionPartTwo, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        lbl_name.Text = dt.Rows[0]["STUDENT_NAME"].ToString();
                    }
                }

                // 4. Passing Exam Load
                string examQuery = string.Format("SELECT * FROM {0} WHERE REGISTRATION_ID=@REGISTRATION_ID ORDER BY ORDER_TO_SHOW", tblPassingExam);
                using (SqlCommand examCmd = new SqlCommand(examQuery, con))
                {
                    examCmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                    DataTable dtExam = new DataTable();
                    new SqlDataAdapter(examCmd).Fill(dtExam);

                    foreach (DataRow row in dtExam.Rows)
                    {
                        int order = Convert.ToInt32(row["ORDER_TO_SHOW"]);

                        if (order == 1)
                        {
                            txt_exam_10th.Text = row["PASSING_EXAM"].ToString();
                            if (ddl_year_10th.Items.FindByValue(row["PASSING_YEAR"].ToString()) != null) ddl_year_10th.SelectedValue = row["PASSING_YEAR"].ToString();
                            if (ddl_board_10th.Items.FindByValue(row["BOARD_UNIVERSITY"].ToString()) != null) ddl_board_10th.SelectedValue = row["BOARD_UNIVERSITY"].ToString();
                            txt_school_10th.Text = row["SCHOOL_COLLEGE"].ToString();
                            txt_obt_10th.Text = row["MARKS"].ToString();
                            txt_total_10th.Text = row["TOTALMARKS"].ToString();
                            txt_percent_10th.Text = row["PERCENTAGE"].ToString();
                        }
                        else if (order == 2)
                        {
                            txt_exam_12th.Text = row["PASSING_EXAM"].ToString();
                            if (ddl_year_12th.Items.FindByValue(row["PASSING_YEAR"].ToString()) != null) ddl_year_12th.SelectedValue = row["PASSING_YEAR"].ToString();
                            if (ddl_board_12th.Items.FindByValue(row["BOARD_UNIVERSITY"].ToString()) != null) ddl_board_12th.SelectedValue = row["BOARD_UNIVERSITY"].ToString();
                            txt_school_12th.Text = row["SCHOOL_COLLEGE"].ToString();
                            txt_obt_12th.Text = row["MARKS"].ToString();
                            txt_total_12th.Text = row["TOTALMARKS"].ToString();
                            txt_percent_12th.Text = row["PERCENTAGE"].ToString();
                        }
                        else if (order == 3)
                        {
                            txt_exam_lastsem.Text = row["PASSING_EXAM"].ToString();
                            if (ddl_year_lastsem.Items.FindByValue(row["PASSING_YEAR"].ToString()) != null) ddl_year_lastsem.SelectedValue = row["PASSING_YEAR"].ToString();
                            if (ddl_university_lastsem.Items.FindByValue(row["BOARD_UNIVERSITY"].ToString()) != null) ddl_university_lastsem.SelectedValue = row["BOARD_UNIVERSITY"].ToString();
                            if (ddl_college_lastsem.Items.FindByValue(row["SCHOOL_COLLEGE"].ToString()) != null) ddl_college_lastsem.SelectedValue = row["SCHOOL_COLLEGE"].ToString();
                            txt_obtained_lastsem.Text = row["MARKS"].ToString();
                            txt_total_lastsem.Text = row["TOTALMARKS"].ToString();
                            txt_percent_lastsem.Text = row["PERCENTAGE"].ToString();
                        }
                    }
                }

                // 5. Fetch Registration Semester ID
                int semNum = !string.IsNullOrEmpty(hf_semester.Text) ? Convert.ToInt32(hf_semester.Text) : 1;
                string semQuery = string.Format("SELECT ISNULL(MAX(REGISTRATION_SEMESTER_ID), 0) FROM {0} WHERE REGISTRATION_ID = @REGISTRATION_ID AND SEMESTER = @SEM", tblAdmissionSemester);

                using (SqlCommand semCmd = new SqlCommand(semQuery, con))
                {
                    semCmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                    semCmd.Parameters.AddWithValue("@SEM", semNum); 
                    lbl_RegistrationSemesterId.Text = semCmd.ExecuteScalar().ToString(); 
                }

                // Fallback: Exact match na hone par max ID
                if (Convert.ToInt32(lbl_RegistrationSemesterId.Text) == 0)
                {
                    string fallbackQuery = string.Format("SELECT ISNULL(MAX(REGISTRATION_SEMESTER_ID), 0) FROM {0} WHERE REGISTRATION_ID = @REGISTRATION_ID", tblAdmissionSemester);
                    using (SqlCommand fallbackCmd = new SqlCommand(fallbackQuery, con))
                    {
                        fallbackCmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                        lbl_RegistrationSemesterId.Text = fallbackCmd.ExecuteScalar().ToString();
                    }
                }
                 
                // 7. Load All Semester Subjects
                if (Convert.ToInt32(lbl_RegistrationSemesterId.Text) > 0)
                {
                    int registrationSemesterId = Convert.ToInt32(lbl_RegistrationSemesterId.Text);
                    int courseId = Convert.ToInt32(hf_admissionclass.Text);
                    string Combinationgroup = lbl_Combinationgroup.Text.Trim();

                    string subQuery = string.Format("SELECT * FROM {0} WHERE REGISTRATION_SEMESTER_ID = @REG_SEM_ID", tblAllSemesterSubject);

                    using (SqlCommand subCmd = new SqlCommand(subQuery, con))
                    {
                        subCmd.Parameters.AddWithValue("@REG_SEM_ID", registrationSemesterId);

                        using (SqlDataAdapter da = new SqlDataAdapter(subCmd))
                        {
                            DataTable dtSub = new DataTable();
                            da.Fill(dtSub);

                            if (dtSub.Rows.Count > 0)
                            {
                                DataRow row = dtSub.Rows[0];

                                semestersubjectshelper.GetSelectedSemesterSubjects(ddl_VAC_1, courseId, 1, 6, row["VAC_SEM_1"], Combinationgroup);
                                semestersubjectshelper.GetSelectedSemesterSubjects(ddl_GE_1, courseId, 1, 1, row["GE_SEM_1"], Combinationgroup);

                                semestersubjectshelper.GetSelectedSemesterSubjects(ddl_SEC_2, courseId, 2, 4, row["SEC_SEM_2"], Combinationgroup);
                                semestersubjectshelper.GetSelectedSemesterSubjects(ddl_GE_2, courseId, 2, 1, row["GE_SEM_2"], Combinationgroup);

                                semestersubjectshelper.GetSelectedSemesterSubjects(ddl_VAC_3, courseId, 3, 6, row["VAC_SEM_3"], Combinationgroup);
                                semestersubjectshelper.GetSelectedSemesterSubjects(ddl_GE_3, courseId, 3, 1, row["GE_SEM_3"], Combinationgroup);
                                semestersubjectshelper.GetSelectedSemesterSubjects(ddl_DSE_3, courseId, 3, 2, row["DSE_SEM_3"], Combinationgroup);

                                semestersubjectshelper.GetSelectedSemesterSubjects(ddl_SEC_4, courseId, 4, 4, row["SEC_SEM_4"], Combinationgroup);
                                semestersubjectshelper.GetSelectedSemesterSubjects(ddl_GE_4, courseId, 4, 1, row["GE_SEM_4"], Combinationgroup);
                                semestersubjectshelper.GetSelectedSemesterSubjects(ddl_DSE_4, courseId, 4, 2, row["DSE_SEM_4"], Combinationgroup);
                                 
                                if (hf_semester.Text.Trim() == "5")
                                {
                                    if (string.IsNullOrEmpty(row["GE_SEM_3"].ToString()) && string.IsNullOrEmpty(row["GE_SEM_4"].ToString()))
                                    {
                                        ddl_GEorDSE.SelectedValue = "DSE";
                                    }
                                    else if (string.IsNullOrEmpty(row["DSE_SEM_3"].ToString()) && string.IsNullOrEmpty(row["DSE_SEM_4"].ToString()))
                                    {
                                        ddl_GEorDSE.SelectedValue = "GE";
                                    }
                                    ddl_GEorDSE_SelectedIndexChanged(ddl_GEorDSE, EventArgs.Empty);
                                    div_4and5.Visible = true;
                                }
                                else
                                {
                                    div_4and5.Visible = false;
                                }
                                Sub_select.Visible = true;

                            }
                            else
                            {
                                DropdownData();
                            }
                        }
                    }
                }

                // 6. Load Subjects
                if (Convert.ToInt32(lbl_RegistrationSemesterId.Text) > 0)
                {
                    int registrationSemesterId = Convert.ToInt32(lbl_RegistrationSemesterId.Text);
                    int courseId = Convert.ToInt32(hf_admissionclass.Text);
                    int currentSem = Convert.ToInt32(hf_semester.Text);

                    string subQuery = string.Format("SELECT SUBJECT_ID, TYPE_ID FROM {0} WHERE REGISTRATION_SEMESTER_ID = @REG_SEM_ID", tblSemesterSubject);

                    using (SqlCommand subCmd = new SqlCommand(subQuery, con))
                    {
                        subCmd.Parameters.AddWithValue("@REG_SEM_ID", registrationSemesterId);

                        DataTable dtSub = new DataTable();
                        new SqlDataAdapter(subCmd).Fill(dtSub);

                        // Set GE/DSE toggle FIRST so ddl_GEorDSE_SelectedIndexChanged never clears the bound selection
                        if (currentSem == 3 || currentSem == 5)
                        {
                            foreach (DataRow subRow in dtSub.Rows)
                            {
                                int tId = subRow["TYPE_ID"] != DBNull.Value ? Convert.ToInt32(subRow["TYPE_ID"]) : 0;
                                if (tId == 1)
                                {
                                    ddl_GEorDSE.SelectedValue = "GE";
                                    ddl_GEorDSE_SelectedIndexChanged(ddl_GEorDSE, EventArgs.Empty);
                                    break;
                                }
                                else if (tId == 2)
                                {
                                    ddl_GEorDSE.SelectedValue = "DSE";
                                    ddl_GEorDSE_SelectedIndexChanged(ddl_GEorDSE, EventArgs.Empty);
                                    break;
                                }
                            }
                        }

                        foreach (DataRow subRow in dtSub.Rows)
                        {
                            int typeId = subRow["TYPE_ID"] != DBNull.Value ? Convert.ToInt32(subRow["TYPE_ID"]) : 0;
                            int subjectId = subRow["SUBJECT_ID"] != DBNull.Value ? Convert.ToInt32(subRow["SUBJECT_ID"]) : 0;

                            if (typeId == 1)
                            {
                                semestersubjectshelper.GetSelectedSemesterSubjects(ddl_GE, courseId, currentSem, 1, subjectId, lbl_Combinationgroup.Text.Trim());
                            }
                            else if (typeId == 2)
                            {
                                semestersubjectshelper.GetSelectedSemesterSubjects(ddl_DSE, courseId, currentSem, 2, subjectId, lbl_Combinationgroup.Text.Trim());
                            }
                            else if (typeId == 4)
                            {
                                semestersubjectshelper.GetSelectedSemesterSubjects(ddl_SEC, courseId, currentSem, 4, subjectId, lbl_Combinationgroup.Text.Trim());
                            }
                            else if (typeId == 6)
                            {
                                semestersubjectshelper.GetSelectedSemesterSubjects(ddl_VAC, courseId, currentSem, 6, subjectId, lbl_Combinationgroup.Text.Trim());
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            string msg = ex.Message.Replace("'", "").Replace("\r", "").Replace("\n", " ");
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ErrorAlert", "alert('" + msg + "')", true);
        }
    }
 
    private void GetCourseName()
    {
        string cid = hf_admissionclass.Text;

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand("SELECT CourseName FROM tbl_Course WHERE CourseId = @CourseId", con))
        {
            cmd.Parameters.AddWithValue("@CourseId", cid);
            con.Open();
            object result = cmd.ExecuteScalar();
            if (result != null)
            {
                lblCourseName.Text = result.ToString();
            }
        }
    }

    protected void FillAcademicDetails(int registrationId, string StudentType = "")
    {
        try
        {
            // 1. Identify Student Type safely (Overridden by passed parameter if present)
            string regType = !string.IsNullOrEmpty(StudentType) ? StudentType.Trim().ToUpper() : "";
             

            bool isPrivate = (regType == "PVT" || regType == "PRIVATE");

            if (lblStudentType != null)
            {
                lblStudentType.Text = "STUDENT TYPE - " + StudentType;
                lblStudentType.Visible = true;
            }

            // 2. Set Dynamic Tables according to type
            string tblPassingExam = isPrivate ? "PVT_ADMISSION_PASSING_EXAM" : "ADMISSION_PASSING_EXAM";
            string tblAdmissionSemester = isPrivate ? "PVT_ADMISSION_SEMESTER" : "ADMISSION_SEMESTER";
            string tblSemesterSubject = isPrivate ? "PVT_ADMISSION_SEMESTER_SUBJECT" : "ADMISSION_SEMESTER_SUBJECT";

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                con.Open();
                
                // ================= GET PASSING EXAM DETAILS =================
                string examQuery = string.Format("SELECT * FROM {0} WHERE REGISTRATION_ID = @REGISTRATION_ID ORDER BY ORDER_TO_SHOW", tblPassingExam);

                using (SqlCommand cmd = new SqlCommand(examQuery, con))
                {
                    cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            int order = Convert.ToInt32(row["ORDER_TO_SHOW"]);

                            // 10th Details
                            if (order == 1)
                            {
                                txt_exam_10th.Text = row["PASSING_EXAM"].ToString();

                                if (ddl_year_10th.Items.FindByValue(row["PASSING_YEAR"].ToString()) != null)
                                {
                                    ddl_year_10th.SelectedValue = row["PASSING_YEAR"].ToString();
                                }

                                if (ddl_board_10th.Items.FindByValue(row["BOARD_UNIVERSITY"].ToString()) != null)
                                {
                                    ddl_board_10th.SelectedValue = row["BOARD_UNIVERSITY"].ToString();
                                }

                                txt_school_10th.Text = row["SCHOOL_COLLEGE"].ToString();
                                txt_obt_10th.Text = row["MARKS"].ToString();
                                txt_total_10th.Text = row["TOTALMARKS"].ToString();
                                txt_percent_10th.Text = row["PERCENTAGE"].ToString();
                            }
                            // 12th Details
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
                            // Last Semester Details (For UG > Sem 1)
                            else if (order == 3 && Convert.ToInt32(hf_semester.Text) > 1 && regType != "PG")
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

                                txt_obtained_lastsem.Text = row["MARKS"].ToString();
                                txt_total_lastsem.Text = row["TOTALMARKS"].ToString();
                                txt_percent_lastsem.Text = row["PERCENTAGE"].ToString();
                            }
                            // Last Exam Details for PG
                            else if (order == 3 && regType == "PG")
                            {
                                if (hf_semester.Text.Trim() == "1")
                                {
                                    txt_exam_lastsemPG.Text = row["PASSING_EXAM"].ToString();
                                }
                                else
                                {
                                    txt_exam_lastsem.Text = row["PASSING_EXAM"].ToString();
                                }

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
                    }
                }

                // ================= GET SUBJECT DETAILS =================
                // Use the exact current-semester REGISTRATION_SEMESTER_ID resolved by GetStudentDetailsByRegistrationId
                int currentRegSemId = 0;
                int.TryParse(lbl_RegistrationSemesterId.Text, out currentRegSemId);
                if (currentRegSemId > 0)
                {
                    string subQuery = string.Format(@"SELECT SUBJECT_ID, TYPE_ID FROM {0} WHERE REGISTRATION_SEMESTER_ID = @REG_SEM_ID", tblSemesterSubject);

                    using (SqlCommand subCmd = new SqlCommand(subQuery, con))
                    {
                        subCmd.Parameters.Add("@REG_SEM_ID", SqlDbType.Int).Value = currentRegSemId;
                        SqlDataAdapter daSub = new SqlDataAdapter(subCmd);
                        DataTable dtSub = new DataTable();
                        daSub.Fill(dtSub);

                        foreach (DataRow subRow in dtSub.Rows)
                        {
                            int typeId = Convert.ToInt32(subRow["TYPE_ID"]);
                            string subjectId = subRow["SUBJECT_ID"].ToString();

                            if (typeId == 1 && ddl_GE.Items.FindByValue(subjectId) != null)
                            {
                                ddl_GE.SelectedValue = subjectId;
                            }
                            else if (typeId == 2 && ddl_DSE.Items.FindByValue(subjectId) != null)
                            {
                                ddl_DSE.SelectedValue = subjectId;
                            }
                            else if (typeId == 4 && ddl_SEC.Items.FindByValue(subjectId) != null)
                            {
                                ddl_SEC.SelectedValue = subjectId;
                            }
                            else if (typeId == 6 && ddl_VAC.Items.FindByValue(subjectId) != null)
                            {
                                ddl_VAC.SelectedValue = subjectId;
                            }
                        }
                    }
                }

            }
             
            if (isPrivate)
            {
                GetPrivateStudentFees();
            }
        }
        catch (Exception ex)
        {
            string errorMsg = ex.Message.Replace("'", "").Replace("\r", "").Replace("\n", " ");
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error : " + errorMsg + "');", true);
        }
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        string errorMsg = ""; // errorMsg variable declare kiya hai

        if (ValidateAllFieldsAndDropdowns(out errorMsg))
        {
            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                con.Open();
                SqlTransaction trans = null;

                try
                {
                    trans = con.BeginTransaction();
                    int registrationId = Convert.ToInt32(lbl_id.Text);

                    // 1. Private Status Logic Fixed
                    string regType = lbl_StudentType.Text;
                    bool isPrivate = (regType == "PVT" || regType == "PRIVATE");

                    // Agar Label empty/null ho, TABHI Fallback DB check karein
                    if (string.IsNullOrEmpty(regType))
                    {
                        SqlCommand checkPvtCmd = new SqlCommand("SELECT COUNT(*) FROM PVT_ADMISSION WHERE REGISTRATION_ID=@REG_ID", con, trans);
                        checkPvtCmd.Parameters.AddWithValue("@REG_ID", registrationId);
                        isPrivate = Convert.ToInt32(checkPvtCmd.ExecuteScalar()) > 0;
                    }

                    // Dynamic Table and Procedure Routing
                    string tblPassingExam = isPrivate ? "PVT_ADMISSION_PASSING_EXAM" : "ADMISSION_PASSING_EXAM";
                    string spInsertExam = isPrivate ? "SP_INSERT_PVT_PASSING_EXAM" : "SP_INSERT_PASSING_EXAM";
                    string tblSemesterSubject = isPrivate ? "PVT_ADMISSION_SEMESTER_SUBJECT" : "ADMISSION_SEMESTER_SUBJECT";

                    // 2. DELETE OLD EXAMS Dynamically
                    string deleteQuery = string.Format("DELETE FROM {0} WHERE REGISTRATION_ID=@REGISTRATION_ID", tblPassingExam);
                    SqlCommand deleteCmd = new SqlCommand(deleteQuery, con, trans);
                    deleteCmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                    deleteCmd.ExecuteNonQuery();

                    // Safe Conversion variables
                    double obt10 = string.IsNullOrEmpty(txt_obt_10th.Text) ? 0 : Convert.ToDouble(txt_obt_10th.Text);
                    int total10 = string.IsNullOrEmpty(txt_total_10th.Text) ? 0 : Convert.ToInt32(txt_total_10th.Text);
                    double per10 = string.IsNullOrEmpty(txt_percent_10th.Text) ? 0 : Convert.ToDouble(txt_percent_10th.Text);

                    double obt12 = string.IsNullOrEmpty(txt_obt_12th.Text) ? 0 : Convert.ToDouble(txt_obt_12th.Text);
                    int total12 = string.IsNullOrEmpty(txt_total_12th.Text) ? 0 : Convert.ToInt32(txt_total_12th.Text);
                    double per12 = string.IsNullOrEmpty(txt_percent_12th.Text) ? 0 : Convert.ToDouble(txt_percent_12th.Text);

                    double obtLast = string.IsNullOrEmpty(txt_obtained_lastsem.Text) ? 0 : Convert.ToDouble(txt_obtained_lastsem.Text);
                    int totalLast = string.IsNullOrEmpty(txt_total_lastsem.Text) ? 0 : Convert.ToInt32(txt_total_lastsem.Text);
                    double perLast = string.IsNullOrEmpty(txt_percent_lastsem.Text) ? 0 : Convert.ToDouble(txt_percent_lastsem.Text);

                    // Dropdowns text safe retrieval
                    string board10 = ddl_board_10th.SelectedItem != null ? ddl_board_10th.SelectedItem.Text : "";
                    string board12 = ddl_board_12th.SelectedItem != null ? ddl_board_12th.SelectedItem.Text : "";
                    string uniLast = ddl_university_lastsem.SelectedItem != null ? ddl_university_lastsem.SelectedItem.Text : "";
                    string collLast = ddl_college_lastsem.SelectedItem != null ? ddl_college_lastsem.SelectedItem.Text : "";

                    // 3. INSERT 10TH 
                    InsertPassingExam(con, trans, spInsertExam, registrationId, txt_exam_10th.Text.Trim(), Convert.ToInt32(ddl_year_10th.SelectedValue), board10, txt_school_10th.Text.Trim(), "", "CG", obt10, total10, per10, 1);

                    // 4. INSERT 12TH 
                    InsertPassingExam(con, trans, spInsertExam, registrationId, txt_exam_12th.Text.Trim(), Convert.ToInt32(ddl_year_12th.SelectedValue), board12, txt_school_12th.Text.Trim(), "", "CG", obt12, total12, per12, 2);

                    // LAST SEM (For UG > Sem 1 and Non-PG)
                    if (Convert.ToInt32(hf_semester.Text) > 1 && regType != "PG")
                    {
                        InsertPassingExam(con, trans, spInsertExam, registrationId, txt_exam_lastsem.Text.Trim(), Convert.ToInt32(ddl_year_lastsem.SelectedValue), uniLast, collLast, "", "CG", obtLast, totalLast, perLast, 3);
                    }

                    // LAST SEM For PG
                    if (lbl_RegistrationType.Text == "PG")
                    {
                        string passingExamPG = hf_semester.Text.Trim() == "1" ? txt_exam_lastsemPG.Text.Trim() : txt_exam_lastsem.Text.Trim();

                        InsertPassingExam(con, trans, spInsertExam, registrationId, passingExamPG, Convert.ToInt32(ddl_year_lastsem.SelectedValue), uniLast, collLast, "", "CG", obtLast, totalLast, perLast, 3);
                    }

                    // ================= SUBJECT SAVE & PRIVATE FEES UPSERT =================
                    if (lbl_RegistrationType.Text == "UG")
                    {
                        int regSemId = Convert.ToInt32(lbl_RegistrationSemesterId.Text);

                        // Fallback Query with dynamic PVT table support
                        if (regSemId <= 0)
                        {
                            string targetTable = isPrivate ? "PVT_ADMISSION_SEMESTER" : "ADMISSION_SEMESTER";
                            string getSemSql = string.Format("SELECT ISNULL(MAX(REGISTRATION_SEMESTER_ID),0) FROM {0} WHERE REGISTRATION_ID=@REG_ID", targetTable);

                            SqlCommand getSemCmd = new SqlCommand(getSemSql, con, trans);
                            getSemCmd.Parameters.AddWithValue("@REG_ID", registrationId);
                            regSemId = Convert.ToInt32(getSemCmd.ExecuteScalar());
                        }

                        if (regSemId <= 0)
                        {
                            throw new Exception("Registration Semester record not found.");
                        }

                        // Save Subjects
                        SaveSelectedSubjects(con, trans, regSemId, isPrivate);

                        SaveAllSemesterSelectedSubjects(con, trans, regSemId, isPrivate);

                        // Dynamic Verification Check
                        string verifyQuery = string.Format("SELECT COUNT(*) FROM {0} WHERE REGISTRATION_SEMESTER_ID=@ID", tblSemesterSubject);
                        SqlCommand verifyCmd = new SqlCommand(verifyQuery, con, trans);
                        verifyCmd.Parameters.AddWithValue("@ID", regSemId);

                        int totalSubjects = Convert.ToInt32(verifyCmd.ExecuteScalar());

                        if (totalSubjects == 0)
                        {
                            throw new Exception("No subject selected or saved.");
                        }

                        // ================= PRIVATE FEES UPSERT BLOCK =================
                        if (isPrivate)
                        {
                            int prFee = Convert.ToInt32(lbl_PR_FEES.Text);
                            int nprFee = Convert.ToInt32(lbl_NPR_FEES.Text);
                            int jbsFee = Convert.ToInt32(lbl_JBS.Text);
                            int fwdFee = Convert.ToInt32(lbl_FORWADING.Text);
                            int totalFee = Convert.ToInt32(lbl_TOTAL.Text);

                            SqlCommand feeCmd = new SqlCommand("sp_PVT_Admission_Semester_FEES_Upsert", con, trans);
                            feeCmd.CommandType = CommandType.StoredProcedure;
                            feeCmd.Parameters.AddWithValue("@REGISTRATION_SEMESTER_ID", regSemId);
                            feeCmd.Parameters.AddWithValue("@PR_FEES", prFee);
                            feeCmd.Parameters.AddWithValue("@NPR_FEES", nprFee);
                            feeCmd.Parameters.AddWithValue("@JBS", jbsFee);
                            feeCmd.Parameters.AddWithValue("@FORWARDING", fwdFee);
                            feeCmd.Parameters.AddWithValue("@TOTAL", totalFee);

                            feeCmd.ExecuteNonQuery();
                        }
                    }

                    // ================= COMMIT TRANSACTION =================
                    trans.Commit();

                    string redirectUrl = "ChangePhoto.aspx";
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

                    string errMessage = ex.Message.Replace("'", "\\'").Replace("\r\n", " ").Replace("\n", " ");
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ErrorAlert", "alert('Error: " + errMessage + "');", true);
                }
            }
        }
        else
        {
            // Yahan ab exact errorMsg alert me show hoga jo ValidateAllFieldsAndDropdowns ne diya hai
            if (!string.IsNullOrEmpty(errorMsg))
            {
                string cleanMsg = errorMsg.Replace("'", "\\'").Replace("\r\n", " ").Replace("\n", " ");
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ValidationAlert", "alert('" + cleanMsg + "');", true);
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ValidationAlert", "alert('Validation Failed. Please check input fields.');", true);
            }
        }
    }

    private void InsertPassingExam(SqlConnection con, SqlTransaction trans, string spName, int registrationId, string passingExam, int passingYear, string boardUniversity, string schoolCollege, string rollNo, string stateName, double marks, int totalMarks, double percentage, int orderToShow)
    {
        SqlCommand cmd = new SqlCommand(spName, con, trans);

        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
        cmd.Parameters.AddWithValue("@PASSING_EXAM", passingExam);
        cmd.Parameters.AddWithValue("@PASSING_YEAR", passingYear);
        cmd.Parameters.AddWithValue("@BOARD_UNIVERSITY", boardUniversity);
        cmd.Parameters.AddWithValue("@SCHOOL_COLLEGE", schoolCollege);
        cmd.Parameters.AddWithValue("@B_State", stateName);
        cmd.Parameters.AddWithValue("@ROLLNO", rollNo);
        cmd.Parameters.AddWithValue("@MARKS", marks);
        cmd.Parameters.AddWithValue("@TOTALMARKS", totalMarks);
        cmd.Parameters.AddWithValue("@PERCENTAGE", percentage);
        cmd.Parameters.AddWithValue("@ORDER_TO_SHOW", orderToShow);
        cmd.ExecuteNonQuery();
    }

    private void SaveSelectedSubjects(SqlConnection conn, SqlTransaction transaction, int registrationSemesterId, bool isPrivate)
    {
        string tblSemesterSubject = isPrivate ? "PVT_ADMISSION_SEMESTER_SUBJECT" : "ADMISSION_SEMESTER_SUBJECT";

        // Dynamic Delete Old Subjects
        string deleteQuery = string.Format("DELETE FROM {0} WHERE REGISTRATION_SEMESTER_ID=@REGISTRATION_SEMESTER_ID", tblSemesterSubject);
        using (SqlCommand cmdDelete = new SqlCommand(deleteQuery, conn, transaction))
        {
            cmdDelete.Parameters.AddWithValue("@REGISTRATION_SEMESTER_ID", registrationSemesterId);
            cmdDelete.ExecuteNonQuery();
        }

        // GE
        if (ddl_GE.Visible && ddl_GE.SelectedIndex > 0)
        {
            InsertSemesterSubject(conn, transaction, tblSemesterSubject, registrationSemesterId, Convert.ToInt32(ddl_GE.SelectedValue), 1);
        }

        // DSE
        if (ddl_DSE.Visible && ddl_DSE.SelectedIndex > 0)
        {
            InsertSemesterSubject(conn, transaction, tblSemesterSubject, registrationSemesterId, Convert.ToInt32(ddl_DSE.SelectedValue), 2);
        }

        // SEC
        if (ddl_SEC.Visible && ddl_SEC.SelectedIndex > 0)
        {
            InsertSemesterSubject(conn, transaction, tblSemesterSubject, registrationSemesterId, Convert.ToInt32(ddl_SEC.SelectedValue), 4);
        }
          
        // VAC
        if (ddl_VAC.Visible && ddl_VAC.SelectedIndex > 0)
        {
            InsertSemesterSubject(conn, transaction, tblSemesterSubject, registrationSemesterId, Convert.ToInt32(ddl_VAC.SelectedValue), 6);
        }
         
         
        string checkQuery = string.Format("SELECT COUNT(*) FROM {0} WHERE REGISTRATION_SEMESTER_ID=@ID", tblSemesterSubject);
        SqlCommand checkCmd = new SqlCommand(checkQuery, conn, transaction);
        checkCmd.Parameters.AddWithValue("@ID", registrationSemesterId);

        int totalSubjects = Convert.ToInt32(checkCmd.ExecuteScalar());

        if (totalSubjects == 0)
        {
            throw new Exception("No subject selected. Please select at least one subject.");
        }
    }
     
    private void InsertSemesterSubject(SqlConnection con, SqlTransaction trans, string tableName, int registrationSemesterId, int subjectId, int typeId)
    {
        string insertQuery = string.Format("INSERT INTO {0} (REGISTRATION_SEMESTER_ID, SUBJECT_ID, TYPE_ID) VALUES (@REGISTRATION_SEMESTER_ID, @SUBJECT_ID, @TYPE_ID)", tableName);
        using (SqlCommand cmd = new SqlCommand(insertQuery, con, trans))
        {
            cmd.Parameters.AddWithValue("@REGISTRATION_SEMESTER_ID", registrationSemesterId);
            cmd.Parameters.AddWithValue("@SUBJECT_ID", subjectId);
            cmd.Parameters.AddWithValue("@TYPE_ID", typeId);
            cmd.ExecuteNonQuery();
        }
    }

    private object GetSelectedValue(DropDownList ddl)
    {
        return string.IsNullOrWhiteSpace(ddl.SelectedValue) || ddl.SelectedValue == "0" ? (object)DBNull.Value : ddl.SelectedValue;
    }

    private void SaveAllSemesterSelectedSubjects(SqlConnection conn, SqlTransaction transaction, int registrationSemesterId, bool isPrivate)
    {
        string tblSemesterSubject = isPrivate ? "PVT_ADMISSION_ALL_SEMESTER_SUBJECTS" : "ADMISSION_ALL_SEMESTER_SUBJECTS";
        int semester = Convert.ToInt32(hf_semester.Text);
        int courseId = Convert.ToInt32(hf_admissionclass.Text);
        string query = "";

        if (semester == 3)
        {
            query = string.Format(@"IF EXISTS (SELECT 1 FROM {0} WHERE REGISTRATION_SEMESTER_ID = @REG_SEM_ID AND COURSE_ID = @COURSE_ID)
                                UPDATE {0} SET VAC_SEM_1 = @VAC_SEM_1, GE_SEM_1 = @GE_SEM_1, SEC_SEM_2 = @SEC_SEM_2, GE_SEM_2 = @GE_SEM_2 WHERE REGISTRATION_SEMESTER_ID = @REG_SEM_ID AND COURSE_ID = @COURSE_ID
                                ELSE INSERT INTO {0} (REGISTRATION_SEMESTER_ID, COURSE_ID, VAC_SEM_1, GE_SEM_1, SEC_SEM_2, GE_SEM_2) VALUES (@REG_SEM_ID, @COURSE_ID, @VAC_SEM_1, @GE_SEM_1, @SEC_SEM_2, @GE_SEM_2)", tblSemesterSubject);

            using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@REG_SEM_ID", registrationSemesterId);
                cmd.Parameters.AddWithValue("@COURSE_ID", courseId);
                cmd.Parameters.AddWithValue("@VAC_SEM_1", GetSelectedValue(ddl_VAC_1));
                cmd.Parameters.AddWithValue("@GE_SEM_1", GetSelectedValue(ddl_GE_1));
                cmd.Parameters.AddWithValue("@SEC_SEM_2", GetSelectedValue(ddl_SEC_2));
                cmd.Parameters.AddWithValue("@GE_SEM_2", GetSelectedValue(ddl_GE_2));
                //cmd.Parameters.AddWithValue("@VAC_SEM_3", DBNull.Value);
                //cmd.Parameters.AddWithValue("@GE_SEM_3", DBNull.Value);
                //cmd.Parameters.AddWithValue("@DSE_SEM_3", DBNull.Value);
                //cmd.Parameters.AddWithValue("@SEC_SEM_4", DBNull.Value);
                //cmd.Parameters.AddWithValue("@GE_SEM_4", DBNull.Value);
                //cmd.Parameters.AddWithValue("@DSE_SEM_4", DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }
        else if (semester == 5)
        {
            if (ddl_GEorDSE.SelectedValue == "GE")
            {
                query = string.Format(@"IF EXISTS (SELECT 1 FROM {0} WHERE REGISTRATION_SEMESTER_ID = @REG_SEM_ID AND COURSE_ID = @COURSE_ID)
                                UPDATE {0} SET VAC_SEM_1 = @VAC_SEM_1, GE_SEM_1 = @GE_SEM_1, SEC_SEM_2 = @SEC_SEM_2, GE_SEM_2 = @GE_SEM_2, VAC_SEM_3 = @VAC_SEM_3, GE_SEM_3 = @GE_SEM_3, DSE_SEM_3 = @DSE_SEM_3, SEC_SEM_4 = @SEC_SEM_4, GE_SEM_4 = @GE_SEM_4, DSE_SEM_4 = @DSE_SEM_4 
                                ELSE INSERT INTO {0} (REGISTRATION_SEMESTER_ID, COURSE_ID, VAC_SEM_1, GE_SEM_1, SEC_SEM_2, GE_SEM_2, VAC_SEM_3, GE_SEM_3, DSE_SEM_3, SEC_SEM_4, GE_SEM_4, DSE_SEM_4)
                                VALUES (@REG_SEM_ID, @COURSE_ID, @VAC_SEM_1, @GE_SEM_1, @SEC_SEM_2, @GE_SEM_2, @VAC_SEM_3, @GE_SEM_3, @DSE_SEM_3, @SEC_SEM_4, @GE_SEM_4, @DSE_SEM_4)", tblSemesterSubject);

                using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@REG_SEM_ID", registrationSemesterId);
                    cmd.Parameters.AddWithValue("@COURSE_ID", courseId);
                    cmd.Parameters.AddWithValue("@VAC_SEM_1", GetSelectedValue(ddl_VAC_1));
                    cmd.Parameters.AddWithValue("@GE_SEM_1", GetSelectedValue(ddl_GE_1));
                    cmd.Parameters.AddWithValue("@SEC_SEM_2", GetSelectedValue(ddl_SEC_2));
                    cmd.Parameters.AddWithValue("@GE_SEM_2", GetSelectedValue(ddl_GE_2));
                    cmd.Parameters.AddWithValue("@VAC_SEM_3", GetSelectedValue(ddl_VAC_3));
                    cmd.Parameters.AddWithValue("@GE_SEM_3", GetSelectedValue(ddl_GE_3));
                    cmd.Parameters.AddWithValue("@DSE_SEM_3", DBNull.Value);
                    cmd.Parameters.AddWithValue("@SEC_SEM_4", GetSelectedValue(ddl_SEC_4));
                    cmd.Parameters.AddWithValue("@GE_SEM_4", GetSelectedValue(ddl_GE_4));
                    cmd.Parameters.AddWithValue("@DSE_SEM_4", DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            } 
            else if (ddl_GEorDSE.SelectedValue == "DSE")
            {
                query = string.Format(@"IF EXISTS (SELECT 1 FROM {0} WHERE REGISTRATION_SEMESTER_ID = @REG_SEM_ID AND COURSE_ID = @COURSE_ID)
                                UPDATE {0} SET VAC_SEM_1 = @VAC_SEM_1, GE_SEM_1 = @GE_SEM_1, SEC_SEM_2 = @SEC_SEM_2, GE_SEM_2 = @GE_SEM_2, VAC_SEM_3 = @VAC_SEM_3, GE_SEM_3 = @GE_SEM_3, DSE_SEM_3 = @DSE_SEM_3, SEC_SEM_4 = @SEC_SEM_4, GE_SEM_4 = @GE_SEM_4, DSE_SEM_4 = @DSE_SEM_4 
                                ELSE INSERT INTO {0} (REGISTRATION_SEMESTER_ID, COURSE_ID, VAC_SEM_1, GE_SEM_1, SEC_SEM_2, GE_SEM_2, VAC_SEM_3, GE_SEM_3, DSE_SEM_3, SEC_SEM_4, GE_SEM_4, DSE_SEM_4)
                                VALUES (@REG_SEM_ID, @COURSE_ID, @VAC_SEM_1, @GE_SEM_1, @SEC_SEM_2, @GE_SEM_2, @VAC_SEM_3, @GE_SEM_3, @DSE_SEM_3, @SEC_SEM_4, @GE_SEM_4, @DSE_SEM_4)", tblSemesterSubject);

                using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@REG_SEM_ID", registrationSemesterId);
                    cmd.Parameters.AddWithValue("@COURSE_ID", courseId);
                    cmd.Parameters.AddWithValue("@VAC_SEM_1", GetSelectedValue(ddl_VAC_1));
                    cmd.Parameters.AddWithValue("@GE_SEM_1", GetSelectedValue(ddl_GE_1));
                    cmd.Parameters.AddWithValue("@SEC_SEM_2", GetSelectedValue(ddl_SEC_2));
                    cmd.Parameters.AddWithValue("@GE_SEM_2", GetSelectedValue(ddl_GE_2));
                    cmd.Parameters.AddWithValue("@VAC_SEM_3", GetSelectedValue(ddl_VAC_3));
                    cmd.Parameters.AddWithValue("@GE_SEM_3", DBNull.Value);
                    cmd.Parameters.AddWithValue("@DSE_SEM_3", GetSelectedValue(ddl_DSE_3));
                    cmd.Parameters.AddWithValue("@SEC_SEM_4", GetSelectedValue(ddl_SEC_4));
                    cmd.Parameters.AddWithValue("@GE_SEM_4", DBNull.Value);
                    cmd.Parameters.AddWithValue("@DSE_SEM_4", GetSelectedValue(ddl_DSE_4));
                    cmd.ExecuteNonQuery();
                }
            }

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
        Response.Redirect("AcademicDetails.aspx?rid=" + uiHelper.encrypt(lbl_id.Text));
    }
     

    protected void SetSemesterSubjects()
    {
        div_GE.Visible = false;
        div_DSE.Visible = false;
        div_VAC.Visible = false;
        div_SEC.Visible = false;  
        div_if3rd.Visible = false;

        string sem = hf_semester.Text.Trim();

        switch (sem)
        {
            case "1":
                ddl_GEorDSE.Visible = false;
                lbl_SSmsgenglish.Visible = false;
                lbl_SSmsgHindi.Visible = false;

                div_GE.Visible = true;
                div_VAC.Visible = true;                 
                break;
                 
            case "3":

                div_if3rd.Visible = true;
                lbl_SSmsgenglish.Text = "3rd Semester students can select either GE or DSE for the 3rd Semester. You can choose only one option, not both.";
                lbl_SSmsgHindi.Text = "तृतीय सेमेस्टर के विद्यार्थी 3rd Semester के लिए GE या DSE में से किसी एक का चयन कर सकते हैं। दोनों का चयन एक साथ नहीं कर सकते।";

                lbl_SSmsgenglish.Visible = true;
                lbl_SSmsgHindi.Visible = true;

                div_GE.Visible = (ddl_GEorDSE.SelectedValue == "GE");
                div_DSE.Visible = (ddl_GEorDSE.SelectedValue == "DSE");
                div_VAC.Visible = true;

                break;
                 
            case "5":
                div_if3rd.Visible = true;
                if (ddl_GEorDSE.SelectedValue == "") Sub_select.Visible = false;

                lbl_SSmsgenglish.Text = "Before filling out the form, 5th Semester students must select the same GE or DSE option they chose in their 3rd and 4th Semesters.";
                lbl_SSmsgHindi.Text = "फॉर्म भरने से पहले 5वें सेमेस्टर के विद्यार्थियों को 3rd और 4th Semester में चुने गए GE या DSE विकल्प का ही चयन करना होगा।";

                lbl_SSmsgenglish.Visible = true;
                lbl_SSmsgHindi.Visible = true;
                
                div_VAC.Visible = true;
                div_SEC.Visible = true;
                div_GE.Visible = (ddl_GEorDSE.SelectedValue == "GE");
                div_DSE.Visible = (ddl_GEorDSE.SelectedValue == "DSE");
                break;

             
        }
    }


    protected void btn_Subjectreset_Click(object sender, EventArgs e)
    {
        ddl_GE.ClearSelection();
        ddl_DSE.ClearSelection();
        ddl_SEC.ClearSelection();
        ddl_VAC.ClearSelection();

        ddl_GE.ClearSelection(); 
        ddl_GE_1.ClearSelection();
        ddl_GE_2.ClearSelection();
        ddl_GE_3.ClearSelection();
        ddl_GE_4.ClearSelection();

        ddl_DSE.ClearSelection();
        ddl_DSE_3.ClearSelection();
        ddl_DSE_4.ClearSelection(); 

        ddl_SEC.ClearSelection();
        ddl_SEC_2.ClearSelection();
        ddl_SEC_4.ClearSelection();

        ddl_VAC.ClearSelection();
        ddl_VAC_1.ClearSelection();
        ddl_VAC_3.ClearSelection();

        ddl_GEorDSE.SelectedValue = "";
        if (ddl_GEorDSE.SelectedValue == "")
        {
            ddl_GEorDSE_SelectedIndexChanged(ddl_GEorDSE, EventArgs.Empty);
        }
        SetSemesterSubjects();
        DropdownData();
    }

    #region 
    public void GetPrivateStudentFees()
    { 
        divPVTFEES.Visible = true;

        try
        {
            if (!string.IsNullOrEmpty(lbl_Combinationid.Text))
            {
                using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
                {
                    string query = "SELECT ISNULL(PR_Fees, 0) AS PR_Fees, ISNULL(Non_PR_Fees, 0) AS Non_PR_Fees FROM TBL_COMBINATION WHERE COMBINATION_ID = @COMBINATION_ID";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@COMBINATION_ID", Convert.ToInt32(lbl_Combinationid.Text));

                        con.Open();
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                lbl_CombinationPrFees.Text = dr["PR_Fees"].ToString();
                                lbl_CombinationNprFees.Text = dr["Non_PR_Fees"].ToString();
                            }
                        }
                    }
                }
            }


            if (div_VAC.Visible && ddl_VAC.SelectedIndex > 0)
            {
                lbl_VacNprFees.Text = "50";
            }
            else lbl_VacNprFees.Text = "0";

            if (ddl_SEC.Visible && ddl_SEC.SelectedIndex > 0)
            {
                lbl_SecNprFees.Text = "50";
            }
            else lbl_SecNprFees.Text = "0";

            if (div_GE.Visible && ddl_GE.SelectedIndex > 0)
            {
                int geSubjectId = Convert.ToInt32(ddl_GE.SelectedValue);
                AddSubjectTypeFee(geSubjectId, false);
            }
            else
            {
                lbl_GeNprFees.Text = "0";
                lbl_GePrFees.Text = "0";
            }

            if (div_DSE.Visible && ddl_DSE.SelectedIndex > 0)
            {
                int dseSubjectId = Convert.ToInt32(ddl_DSE.SelectedValue);
                AddSubjectTypeFee(dseSubjectId, true);
            }
            else
            {
                lbl_DseNprFees.Text = "0";
                lbl_DsePrFees.Text = "0";
            }

            lbl_AecNprFees.Text = "50";

            CalculatePvtTotalFees();

        }
        catch (Exception ex)
        {
            string errorMsg = ex.Message.Replace("'", "\\'").Replace("\r\n", " ").Replace("\n", " ");
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "FeeError", "alert('Fee Calculation Error: " + errorMsg + "');", true);
        }
    }

    private void CalculatePvtTotalFees()
    {
        int prFees = 0;
        int nonPrFees = 0;
        int jbsFees = 500;
        int forwardingFees = 30;


        int GePrFees = Convert.ToInt32(lbl_GePrFees.Text);
        int CombinationPrFees = Convert.ToInt32(lbl_CombinationPrFees.Text);
        int DsePrFees = Convert.ToInt32(lbl_DsePrFees.Text);

        prFees = GePrFees + CombinationPrFees + DsePrFees;
        lbl_PR_FEES.Text = prFees.ToString();
        lbl_PR_FEES.Visible = true;

        int CombinationNprFees = Convert.ToInt32(lbl_CombinationNprFees.Text);
        int GeNprFees = Convert.ToInt32(lbl_GeNprFees.Text);
        int AecNprFees = Convert.ToInt32(lbl_AecNprFees.Text);
        int VacNprFees = Convert.ToInt32(lbl_VacNprFees.Text);
        int SecNprFees = Convert.ToInt32(lbl_SecNprFees.Text);
        int DseNprFees = Convert.ToInt32(lbl_DseNprFees.Text);

        nonPrFees = CombinationNprFees + GeNprFees + AecNprFees + VacNprFees + SecNprFees + DseNprFees;
        lbl_NPR_FEES.Text = nonPrFees.ToString();
        lbl_NPR_FEES.Visible = true;

        lbl_JBS.Text = jbsFees.ToString();
        lbl_JBS.Visible = true;

        lbl_FORWADING.Text = forwardingFees.ToString();
        lbl_FORWADING.Visible = true;

        int totalFees = prFees + nonPrFees + jbsFees + forwardingFees;

        lbl_TOTAL.Text = totalFees.ToString();
        lbl_TOTAL.Visible = true;
    } 
    #endregion

    private void AddSubjectTypeFee(int subjectId, bool isDse)
    {
        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        { 
            string query = @"SELECT ISNULL(m.SUBJECT_TYPE, s.SUBJECT_TYPE) AS FINAL_SUBJECT_TYPE
            FROM ADMISSION_SUBJECT s LEFT JOIN ADMISSION_SUBJECT m  ON s.MAPPED_SUBECT_ID = m.SUBJECT_ID AND m.Discipline = 1 WHERE s.SUBJECT_ID = @SUBJECT_ID";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@SUBJECT_ID", SqlDbType.Int).Value = subjectId;

                con.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    string subType = result.ToString().Trim().ToUpper();
                    bool isPractical = (subType == "PR" || subType == "PRACTICAL");

                    if (!isDse)
                    {
                        lbl_GePrFees.Text = isPractical ? "100" : "0";
                        lbl_GeNprFees.Text = isPractical ? "0" : "50";
                    }
                    else
                    {
                        lbl_DsePrFees.Text = isPractical ? "100" : "0";
                        lbl_DseNprFees.Text = isPractical ? "0" : "50";
                    }
                }
            }
        }
    }

    protected void ddl_DSE_SelectedIndexChangedCS(object sender, EventArgs e)
    {  
        if (lbl_IsPvt.Text == "PVT" || lbl_IsPvt.Text == "PRIVATE")
        {
            GetPrivateStudentFees();
        }
    }

    protected void ddl_GE_SelectedIndexChangedCS(object sender, EventArgs e)
    {
        if (lbl_IsPvt.Text == "PVT" || lbl_IsPvt.Text == "PRIVATE")
        {
            GetPrivateStudentFees();
        } 
    }
   
    protected void ddl_VAC_SelectedIndexChangedCS(object sender, EventArgs e)
    {
        if (lbl_IsPvt.Text == "PVT" || lbl_IsPvt.Text == "PRIVATE")
        {
            GetPrivateStudentFees();
        }
    }
   
    protected void ddl_SEC_SelectedIndexChangedCS(object sender, EventArgs e)
    {
        if (lbl_IsPvt.Text == "PVT" || lbl_IsPvt.Text == "PRIVATE")
        {
            GetPrivateStudentFees();
        }
    }

    private void DropdownData()
    {
        string selectedSubjects = ""; 
        int courseId = Convert.ToInt32(hf_admissionclass.Text);
        int smester = Convert.ToInt32(hf_semester.Text);
        string Combinationgroup = lbl_Combinationgroup.Text.Trim();

        if (smester  == 1)
        {
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_GE, courseId, 1, 1, selectedSubjects, Combinationgroup);
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_DSE, courseId, 1, 2, selectedSubjects, Combinationgroup);
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_SEC, courseId, 1, 4, selectedSubjects, Combinationgroup);
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_VAC, courseId, 1, 6, selectedSubjects, Combinationgroup); 
        }
        if (smester == 3)
        { 
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_VAC, courseId, 3, 6, selectedSubjects, Combinationgroup);
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_GE, courseId, 3, 1, selectedSubjects, Combinationgroup);
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_DSE, courseId, 3, 2, selectedSubjects, Combinationgroup); 
        }
        if (smester == 5)
        {
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_VAC, courseId, 5, 6, selectedSubjects, Combinationgroup);
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_SEC, courseId, 5, 4, selectedSubjects, Combinationgroup);
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_GE, courseId, 5, 1, selectedSubjects, Combinationgroup);
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_DSE, courseId, 5, 2, selectedSubjects, Combinationgroup);
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_VAC_3, courseId, 3, 6, selectedSubjects, Combinationgroup);
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_GE_3, courseId, 3, 1, selectedSubjects, Combinationgroup);
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_SEC_4, courseId, 4, 4, selectedSubjects, Combinationgroup);
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_GE_4, courseId, 4, 1, selectedSubjects, Combinationgroup);
        }
        semestersubjectshelper.GetSemesterTypeSubjects(ddl_VAC_1, courseId, 1, 6, selectedSubjects, Combinationgroup);
        semestersubjectshelper.GetSemesterTypeSubjects(ddl_GE_1, courseId, 1, 1, selectedSubjects, Combinationgroup);
        semestersubjectshelper.GetSemesterTypeSubjects(ddl_GE_2, courseId, 2, 1, selectedSubjects, Combinationgroup);
        semestersubjectshelper.GetSemesterTypeSubjects(ddl_SEC_2, courseId, 2, 4, selectedSubjects, Combinationgroup);
        semestersubjectshelper.GetSemesterTypeSubjects(ddl_DSE_3, courseId, 3, 2, selectedSubjects, Combinationgroup);
        semestersubjectshelper.GetSemesterTypeSubjects(ddl_DSE_4, courseId, 4, 2, selectedSubjects, Combinationgroup); 
        
    }


    


   
 
    #region ASPX Dropdowns – SelectedIndexChanged Section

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

    protected void ddl_semester_SelectedIndexChanged(object sender, EventArgs e)
    {
        SetSemesterSubjects();
        //BindSemesterSubjects();
    }

    protected void ddl_GEorDSE_SelectedIndexChanged(object sender, EventArgs e)
    {
        string selectedValue = ddl_GEorDSE.SelectedValue; 

        if (selectedValue == "")
        {
            div_4and5.Visible = false;
        }

        if (selectedValue == "DSE")
        {
            if (hf_semester.Text == "3")
            {
                div_DSE.Visible = true; 
                div_GE.Visible = false;
                ddl_DSE.Attributes["required"] = "required";
                semestersubjectshelper.GetSemesterTypeSubjects(ddl_DSE, Convert.ToInt32(hf_admissionclass.Text), 3, 2, "", lbl_Combinationgroup.Text.Trim());

            }
            else if (hf_semester.Text == "5")
            {
                Sub_select.Visible = true;
                div_4and5.Visible = true;
                div_DSE.Visible = true;
                div_DSE_3.Visible = true;
                div_DSE_4.Visible = true;

                div_GE.Visible = false;
                div_GE_3.Visible = false; 
                div_GE_4.Visible = false;
                ddl_GE_3.ClearSelection();
                ddl_GE_4.ClearSelection();

                ddl_DSE.Attributes["required"] = "required";
                ddl_DSE_3.Attributes["required"] = "required";
                ddl_DSE_4.Attributes["required"] = "required";

            }
        }

        else if (selectedValue == "GE")
        {
            if (hf_semester.Text == "3")
            {
                div_GE.Visible = true;
                div_DSE.Visible = false;

                ddl_GE.Attributes["required"] = "required";
            }
            else if (hf_semester.Text == "5")
            {
                Sub_select.Visible = true;
                div_4and5.Visible = true;

                div_GE.Visible = true;
                div_GE_3.Visible = true;
                div_GE_4.Visible = true;

                div_DSE.Visible = false;
                div_DSE_3.Visible = false; 
                div_DSE_4.Visible = false;
                ddl_DSE_3.ClearSelection();
                ddl_DSE_4.ClearSelection();

                ddl_GE.Attributes["required"] = "required";
                ddl_GE_3.Attributes["required"] = "required";
                ddl_GE_4.Attributes["required"] = "required";
            }

        }
    }
     

        #region ddl_GE  SelectedIndexChanged

        protected void ddl_GE_1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (hf_semester.Text == "3")
            {
                string selectedSubjects = ddl_GE_1.SelectedValue.ToString();
                int courseId = Convert.ToInt32(hf_admissionclass.Text);
                semestersubjectshelper.GetSemesterTypeSubjects(ddl_GE, courseId, 3, 1, selectedSubjects, lbl_Combinationgroup.Text.Trim());

             semestersubjectshelper.GetSemesterTypeSubjects(ddl_DSE, courseId, 3, 2, "", lbl_Combinationgroup.Text.Trim());
            }
            else
            {
                string selectedSubjects = ddl_GE_1.SelectedValue.ToString();
                int courseId = Convert.ToInt32(hf_admissionclass.Text);
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_GE_3, courseId, 3, 1, selectedSubjects, lbl_Combinationgroup.Text.Trim());
            }

        }
        protected void ddl_GE_3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (hf_semester.Text == "5")
            {
                string selectedSubjects = ddl_GE_1.SelectedValue.ToString();
                selectedSubjects = selectedSubjects + "," + ddl_GE_3.SelectedValue.ToString();
                int courseId = Convert.ToInt32(hf_admissionclass.Text);
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_GE, courseId, 5, 1, selectedSubjects, lbl_Combinationgroup.Text.Trim());
            }


            if (Convert.ToInt32(ddl_GE_3.SelectedValue) > 0)
            {
                ddl_DSE.Enabled = false;
                ddl_DSE_3.Enabled = false;
                ddl_DSE_4.Enabled = false;
                div_mssC.Visible = true;
                lblmsg.Text = "You selected GE, so you cannot choose DSE. \n आपने जीई का चयन किया है, इसलिए आप डीएसई का चयन नहीं कर सकते।";
            }
        }
        protected void ddl_GE_5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        protected void ddl_GE_2_SelectedIndexChanged(object sender, EventArgs e)
        {
        if (hf_semester.Text == "3")
        {
            string selectedSubjects = ddl_GE_1.SelectedValue + "," + ddl_GE_2.SelectedValue;
            int courseId = Convert.ToInt32(hf_admissionclass.Text);
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_GE, courseId, 3, 1, selectedSubjects, lbl_Combinationgroup.Text.Trim());
        }
        if (hf_semester.Text == "5")
        {
            string selectedSubjects = ddl_GE_1.SelectedValue + "," + ddl_GE_2.SelectedValue;
            int courseId = Convert.ToInt32(hf_admissionclass.Text);
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_GE_4, courseId, 4, 1, selectedSubjects, lbl_Combinationgroup.Text.Trim());
        }

        
        }
        protected void ddl_GE_4_SelectedIndexChanged(object sender, EventArgs e)
        {
        } 
        protected void ddl_GE_6_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        #endregion 

        #region ddl_DSE SelectedIndexChanged
        protected void ddl_DSE_3_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (hf_semester.Text == "5")
            {
                string selectedSubjects = ddl_DSE_3.SelectedValue.ToString();
                int courseId = Convert.ToInt32(hf_admissionclass.Text);
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_DSE, courseId, 5, 2, selectedSubjects, lbl_Combinationgroup.Text.Trim());
            }

            if (Convert.ToInt32(ddl_DSE_3.SelectedValue) > 0)
            { 
                div_mssC.Visible = true;
                lblmsg.Text = "You selected DSE, so you cannot choose GE.";
            }

        }
        protected void ddl_DSE_5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        protected void ddl_DSE_4_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
        protected void ddl_DSE_6_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        #endregion

        #region ddl_SEC SelectedIndexChanged

        protected void ddl_SEC_2_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedSubjects = ddl_SEC_2.SelectedValue.ToString();
            int courseId = Convert.ToInt32(hf_admissionclass.Text);
        semestersubjectshelper.GetSemesterTypeSubjects(ddl_SEC_4, courseId, 4, 4, selectedSubjects, lbl_Combinationgroup.Text.Trim());
        }

        protected void ddl_SEC_4_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (hf_semester.Text == "5")
            {
                string selectedSubjects = ddl_SEC_2.SelectedValue.ToString();
                selectedSubjects = selectedSubjects + "," + ddl_SEC_4.SelectedValue.ToString();
                int courseId = Convert.ToInt32(hf_admissionclass.Text);
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_SEC, courseId, 5, 4, selectedSubjects, lbl_Combinationgroup.Text.Trim());
            }

        }
        protected void ddl_SEC_6_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        #endregion

        #region ddl_VAC SelectedIndexChanged
        protected void ddl_VAC_1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (hf_semester.Text == "3")
            {
                string selectedSubjects = ddl_VAC_1.SelectedValue.ToString();
                int courseId = Convert.ToInt32(hf_admissionclass.Text);
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_VAC, courseId, 3, 6, selectedSubjects, lbl_Combinationgroup.Text.Trim());
            }
            else if (hf_semester.Text == "5")
            {
                string selectedSubjects = ddl_VAC_1.SelectedValue.ToString();
                int courseId = Convert.ToInt32(hf_admissionclass.Text);
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_VAC_3, courseId, 3, 6, selectedSubjects, lbl_Combinationgroup.Text.Trim());
            }

        }

        protected void ddl_VAC_3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (hf_semester.Text == "5")
            {
                string selectedSubjects = ddl_VAC_1.SelectedValue.ToString();
                selectedSubjects = selectedSubjects + "," + ddl_VAC_3.SelectedValue.ToString();
                int courseId = Convert.ToInt32(hf_admissionclass.Text);
            semestersubjectshelper.GetSemesterTypeSubjects(ddl_VAC, courseId, 5, 6, selectedSubjects, lbl_Combinationgroup.Text.Trim());
            }
        }

        protected void ddl_VAC_5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        #endregion

    #endregion

    private bool ValidateAllFieldsAndDropdowns(out string errorMessage)
    {
        errorMessage = "";
        string sem = hf_semester.Text.Trim();
        string regType = lbl_RegistrationType.Text.Trim();
        string selectedGEorDSE = ddl_GEorDSE.SelectedValue;

        // --- 1. 10th Fields Check ---
        if (string.IsNullOrEmpty(txt_school_10th.Text)) { errorMessage = "10th School Name is required."; return false; }
        if (string.IsNullOrEmpty(txt_obt_10th.Text)) { errorMessage = "10th Obtained Marks are required."; return false; }
        if (string.IsNullOrEmpty(txt_total_10th.Text)) { errorMessage = "10th Total Marks are required."; return false; }
        if (string.IsNullOrEmpty(txt_percent_10th.Text)) { errorMessage = "10th Percentage is required."; return false; }

        // --- 2. 12th Fields Check ---
        if (string.IsNullOrEmpty(txt_school_12th.Text)) { errorMessage = "12th School Name is required."; return false; }
        if (string.IsNullOrEmpty(txt_obt_12th.Text)) { errorMessage = "12th Obtained Marks are required."; return false; }
        if (string.IsNullOrEmpty(txt_total_12th.Text)) { errorMessage = "12th Total Marks are required."; return false; }
        if (string.IsNullOrEmpty(txt_percent_12th.Text)) { errorMessage = "12th Percentage is required."; return false; }
         
        // If the Semester is 1 or 3, or the Registration Type is PG.
        if (sem == "5" || sem == "3" || regType == "PG")
        {
            if (string.IsNullOrEmpty(txt_obtained_lastsem.Text)) { errorMessage = "Last Sem Obtained Marks are required."; return false; }
            if (string.IsNullOrEmpty(txt_total_lastsem.Text)) { errorMessage = "Last Sem Total Marks are required."; return false; }
            if (string.IsNullOrEmpty(txt_percent_lastsem.Text)) { errorMessage = "Last Sem Percentage is required."; return false; }
        }
         
        if (sem == "1")
        {
            if (string.IsNullOrEmpty(ddl_VAC.SelectedValue)) { errorMessage = "Please select VAC (Current Semester)."; return false; }
            if (string.IsNullOrEmpty(ddl_GE.SelectedValue)) { errorMessage = "Please select GE (Current Semester)."; return false; }
        }
        // Semester 3 ya 5 ke liye purane semesters ka validation
        if (sem == "3" || sem == "5")
        {
            // Semester 1 Check
            if (string.IsNullOrEmpty(ddl_VAC_1.SelectedValue)) { errorMessage = "Please select VAC (Semester 1)."; return false; }
            if (string.IsNullOrEmpty(ddl_GE_1.SelectedValue)) { errorMessage = "Please select GE (Semester 1)."; return false; }

            // Semester 2 Check
            if (string.IsNullOrEmpty(ddl_SEC_2.SelectedValue)) { errorMessage = "Please select SEC (Semester 2)."; return false; }
            if (string.IsNullOrEmpty(ddl_GE_2.SelectedValue)) { errorMessage = "Please select GE (Semester 2)."; return false; }
            
            // GE or DSE selection checks for Sem 3 
            if (selectedGEorDSE == "GE")
            {  
                if (string.IsNullOrEmpty(ddl_GE.SelectedValue)) { errorMessage = "Please select GE (Current Semester)."; return false; }
            }
            else if (selectedGEorDSE == "DSE")
            { 
                if (string.IsNullOrEmpty(ddl_DSE.SelectedValue)) { errorMessage = "Please select DSE (Current Semester)."; return false; }
            }

            if (sem == "5")
            {
                // Special checks strictly for Semester 5 
                if (string.IsNullOrEmpty(selectedGEorDSE))
                {
                    errorMessage = "Please select GE or DSE type.";
                    return false;
                }
                 
                if (string.IsNullOrEmpty(ddl_VAC_3.SelectedValue)) { errorMessage = "Please select VAC (Semester 3)."; return false; }
                if (string.IsNullOrEmpty(ddl_SEC_4.SelectedValue)) { errorMessage = "Please select SEC (Semester 4)."; return false; }
                

                // GE or DSE selection checks for Sem 3 & 4
                if (selectedGEorDSE == "GE")
                { 
                    if (string.IsNullOrEmpty(ddl_GE_3.SelectedValue)) { errorMessage = "Please select GE (Semester 3)."; return false; }
                    if (string.IsNullOrEmpty(ddl_GE_4.SelectedValue)) { errorMessage = "Please select GE (Semester 4)."; return false; }
                    if (string.IsNullOrEmpty(ddl_VAC.SelectedValue)) { errorMessage = "Please select VAC (Current Semester)."; return false; }
                    if (string.IsNullOrEmpty(ddl_SEC.SelectedValue)) { errorMessage = "Please select SEC (Current Semester)."; return false; }
                    if (string.IsNullOrEmpty(ddl_GE.SelectedValue)) { errorMessage = "Please select GE (Current Semester)."; return false; }
                }
                else if (selectedGEorDSE == "DSE")
                {
                   
                    if (string.IsNullOrEmpty(ddl_DSE_3.SelectedValue)) { errorMessage = "Please select DSE (Semester 3)."; return false; }
                    if (string.IsNullOrEmpty(ddl_DSE_4.SelectedValue)) { errorMessage = "Please select DSE (Semester 4)."; return false; }
                    if (string.IsNullOrEmpty(ddl_VAC.SelectedValue)) { errorMessage = "Please select VAC (Current Semester)."; return false; }
                    if (string.IsNullOrEmpty(ddl_SEC.SelectedValue)) { errorMessage = "Please select SEC (Current Semester)."; return false; }
                    if (string.IsNullOrEmpty(ddl_DSE.SelectedValue)) { errorMessage = "Please select DSE (Current Semester)."; return false; }
                }
               
            }
        } 
        return true; // Sabhi fields valid hain
    }

}