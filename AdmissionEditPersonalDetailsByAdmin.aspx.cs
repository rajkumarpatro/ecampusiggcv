using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdmissionEditPersonalDetailsByAdmin : System.Web.UI.Page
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
                admissionHelper.setAdmissionAllClassType(ddl_admissionclasstypeadmin);
                admissionHelper.setAdmissionAllClass(ddl_admissionclassadmin, ddl_admissionclasstypeadmin.SelectedValue);
            }
            else
            {
                Response.Redirect("adminlogin.aspx");
            }
             
        }
    }

    #region TOP ADMIN CONTROLLER – SEARCH STUDENT AND EDIT BUTTON
    protected void ddl_admissionclasstypeadmin_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setAdmissionEnabledClass(ddl_admissionclassadmin, ddl_admissionclasstypeadmin.SelectedValue);
    }

    protected void btnsearch_Click(object sender, EventArgs e)
    {
        ClearPage();
        dv_edit.Visible = false;
        try
        {
            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                string query = @" SELECT REGISTRATION_ID, ADMISSION_NUMBER, MARKS, STUDY_MEDIUM, MOBILENO, E_MAIL, REGISTRATION_TYPE, COURSE_ID, PASSWORD, STUDENT_NAME, FATHERNAME,  MOTHERNAME, GENDER, CATEGORY, ABC_ID, ROLL_NUMBER 
                              FROM ADMISSION 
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

                Response.Redirect("AdmissionEditPersonalDetailsByAdmin.aspx?rid=" + rid, false);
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
        GetFeesDetails();
    }


    private void GetStudentDetailsByRegistrationId(int regId)
    {
        DataTable dt = new DataTable();

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            SqlCommand cmd = new SqlCommand("SP_STUDENT_PERSONAL_DETAILS", con);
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
     
    private void GetFeesDetails()
    {
        try
        {
            divFees.Visible = true;
            int courseId = Convert.ToInt32(ddl_admissionclass.SelectedValue);
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                string query = "SELECT * FROM ADMISSION_FEES WHERE COURSE_ID = @COURSE_ID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@COURSE_ID", SqlDbType.Int).Value = courseId;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            } 
            if (dt.Rows.Count == 0)
            {
                //ResetFeeFields();
                return;
            }

            DataRow row = dt.Rows[0];

            int l_tf = row["TF"] == DBNull.Value ? 0 : Convert.ToInt32(row["TF"]);
            int l_lab = row["LAB"] == DBNull.Value ? 0 : Convert.ToInt32(row["LAB"]);
            int l_ad = row["AD"] == DBNull.Value ? 0 : Convert.ToInt32(row["AD"]);
            int l_st = row["ST"] == DBNull.Value ? 0 : Convert.ToInt32(row["ST"]);
            int l_uni = row["UNI"] == DBNull.Value ? 0 : Convert.ToInt32(row["UNI"]);
            int l_pf = row["PF"] == DBNull.Value ? 0 : Convert.ToInt32(row["PF"]);
            int l_af = row["AF"] == DBNull.Value ? 0 : Convert.ToInt32(row["AF"]);
            int l_pbf = row["PBF"] == DBNull.Value ? 0 : Convert.ToInt32(row["PBF"]);
            int l_sports = row["Sports"] == DBNull.Value ? 0 : Convert.ToInt32(row["Sports"]);
            int l_dev = row["DEV"] == DBNull.Value ? 0 : Convert.ToInt32(row["DEV"]);
            int l_cr = row["CR"] == DBNull.Value ? 0 : Convert.ToInt32(row["CR"]);
            int l_lib = row["LIB"] == DBNull.Value ? 0 : Convert.ToInt32(row["LIB"]);
            int l_pwf = row["PWF"] == DBNull.Value ? 0 : Convert.ToInt32(row["PWF"]);
            int l_id = row["ID"] == DBNull.Value ? 0 : Convert.ToInt32(row["ID"]);
            int l_cyc = row["CYC"] == DBNull.Value ? 0 : Convert.ToInt32(row["CYC"]);
            int l_ief = row["IEF"] == DBNull.Value ? 0 : Convert.ToInt32(row["IEF"]);
            int l_cm = row["CM"] == DBNull.Value ? 0 : Convert.ToInt32(row["CM"]);
            int l_pw = row["PW"] == DBNull.Value ? 0 : Convert.ToInt32(row["PW"]);
            int l_red = row["RED"] == DBNull.Value ? 0 : Convert.ToInt32(row["RED"]);
            int l_pros = row["PROS"] == DBNull.Value ? 0 : Convert.ToInt32(row["PROS"]);
            int l_med = row["MED"] == DBNull.Value ? 0 : Convert.ToInt32(row["MED"]);
            int l_jbs = row["JBS"] == DBNull.Value ? 0 : Convert.ToInt32(row["JBS"]);
            int l_self = row["SELF"] == DBNull.Value ? 0 : Convert.ToInt32(row["SELF"]);
            int l_migration = row["MIGRATION"] == DBNull.Value ? 0 : Convert.ToInt32(row["MIGRATION"]);
            int l_other = row["OTHER"] == DBNull.Value ? 0 : Convert.ToInt32(row["OTHER"]);
            int l_phd = row["PHD"] == DBNull.Value ? 0 : Convert.ToInt32(row["PHD"]);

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
                if (ddl_semester.SelectedValue == "2" ||
                    ddl_semester.SelectedValue == "3" ||
                    ddl_semester.SelectedValue == "4" ||
                    ddl_semester.SelectedValue == "5" ||
                    ddl_semester.SelectedValue == "6")
                {
                    l_cm = 0;
                }
            }
            else if (ddl_admissionclasstype.SelectedValue == "PG")
            {
                if (ddl_semester.SelectedValue == "1")
                {
                    if (ddl_Pastcollege.SelectedValue == "Indira Gandhi Government P.G. College")
                    {
                        l_cm = 40;
                    }
                }
                else if (ddl_semester.SelectedValue == "2" ||
                         ddl_semester.SelectedValue == "3" ||
                         ddl_semester.SelectedValue == "4")
                {
                    l_cm = 0;
                }
            }

            // COMBINATION
            string combination = "";

            if (ddl_combinationSubject.SelectedIndex > 0)
            {
                combination = ddl_combinationSubject.SelectedValue.Trim();
                lblCombination.Text = combination;
            }
            else
            {
                combination = lblCombination.Text.Trim();
            }

            // JBS AND LAB
            if (courseId == 1 &&
                (combination == "EnEcGe" ||
                 combination == "EnSoGe" ||
                 combination == "GePsSn" ||
                 combination == "HnEcGe" ||
                 combination == "HnEnGe" ||
                 combination == "PsEnGe" ||
                 combination == "SnEcGe" ||
                 combination == "SnEnGe" ||
                 combination == "SoEcGe" ||
                 combination == "SoSnGe" ||
                 combination == "PsSG" ||
                 combination == "HnPsG" ||
                 combination == "EcPsG" ||
                 combination == "HnSG"))
            {
                l_lab = 20;
                l_jbs = l_jbs + 100;
            }

            // BIND FEES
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

            // TOTAL
            int total = l_tf + l_lab + l_ad + l_st + l_uni +
                        l_pf + l_af + l_pbf + l_sports + l_dev +
                        l_cr + l_lib + l_pwf + l_id + l_cyc +
                        l_ief + l_cm + l_pw + l_red + l_pros +
                        l_med + l_jbs + l_self + l_migration +
                        l_other + l_phd;

            lblTotal.Text = total.ToString();

            lbl_feesdetails.Text = "Total Fees : Rs. " + total;
            lbl_feesdetails.ForeColor = System.Drawing.Color.Red;
            lbl_feesdetails.Visible = true;
        }
        catch (Exception ex)
        {
            lbl_msg.Text = "Error while getting fees details: " + ex.Message;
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
             GetFeesDetails(); 
        }
    }

    #endregion

    #region DATA SAVE AND OTHER BUTTON
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            int rid = Convert.ToInt32(lbl_id.Text);
            GetFeesDetails();

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    string query = @"UPDATE ADMISSION SET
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
                        // Aapke existing saare parameters yahan same rahenge.

                        cmd.Parameters.AddWithValue("@REGISTRATION_ID", rid);
                        cmd.Parameters.AddWithValue("@STUDENT_NAME", txt_name.Text.Trim());
                        cmd.Parameters.AddWithValue("@FATHERNAME", txt_father.Text.Trim());
                        cmd.Parameters.AddWithValue("@MOTHERNAME", txt_mother.Text.Trim());
                        cmd.Parameters.AddWithValue("@DOB", DateTime.ParseExact(txt_dob.Text, "dd-MM-yyyy", CultureInfo.InvariantCulture)); 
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
                            SaveAdmissionSemester(con, tran, rid);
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

    private void SaveAdmissionSemester(SqlConnection conn, SqlTransaction transaction, int registrationId)
    {
        using (SqlCommand cmd = new SqlCommand("sp_UPDATE_INSERT_Admission_Semester_By_Student", conn, transaction))
        {
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@REGISTRATION_SEMESTER_ID", admissionHelper.newRegistrationSemesterId());
            cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
            cmd.Parameters.AddWithValue("@COURSE_ID", Convert.ToInt32(ddl_admissionclass.SelectedValue));
            cmd.Parameters.AddWithValue("@SEMESTER", Convert.ToInt32(ddl_semester.SelectedValue));
            cmd.Parameters.AddWithValue("@REGISTRATION_YEAR", admissionHelper.enabledSession());
            cmd.Parameters.AddWithValue("@REGISTRATION_SESSION", admissionHelper.enabledSession());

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
            cmd.Parameters.AddWithValue("@TOTAL", Convert.ToInt32(lblTotal.Text));

            cmd.ExecuteNonQuery();
        }
    }
    #endregion

    #region ClearPage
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
    #endregion
}
