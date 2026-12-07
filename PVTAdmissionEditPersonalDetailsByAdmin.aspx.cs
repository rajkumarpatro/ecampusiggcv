using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PVTAdmissionEditPersonalDetailsByAdmin : System.Web.UI.Page
{
    UIHelper uiHelper = new UIHelper();
    AdmissionHelper admissionHelper = new AdmissionHelper();
    SemestersubjectsHelper semestersubjectshelper = new SemestersubjectsHelper();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["admin"] != null)
            {
                DataTable dt_admin = Session["admin"] as DataTable;

                if (Request.QueryString["rid"] != null && Request.QueryString["rid"].Trim() != "")
                {
                    int rid = Convert.ToInt32(Request.QueryString["rid"]);
                    lbl_id.Text = rid.ToString();

                    if (Convert.ToInt32(lbl_id.Text) > 0)
                    {
                        dv_edit.Visible = true;
                        Getandbindstudentdetails();

                        grid_record.DataSource = null;
                        grid_record.DataBind();
                    }
                }
            }
            else
            {
                Response.Redirect("adminlogin.aspx");
            }
            admissionHelper.setAdmissionAllClassType(ddl_admissionclasstypeadmin);
            admissionHelper.setAdmissionAllClass(ddl_admissionclassadmin, ddl_admissionclasstypeadmin.SelectedValue);
        }
    }

    #region TOP ADMIN CONTROLLER – SEARCH STUDENT AND EDIT BUTTON
    protected void ddl_admissionclasstypeadmin_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setAdmissionEnabledClass(ddl_admissionclassadmin, ddl_admissionclasstypeadmin.SelectedValue);
    }

    protected void btnsearch_Click(object sender, EventArgs e)
    {
        dv_edit.Visible = false;
        ClearPage();
        try
        {
            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                string query = @"SELECT REGISTRATION_ID, ADMISSION_NUMBER, MARKS, STUDY_MEDIUM, MOBILENO, E_MAIL, REGISTRATION_TYPE, COURSE_ID, PASSWORD, STUDENT_NAME, FATHERNAME,  MOTHERNAME, GENDER, CATEGORY, ABC_ID, ROLL_NUMBER 
                                      FROM PVT_ADMISSION 
                                      WHERE REGISTRATION_YEAR = @REGISTRATION_YEAR 
                                        AND COURSE_ID = @COURSE_ID 
                                        AND SEMESTER = @SEMESTER";

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;

                    // ✅ Base parameters
                    cmd.Parameters.AddWithValue("@REGISTRATION_YEAR", admissionHelper.enabledSession());
                    cmd.Parameters.AddWithValue("@COURSE_ID", Convert.ToInt32(ddl_admissionclassadmin.SelectedValue));
                    cmd.Parameters.AddWithValue("@SEMESTER", Convert.ToInt32(ddl_part.SelectedValue));

                    // ✅ Condition 1: Admitted vs Not Admitted
                    if (ddl_admitted.SelectedValue == "YES")
                    {
                        query += " AND FEES_PAID = 'YES' AND ADMISSION_CANCEL IS NULL";
                    }
                    else if (ddl_admitted.SelectedValue == "NO")
                    {
                        query += " AND (FEES_PAID IS NULL)";
                    }

                    // ✅ Condition 2 (ABC_ID)
                    if (!string.IsNullOrWhiteSpace(txt_searchAbcId.Text))
                    {
                        query += " AND ABC_ID = @ABC_ID";
                        cmd.Parameters.AddWithValue("@ABC_ID", txt_searchAbcId.Text.Trim());
                    }

                    // ✅ Condition 3 (REGISTRATION_ID)
                    if (!string.IsNullOrWhiteSpace(txt_searchRegistrationId.Text))
                    {
                        query += " AND REGISTRATION_ID = @REG_ID";
                        cmd.Parameters.AddWithValue("@REG_ID", txt_searchRegistrationId.Text.Trim());
                    }

                    query += " ORDER BY STUDENT_NAME";

                    cmd.CommandText = query;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            grid_record.DataSource = dt;
                            grid_record.DataBind();
                            lbl_msg.Text = "";
                        }
                        else
                        {
                            grid_record.DataSource = null;
                            grid_record.DataBind();
                            lbl_msg.Text = "No record found.";
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lbl_msg.Text = "Error: " + ex.Message;
        }
    }

    protected void imgbtn_edit_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btnedit = sender as ImageButton;
            if (btnedit != null)
            {
                GridViewRow gvrow = (GridViewRow)btnedit.NamingContainer;
                string rid = grid_record.DataKeys[gvrow.RowIndex].Values["REGISTRATION_ID"].ToString();

                Response.Redirect("PVTAdmissionEditPersonalDetailsByAdmin.aspx?rid=" + rid, false);
                Context.ApplicationInstance.CompleteRequest();
            }
            div_studentlist.Visible = false;
        }
        catch (Exception ex)
        {
            lbl_msg.Text = "Error: " + ex.Message;
        }
    }
    #endregion

    #region GET AND BIND STUDENT DETAILS
    public void Getandbindstudentdetails()
    {
        InitializeMasterDropdowns();
        GetStudentDetailsByRegistrationId(Convert.ToInt32(lbl_id.Text));
    }

    private void GetStudentDetailsByRegistrationId(int regId)
    {
        DataTable dt = new DataTable();

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            SqlCommand cmd = new SqlCommand("SP_PVT_STUDENT_PERSONAL_DETAILS", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REGISTRATION_ID", regId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
        }

        if (dt.Rows.Count > 0)
        {
            DataRow dr = dt.Rows[0];

            txt_name.Text = dr["STUDENT_NAME"].ToString();
            txt_father.Text = dr["FATHERNAME"].ToString();
            txt_mother.Text = dr["MOTHERNAME"].ToString();
            txt_dob.Text = dr["DOB"].ToString();
            txt_aadharnumber.Text = dr["ADHARNUMBER"].ToString();
            txt_emailid.Text = dr["E_MAIL"].ToString();
            txt_mobile.Text = dr["MOBILENO"].ToString();
            txt_address.Text = dr["ADDRESS"].ToString();
            txt_pincode.Text = dr["PINCODE"].ToString();
            txt_localaddress.Text = dr["LOCAL_ADDRESS"].ToString();
            txt_localpincode.Text = dr["LOCAL_PINCODE"].ToString();
            lblCombination.Text = dr["COMBINATION"].ToString();

            ddl_gender.SelectedValue = dr["GENDER"].ToString();
            ddl_bloodgroup.SelectedValue = dr["BLOOD_GROUP"].ToString();
            ddl_category.SelectedValue = dr["CATEGORY"].ToString();
            ddl_minority.SelectedValue = dr["MINORITY"].ToString();
            ddl_religion.SelectedValue = dr["RELIGION"].ToString();
            ddl_ph.SelectedValue = dr["PHYSICALLY"].ToString();
            ddl_bpl.SelectedValue = dr["BPL"].ToString();
            ddl_marital.SelectedValue = dr["MARITAL_STATUS"].ToString();
            ddl_domicile.SelectedValue = dr["DOMICILE"].ToString();
            ddl_medium.SelectedValue = dr["STUDY_MEDIUM"].ToString();
            ddl_district.SelectedValue = dr["DIST_ID"].ToString();
            ddl_localdistrict.SelectedValue = dr["LOCAL_DIST_ID"].ToString();

            ddl_admissionclasstype.SelectedValue = dr["REGISTRATION_TYPE"].ToString();

            admissionHelper.setAdmissionEnabledClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);

            ddl_admissionclass.SelectedValue = dr["COURSE_ID"].ToString();
            lblCourseId.Text = dr["COURSE_ID"].ToString();

            ddl_semester.SelectedValue = dr["SEMESTER"].ToString();

            admissionHelper.setCombinationEnabledSubject(ddl_combinationSubject, ddl_admissionclass.SelectedValue);

            string combinationSubjects = dr["COMBINATION_SUBJECTS"].ToString();

            if (ddl_combinationSubject.Items.FindByText(combinationSubjects) != null)
            {
                ddl_combinationSubject.ClearSelection();
                ddl_combinationSubject.Items.FindByText(combinationSubjects).Selected = true;
            }

        }
    }

    #endregion

    #region BIND DATA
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

        admissionHelper.setAdmissionClassType(ddl_admissionclasstype);
        admissionHelper.setAdmissionEnabledClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
        ddl_admissionclass.Items.Insert(0, new ListItem("Select", "0"));
        admissionHelper.setAllAdmissionRegiPartall(ddl_semester);
        admissionHelper.setCATEGORYCLASSIFICATION(ddl_categoryClassification);
    }
    #endregion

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
    }

    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setCombinationEnabledSubject(ddl_combinationSubject, ddl_admissionclass.SelectedValue);
    }

    protected void chk_same_as_permanent_CheckedChanged(object sender, EventArgs e)
    {
        txt_localaddress.Text = txt_address.Text;
        txt_localpincode.Text = txt_pincode.Text;
        ddl_localdistrict.SelectedValue = ddl_district.SelectedValue;
    }

    protected void ddl_combinationSubject_SelectedIndexChanged(object sender, EventArgs e)
    {
        string selectedCombination = ddl_combinationSubject.SelectedValue;
        if (!string.IsNullOrEmpty(selectedCombination) && selectedCombination != "0")
        {
            lblCombination.Text = selectedCombination;
        }
    }

    #endregion

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            int rid = Convert.ToInt32(lbl_id.Text);
            DateTime dob;
            object dobValue;

            if (string.IsNullOrWhiteSpace(txt_dob.Text))
            {
                dobValue = DBNull.Value;
            }
            else if (DateTime.TryParseExact(
                txt_dob.Text.Trim(), new string[] { "dd/MM/yyyy", "dd-MM-yyyy", "yyyy-MM-dd" }, System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out dob))
            {
                dobValue = dob;
            }
            else
            {
                lbl_msg.Text = "DOB galat format mein hai (dd/MM/yyyy use karein).";
                return;
            }

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    string query = @"UPDATE PVT_ADMISSION SET
                STUDENT_NAME=@STUDENT_NAME, FATHERNAME=@FATHERNAME,
                MOTHERNAME=@MOTHERNAME, DOB=@DOB, ADHARNUMBER=@ADHARNUMBER,
                E_MAIL=@E_MAIL, MOBILENO=@MOBILENO, ADDRESS=@ADDRESS,
                PINCODE=@PINCODE, LOCAL_ADDRESS=@LOCAL_ADDRESS,
                LOCAL_PINCODE=@LOCAL_PINCODE, GENDER=@GENDER,
                BLOOD_GROUP=@BLOOD_GROUP, CATEGORY=@CATEGORY,
                MINORITY=@MINORITY, RELIGION=@RELIGION,
                PHYSICALLY=@PHYSICALLY, BPL=@BPL, MARITAL_STATUS=@MARITAL_STATUS,
                DOMICILE=@DOMICILE, STUDY_MEDIUM=@STUDY_MEDIUM,
                DIST_ID=@DIST_ID, LOCAL_DIST_ID=@LOCAL_DIST_ID,
                REGISTRATION_TYPE=@REGISTRATION_TYPE, COURSE_ID=@COURSE_ID,
                SEMESTER=@SEMESTER, COMBINATION=@COMBINATION, COMBINATION_SUBJECTS=@COMBINATION_SUBJECTS
                WHERE REGISTRATION_ID=@REGISTRATION_ID";

                    using (SqlCommand cmd = new SqlCommand(query, con, tran))
                    {
                        cmd.Parameters.AddWithValue("@REGISTRATION_ID", rid);
                        cmd.Parameters.AddWithValue("@STUDENT_NAME", txt_name.Text.Trim());
                        cmd.Parameters.AddWithValue("@FATHERNAME", txt_father.Text.Trim());
                        cmd.Parameters.AddWithValue("@MOTHERNAME", txt_mother.Text.Trim());
                        cmd.Parameters.Add("@DOB", SqlDbType.DateTime).Value = dobValue;
                        cmd.Parameters.AddWithValue("@ADHARNUMBER", txt_aadharnumber.Text.Trim());
                        cmd.Parameters.AddWithValue("@E_MAIL", txt_emailid.Text.Trim());
                        cmd.Parameters.AddWithValue("@MOBILENO", txt_mobile.Text.Trim());
                        cmd.Parameters.AddWithValue("@ADDRESS", txt_address.Text.Trim());
                        cmd.Parameters.AddWithValue("@PINCODE", txt_pincode.Text.Trim());
                        cmd.Parameters.AddWithValue("@LOCAL_ADDRESS", txt_localaddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@LOCAL_PINCODE", txt_localpincode.Text.Trim());
                        cmd.Parameters.AddWithValue("@GENDER", ddl_gender.SelectedValue);
                        cmd.Parameters.AddWithValue("@BLOOD_GROUP", ddl_bloodgroup.SelectedValue);
                        cmd.Parameters.AddWithValue("@CATEGORY", ddl_category.SelectedValue);
                        cmd.Parameters.AddWithValue("@MINORITY", ddl_minority.SelectedValue);
                        cmd.Parameters.AddWithValue("@RELIGION", ddl_religion.SelectedValue);
                        cmd.Parameters.AddWithValue("@PHYSICALLY", ddl_ph.SelectedValue);
                        cmd.Parameters.AddWithValue("@BPL", ddl_bpl.SelectedValue);
                        cmd.Parameters.AddWithValue("@MARITAL_STATUS", ddl_marital.SelectedValue);
                        cmd.Parameters.AddWithValue("@DOMICILE", ddl_domicile.SelectedValue);
                        cmd.Parameters.AddWithValue("@STUDY_MEDIUM", ddl_medium.SelectedValue);
                        cmd.Parameters.AddWithValue("@DIST_ID", ddl_district.SelectedValue);
                        cmd.Parameters.AddWithValue("@LOCAL_DIST_ID", ddl_localdistrict.SelectedValue);
                        cmd.Parameters.AddWithValue("@REGISTRATION_TYPE", ddl_admissionclasstype.SelectedValue);
                        cmd.Parameters.AddWithValue("@COURSE_ID", ddl_admissionclass.SelectedValue);
                        cmd.Parameters.AddWithValue("@SEMESTER", ddl_semester.SelectedValue);
                        cmd.Parameters.AddWithValue("@COMBINATION", lblCombination.Text.Trim());
                        cmd.Parameters.AddWithValue("@COMBINATION_SUBJECTS", ddl_combinationSubject.SelectedItem.Text.Trim());

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            SavePVTAdmissionSemester(con, tran, rid);
                            tran.Commit();
                            lbl_msg.Text = "Student details updated successfully!";
                        }
                        else
                        {
                            tran.Rollback();
                            lbl_msg.Text = "Student record not found!";
                        }
                    }
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }
        catch (Exception ex)
        {
            lbl_msg.Text = "Error: " + ex.Message;
        }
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
    private void ClearPage()
    {
        // TextBoxes
        txt_name.Text = "";
        txt_father.Text = "";
        txt_mother.Text = "";
        txt_dob.Text = "";
        txt_aadharnumber.Text = "";
        txt_emailid.Text = "";
        txt_mobile.Text = "";
        txt_address.Text = "";
        txt_pincode.Text = "";
        txt_localaddress.Text = "";
        txt_localpincode.Text = "";

        // Labels 
        lblCombination.Text = "";
        Label2.Text = "";
        Label3.Text = "";
        Label12.Text = "";
        Label13.Text = "";
        Label14.Text = "";
        Label15.Text = "";
        lblMsg.Text = "";
        notallowed.Text = "";
        notallowed.Visible = false;

        // CheckBox
        chk_same_as_permanent.Checked = false;

        // DropDownLists (reset to first item)

        ddl_admissionclasstype.ClearSelection();
        ddl_admissionclass.ClearSelection();
        ddl_semester.ClearSelection();
        ddl_combinationSubject.ClearSelection();
        ddl_Pastcollege.ClearSelection();
        ddl_gender.ClearSelection();
        ddl_category.ClearSelection();
        ddl_categoryClassification.ClearSelection();
        ddl_minority.ClearSelection();
        ddl_religion.ClearSelection();
        ddl_bloodgroup.ClearSelection();
        ddl_ph.ClearSelection();
        ddl_bpl.ClearSelection();
        ddl_marital.ClearSelection();
        ddl_domicile.ClearSelection();
        ddl_medium.ClearSelection();
        ddl_district.ClearSelection();
        ddl_localdistrict.ClearSelection();
    }

}

