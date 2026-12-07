using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI.WebControls;
using System.Web.UI;
public partial class UploadAdmissionDataManual : System.Web.UI.Page
{
    UIHelper uiHelper = new UIHelper();
    AdmissionHelper admissionHelper = new AdmissionHelper();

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
            admissionHelper.setAdmissionAllClassType(ddl_admissionclasstype);
            uiHelper.setCategory(ddl_category);
            uiHelper.setGender(ddl_gender);
            admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
            //admissionHelper.setAllAdmissionPart(ddl_part);
            for (int i = 1; i <= 8; i++)
            {
                ddl_part.Items.Add(new ListItem(i.ToString(), i.ToString()));
            }

            CheckSem();
        }
    }

    private void ClearMyPage()
    {
        txt_fname.Text = "";
        txtabcdid.Text = "";
        txt_mname.Text = "";
        txt_password.Text = "";
        txt_rollnumber.Text = "";
        txt_studenName.Text = "";
        txt_duedate.Text = "";
        txt_mobile.Text = "";
        txt_emailid.Text = "";
        ddl_medium.Text = "";
        ddl_admitted.Text = "";
        msg.Visible = false;
    }
    
    protected void ddl_admissionclasstype_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
    }
     
    protected void btn_add_Click(object sender, EventArgs e)
    {
        string abcIdRaw = txtabcdid.Text;

        string abcId = Server.HtmlEncode(abcIdRaw);

        bool isEmptyOrBlank =
            string.IsNullOrEmpty(abcId)
            || abcId == "\u00A0";

        if (!isEmptyOrBlank && admissionHelper.IsAbcIdAlreadyAdmitted(abcId) && string.IsNullOrEmpty(lbl_id.Text))
        {
            ScriptManager.RegisterClientScriptBlock( this, this.GetType(), "", "alert('Record Already Exists')", true);

            return;
        }

        string regType = ddl_admissionclasstype.SelectedValue; 
        int courseId = Convert.ToInt32( ddl_admissionclass.SelectedValue); 
        int sem = Convert.ToInt32( ddl_part.SelectedValue); 
        bool isPGThirdSem = regType == "PG" && sem == 3; 
        bool isSeventhSemBCABCom = sem == 7 && (courseId == 21 || courseId == 22);

        if (regType == "UG" && sem == 7 && courseId != 21 && courseId != 22  && txt_marks_obtained.Text == "")
        {
            lbl_msg.ForeColor = System.Drawing.Color.Red; 
            lbl_msg.Text = "Please enter marks obtained"; 
            return;
        }

        int regId;

        if (!string.IsNullOrEmpty(lbl_id.Text))
        {
            regId = Convert.ToInt32(lbl_id.Text);
        }
        else
        {
            regId = admissionHelper.getId( "ADMISSION", "REGISTRATION_ID");
        }

        try
        {
            using (SqlConnection conn = new SqlConnection( Connection.My_Connection()))
            {
                conn.Open();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        int admissionYear = admissionHelper.enabledSession(); 
                        string category = ddl_category.SelectedValue; 
                        string gender = ddl_gender.SelectedValue; 
                        using (SqlCommand cmd = new SqlCommand( "SP_INSERT_OR_UPDATE_ADMISSION_BY_ADMIN", conn, transaction))
                        {
                            cmd.CommandType = CommandType.StoredProcedure; 
                            cmd.Parameters.Add( "@REGISTRATION_ID", SqlDbType.Int).Value = regId; 
                            cmd.Parameters.Add( "@COURSE_ID", SqlDbType.Int).Value = courseId; 
                            cmd.Parameters.Add( "@SEMESTER", SqlDbType.Int).Value = sem; 
                            cmd.Parameters.Add( "@REGISTRATION_TYPE", SqlDbType.VarChar, 10).Value = regType; 
                            cmd.Parameters.Add( "@ROLL_NUMBER", SqlDbType.VarChar, 50).Value = txt_rollnumber.Text; 
                            cmd.Parameters.Add( "@SECTION_ID", SqlDbType.Int).Value = DBNull.Value; 
                            cmd.Parameters.Add( "@BATCH_ID", SqlDbType.Int).Value = DBNull.Value; 
                            cmd.Parameters.Add( "@COMBINATION", SqlDbType.VarChar, 50).Value = DBNull.Value; 
                            cmd.Parameters.Add( "@COMBINATION_SUBJECTS", SqlDbType.VarChar).Value = DBNull.Value; 
                            cmd.Parameters.Add( "@REGISTRATION_YEAR", SqlDbType.Int).Value = admissionYear; 
                            cmd.Parameters.Add( "@STUDENT_NAME", SqlDbType.VarChar, 200).Value = Server.HtmlEncode( txt_studenName.Text.ToUpper()); 
                            cmd.Parameters.Add( "@FATHERNAME", SqlDbType.VarChar, 200).Value = Server.HtmlEncode( txt_fname.Text.ToUpper()); 
                            cmd.Parameters.Add( "@MOTHERNAME", SqlDbType.VarChar, 200).Value = Server.HtmlEncode( txt_mname.Text.ToUpper()); 
                            cmd.Parameters.Add( "@GENDER", SqlDbType.VarChar, 10).Value = gender; 
                            cmd.Parameters.Add( "@CATEGORY", SqlDbType.VarChar, 50).Value = category; 
                            cmd.Parameters.Add( "@ABC_ID", SqlDbType.VarChar, 20).Value = Server.HtmlEncode( txtabcdid.Text.ToUpper()); 
                            cmd.Parameters.Add( "@PASSWORD", SqlDbType.VarChar, 30).Value = Server.HtmlEncode( txt_password.Text);

                            // NEW FIELD
                            cmd.Parameters.Add( "@STUDENT_TYPE", SqlDbType.VarChar, 20).Value = ddl_StudentType.SelectedValue;

                            // OPTIONAL MARKS
                            if (sem == 7 && courseId != 21 && courseId != 22)
                            {
                                int marks_obtained = Convert.ToInt32( txt_marks_obtained.Text); 
                                int total_marks = 3300; 
                                decimal percentage =  Math.Round( ((decimal)marks_obtained / total_marks) * 100, 2);

                                cmd.Parameters.Add( "@MARKS", SqlDbType.Int).Value = marks_obtained; 
                                cmd.Parameters.Add( "@TOTALMARKS", SqlDbType.Int).Value = total_marks; 
                                cmd.Parameters.Add( "@PERCENTAGE", SqlDbType.Decimal).Value = percentage; 
                                cmd.Parameters.Add( "@MERIT_PERCENTAGE", SqlDbType.Decimal).Value = percentage;
                            }

                            cmd.Parameters.Add( "@MOBILENO", SqlDbType.VarChar, 10).Value = Server.HtmlEncode( txt_mobile.Text); 
                            cmd.Parameters.Add( "@E_MAIL", SqlDbType.VarChar, 50).Value = Server.HtmlEncode( txt_emailid.Text); 
                            cmd.Parameters.Add( "@STUDY_MEDIUM", SqlDbType.VarChar, 10).Value = ddl_medium.SelectedValue;

                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        ScriptManager.RegisterClientScriptBlock( this, this.GetType(), "", "alert('Record Add/Edit Successfully')", true);

                        ClearMyPage(); 
                        getDetail();
                    }
                    catch (Exception innerEx)
                    {
                        transaction.Rollback(); 
                        lbl_msg.ForeColor = System.Drawing.Color.Red; 
                        lbl_msg.Text = innerEx.Message;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lbl_msg.ForeColor = System.Drawing.Color.Red; 
            lbl_msg.Text = ex.Message;
        }
    }

    //protected void btn_add_Click(object sender, EventArgs e)
    //{
    //    string abcIdRaw = txtabcdid.Text;
    //    string abcId = Server.HtmlEncode(abcIdRaw);

    //    bool isEmptyOrBlank = string.IsNullOrEmpty(abcId) || abcId == "\u00A0";

    //    if (!isEmptyOrBlank && admissionHelper.IsAbcIdAlreadyAdmitted(abcId) && string.IsNullOrEmpty(lbl_id.Text))
    //    {
    //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Record Add/Edit Successfully')", true);
    //        return;
    //    }

    //    string regType = ddl_admissionclasstype.SelectedValue;
    //    int courseId = Convert.ToInt32(ddl_admissionclass.SelectedValue);
    //    int sem = Convert.ToInt32(ddl_part.SelectedValue);

    //    bool isPGThirdSem = regType == "PG" && sem == 3;
    //    bool isSeventhSemBCABCom = sem == 7 && (courseId == 21 || courseId == 22);

    //    if (regType == "UG" && sem == 7 && courseId != 21 && courseId != 22 && txt_marks_obtained.Text == "")
    //    {
    //        lbl_msg.ForeColor = System.Drawing.Color.Red;
    //        lbl_msg.Text = "Please enter marks obtained";
    //        return;
    //    }
    //    int regId;

    //    if (!string.IsNullOrEmpty(lbl_id.Text))
    //    {
    //        regId = Convert.ToInt32(lbl_id.Text);
    //    }
    //    else
    //    {
    //        regId = admissionHelper.getId("ADMISSION", "REGISTRATION_ID");
    //    }

    //    try
    //    {
    //        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
    //        {
    //            conn.Open();
    //            using (SqlTransaction transaction = conn.BeginTransaction())
    //            {
    //                try
    //                {
    //                    int admissionYear = admissionHelper.enabledSession();
    //                    string category = ddl_category.SelectedValue;
    //                    string gender = ddl_gender.SelectedValue;

    //                    // Always insert/update admission data
    //                    using (SqlCommand cmd = new SqlCommand("SP_INSERT_OR_UPDATE_ADMISSION_BY_ADMIN", conn, transaction))
    //                    {
    //                        cmd.CommandType = CommandType.StoredProcedure;

    //                        cmd.Parameters.Add("@REGISTRATION_ID", SqlDbType.Int).Value = regId;
    //                        cmd.Parameters.Add("@COURSE_ID", SqlDbType.Int).Value = courseId;
    //                        cmd.Parameters.Add("@SEMESTER", SqlDbType.Int).Value = sem;
    //                        cmd.Parameters.Add("@REGISTRATION_TYPE", SqlDbType.VarChar, 10).Value = regType;
    //                        cmd.Parameters.Add("@ROLL_NUMBER", SqlDbType.VarChar, 50).Value = txt_rollnumber.Text;
    //                        cmd.Parameters.Add("@SECTION_ID", SqlDbType.Int).Value = DBNull.Value;
    //                        cmd.Parameters.Add("@BATCH_ID", SqlDbType.Int).Value = DBNull.Value;
    //                        cmd.Parameters.Add("@COMBINATION", SqlDbType.VarChar, 50).Value = DBNull.Value;
    //                        cmd.Parameters.Add("@COMBINATION_SUBJECTS", SqlDbType.VarChar).Value = DBNull.Value;
    //                        cmd.Parameters.Add("@REGISTRATION_YEAR", SqlDbType.Int).Value = admissionYear;
    //                        cmd.Parameters.Add("@STUDENT_NAME", SqlDbType.VarChar, 200).Value = Server.HtmlEncode(txt_studenName.Text.ToUpper());
    //                        cmd.Parameters.Add("@FATHERNAME", SqlDbType.VarChar, 200).Value = Server.HtmlEncode(txt_fname.Text.ToUpper());
    //                        cmd.Parameters.Add("@MOTHERNAME", SqlDbType.VarChar, 200).Value = Server.HtmlEncode(txt_mname.Text.ToUpper());
    //                        cmd.Parameters.Add("@GENDER", SqlDbType.VarChar, 10).Value = gender;
    //                        cmd.Parameters.Add("@CATEGORY", SqlDbType.VarChar, 50).Value = category;
    //                        cmd.Parameters.Add("@ABC_ID", SqlDbType.VarChar, 20).Value = Server.HtmlEncode(txtabcdid.Text.ToUpper());
    //                        cmd.Parameters.Add("@PASSWORD", SqlDbType.VarChar, 30).Value = Server.HtmlEncode(txt_password.Text);

    //                        // Optional Parameters — only pass when ddl_part.SelectedValue == "7"
    //                        if (sem == 7 && courseId != 21 && courseId != 22)
    //                        {
    //                            int marks_obtained = Convert.ToInt32(txt_marks_obtained.Text);
    //                            int total_marks = 3300;
    //                            decimal percentage = Math.Round(((decimal)marks_obtained / total_marks) * 100, 2);
    //                            cmd.Parameters.Add("@MARKS", SqlDbType.Int).Value = marks_obtained; // example
    //                            cmd.Parameters.Add("@TOTALMARKS", SqlDbType.Int).Value = total_marks;
    //                            cmd.Parameters.Add("@PERCENTAGE", SqlDbType.Decimal).Value = percentage;
    //                            cmd.Parameters.Add("@MERIT_PERCENTAGE", SqlDbType.Decimal).Value = percentage;
    //                        }
    //                        // Optional Parameters- Not used in bulk insert in UploadAdmissionData
    //                        cmd.Parameters.Add("@MOBILENO", SqlDbType.VarChar, 10).Value = Server.HtmlEncode(txt_mobile.Text);
    //                        cmd.Parameters.Add("@E_MAIL", SqlDbType.VarChar, 50).Value = Server.HtmlEncode(txt_emailid.Text);
    //                        cmd.Parameters.Add("@STUDY_MEDIUM", SqlDbType.VarChar, 10).Value = Server.HtmlEncode(ddl_medium.SelectedValue);

    //                        cmd.ExecuteNonQuery();
    //                    }

    //                    // Only proceed if PG and Semester 3
    //                    if (isPGThirdSem || isSeventhSemBCABCom)
    //                    {
    //                        DataTable dt_fees = new DataTable();

    //                        // 1️⃣ Get Fees (SP_ADMISSION_FEES)
    //                        using (SqlCommand cmd = new SqlCommand("SP_ADMISSION_FEES", conn, transaction))
    //                        {
    //                            cmd.CommandType = CommandType.StoredProcedure;
    //                            cmd.Parameters.Add("@COURSE_ID", SqlDbType.Int).Value = courseId;

    //                            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
    //                            {
    //                                da.Fill(dt_fees);
    //                            }
    //                        }

    //                        if (dt_fees.Rows.Count == 0)
    //                            throw new Exception("Fees not found!");

    //                        DataRow feeRow = dt_fees.Rows[0];

    //                        // 2️⃣ Delete Old Record (Safe Way)
    //                        using (SqlCommand cmdDel = new SqlCommand("DELETE FROM ADMISSION_SEMESTER WHERE REGISTRATION_ID=@REGID", conn, transaction))
    //                        {
    //                            cmdDel.Parameters.Add("@REGID", SqlDbType.Int).Value = regId;
    //                            cmdDel.ExecuteNonQuery();
    //                        }

    //                        // 3️⃣ Read Fees (Null Safe)
    //                        int tf = feeRow["TF"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["TF"]);
    //                        int lab = feeRow["LAB"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["LAB"]);
    //                        int ad = feeRow["AD"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["AD"]);
    //                        int st = feeRow["ST"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["ST"]);
    //                        int cm = feeRow["CM"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["CM"]);
    //                        int af = feeRow["AF"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["AF"]);
    //                        int dev = feeRow["DEV"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["DEV"]);
    //                        int rr = feeRow["RR"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["RR"]);
    //                        int phy = feeRow["PHY"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["PHY"]);
    //                        int gems = feeRow["GEMS"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["GEMS"]);
    //                        int cyl = feeRow["CYL"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["CYL"]);
    //                        int soci = feeRow["SOCI"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["SOCI"]);
    //                        int saf = feeRow["SAF"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["SAF"]);
    //                        int ic = feeRow["IC"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["IC"]);
    //                        int med = feeRow["MED"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["MED"]);
    //                        int unions = feeRow["UNIONS"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["UNIONS"]);
    //                        int lib = feeRow["LIB"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["LIB"]);
    //                        int redcross = feeRow["REDCROSS"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["REDCROSS"]);
    //                        int nl = feeRow["NL"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["NL"]);
    //                        int pro = feeRow["PRO"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["PRO"]);
    //                        int jbs = feeRow["JBS"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["JBS"]);
    //                        int lex = feeRow["LEX"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["LEX"]);
    //                        int auto = feeRow["AUTO"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["AUTO"]);
    //                        int regfees = feeRow["REGFEES"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["REGFEES"]);
    //                        int migration = feeRow["MIGRATION"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["MIGRATION"]);
    //                        int self = feeRow["SELF"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["SELF"]);
    //                        int other = feeRow["OTHER"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["OTHER"]);
    //                        int phd = feeRow["PHD"] == DBNull.Value ? 0 : Convert.ToInt32(feeRow["PHD"]);

    //                        // 4️⃣ Apply Rules
    //                        if (gender == "FEMALE" || category == "ST" || category == "SC")
    //                            tf = 0;

    //                        if (gender == "FEMALE")
    //                            lab = 0;

    //                        if (sem != 1)
    //                        {
    //                            cm = 0;
    //                            auto = 0;
    //                        }

    //                        int total = tf + lab + ad + st + cm + af + dev + rr + phy + gems + cyl + soci +
    //                                    saf + ic + med + unions + lib + redcross + nl + pro + jbs + lex +
    //                                    auto + regfees + migration + self + other + phd;

    //                        // 5️⃣ Insert / Update (SP_INSERT_UPDATE_ADMISSION_SEMESTER)
    //                        using (SqlCommand cmdSp =
    //                            new SqlCommand("SP_INSERT_UPDATE_ADMISSION_SEMESTER", conn, transaction))
    //                        {
    //                            cmdSp.CommandType = CommandType.StoredProcedure;

    //                            int regSemId = admissionHelper.getId(
    //                                "ADMISSION_SEMESTER", "REGISTRATION_SEMESTER_ID");

    //                            cmdSp.Parameters.Add("@REGISTRATION_SEMESTER_ID", SqlDbType.Int).Value = regSemId;
    //                            cmdSp.Parameters.Add("@REGISTRATION_ID", SqlDbType.Int).Value = regId;
    //                            cmdSp.Parameters.Add("@COURSE_ID", SqlDbType.Int).Value = courseId;
    //                            cmdSp.Parameters.Add("@SEMESTER", SqlDbType.Int).Value = sem;
    //                            cmdSp.Parameters.Add("@REGISTRATION_YEAR", SqlDbType.Int).Value = admissionYear;
    //                            cmdSp.Parameters.Add("@REGISTRATION_SESSION", SqlDbType.VarChar).Value = "JUNE";
    //                            cmdSp.Parameters.Add("@REGISTRATION_STATUS", SqlDbType.VarChar).Value = "REGULAR";

    //                            cmdSp.Parameters.Add("@TF", SqlDbType.Int).Value = tf;
    //                            cmdSp.Parameters.Add("@LAB", SqlDbType.Int).Value = lab;
    //                            cmdSp.Parameters.Add("@AD", SqlDbType.Int).Value = ad;
    //                            cmdSp.Parameters.Add("@ST", SqlDbType.Int).Value = st;
    //                            cmdSp.Parameters.Add("@CM", SqlDbType.Int).Value = cm;
    //                            cmdSp.Parameters.Add("@AF", SqlDbType.Int).Value = af;
    //                            cmdSp.Parameters.Add("@DEV", SqlDbType.Int).Value = dev;
    //                            cmdSp.Parameters.Add("@RR", SqlDbType.Int).Value = rr;
    //                            cmdSp.Parameters.Add("@PHY", SqlDbType.Int).Value = phy;
    //                            cmdSp.Parameters.Add("@GEMS", SqlDbType.Int).Value = gems;
    //                            cmdSp.Parameters.Add("@CYL", SqlDbType.Int).Value = cyl;
    //                            cmdSp.Parameters.Add("@SOCI", SqlDbType.Int).Value = soci;
    //                            cmdSp.Parameters.Add("@SAF", SqlDbType.Int).Value = saf;
    //                            cmdSp.Parameters.Add("@IC", SqlDbType.Int).Value = ic;
    //                            cmdSp.Parameters.Add("@MED", SqlDbType.Int).Value = med;
    //                            cmdSp.Parameters.Add("@UNIONS", SqlDbType.Int).Value = unions;
    //                            cmdSp.Parameters.Add("@LIB", SqlDbType.Int).Value = lib;
    //                            cmdSp.Parameters.Add("@REDCROSS", SqlDbType.Int).Value = redcross;
    //                            cmdSp.Parameters.Add("@NL", SqlDbType.Int).Value = nl;
    //                            cmdSp.Parameters.Add("@PRO", SqlDbType.Int).Value = pro;
    //                            cmdSp.Parameters.Add("@JBS", SqlDbType.Int).Value = jbs;
    //                            cmdSp.Parameters.Add("@LEX", SqlDbType.Int).Value = lex;
    //                            cmdSp.Parameters.Add("@AUTO", SqlDbType.Int).Value = auto;
    //                            cmdSp.Parameters.Add("@REGFEES", SqlDbType.Int).Value = regfees;
    //                            cmdSp.Parameters.Add("@MIGRATION", SqlDbType.Int).Value = migration;
    //                            cmdSp.Parameters.Add("@SELF", SqlDbType.Int).Value = self;
    //                            cmdSp.Parameters.Add("@OTHER", SqlDbType.Int).Value = other;
    //                            cmdSp.Parameters.Add("@PHD", SqlDbType.Int).Value = phd;
    //                            cmdSp.Parameters.Add("@total", SqlDbType.Int).Value = total;

    //                            cmdSp.Parameters.Add("@FEES_DUE_DATE", SqlDbType.Date)
    //                                .Value = DateTime.ParseExact(
    //                                    txt_duedate.Text,
    //                                    "dd-MM-yyyy",
    //                                    CultureInfo.InvariantCulture);

    //                            cmdSp.ExecuteNonQuery();
    //                        }
    //                    }


    //                    transaction.Commit();
    //                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Record Add/Edit Successfully')", true);
    //                    ClearMyPage();
    //                    getDetail();
    //                }
    //                catch (Exception innerEx)
    //                {
    //                    transaction.Rollback();
    //                    throw new Exception("Error: " + innerEx.Message);
    //                }
    //            }
    //        }
    //    }
    //    catch (Exception ee)
    //    {
    //        // Optional: Log error
    //    }
    //}

    protected void getDetail()
    {
        string str_query = "";

        if (ddl_admitted.SelectedValue == "YES")
            str_query = " AND FEES_PAID='YES' AND ADMISSION_CANCEL IS NULL";

        try
        {
            using (SqlConnection conn =
                new SqlConnection(Connection.My_Connection()))
            {
                string query = @"SELECT 
                                [REGISTRATION_ID],
                                STUDENT_TYPE, MARKS, STUDY_MEDIUM, MOBILENO, E_MAIL, REGISTRATION_TYPE, COURSE_ID,  PASSWORD,
                                [STUDENT_NAME], [FATHERNAME], [MOTHERNAME], [GENDER], [CATEGORY], [ABC_ID], [ROLL_NUMBER]

                             FROM [dbo].[ADMISSION] 
                             WHERE REGISTRATION_YEAR = @REGISTRATION_YEAR
                             AND COURSE_ID = @COURSE_ID
                             AND SEMESTER = @SEMESTER
                             AND STUDENT_TYPE = @STUDENT_TYPE " + str_query + " ORDER BY STUDENT_NAME";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue( "@REGISTRATION_YEAR", admissionHelper.enabledSession()); 
                    cmd.Parameters.AddWithValue( "@COURSE_ID", Convert.ToInt32( ddl_admissionclass.SelectedValue)); 
                    cmd.Parameters.AddWithValue( "@SEMESTER", Convert.ToInt32( ddl_part.SelectedValue)); 
                    cmd.Parameters.AddWithValue( "@STUDENT_TYPE", ddl_StudentType.SelectedValue);

                    using (SqlDataAdapter da =
                        new SqlDataAdapter(cmd))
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
            lbl_msg.Text = "Error in search: " + ex.Message;
        }
    }

    //protected void imgbtn_edit_Click(object sender, ImageClickEventArgs e)
    //{
    //    ImageButton btnedit = sender as ImageButton;
    //    GridViewRow gvrow = (GridViewRow)btnedit.NamingContainer;

    //    lbl_id.Text = grid_record.DataKeys[gvrow.RowIndex].Values["REGISTRATION_ID"].ToString();

    //    txt_studenName.Text = gvrow.Cells[1].Text;
    //    txt_fname.Text = gvrow.Cells[2].Text;
    //    txt_mname.Text = gvrow.Cells[3].Text;
    //    ddl_gender.SelectedValue = gvrow.Cells[4].Text;
    //    ddl_category.SelectedValue = gvrow.Cells[5].Text;
    //    txtabcdid.Text = gvrow.Cells[6].Text;
    //    txt_rollnumber.Text = gvrow.Cells[7].Text == "&nbsp;" ? "" : gvrow.Cells[7].Text;
    //    txt_password.Text = gvrow.Cells[8].Text;
    //    ddl_medium.SelectedValue = gvrow.Cells[11].Text.ToUpper();
    //    txt_mobile.Text = gvrow.Cells[12].Text;
    //    txt_emailid.Text = gvrow.Cells[13].Text;
    //}

    protected void imgbtn_edit_Click(object sender, ImageClickEventArgs e)
    {
        ImageButton btnedit = sender as ImageButton; 
        GridViewRow gvrow = (GridViewRow)btnedit.NamingContainer; 
        lbl_id.Text = grid_record.DataKeys[gvrow.RowIndex] .Values["REGISTRATION_ID"].ToString(); 
        txt_studenName.Text = gvrow.Cells[1].Text == "&nbsp;" ? "" : gvrow.Cells[1].Text; 
        txt_fname.Text = gvrow.Cells[2].Text == "&nbsp;" ? "" : gvrow.Cells[2].Text; 
        txt_mname.Text = gvrow.Cells[3].Text == "&nbsp;" ? "" : gvrow.Cells[3].Text; 
        string gender = gvrow.Cells[4].Text.Replace("&nbsp;", "").Trim();

        if (ddl_gender.Items.FindByValue(gender) != null)
        {
            ddl_gender.SelectedValue = gender;
        }

        // CATEGORY SAFE BIND
        string category = gvrow.Cells[5].Text.Replace("&nbsp;", "").Trim();

        if (ddl_category.Items.FindByValue(category) != null)
        { ddl_category.SelectedValue = category; }

        txtabcdid.Text = gvrow.Cells[6].Text == "&nbsp;" ? "" : gvrow.Cells[6].Text; 
        txt_rollnumber.Text = gvrow.Cells[7].Text == "&nbsp;"  ? "" : gvrow.Cells[7].Text; 
        txt_password.Text = gvrow.Cells[8].Text == "&nbsp;" ? "" : gvrow.Cells[8].Text;

        // STUDENT TYPE SAFE BIND
        string studentType = gvrow.Cells[9].Text.Replace("&nbsp;", "").Trim();

        if (ddl_StudentType.Items.FindByValue(studentType) != null)
        { ddl_StudentType.SelectedValue = studentType; }

        txt_marks_obtained.Text =  gvrow.Cells[10].Text == "&nbsp;" ? "" : gvrow.Cells[10].Text; 
        string medium = gvrow.Cells[11].Text.Replace("&nbsp;", "").Trim().ToUpper();

        if (ddl_medium.Items.FindByValue(medium) != null)
        {  ddl_medium.SelectedValue = medium; } 

        txt_mobile.Text = gvrow.Cells[12].Text == "&nbsp;" ? "" : gvrow.Cells[12].Text; 
        txt_emailid.Text =  gvrow.Cells[13].Text == "&nbsp;" ? "" : gvrow.Cells[13].Text;
    }


    protected void btnsearch_Click(object sender, EventArgs e)
    {
        getDetail();
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        Response.Redirect("UploadAdmissionDataManual.aspx");
    }

    protected void ddl_part_SelectedIndexChanged(object sender, EventArgs e)
    {
        CheckSem();
    }

    private void CheckSem()
    {
        if (ddl_admissionclasstype.SelectedValue == "UG" && ddl_part.SelectedValue == "7")
        {
            dvSeventhSem.Visible = true;
        }
        else
        {
            dvSeventhSem.Visible = false;
        }
    }

}