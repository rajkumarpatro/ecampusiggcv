using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PersonalDetails : System.Web.UI.Page
{  
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    AdmissionHelper admissionHelper = new AdmissionHelper();
    public string COMBINATION = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["student"] == null)
            {
                Response.Redirect("StudentLogin.aspx");
                return;
            }
             
            InitializeMasterDropdowns();
            setStudentType(ddl_StudentType);  

            DataTable dtStudent = Session["student"] as DataTable;
            if (dtStudent != null && dtStudent.Rows.Count > 0)
            {
                DataRow studentRow = dtStudent.Rows[0];

                int registrationId = Convert.ToInt32(studentRow["REGISTRATION_ID"]);
                 
                if (Request.QueryString["RegId"] != null)
                {
                    registrationId = Convert.ToInt32(Request.QueryString["RegId"]);
                }

                lbl_id.Text = registrationId.ToString();
                lblSemester.Text = studentRow["SEMESTER"].ToString();
                lblCourseId.Text = studentRow["COURSE_ID"].ToString();
                lblRegistrationType.Text = studentRow["REGISTRATION_TYPE"].ToString();
                lblCombination.Text = studentRow["COMBINATION"].ToString();

                if (dtStudent.Columns.Contains("CourseName"))
                {
                    lblAdmissionClass.Text = studentRow["CourseName"].ToString();
                }
                 
                string studentType = "REGULAR";
                if (Request.QueryString["StudentType"] != null)
                {
                    studentType = Request.QueryString["StudentType"];
                }
                else if (dtStudent.Columns.Contains("STUDENT_TYPE") && studentRow["STUDENT_TYPE"] != DBNull.Value)
                {
                    studentType = studentRow["STUDENT_TYPE"].ToString();
                }
                else if (Session["StudentType"] != null)
                {
                    studentType = Session["StudentType"].ToString();
                }
                 
                GetStudentDetailsByRegistrationId(registrationId, studentType); 
                CheckAndDisableSubmitButton(registrationId);
                CheckRegistrationType(lblRegistrationType.Text);

                btn_disabledorEnabled(studentType);

                // Category classification condition
                if (ddl_category.SelectedValue != null && ddl_category.SelectedValue.Equals("GENERAL", StringComparison.OrdinalIgnoreCase))
                {
                    if (ddl_categoryClassification.Items.FindByValue("None") != null)
                    {
                        ddl_categoryClassification.SelectedValue = "None";
                    }
                    ddl_categoryClassification.Enabled = false;
                }

                string workMode = ConfigurationManager.AppSettings["workMode"];
                if (workMode == "Test Mode")
                {
                    divFees.Visible = true;
                }
                else
                {
                    divFees.Visible = false;
                }

            }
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
                    //btn_submit.Enabled = false;
                    //btn_reset.Enabled = false;
                }
                else
                {
                    btn_submit.Enabled = true;
                    btn_reset.Enabled = true;
                }
            }
        }
    }

    private void InitializeMasterDropdowns()
    {
        uiHelper.setReligion(ddl_religion);
        uiHelper.setCategory(ddl_category);
        uiHelper.setGender(ddl_gender);
        uiHelper.setBloodGroup(ddl_bloodgroup);
        uiHelper.setMaritalStatus(ddl_marital);
        uiHelper.setYesNo(ddl_ph);
        uiHelper.setYesNo(ddl_domicile);
        uiHelper.setYesNo(ddl_minority);
        uiHelper.setYesNo(ddl_bpl);

        ddl_domicile.SelectedValue = "YES";

        uiHelper.GetDistrict(ddl_district);
        ddl_district.SelectedValue = "10";

        uiHelper.GetDistrict(ddl_localdistrict);
        ddl_localdistrict.SelectedValue = "10";

        uiHelper.setYesNo(ddl_admitted_in_other);

        admissionHelper.setAdmissionClassType(ddl_admissionclasstype);
        admissionHelper.setAdmissionEnabledClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
        ddl_admissionclass.Items.Insert(0, new ListItem("Select", "0"));
        admissionHelper.setAllAdmissionRegiPartall(ddl_semester);
        admissionHelper.setCATEGORYCLASSIFICATION(ddl_categoryClassification);
    }
    public void setStudentType(DropDownList part)
    {
        part.Items.Clear();
        part.Items.Add(new ListItem("--Select--", ""));
        part.Items.Add(new ListItem("Regular", "Regular"));
        part.Items.Add(new ListItem("Private", "Private"));
    }

    private void GetStudentDetailsByRegistrationId(int regId, string studentType)
    {
        DataTable dt = GetLoginDetails(regId, studentType);
        if (dt != null && dt.Rows.Count > 0)
        {
            FillDetails(dt);
        }
    }

    private DataTable GetLoginDetails(int registrationId, string studentType)
    {
        DataTable dt = new DataTable();

        string stType = (studentType == null ? string.Empty : studentType).Trim().ToUpper();

        bool isPrivate = stType.Contains("PVT") || stType.Contains("PRIVATE");
         
        string spName = isPrivate ? "SP_PVT_STUDENT_PERSONAL_DETAILS" : "SP_STUDENT_PERSONAL_DETAILS";

        dt = FetchDataFromSP(spName, registrationId);
         
        if (dt == null || dt.Rows.Count == 0)
        {
            string fallbackSp = isPrivate ? "SP_STUDENT_PERSONAL_DETAILS" : "SP_PVT_STUDENT_PERSONAL_DETAILS";
            DataTable dtFallback = FetchDataFromSP(fallbackSp, registrationId);

            if (dtFallback != null && dtFallback.Rows.Count > 0)
            {
                dt = dtFallback;
                isPrivate = !isPrivate;
            }
        }

        if (dt != null && dt.Rows.Count > 0)
        {
            if (!dt.Columns.Contains("STUDENT_TYPE"))
            {
                dt.Columns.Add("STUDENT_TYPE", typeof(string));
            }

            string resolvedType = isPrivate ? "PRIVATE" : "REGULAR";
            foreach (DataRow row in dt.Rows)
            {
                row["STUDENT_TYPE"] = resolvedType;
            }
        }

        return dt;
    }

    private DataTable FetchDataFromSP(string spName, int registrationId)
    {
        DataTable dt = new DataTable();
        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }
        return dt;
    }

    private void FillDetails(DataTable dt_basic_details)
    {
        if (dt_basic_details == null || dt_basic_details.Rows.Count == 0)
            return;

        DataRow row = dt_basic_details.Rows[0];

        txt_name.Text = GetRowValue(row, "STUDENT_NAME");
        txt_father.Text = GetRowValue(row, "FATHERNAME");
        txt_mother.Text = GetRowValue(row, "MOTHERNAME");
         
        string rawDob = GetRowValue(row, "DOB");
        DateTime dob;
        if (DateTime.TryParse(rawDob, out dob))
        {
            txt_dob.Text = dob.ToString("dd-MM-yyyy");
        }
        else
        {
            txt_dob.Text = string.Empty;
        }

        txt_aadharnumber.Text = GetRowValue(row, "ADHARNUMBER");
        txt_emailid.Text = GetRowValue(row, "E_MAIL");
        txt_mobile.Text = GetRowValue(row, "MOBILENO");
        txt_address.Text = GetRowValue(row, "ADDRESS");
        txt_pincode.Text = GetRowValue(row, "PINCODE");
        txt_localaddress.Text = GetRowValue(row, "LOCAL_ADDRESS");
        txt_localpincode.Text = GetRowValue(row, "LOCAL_PINCODE");
        lblCombination.Text = GetRowValue(row, "COMBINATION");

        if (dt_basic_details.Columns.Contains("STUDENT_TYPE"))
        {
            lblStudentType.Text = GetRowValue(row, "STUDENT_TYPE");
        }  
          
        SetDropdownValue(ddl_gender, GetRowValue(row, "GENDER"));
        SetDropdownValue(ddl_StudentType, GetRowValue(row, "STUDENT_TYPE"));
        SetDropdownValue(ddl_bloodgroup, GetRowValue(row, "BLOOD_GROUP"));
        SetDropdownValue(ddl_category, GetRowValue(row, "CATEGORY"));
        SetDropdownValue(ddl_minority, GetRowValue(row, "MINORITY"));
        SetDropdownValue(ddl_religion, GetRowValue(row, "RELIGION"));
        SetDropdownValue(ddl_ph, GetRowValue(row, "PHYSICALLY"));
        SetDropdownValue(ddl_bpl, GetRowValue(row, "BPL"));
        SetDropdownValue(ddl_marital, GetRowValue(row, "MARITAL_STATUS"));
        SetDropdownValue(ddl_domicile, GetRowValue(row, "DOMICILE"));
        SetDropdownValue(ddl_medium, GetRowValue(row, "STUDY_MEDIUM"));
        SetDropdownValue(ddl_district, GetRowValue(row, "DIST_ID"));
        SetDropdownValue(ddl_localdistrict, GetRowValue(row, "LOCAL_DIST_ID"));
        SetDropdownValue(ddl_admissionclasstype, GetRowValue(row, "REGISTRATION_TYPE"));
        SetDropdownValue(ddl_categoryClassification, GetRowValue(row, "CATEGORY_CLASSIFICATION"));

        admissionHelper.setAdmissionEnabledClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
         
        SetDropdownValue(ddl_admissionclass, (GetRowValue(row, "COURSE_ID") ?? string.Empty).Trim());
        SetDropdownValue(ddl_semester, (GetRowValue(row, "SEMESTER") ?? string.Empty).Trim());
        SetDropdownValue(ddl_combinationSubject, (GetRowValue(row, "COMBINATION_SUBJECTS") ?? string.Empty).Trim());

        if (ddl_StudentType.SelectedValue != null && ddl_StudentType.SelectedValue.Equals("REGULAR", StringComparison.OrdinalIgnoreCase))
        {
            GetFeesDetails();
        }
    }

    private void SetDropdownValue(DropDownList ddl, string valueToSet)
    {
        if (ddl == null || string.IsNullOrEmpty(valueToSet)) return;

        string val = valueToSet.Trim();
         
        ListItem itemByValue = ddl.Items.FindByValue(val);
        if (itemByValue != null)
        {
            ddl.ClearSelection();
            itemByValue.Selected = true;
            return;
        }
         
        ListItem itemByText = ddl.Items.FindByText(val);
        if (itemByText != null)
        {
            ddl.ClearSelection();
            itemByText.Selected = true;
            return;
        }
         
        foreach (ListItem item in ddl.Items)
        {
            if (item.Value.Equals(val, StringComparison.OrdinalIgnoreCase) || item.Text.Equals(val, StringComparison.OrdinalIgnoreCase))
            {
                ddl.ClearSelection();
                item.Selected = true;
                return;
            }
        }
    }

    private string GetRowValue(DataRow row, string columnName)
    {
        if (row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value)
        {
            return row[columnName].ToString();
        }
        return string.Empty;
    }
  
    private void GetFeesDetails()
    {
        try
        {
            string selectedCourseIdStr = ddl_admissionclass.SelectedValue;
            int selectedCourseId = 0;
            int.TryParse(selectedCourseIdStr, out selectedCourseId);

            DataTable dt = new DataTable();



            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                string query = "SELECT * FROM ADMISSION_FEES WHERE COURSE_ID=@COURSE_ID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@COURSE_ID", ddl_admissionclass.SelectedValue);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            string workMode = ConfigurationManager.AppSettings["workMode"];

            if (workMode == "Live")
                divFees.Visible = false;
            else
                divFees.Visible = true;

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                int l_tf = GetIntValue(row, "TF");
                int l_lab = GetIntValue(row, "LAB");
                int l_ad = GetIntValue(row, "AD");
                int l_st = GetIntValue(row, "ST");
                int l_uni = GetIntValue(row, "UNI");
                int l_pf = GetIntValue(row, "PF");
                int l_af = GetIntValue(row, "AF");
                int l_pbf = GetIntValue(row, "PBF");
                int l_sports = GetIntValue(row, "Sports");
                int l_dev = GetIntValue(row, "DEV");
                int l_cr = GetIntValue(row, "CR");
                int l_lib = GetIntValue(row, "LIB");
                int l_pwf = GetIntValue(row, "PWF");
                int l_id = GetIntValue(row, "ID");
                int l_cyc = GetIntValue(row, "CYC");
                int l_ief = GetIntValue(row, "IEF");
                int l_cm = GetIntValue(row, "CM");
                int l_pw = GetIntValue(row, "PW");
                int l_red = GetIntValue(row, "RED");
                int l_pros = GetIntValue(row, "PROS");
                int l_med = GetIntValue(row, "MED");
                int l_jbs = GetIntValue(row, "JBS");
                int l_self = GetIntValue(row, "SELF");
                int l_migration = GetIntValue(row, "MIGRATION");
                int l_other = GetIntValue(row, "OTHER");
                int l_phd = GetIntValue(row, "PHD");

                // TF
                if (ddl_gender.SelectedValue.ToUpper() == "FEMALE" ||
                    ddl_category.SelectedValue == "SC" ||
                    ddl_category.SelectedValue == "ST")
                {
                    l_tf = 0;
                }

                // CM
                if (ddl_admissionclasstype.SelectedValue == "UG")
                {
                    if (ddl_semester.SelectedValue == "2" || ddl_semester.SelectedValue == "3" || ddl_semester.SelectedValue == "4"
                        || ddl_semester.SelectedValue == "5" || ddl_semester.SelectedValue == "6")
                        l_cm = 0;
                }
                else if (ddl_admissionclasstype.SelectedValue == "PG" && ddl_semester.SelectedValue == "1")
                {
                    if (ddl_Pastcollege.SelectedValue == "Indira Gandhi Government P.G. College")
                    {
                        l_cm = 40;
                    }

                }
                else if (ddl_admissionclasstype.SelectedValue == "PG" && ddl_semester.SelectedValue == "2"
                            || ddl_semester.SelectedValue == "3" || ddl_semester.SelectedValue == "4")
                {
                    l_cm = 0;
                }



                // COMBINATION CODE
                string combination = "";

                if (ddl_combinationSubject.SelectedIndex > 0)
                {
                    combination = ddl_combinationSubject.SelectedValue.Trim();

                    // Label me bhi COMBINATION code save karo
                    lblCombination.Text = combination;
                }
                else
                {
                    combination = lblCombination.Text.Trim();
                }


                // JBS AND LAB
                if (selectedCourseId == 1 && combination == "EnEcGe" || combination == "EnSoGe" || combination == "GePsSn" ||
                    combination == "HnEcGe" || combination == "HnEnGe" || combination == "PsEnGe" || combination == "SnEcGe" ||
                    combination == "SnEnGe" || combination == "SoEcGe" || combination == "SoSnGe" || combination == "PsSG" ||
                    combination == "HnPsG" || combination == "EcPsG" || combination == "HnSG")
                {
                    l_lab = 20;
                    l_jbs = l_jbs + 100;
                }


                lblTF.Text = l_tf.ToString();
                lblLAB.Text = l_lab.ToString();
                lblAD.Text = l_ad.ToString();
                lblST.Text = l_st.ToString();
                lblUNI.Text = l_uni.ToString();
                lblPF.Text = l_pf.ToString();
                lblAF.Text = l_af.ToString();
                lblPBF.Text = l_pbf.ToString();
                lblSports.Text = l_sports.ToString();
                lblDEV.Text = l_dev.ToString();
                lblCR.Text = l_cr.ToString();
                lblLIB.Text = l_lib.ToString();
                lblPWF.Text = l_pwf.ToString();
                lblID.Text = l_id.ToString();
                lblCYC.Text = l_cyc.ToString();
                lblIEF.Text = l_ief.ToString();
                lblCM.Text = l_cm.ToString();
                lblPW.Text = l_pw.ToString();
                lblRED.Text = l_red.ToString();
                lblPROS.Text = l_pros.ToString();
                lblMED.Text = l_med.ToString();
                lblJBS.Text = l_jbs.ToString();
                lblSELF.Text = l_self.ToString();
                lblMIGRATION.Text = l_migration.ToString();
                lblOTHER.Text = l_other.ToString();
                lblPHD.Text = l_phd.ToString();

                int total =
                    l_tf +
                    l_lab +
                    l_ad +
                    l_st +
                    l_uni +
                    l_pf +
                    l_af +
                    l_pbf +
                    l_sports +
                    l_dev +
                    l_cr +
                    l_lib +
                    l_pwf +
                    l_id +
                    l_cyc +
                    l_ief +
                    l_cm +
                    l_pw +
                    l_red +
                    l_pros +
                    l_med +
                    l_jbs +
                    l_self +
                    l_migration +
                    l_other +
                    l_phd;

                lblTotal.Text = total.ToString();

                lbl_feesdetails.Text = "Total Fees : Rs. " + total;
                lbl_feesdetails.ForeColor = System.Drawing.Color.Red;
                lbl_feesdetails.Visible = true;
            }
            else
            {
                ResetFeeFields();
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(
                this,
                this.GetType(),
                "FeeError",
                "alert('Error while getting fees details : " +
                ex.Message.Replace("'", "") + "');",
                true);
        }
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        if (lblSemester.Text == "7" && !ValidateSeventhSemester()) return;

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        {
            conn.Open();
            SqlTransaction transaction = conn.BeginTransaction();

            try
            {
                int registrationid = Convert.ToInt32(lbl_id.Text);
                string registrationType = lblRegistrationType.Text.Trim().ToUpper();
                string studentType = ddl_StudentType.SelectedValue;

                bool isPrivate = studentType.Equals("Private", StringComparison.OrdinalIgnoreCase);
                string spName = isPrivate ? "sp_Update_PVT_AdmissionDetails" : "sp_UpdateAdmissionDetails";
                string tableName = isPrivate ? "PVT_ADMISSION" : "ADMISSION";

                SqlCommand updateCmd = new SqlCommand(spName, conn, transaction);
                updateCmd.CommandType = CommandType.StoredProcedure;

                // Student Basic Details
                updateCmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationid);
                updateCmd.Parameters.AddWithValue("@STUDENT_NAME", txt_name.Text.Trim().ToUpper());
                updateCmd.Parameters.AddWithValue("@FATHERNAME", txt_father.Text.Trim());
                updateCmd.Parameters.AddWithValue("@MOTHERNAME", txt_mother.Text.Trim());
                updateCmd.Parameters.AddWithValue("@GENDER", ddl_gender.SelectedValue);

                // Date of Birth Handling
                DateTime dob;
                if (DateTime.TryParseExact(txt_dob.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dob))
                {
                    updateCmd.Parameters.AddWithValue("@DOB", dob);
                }
                else
                {
                    updateCmd.Parameters.AddWithValue("@DOB", DBNull.Value);
                }

                // Other Dropdown & Personal Details
                updateCmd.Parameters.AddWithValue("@BLOOD_GROUP", ddl_bloodgroup.SelectedValue);
                updateCmd.Parameters.AddWithValue("@CATEGORY", ddl_category.SelectedValue);
                updateCmd.Parameters.AddWithValue("@CATEGORY_CLASSIFICATION", ddl_categoryClassification.SelectedValue);
                updateCmd.Parameters.AddWithValue("@MINORITY", ddl_minority.SelectedValue);
                updateCmd.Parameters.AddWithValue("@RELIGION", ddl_religion.SelectedValue);
                updateCmd.Parameters.AddWithValue("@PHYSICALLY", ddl_ph.SelectedValue);
                updateCmd.Parameters.AddWithValue("@BPL", ddl_bpl.SelectedValue);
                updateCmd.Parameters.AddWithValue("@MARITAL_STATUS", ddl_marital.SelectedValue);
                updateCmd.Parameters.AddWithValue("@DOMICILE", ddl_domicile.SelectedValue);
                updateCmd.Parameters.AddWithValue("@MOBILENO", txt_mobile.Text.Trim());
                updateCmd.Parameters.AddWithValue("@E_MAIL", txt_emailid.Text.Trim());
                updateCmd.Parameters.AddWithValue("@ADDRESS", txt_address.Text.Trim());
                updateCmd.Parameters.AddWithValue("@LOCAL_ADDRESS", txt_localaddress.Text.Trim());

                // District IDs Null Handling
                updateCmd.Parameters.AddWithValue("@DIST_ID", string.IsNullOrEmpty(ddl_district.SelectedValue) ? (object)DBNull.Value : Convert.ToInt32(ddl_district.SelectedValue));
                updateCmd.Parameters.AddWithValue("@LOCAL_DIST_ID", string.IsNullOrEmpty(ddl_localdistrict.SelectedValue) ? (object)DBNull.Value : Convert.ToInt32(ddl_localdistrict.SelectedValue));

                updateCmd.Parameters.AddWithValue("@PINCODE", txt_pincode.Text.Trim());
                updateCmd.Parameters.AddWithValue("@LOCAL_PINCODE", txt_localpincode.Text.Trim());
                updateCmd.Parameters.AddWithValue("@ADHARNUMBER", txt_aadharnumber.Text.Trim());
                updateCmd.Parameters.AddWithValue("@STUDY_MEDIUM", ddl_medium.SelectedValue);
                updateCmd.Parameters.AddWithValue("@STUDENT_TYPE", studentType);
                updateCmd.Parameters.AddWithValue("@REGISTRATION_TYPE", ddl_admissionclasstype.SelectedValue);

                // Semester & Course ID
                updateCmd.Parameters.AddWithValue("@SEMESTER", string.IsNullOrEmpty(ddl_semester.SelectedValue) ? (object)DBNull.Value : ddl_semester.SelectedValue);
                updateCmd.Parameters.AddWithValue("@COURSE_ID", string.IsNullOrEmpty(ddl_admissionclass.SelectedValue) ? (object)DBNull.Value : Convert.ToInt32(ddl_admissionclass.SelectedValue));

                updateCmd.Parameters.AddWithValue("@REGISTRATION_DATE", DateTime.Now);
                updateCmd.Parameters.AddWithValue("@REGISTRATION_YEAR", DateTime.Now.Year);

                // 1. COMBINATION (एकाच वेळा डिक्लेअर केला आहे)
                updateCmd.Parameters.AddWithValue("@COMBINATION", lblCombination.Text.Trim());

                // 2. COMBINATION_SUBJECTS (ddl_combinationSubject मधून नाव किंवा व्हॅल्यू सुरक्षितपणे घेणे)
                if (ddl_combinationSubject.SelectedItem != null && ddl_combinationSubject.SelectedValue != "0")
                {
                    updateCmd.Parameters.AddWithValue("@COMBINATION_SUBJECTS", ddl_combinationSubject.SelectedItem.Text.Trim());
                }
                else if (!string.IsNullOrEmpty(lblCombination.Text))
                {
                    updateCmd.Parameters.AddWithValue("@COMBINATION_SUBJECTS", lblCombination.Text.Trim());
                }
                else
                {
                    updateCmd.Parameters.AddWithValue("@COMBINATION_SUBJECTS", DBNull.Value);
                }

                // Stored Procedure Executed
                updateCmd.ExecuteNonQuery();

                // Student Type Semester Save
                if (ddl_StudentType.SelectedValue == "Regular")
                {
                    GetFeesDetails();
                    SaveAdmissionSemester(conn, transaction, registrationid);
                }
                else if (ddl_StudentType.SelectedValue == "Private" || ddl_StudentType.SelectedValue == "PVT")
                {
                    SavePVTAdmissionSemester(conn, transaction, registrationid);
                }

                // Additional Marks / Semester 7 Specific Updates
                if (registrationType == "UG" && lblSemester.Text == "7" && lblCourseId.Text != "21" && lblCourseId.Text != "22")
                {
                    string updateQuery = string.Format(@"
                    UPDATE {0} SET 
                        MARKS = @MARKS,
                        TOTALMARKS = @TOTALMARKS,
                        PERCENTAGE = @PERCENTAGE,
                        EXTRA_PERCENTAGE = 0,
                        MERIT_PERCENTAGE = @MERIT_PERCENTAGE,
                        ADMITTED_IN_OTHER = @ADMITTED_IN_OTHER,
                        DATETIMESTAMP = GETDATE()
                    WHERE REGISTRATION_ID = @REGISTRATION_ID", tableName);

                    SqlCommand updateMarksCmd = new SqlCommand(updateQuery, conn, transaction);

                    updateMarksCmd.Parameters.AddWithValue("@MARKS", string.IsNullOrEmpty(txt_marks_obtained.Text) ? 0 : Convert.ToDouble(txt_marks_obtained.Text));
                    updateMarksCmd.Parameters.AddWithValue("@TOTALMARKS", string.IsNullOrEmpty(txt_total_marks.Text) ? 0 : Convert.ToInt32(txt_total_marks.Text));
                    updateMarksCmd.Parameters.AddWithValue("@PERCENTAGE", string.IsNullOrEmpty(txt_percentage.Text) ? 0 : Convert.ToDouble(txt_percentage.Text));
                    updateMarksCmd.Parameters.AddWithValue("@MERIT_PERCENTAGE", string.IsNullOrEmpty(txt_percentage.Text) ? 0 : Convert.ToDouble(txt_percentage.Text));
                    updateMarksCmd.Parameters.AddWithValue("@ADMITTED_IN_OTHER", ddl_admitted_in_other.SelectedValue);
                    updateMarksCmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationid);

                    updateMarksCmd.ExecuteNonQuery();

                    DeleteDisciplineChoices(conn, transaction, registrationid);
                }

                // Commit Transaction
                transaction.Commit();

                RefreshStudentSession(registrationid, isPrivate);

                Response.Redirect("AcademicDetails.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                try { transaction.Rollback(); } catch { }

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ErrorAlert", "alert('Error: " + ex.Message.Replace("'", "\\'").Replace("\r\n", " ") + "');", true);
            }
        }
    }

    private void RefreshStudentSession(int registrationId, bool isPrivate)
    {
        try
        {
            string spName = isPrivate ? "SP_PVT_STUDENT_LOGIN_DETAILS" : "SP_LOGIN_DETAILS";
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            using (SqlCommand cmd = new SqlCommand(spName, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@REGISTRATION_ID", SqlDbType.Int).Value = registrationId;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            if (dt.Rows.Count > 0)
            {
                string studentType = isPrivate ? "PRIVATE" : "REGULAR";
                if (!dt.Columns.Contains("STUDENT_TYPE"))
                {
                    dt.Columns.Add("STUDENT_TYPE", typeof(string));
                }
                foreach (DataRow r in dt.Rows)
                {
                    r["STUDENT_TYPE"] = studentType;
                }
                dt.AcceptChanges();
                Session["student"] = dt;
                Session["StudentType"] = studentType;
            }
        }
        catch
        {
            // Keep existing session if refresh fails; AcademicDetails also reads authoritative DB metadata
        }
    }

    private void SaveAdmissionSemester(SqlConnection conn, SqlTransaction transaction, int registrationId)
    {
        using (SqlCommand cmd = new SqlCommand("sp_UPDATE_INSERT_Admission_Semester_By_Student", conn, transaction))
        {
            cmd.CommandType = CommandType.StoredProcedure;
             
            cmd.Parameters.AddWithValue("@REGISTRATION_SEMESTER_ID", admissionHelper.newRegistrationSemesterId());
            cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
             
            int courseId = 0;
            int.TryParse(ddl_admissionclass.SelectedValue, out courseId);
            cmd.Parameters.AddWithValue("@COURSE_ID", courseId);

            int semester = 0;
            int.TryParse(ddl_semester.SelectedValue, out semester);
            cmd.Parameters.AddWithValue("@SEMESTER", semester);

            cmd.Parameters.AddWithValue("@REGISTRATION_YEAR", admissionHelper.enabledSession());
            cmd.Parameters.AddWithValue("@REGISTRATION_SESSION", admissionHelper.enabledSession());
             
            cmd.Parameters.AddWithValue("@TF", GetSafeInt(lblTF.Text));
            cmd.Parameters.AddWithValue("@LAB", GetSafeInt(lblLAB.Text));
            cmd.Parameters.AddWithValue("@AD", GetSafeInt(lblAD.Text));
            cmd.Parameters.AddWithValue("@ST", GetSafeInt(lblST.Text));
            cmd.Parameters.AddWithValue("@UNI", GetSafeInt(lblUNI.Text));
            cmd.Parameters.AddWithValue("@PF", GetSafeInt(lblPF.Text));
            cmd.Parameters.AddWithValue("@AF", GetSafeInt(lblAF.Text));
            cmd.Parameters.AddWithValue("@Sports", GetSafeInt(lblSports.Text));
            cmd.Parameters.AddWithValue("@DEV", GetSafeInt(lblDEV.Text));
            cmd.Parameters.AddWithValue("@PBF", GetSafeInt(lblPBF.Text));
            cmd.Parameters.AddWithValue("@CR", GetSafeInt(lblCR.Text));
            cmd.Parameters.AddWithValue("@LIB", GetSafeInt(lblLIB.Text));
            cmd.Parameters.AddWithValue("@PWF", GetSafeInt(lblPWF.Text));
            cmd.Parameters.AddWithValue("@ID", GetSafeInt(lblID.Text));
            cmd.Parameters.AddWithValue("@CYC", GetSafeInt(lblCYC.Text));
            cmd.Parameters.AddWithValue("@IEF", GetSafeInt(lblIEF.Text));
            cmd.Parameters.AddWithValue("@CM", GetSafeInt(lblCM.Text));
            cmd.Parameters.AddWithValue("@PW", GetSafeInt(lblPW.Text));
            cmd.Parameters.AddWithValue("@REDCROSS", GetSafeInt(lblRED.Text));
            cmd.Parameters.AddWithValue("@PROS", GetSafeInt(lblPROS.Text));
            cmd.Parameters.AddWithValue("@MED", GetSafeInt(lblMED.Text));
            cmd.Parameters.AddWithValue("@JBS", GetSafeInt(lblJBS.Text));
            cmd.Parameters.AddWithValue("@MIGRATION", GetSafeInt(lblMIGRATION.Text));
            cmd.Parameters.AddWithValue("@SELF", GetSafeInt(lblSELF.Text));
            cmd.Parameters.AddWithValue("@OTHER", GetSafeInt(lblOTHER.Text));
            cmd.Parameters.AddWithValue("@PHD", GetSafeInt(lblPHD.Text));

            cmd.Parameters.AddWithValue("@TOTAL", GetSafeInt(lblTotal.Text));

            cmd.ExecuteNonQuery();
        }
    }
     
    private int GetSafeInt(string value)
    {
        int result = 0;
        if (!string.IsNullOrEmpty(value))
        {
            int.TryParse(value.Trim(), out result);
        }
        return result;
    }

    private void SavePVTAdmissionSemester(SqlConnection conn, SqlTransaction transaction, int registrationId)
    {
        int semester = Convert.ToInt32(ddl_semester.SelectedValue);
        int courseId = Convert.ToInt32(ddl_admissionclass.SelectedValue);
        int regYear = admissionHelper.enabledSession();
         
        string checkQuery = "SELECT COUNT(1) FROM PVT_ADMISSION_SEMESTER WHERE REGISTRATION_ID = @REG_ID AND SEMESTER = @SEM";
        using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn, transaction))
        {
            checkCmd.Parameters.AddWithValue("@REG_ID", registrationId);
            checkCmd.Parameters.AddWithValue("@SEM", semester);
            int count = Convert.ToInt32(checkCmd.ExecuteScalar());

            if (count > 0)
            { 
                string updateQuery = @"UPDATE PVT_ADMISSION_SEMESTER 
                                   SET COURSE_ID = @COURSE_ID, 
                                       REGISTRATION_YEAR = @REG_YEAR, 
                                       REGISTRATION_SESSION = @REG_SESSION 
                                   WHERE REGISTRATION_ID = @REG_ID AND SEMESTER = @SEM";
                using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn, transaction))
                {
                    updateCmd.Parameters.AddWithValue("@COURSE_ID", courseId);
                    updateCmd.Parameters.AddWithValue("@REG_YEAR", regYear);
                    updateCmd.Parameters.AddWithValue("@REG_SESSION", regYear);
                    updateCmd.Parameters.AddWithValue("@REG_ID", registrationId);
                    updateCmd.Parameters.AddWithValue("@SEM", semester);
                    updateCmd.ExecuteNonQuery();
                }
            }
            else
            { 
                string insertQuery = @"INSERT INTO PVT_ADMISSION_SEMESTER (REGISTRATION_SEMESTER_ID, REGISTRATION_ID, COURSE_ID, SEMESTER, REGISTRATION_YEAR, REGISTRATION_SESSION) 
                                   VALUES (@REG_SEM_ID, @REG_ID, @COURSE_ID, @SEM, @REG_YEAR, @REG_SESSION)";
                using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn, transaction))
                {
                    insertCmd.Parameters.AddWithValue("@REG_SEM_ID", admissionHelper.newPVTRegistrationSemesterId());
                    insertCmd.Parameters.AddWithValue("@REG_ID", registrationId);
                    insertCmd.Parameters.AddWithValue("@COURSE_ID", courseId);
                    insertCmd.Parameters.AddWithValue("@SEM", semester);
                    insertCmd.Parameters.AddWithValue("@REG_YEAR", regYear);
                    insertCmd.Parameters.AddWithValue("@REG_SESSION", regYear);
                    insertCmd.ExecuteNonQuery();
                }
            }
        }
    }

    private void CheckAndDisableSubmitButton(int registrationId)
    {
        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            string query = "SELECT PART_PAYMENT FROM ADMISSION_SEMESTER WHERE REGISTRATION_ID = @ID";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@ID", registrationId);

                con.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    string partPayment = result.ToString();

                    if (partPayment.Equals("YES", StringComparison.OrdinalIgnoreCase))
                    {
                        btn_submit.Visible = false;
                    }
                }
            }
        }
    }

    protected void CheckRegistrationType(string registrationType)
    {
        if (registrationType == "UG")
        {
            dvCombination.Visible = true;
            PastUGCollege.Visible = false;
            ddl_combinationSubject.Items.Clear();

            admissionHelper.setCombinationSubject(ddl_combinationSubject, lblCourseId.Text);
            ddl_combinationSubject.Items.Insert(0, new ListItem("-- Select Combination Subject --", "0"));

            string selectedCombination = lblCombination.Text.Trim();  

            if (!string.IsNullOrEmpty(selectedCombination))
            { 
                ListItem itemByValue = ddl_combinationSubject.Items.FindByValue(selectedCombination);
                if (itemByValue != null)
                {
                    ddl_combinationSubject.SelectedValue = selectedCombination;
                }
                else
                { 
                    ListItem itemByText = ddl_combinationSubject.Items.FindByText(selectedCombination);
                    if (itemByText != null)
                    {
                        ddl_combinationSubject.SelectedValue = itemByText.Value;
                    }
                }
            }
        }
        else
        {
            dvCombination.Visible = false;
            PastUGCollege.Visible = true;
        }
    }

    public bool IsValidDateForEdit(string validDateString)
    {
        DateTime registeredDate;
        DateTime cutOffDate = new DateTime(2025, 7, 14);

        if (DateTime.TryParse(validDateString, out registeredDate))
        {
            return registeredDate.Date >= cutOffDate;
        }

        return true;
    }
      
     
    private void DeleteDisciplineChoices(SqlConnection conn, SqlTransaction transaction, int registrationId)
    {
        string query = "DELETE FROM ADMISSION_DISCIPLINE_CHOICE WHERE REGISTRATION_ID = @REGISTRATION_ID";

        using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
        {
            cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
            cmd.ExecuteNonQuery();
        }
    }
  
    private void InsertAdmissionChoice(SqlConnection con, SqlTransaction transaction, int registrationId, int subjectId, int choice)
    {
        string query = @"INSERT INTO [dbo].[ADMISSION_DISCIPLINE_CHOICE] 
                     ([REGISTRATION_ID], [SUBJECT_ID], [CHOICE]) 
                     VALUES (@REGISTRATION_ID, @SUBJECT_ID, @CHOICE)";

        using (SqlCommand cmd = new SqlCommand(query, con, transaction))
        {
            cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
            cmd.Parameters.AddWithValue("@SUBJECT_ID", subjectId);
            cmd.Parameters.AddWithValue("@CHOICE", choice);

            cmd.ExecuteNonQuery();
        }
    }

    private bool ValidateSeventhSemester()
    {
        if (lblCourseId.Text == "21" || lblCourseId.Text == "22")
            return true;

        if (string.IsNullOrWhiteSpace(txt_total_marks.Text) ||
            string.IsNullOrWhiteSpace(txt_marks_obtained.Text) ||
            string.IsNullOrWhiteSpace(txt_percentage.Text))
        {
            lblMsg.Text = "Please enter total marks obtained in all 3 years";
            return false;
        }

        if (string.IsNullOrWhiteSpace(lblChoice1SubjectName1.Text) ||
            string.IsNullOrWhiteSpace(lblChoice1SubjectName2.Text) ||
            string.IsNullOrWhiteSpace(lblChoice1SubjectName3.Text))
        {
            lblMsg.Text = "Please select all 3 subject choices";
            return false;
        }

        if (txt_percentage.Text == "0")
        {
            lblMsg.Text = "Percentage can not be zero";
            return false;
        }

        return true;
    }

    private void ResetChoice()
    {
        lblChoice1SubjectId1.Text = "";
        lblChoice1SubjectId2.Text = "";
        lblChoice1SubjectId3.Text = "";
        lblChoice1SubjectName1.Text = "";
        lblChoice1SubjectName2.Text = "";
        lblChoice1SubjectName3.Text = "";
        if (gv_dsc.Rows.Count > 0)
        {
            foreach (GridViewRow row in gv_dsc.Rows)
            {
                CheckBox chk = (CheckBox)row.FindControl("chk_course");
                if (chk != null)
                {
                    chk.Checked = false;
                }
            }
        }
    }

    private void CheckForChoiceSubjects()
    {
        if (lblCourseId.Text != "21" && lblCourseId.Text != "22")
        {
            if (lblSemester.Text == "7")
            {
                ResetChoice();
                if (ddl_combinationSubject.SelectedValue != "0" || lblCombination.Text != "")
                {
                    string combination = lblCombination.Text != "" ? lblCombination.Text : ddl_combinationSubject.SelectedValue;
                    DataRow dr = admissionHelper.getCombinationDetail(combination);
                    if (dr != null)
                    {
                        int combinationId = Convert.ToInt32(dr["COMBINATION_ID"].ToString());
                        GetChoiceSubjects(combinationId);
                    }
                }
            }
        }
    }

    private void GetChoiceSubjects(int combinationId)
    {
        DataTable dt = admissionHelper.getCombinationSubject(combinationId);
        gv_dsc.DataSource = dt;
        gv_dsc.DataBind();
    }
     
    private int GetIntValue(DataRow row, string columnName)
    {
        if (row == null)
            return 0;

        if (!row.Table.Columns.Contains(columnName))
            return 0;

        if (row[columnName] == DBNull.Value)
            return 0;

        int value;

        if (int.TryParse(row[columnName].ToString(), out value))
            return value;

        return 0;
    }

    private void ResetFeeFields()
    {
        lblTF.Text = "0";
        lblLAB.Text = "0";
        lblAD.Text = "0";
        lblST.Text = "0";
        lblUNI.Text = "0";
        lblPF.Text = "0";
        lblAF.Text = "0";
        lblPBF.Text = "0";
        lblSports.Text = "0";
        lblDEV.Text = "0";
        lblCR.Text = "0";
        lblLIB.Text = "0";
        lblPWF.Text = "0";
        lblID.Text = "0";
        lblCYC.Text = "0";
        lblIEF.Text = "0";
        lblCM.Text = "0";
        lblPW.Text = "0";
        lblRED.Text = "0";
        lblPROS.Text = "0";
        lblMED.Text = "0";
        lblJBS.Text = "0";
        lblSELF.Text = "0";
        lblMIGRATION.Text = "0";
        lblOTHER.Text = "0";
        lblPHD.Text = "0";
        lblTotal.Text = "0";

        lbl_feesdetails.Text = "No Fee details found for the selected course.";
        lbl_feesdetails.ForeColor = System.Drawing.Color.DarkBlue;
        lbl_feesdetails.Visible = true;
    }

    #region OnSelectedIndexChanged from ASPX Page  Start

    protected void ddl_admissionclasstype_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setAdmissionEnabledClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
        //CheckAdmissionClassType();
        if (ddl_admissionclasstype.SelectedValue == "PG")
        {
            ddl_combinationSubject.DataSource = null;
            ddl_combinationSubject.DataBind();
        }
        if (ddl_StudentType.SelectedValue == "Regular")
        {
            GetFeesDetails();
        }
    }

    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_StudentType.SelectedValue == "Regular")
        {
            GetFeesDetails();
        }
        admissionHelper.setCombinationEnabledSubject(ddl_combinationSubject, ddl_admissionclass.SelectedValue);
    }

    protected void ddl_semester_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_StudentType.SelectedValue == "Regular")
        {
            GetFeesDetails();
        }
    }

    protected void ddl_PastUGCollege_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_StudentType.SelectedValue == "Regular")
        {
            GetFeesDetails();
        }
    }

    protected void ddl_combinationSubject_SelectedIndexChanged(object sender, EventArgs e)
    {
        // 1. Dropdown se direct selected COMBINATION get karein
        string selectedCombination = ddl_combinationSubject.SelectedValue;

        // 2. Agar default "-- Select Combination --" (0) choose nahi hai, tabhi aage chalaein
        if (!string.IsNullOrEmpty(selectedCombination) && selectedCombination != "0")
        { 
            COMBINATION = selectedCombination;
            lblCombination.Text = selectedCombination;

            // Existing Methods Call
            CheckForChoiceSubjects();

            if (ddl_StudentType.SelectedValue.Trim().ToUpper() == "REGULAR")
            {
                GetFeesDetails();
            }
        }
    }

    protected void ddl_gender_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_StudentType.SelectedValue == "Regular")
        {
            GetFeesDetails();
        }
    }

    protected void ddl_category_SelectedIndexChanged(object sender, EventArgs e)
    {
       
        if (ddl_category.SelectedValue == "GENERAL")
        {
            admissionHelper.setCATEGORYCLASSIFICATIONforGEN(ddl_categoryClassification);
        }
        else
        {
            admissionHelper.setCATEGORYCLASSIFICATION(ddl_categoryClassification);
        }
        if (ddl_StudentType.SelectedValue == "Regular")
        {
            GetFeesDetails();
        }
    }

    #endregion
     
    protected void txt_marks_obtained_TextChanged(object sender, EventArgs e)
    {
        string totalMarksText = txt_total_marks.Text.Trim();
        string obtainedMarksText = txt_marks_obtained.Text.Trim();

        if (!string.IsNullOrEmpty(totalMarksText) && !string.IsNullOrEmpty(obtainedMarksText))
        {
            decimal totalMarks;
            decimal obtainedMarks;

            if (Decimal.TryParse(totalMarksText, out totalMarks) &&
                Decimal.TryParse(obtainedMarksText, out obtainedMarks))
            {
                if (obtainedMarks > totalMarks)
                {
                    txt_percentage.Text = "";
                    lblMsg.Text = "Marks obtained cannot be more than total marks.";
                    return;
                }

                if (totalMarks > 0)
                {
                    decimal percentage = (obtainedMarks / totalMarks) * 100;
                    txt_percentage.Text = Math.Round(percentage, 2).ToString();
                    lblMsg.Text = ""; // Clear any previous message
                }
                else
                {
                    txt_percentage.Text = "0";
                    lblMsg.Text = "Total marks should be greater than zero.";
                }
            }
            else
            {
                txt_percentage.Text = "0";
                lblMsg.Text = "Invalid marks entered.";
            }
        }
        else
        {
            txt_percentage.Text = string.Empty;
            lblMsg.Text = "";
        }
    }

    protected void chk_course_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chk = (CheckBox)sender;
        GridViewRow row = (GridViewRow)chk.NamingContainer;

        // Get selected subject info from GridView row
        string subjectName = row.Cells[1].Text; // Assuming SUBJECT_NAME is in second column (index 1)
        string subjectId = gv_dsc.DataKeys[row.RowIndex]["SUBJECT_ID"].ToString();

        if (chk.Checked)
        {
            // Assign to first empty choice

            if (string.IsNullOrEmpty(lblChoice1SubjectId1.Text))
            {
                lblChoice1SubjectName1.Text = subjectName;
                lblChoice1SubjectId1.Text = subjectId;
            }
            else if (string.IsNullOrEmpty(lblChoice1SubjectId2.Text))
            {
                lblChoice1SubjectName2.Text = subjectName;
                lblChoice1SubjectId2.Text = subjectId;
            }
            else if (string.IsNullOrEmpty(lblChoice1SubjectId3.Text))
            {
                lblChoice1SubjectName3.Text = subjectName;
                lblChoice1SubjectId3.Text = subjectId;
            }
            else
            {
                // All three choices filled, maybe uncheck the checkbox and alert user
                chk.Checked = false;
                // Optional: show message user can't select more than 3
            }
        }
        else
        {
            // Do nothing on uncheck, user can reset manually
        }
    }

    protected void btn_print_Click(object sender, EventArgs e)
    {
        Response.Redirect("PreviewApplication.aspx");
    }

    protected void chk_same_as_permanent_CheckedChanged(object sender, EventArgs e)
    {
        txt_localaddress.Text = txt_address.Text;
        txt_localpincode.Text = txt_pincode.Text;
        ddl_localdistrict.SelectedValue = ddl_district.SelectedValue;
    }

    protected void btn_reset_Click(object sender, EventArgs e)
    {
        ResetChoice();
    }

    private void GetChoiceSubjectByRegistrationId(int registrationId)
    {
        string query = @"
        SELECT adc.SUBJECT_ID, ast.SUBJECT_NAME, adc.CHOICE 
        FROM ADMISSION_DISCIPLINE_CHOICE adc
        INNER JOIN ADMISSION_SUBJECT ast ON adc.SUBJECT_ID = ast.SUBJECT_ID
        WHERE adc.REGISTRATION_ID = @REGISTRATION_ID
        ORDER BY adc.CHOICE";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                if (dt.Rows.Count == 3)
                {
                    lblChoice1SubjectId1.Text = dt.Rows[0]["SUBJECT_ID"].ToString();
                    lblChoice1SubjectId2.Text = dt.Rows[1]["SUBJECT_ID"].ToString();
                    lblChoice1SubjectId3.Text = dt.Rows[2]["SUBJECT_ID"].ToString();

                    lblChoice1SubjectName1.Text = dt.Rows[0]["SUBJECT_NAME"].ToString();
                    lblChoice1SubjectName2.Text = dt.Rows[1]["SUBJECT_NAME"].ToString();
                    lblChoice1SubjectName3.Text = dt.Rows[2]["SUBJECT_NAME"].ToString();

                }
            }
        }
    }

    private void InsertAdmissionSemester(SqlConnection conn, SqlTransaction transaction, int registrationid)
    {
        SqlCommand cmd = new SqlCommand("SP_INSERT_ADMISSION_SEMESTER", conn, transaction);

        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@REGISTRATION_SEMESTER_ID", admissionHelper.newRegistrationSemesterId());
        cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationid);
        cmd.Parameters.AddWithValue("@COURSE_ID", Convert.ToInt32(ddl_admissionclass.SelectedValue));
        cmd.Parameters.AddWithValue("@SEMESTER", Convert.ToInt32(ddl_semester.SelectedValue));
        cmd.Parameters.AddWithValue("@REGISTRATION_YEAR", admissionHelper.enabledSession());
        cmd.Parameters.AddWithValue("@REGISTRATION_SESSION", "2025");

        // FEES
        
        if (ddl_gender.SelectedValue.ToUpper().Trim() == "FEMALE" || ddl_category.SelectedValue == "ST" || ddl_category.SelectedValue == "SC")
        {
            lblTF.Text = "0";
        }

        cmd.Parameters.AddWithValue("@TF", Convert.ToInt32(lblTF.Text));
        cmd.Parameters.AddWithValue("@LAB", Convert.ToInt32(lblLAB.Text));
        cmd.Parameters.AddWithValue("@AD", Convert.ToInt32(lblAD.Text));
        cmd.Parameters.AddWithValue("@ST", Convert.ToInt32(lblST.Text));

        cmd.Parameters.AddWithValue("@UNI", Convert.ToInt32(lblUNI.Text));
        cmd.Parameters.AddWithValue("@PF", Convert.ToInt32(lblPF.Text));
        cmd.Parameters.AddWithValue("@AF", Convert.ToInt32(lblAF.Text));
        cmd.Parameters.AddWithValue("@Sports", Convert.ToInt32(lblSports.Text));
        cmd.Parameters.AddWithValue("@DEV", Convert.ToInt32(lblDEV.Text));
        cmd.Parameters.AddWithValue("@PBF", Convert.ToInt32(lblPBF.Text));
        cmd.Parameters.AddWithValue("@CR", Convert.ToInt32(lblCR.Text));
        cmd.Parameters.AddWithValue("@LIB", Convert.ToInt32(lblLIB.Text));
        cmd.Parameters.AddWithValue("@PWF", Convert.ToInt32(lblPWF.Text));
        cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(lblID.Text));
        cmd.Parameters.AddWithValue("@CYC", Convert.ToInt32(lblCYC.Text));
        cmd.Parameters.AddWithValue("@IEF", Convert.ToInt32(lblIEF.Text));
        cmd.Parameters.AddWithValue("@CM", Convert.ToInt32(lblCM.Text));
        cmd.Parameters.AddWithValue("@PW", Convert.ToInt32(lblPW.Text));
        cmd.Parameters.AddWithValue("@REDCROSS", Convert.ToInt32(lblRED.Text));
        cmd.Parameters.AddWithValue("@PROS", Convert.ToInt32(lblPROS.Text));
        cmd.Parameters.AddWithValue("@MED", Convert.ToInt32(lblMED.Text));
        cmd.Parameters.AddWithValue("@JBS", Convert.ToInt32(lblJBS.Text));

        cmd.Parameters.AddWithValue("@MIGRATION", Convert.ToInt32(lblMIGRATION.Text));
        cmd.Parameters.AddWithValue("@SELF", Convert.ToInt32(lblSELF.Text));
        cmd.Parameters.AddWithValue("@OTHER", Convert.ToInt32(lblOTHER.Text));
        cmd.Parameters.AddWithValue("@PHD", Convert.ToInt32(lblPHD.Text));

        cmd.Parameters.AddWithValue("@Total", Convert.ToInt32(lblTotal.Text));
        cmd.Parameters.AddWithValue("@ACTUAL_FEES", Convert.ToInt32(lblTotal.Text));

        cmd.ExecuteNonQuery();
    }
     
    private DataTable GetStudentDetailsByABCID(string abcId)
    {
        DataTable dt = new DataTable();

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(@" SELECT * FROM ADMISSION WHERE ABC_ID=@ABC_ID", con))
            {
                cmd.Parameters.AddWithValue("@ABC_ID", abcId);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }

        return dt;
    }

    private void AddCommonAdmissionParameters(SqlCommand cmd, int registrationid)
    {
        cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationid);

        cmd.Parameters.AddWithValue("@STUDENT_NAME", txt_name.Text.Trim().ToUpper());
        cmd.Parameters.AddWithValue("@FATHERNAME", txt_father.Text.Trim());
        cmd.Parameters.AddWithValue("@MOTHERNAME", txt_mother.Text.Trim());

        cmd.Parameters.AddWithValue("@GENDER", ddl_gender.SelectedValue);

        cmd.Parameters.AddWithValue("@DOB", DateTime.ParseExact(txt_dob.Text.Trim(), "dd-MM-yyyy", CultureInfo.InvariantCulture));

        cmd.Parameters.AddWithValue("@BLOOD_GROUP", ddl_bloodgroup.SelectedValue);
        cmd.Parameters.AddWithValue("@CATEGORY", ddl_category.SelectedValue);
        cmd.Parameters.AddWithValue("@MINORITY", ddl_minority.SelectedValue);
        cmd.Parameters.AddWithValue("@RELIGION", ddl_religion.SelectedValue);
        cmd.Parameters.AddWithValue("@PHYSICALLY", ddl_ph.SelectedValue);
        cmd.Parameters.AddWithValue("@BPL", ddl_bpl.SelectedValue);
        cmd.Parameters.AddWithValue("@MARITAL_STATUS", ddl_marital.SelectedValue);
        cmd.Parameters.AddWithValue("@DOMICILE", ddl_domicile.SelectedValue);

        cmd.Parameters.AddWithValue("@ADHARNUMBER", txt_aadharnumber.Text.Trim());
        cmd.Parameters.AddWithValue("@E_MAIL", txt_emailid.Text.Trim());
        cmd.Parameters.AddWithValue("@MOBILENO", txt_mobile.Text.Trim());

        cmd.Parameters.AddWithValue("@STUDY_MEDIUM", ddl_medium.SelectedValue);

        cmd.Parameters.AddWithValue("@ADDRESS", txt_address.Text.Trim());
        cmd.Parameters.AddWithValue("@DIST_ID", ddl_district.SelectedValue);
        cmd.Parameters.AddWithValue("@PINCODE", txt_pincode.Text.Trim());

        cmd.Parameters.AddWithValue("@LOCAL_ADDRESS", txt_localaddress.Text.Trim());
        cmd.Parameters.AddWithValue("@LOCAL_DIST_ID", ddl_localdistrict.SelectedValue);
        cmd.Parameters.AddWithValue("@LOCAL_PINCODE", txt_localpincode.Text.Trim());

        cmd.Parameters.AddWithValue("@SEMESTER", Convert.ToInt32(lblSemester.Text));

        cmd.Parameters.AddWithValue("@REGISTRATION_TYPE", lblRegistrationType.Text.Trim());
    }

    private void DeleteDisciplineChoices(int registrationId)
    {
        string query = "DELETE FROM ADMISSION_DISCIPLINE_CHOICE WHERE REGISTRATION_ID = @REGISTRATION_ID";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

}
