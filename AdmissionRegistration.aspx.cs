using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdmissionRegistration : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    AdmissionHelper admissionHelper = new AdmissionHelper(); 
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            clearpage();

            dv_feesdetails.Visible = false;
            dv_password.Visible = true;
            dv_repassword.Visible = true;

            // 1. Core Dropdowns Bind Karein
            admissionHelper.setStudentType(ddl_StudentType);
            uiHelper.setReligion(ddl_religion);
            uiHelper.setCategory(ddl_category);
            admissionHelper.setGender(ddl_gender);

            // Filtered Enabled Class Types Load Karein
            admissionHelper.setAdmissionClassTypeEnable(ddl_admissionclasstype); 
            uiHelper.setBloodGroup(ddl_bloodgroup);
            uiHelper.setMaritalStatus(ddl_marital);
            uiHelper.setYesNo(ddl_ph);
            uiHelper.setYesNo(ddl_domicile);
            uiHelper.setYesNo(ddl_minority);
            uiHelper.setYesNo(ddl_bpl);
            admissionHelper.setCATEGORYCLASSIFICATION(ddl_categoryClassification);

            ddl_domicile.SelectedValue = "YES";

            // 2. QueryString Handle Karein (Regular / Private Registration)
            if (Request.QueryString["type"] != null)
            {
                string rawQuery = Request.QueryString["type"].ToString();
                string studentType = uiHelper.DecryptData(rawQuery);

                if (string.IsNullOrEmpty(studentType))
                {
                    studentType = uiHelper.DecryptData(Server.UrlDecode(rawQuery));
                }

                if (!string.IsNullOrEmpty(studentType))
                {
                    string targetType = string.Empty;

                    if (studentType.Equals("regular", StringComparison.OrdinalIgnoreCase))
                    {
                        targetType = "Regular";
                    }
                    else if (studentType.Equals("private", StringComparison.OrdinalIgnoreCase) ||
                             studentType.Equals("pvt", StringComparison.OrdinalIgnoreCase))
                    {
                        targetType = "Private";
                    }

                    if (!string.IsNullOrEmpty(targetType))
                    { 
                        if (ddl_StudentType.Items.FindByValue(targetType) != null)
                        {
                            ddl_StudentType.SelectedValue = targetType;
                        }
                        else
                        { 
                            ddl_StudentType.Items.Clear();
                            ddl_StudentType.Items.Add(new ListItem(targetType, targetType));
                            ddl_StudentType.SelectedValue = targetType;
                        }
                         
                        ddl_StudentType.Enabled = false;
                    }
                }
            }
             
            if (Request.QueryString["rid"] != null)
            {
                lbl_id.Text = uiHelper.Decrypt(Request.QueryString["rid"]);
                GetStudentDetailsByRegistrationId(Convert.ToInt32(lbl_id.Text));
            }
            else if (Request.QueryString["admin"] != null)
            {
                 
            }
            else
            {
                 
                ResetChildDropdowns();
            }
        }
    }


    private void ResetChildDropdowns()
    {
        if (ddl_admissionclass.Items.Count == 0)
        {
            ddl_admissionclass.Items.Clear();
            ddl_admissionclass.Items.Add(new ListItem("-- Select Course --", ""));
        }

        if (ddl_semester.Items.Count == 0)
        {
            ddl_semester.Items.Clear();
            ddl_semester.Items.Add(new ListItem("-- Select Semester --", ""));
        }
    }

    public void clearpage()
    {

        txt_name.Text = "";
        txt_father.Text = "";
        txt_mother.Text = "";
        txt_dob.Text = "";
        txt_password.Text = "";
        txt_repassword.Text = "";
        ddl_admissionclass.SelectedIndex = 0;
        ddl_combination.SelectedIndex = 0;
        ddl_gender.SelectedIndex = 0;
        if (ddl_StudentType.SelectedValue == "Regular")
        {
            admissionHelper.setAllAdmissionRegiPart(ddl_semester, ddl_admissionclass.SelectedValue);
        }


    }

    public bool IsValidDateForEdit(string validDateString)
    {
        DateTime registeredDate;
        DateTime cutOffDate = new DateTime(2026, 7, 4);  

        if (DateTime.TryParseExact(validDateString, "dd-MM-yyyy", null, DateTimeStyles.None, out registeredDate))
        { 
            return registeredDate.Date >= cutOffDate;
        }

        return false;  
    }

    protected void btnBackToLogin_Click(object sender, EventArgs e)
    {
        string studentType = string.Empty;

        if (ddl_StudentType != null && !string.IsNullOrEmpty(ddl_StudentType.SelectedValue))
        {
            studentType = ddl_StudentType.SelectedValue.ToLower();
        }

        if (!string.IsNullOrEmpty(studentType))
        {
            string encryptedType = uiHelper.EncryptData(studentType);
            string urlParam = Server.UrlEncode(encryptedType);

            Response.Redirect(string.Format("StudentLogin.aspx?type={0}", urlParam));
        }
        else
        {
            Response.Redirect("index.aspx");
        }
    }

    protected void GetStudentDetailsByRegistrationId(int registrationId)
    {
        try
        {
            sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            sp[0].Value = registrationId;

            DataTable dt_basic_details = new DataTable();

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand("SP_ADMISSION_PART_ONE_BY_REGISTRATION_ID", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddRange(sp);

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        dt_basic_details.Load(reader);
                    }

                }
            }


            if (dt_basic_details.Rows.Count > 0)
            {
                string datetimestamp = dt_basic_details.Rows[0]["DATETIMESTAMP"].ToString();

                if (dt_basic_details.Rows[0]["DOCUMENT_VERIFICATION"].ToString() != "")
                {
                    Response.Redirect("AdmissionVerifiedStudent.aspx?rid=" + uiHelper.encrypt(registrationId.ToString()) + "");
                }
                else
                {
                    if (!IsValidDateForEdit(datetimestamp))
                    {
                        dv_app.Visible = false;
                        notallowed.Visible = true;
                        if (dt_basic_details.Rows[0]["PHOTOPATH"].ToString() != "")
                        {
                            btn_print.Visible = true;
                        }
                        notallowed.Text = "You are not allowed to edit this application, merit list already out for admission, no more modification allowed<br>Your application should be verified if you are in merit list<br> or you can go for new registration";
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('You are not allowed to edit this application, merit list already out for admission, no more modification allowed')", true);
                        return;
                    }
                    //FillDetails(dt_basic_details);
                }
            }

        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in GetStudentDetails " + ee.Message + "')", true);
        }
    }
     
    protected void txt_abcid_TextChanged(object sender, EventArgs e)
    {
        // Default state reset
        btnAlreadyLogin.Visible = false;
        btn_submit.Visible = true;

        if (!string.IsNullOrWhiteSpace(txt_abcid.Text))
        {
            string abcId = txt_abcid.Text.Trim();
            string studentType = ddl_StudentType.SelectedValue;

            // C# 5.0 string comparison & Table Selection
            string tableName = "ADMISSION";
            if (studentType.Equals("Private", StringComparison.OrdinalIgnoreCase) ||
                studentType.Equals("PVT", StringComparison.OrdinalIgnoreCase))
            {
                tableName = "PVT_ADMISSION";
            }

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                // C# 5.0 compatible string formatting
                string query = string.Format("SELECT COUNT(*) FROM {0} WHERE ABC_ID = @ABC_ID", tableName);

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ABC_ID", abcId);
                    con.Open();

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count > 0)
                    {
                        string alertMsg = string.Format("alert('This ABC ID is already in use for {0} admission, please login with ABC ID and password.');", studentType);

                        ScriptManager.RegisterStartupScript(
                            this,
                            this.GetType(),
                            "abcAlert",
                            alertMsg,
                            true
                        );

                        btnAlreadyLogin.Visible = true;
                        btn_submit.Visible = false;

                        // Fetch Details Method Call
                        GetStudentDetailsByABC_ID(abcId, tableName);
                    }
                    else
                    {
                        btnAlreadyLogin.Visible = false;
                        btn_submit.Visible = true;
                    }
                }
            }
        }
    }

    protected void btnAlreadyLogin_Click(object sender, EventArgs e)
    {
        string studentType = string.Empty;

        if (ddl_StudentType != null && !string.IsNullOrEmpty(ddl_StudentType.SelectedValue))
        {
            studentType = ddl_StudentType.SelectedValue.ToLower();
        }

        if (!string.IsNullOrEmpty(studentType))
        {
            string encryptedType = uiHelper.EncryptData(studentType);
            string urlParam = Server.UrlEncode(encryptedType);

            Response.Redirect(string.Format("StudentLogin.aspx?type={0}", urlParam));
        }
        else
        {
            Response.Redirect("index.aspx");
        }
    }

    public void GetStudentDetailsByABC_ID(string abcId, string tableName)
    {
        string query = string.Format("SELECT * FROM {0} WHERE ABC_ID = @ABC_ID", tableName);

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@ABC_ID", abcId);
            con.Open();

            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                if (dr.Read())
                {
                    // Safe reader helper method call
                    txt_name.Text = GetColumnValue(dr, "STUDENT_NAME", "STUDENTNAME");
                    txt_father.Text = GetColumnValue(dr, "FATHER_NAME", "FATHERNAME", "FATHERS_NAME");
                    txt_father.Text = GetColumnValue(dr, "MOTHER_NAME", "MOTHERNAME", "MOTHERS_NAME");

                    string gender = GetColumnValue(dr, "GENDER", "SEX");
                    if (!string.IsNullOrEmpty(gender) && ddl_gender.Items.FindByValue(gender) != null)
                    {
                        ddl_gender.SelectedValue = gender;
                    }
                }
            }
        }
    }
     
    private string GetColumnValue(SqlDataReader dr, params string[] columnNames)
    {
        foreach (string col in columnNames)
        {
            for (int i = 0; i < dr.FieldCount; i++)
            {
                if (dr.GetName(i).Equals(col, StringComparison.OrdinalIgnoreCase))
                {
                    return dr[col] != DBNull.Value ? dr[col].ToString() : string.Empty;
                }
            }
        }
        return string.Empty;
    }

    protected void GetStudentDetailsByABC_ID(string ABC_ID)
    {
        try
        {
            sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@ABC_ID", SqlDbType.NVarChar, 50);
            sp[0].Value = ABC_ID.Trim();

            DataTable dt_basic_details = new DataTable();

            // Student Type ke base par Stored Procedure dynamically select hoga
            string spName = (ddl_StudentType.SelectedValue == "Private")
                ? "SP_PVT_ADMISSION_PART_ONE_BY_ABC_ID"
                : "SP_ADMISSION_PART_ONE_BY_ABC_ID";

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(spName, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddRange(sp);

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        dt_basic_details.Load(reader);
                    }
                }
            }

            if (dt_basic_details.Rows.Count > 0)
            {
                //FillDetails(dt_basic_details);
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in GetStudentDetails " + ee.Message + "')", true);
        }
    }
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        if (ValidateMyPage() == 1)
        {
            SqlConnection conn = new SqlConnection(Connection.My_Connection());
            if (conn.State != ConnectionState.Open) conn.Open();
            SqlTransaction transaction = conn.BeginTransaction();

            try
            {
                int registrationid;
                bool isPrivate = (ddl_StudentType.SelectedValue == "Private");

                if (!string.IsNullOrEmpty(lbl_id.Text))

                {
                    registrationid = Convert.ToInt32(lbl_id.Text);


                    string updateSpName = isPrivate ? "SP_UPDATE_PVT_ADMISSION_PART" : "SP_UPDATE_ADMISSION_PART1";

                    SqlCommand updateCmd = new SqlCommand(updateSpName, conn, transaction);
                    updateCmd.CommandType = CommandType.StoredProcedure;
                    AddCommonAdmissionParameters(updateCmd);
                    updateCmd.ExecuteNonQuery();
                }
                else // ===== INSERT FLOW =====
                {

                    string abcid = txt_abcid.Text.Trim();
                    int courseId = Convert.ToInt32(ddl_admissionclass.SelectedValue);
                    string combination = "";
                    if (ddl_admissionclasstype.SelectedValue == "UG")
                    {
                        combination = ddl_combination.SelectedValue;
                    }
                   

                    int appCount = NoOfApplications(abcid);
                    if (appCount >= 5)
                    {
                        transaction.Rollback();
                        conn.Close();
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('You have already reached your max limit of application, already applied for " + appCount + " courses')", true);
                        return;
                    }

                     
                    string insertSpName ="";

                    if (ddl_admissionclasstype.SelectedValue == "UG")
                    {
                        insertSpName =  isPrivate ? "SP_INSERT_PVT_ADMISSION" : "SP_INSERT_ADMISSION";
                    }
                    if (ddl_admissionclasstype.SelectedValue == "PG")
                    {
                        insertSpName = isPrivate ? "SP_INSERT_PVT_PG_ADMISSION" : "SP_INSERT_PG_ADMISSION";
                    }
                        

                    SqlCommand insertCmd = new SqlCommand(insertSpName, conn, transaction);
                    insertCmd.CommandType = CommandType.StoredProcedure;
                    AddCommonAdmissionParameters(insertCmd);
                    registrationid = Convert.ToInt32(insertCmd.ExecuteScalar());

                    //// Call relevant Semester procedure based on type
                    //if (isPrivate)
                    //{
                    //    //InsertPvtAdmissionSemester(conn, transaction, registrationid);
                    //}
                    //else
                    //{
                    //    InsertAdmissionSemester(conn, transaction, registrationid);
                    //}
                }

                transaction.Commit();


                // 1. Raw Value Get Karein ("regular" or "private")
                string rawType = ddl_StudentType.SelectedValue.ToLower();

                // 2. ENCRYPT Karein (DecryptData nahi, EncryptData call karein)
                string encryptedType = uiHelper.EncryptData(rawType);

                // 3. Encrypted String ko URL Safe banayein
                string urlParam = Server.UrlEncode(encryptedType);

                // 4. Redirect Karein (C# 5.0 string.Format)
                Response.Redirect(string.Format("StudentLogin.aspx?type={0}", urlParam));
            }
            catch (Exception ex)
            {
                try { transaction.Rollback(); } catch { }

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "",
                    "alert('Error: " + ex.Message.Replace("'", "") + "')", true);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }
    }



    private int NoOfApplications(string ABC_ID)
    {
        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(
            "SELECT COUNT(DISTINCT COMBINATION) FROM ADMISSION WHERE ABC_ID = @ABC_ID", con))
        {
            cmd.CommandType = CommandType.Text;


            cmd.Parameters.Add("@ABC_ID", SqlDbType.VarChar).Value = ABC_ID;

            con.Open();

            return Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
        }
    }

    private bool CheckIfAlreadyExist(string abcid, int courseId, string combination)
    {
        int checkExist = 0;
        bool isPrivate = (ddl_StudentType.SelectedValue == "Private");
        string Checktable = isPrivate ? "PVT_ADMISSION" : "ADMISSION";
        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(REGISTRATION_ID) FROM {Checktable} WHERE ABC_ID = @ABC_ID AND COURSE_ID = @CourseId AND COMBINATION = @Combination", con))
            {
                cmd.CommandType = CommandType.Text;

                cmd.Parameters.Add("@ABC_ID", SqlDbType.VarChar).Value = abcid;
                cmd.Parameters.Add("@CourseId", SqlDbType.Int).Value = courseId;
                cmd.Parameters.Add("@Combination", SqlDbType.VarChar).Value = combination;

                con.Open();

                object result = cmd.ExecuteScalar();

                checkExist = (result != null) ? Convert.ToInt32(result) : 0;
            }
        }

        return checkExist > 0;
    }

    private void AddCommonAdmissionParameters(SqlCommand cmd)
    {
        cmd.Parameters.AddWithValue("@REGISTRATION_TYPE", ddl_admissionclasstype.SelectedValue);
        cmd.Parameters.AddWithValue("@COURSE_ID", Convert.ToInt32(ddl_admissionclass.SelectedValue));
        cmd.Parameters.AddWithValue("@STUDENT_TYPE", ddl_StudentType.SelectedValue);
        cmd.Parameters.AddWithValue("@SEMESTER", Convert.ToInt32(ddl_semester.SelectedValue));
        cmd.Parameters.AddWithValue("@ABC_ID", txt_abcid.Text);
        cmd.Parameters.AddWithValue("@COMBINATION", ddl_combination.SelectedValue);
        if (ddl_admissionclasstype.SelectedValue == "UG") cmd.Parameters.AddWithValue("@COMBINATION_SUBJECTS", ddl_combination.SelectedItem.Text);  
        cmd.Parameters.AddWithValue("@REGISTRATION_YEAR", admissionHelper.enabledSession());
        string password = txt_password.Text;
        if (lbl_password.Text != "") password = lbl_password.Text;
        cmd.Parameters.AddWithValue("@PASSWORD", password);
        cmd.Parameters.AddWithValue("@STUDENT_NAME", txt_name.Text.ToUpper());
        cmd.Parameters.AddWithValue("@FATHERNAME", txt_father.Text);
        cmd.Parameters.AddWithValue("@MOTHERNAME", txt_mother.Text);
        cmd.Parameters.AddWithValue("@GENDER", ddl_gender.SelectedValue);
        cmd.Parameters.AddWithValue("@DOB", DateTime.ParseExact(txt_dob.Text, "dd-MM-yyyy", CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("@BLOOD_GROUP", ddl_bloodgroup.SelectedValue);
        cmd.Parameters.AddWithValue("@CATEGORY", ddl_category.SelectedValue);
        cmd.Parameters.AddWithValue("@CATEGORY_CLASSIFICATION", ddl_categoryClassification.SelectedValue);
        cmd.Parameters.AddWithValue("@MINORITY", ddl_minority.SelectedValue);
        cmd.Parameters.AddWithValue("@RELIGION", ddl_religion.SelectedValue);
        cmd.Parameters.AddWithValue("@PHYSICALLY", ddl_ph.SelectedValue);
        cmd.Parameters.AddWithValue("@BPL", ddl_bpl.SelectedValue);
        cmd.Parameters.AddWithValue("@MARITAL_STATUS", ddl_marital.SelectedValue);
        cmd.Parameters.AddWithValue("@DOMICILE", ddl_domicile.SelectedValue);
    }

    protected void ddl_gender_SelectedIndexChanged(object sender, EventArgs e)
    {
         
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
    }

    protected void ddl_semester_SelectedIndexChanged(object sender, EventArgs e)
    {
        
    }

    protected bool checkIfUserExists(string paraname, string paravalue)
    {
        sp = new SqlParameter[1];
        sp[0] = new SqlParameter("@para", SqlDbType.VarChar, 150);
        sp[0].Value = Server.HtmlEncode(paravalue);

        DataTable dtTable = new DataTable();

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = con;
                cmd.CommandType = CommandType.Text;

                cmd.CommandText = @"SELECT REGISTRATION_ID 
                            FROM TBL_ADMISSION 
                            WHERE COURSE_ID = @CourseId 
                            AND PART = @Part 
                            AND REGISTRATION_YEAR = YEAR(GETDATE()) 
                            AND " + paraname + " = @para";
                 
                cmd.Parameters.AddWithValue("@Part", Convert.ToInt32(ddl_semester.SelectedValue));
                cmd.Parameters.AddWithValue("@para", sp);  

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dtTable);
                }
            }
        } 
        return true;
    }

    protected int ValidateMyPage()
    { 
        return (1);
    }

    protected void ddl_admissionclasstype_SelectedIndexChanged(object sender, EventArgs e)
    { 
        if (ddl_admissionclasstype.SelectedValue != "0")
        {
            admissionHelper.setAdmissionClassAdminEnable(ddl_admissionclass, ddl_admissionclasstype.SelectedValue, ddl_StudentType.SelectedValue);
            combination.Visible = true;
        }
        else
        {
            ddl_admissionclass.Items.Clear();
            ddl_admissionclass.Items.Add(new ListItem("-- Select Course --", "0"));
        }
         
        if (ddl_admissionclasstype.SelectedValue == "PG")
        {
            ddl_combination.Items.Clear();
            ddl_combination.Items.Add(new ListItem("-- Select Combination --", "0"));
            combination.Visible = false;
        }
         
        ResetSemesterDropdown();
    }

    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_admissionclass.SelectedValue != "0")
        { 
            admissionHelper.setCombinationEnabledSubject(ddl_combination, ddl_admissionclass.SelectedValue);
            
             
            string currentStudentType = ddl_StudentType.SelectedValue;

            if (currentStudentType.Equals("Regular", StringComparison.OrdinalIgnoreCase))
            {
                admissionHelper.setAllAdmissionRegiPart(ddl_semester, ddl_admissionclass.SelectedValue);
                
            }
            else  
            {
                admissionHelper.setAllAdmissionRegiPartPVT(ddl_semester, ddl_admissionclass.SelectedValue);
            }
        }
        else
        {
            ddl_semester.Items.Clear(); 
        }
    }

    protected void ddl_StudentType_SelectedIndexChanged(object sender, EventArgs e)
    { 
        BindSemesterData(); 
    }

    // Helper method Semester data load karne ke liye
    private void BindSemesterData()
    {
        if (ddl_admissionclass.SelectedValue != "0" && !string.IsNullOrEmpty(ddl_StudentType.SelectedValue))
        {
            if (ddl_StudentType.SelectedValue == "Regular")
            {
                // Semester 1, 3, 5 aur CourseId match karne wala helper method pass karein
                admissionHelper.setAllAdmissionRegiPart(ddl_semester, ddl_admissionclass.SelectedValue);
            }
            else
            {
                admissionHelper.setAllAdmissionRegiPartPVT(ddl_semester, ddl_admissionclass.SelectedValue);
            }
        }
        else
        {
            ResetSemesterDropdown();
        }
    }

    private void ResetSemesterDropdown()
    {
        ddl_semester.Items.Clear();
        ddl_semester.Items.Add(new ListItem("-- Select Semester --", ""));
    }

     
    protected void ddl_PastUGCollege_SelectedIndexChanged(object sender, EventArgs e)
    {
         
    }
    protected void ddl_combination_SelectedIndexChanged(object sender, EventArgs e)
    {
        // 1. Dropdown se direct selected COMBINATION get karein
        string selectedCombination = ddl_combination.SelectedValue; 
    }
      
    protected void btn_print_Click(object sender, EventArgs e)
    {
        Response.Redirect("admissionform_print.aspx?rid=" + uiHelper.encrypt(lbl_id.Text));
    }

}
