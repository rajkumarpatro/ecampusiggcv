using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
public partial class AdmissionLateralEntry : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    AdmissionHelper admissionHelper = new AdmissionHelper();
    private object registrationId;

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
            //if (Session["admin"] != null && Request.QueryString["rid"]!=null)
            //{
            //    DataTable dt_admin = Session["admin"] as DataTable;
            //    lblUserType.Text = dt_admin.Rows[0]["User_type"].ToString();
            //    ddl_verifiedby.Items.Clear();
            //    ddl_verifiedby.Items.Insert(0, new ListItem(dt_admin.Rows[0]["User_fullname"].ToString(), dt_admin.Rows[0]["User_id"].ToString()));
            //    lbl_regid.Text = Request.QueryString["rid"].ToString();
            //    Getstudentverifydetails();
            //}
            //else
            //{
            //    Response.Redirect("adminlogin.aspx");
            //}
        }
    }

    protected void Getstudentverifydetails()
    {
        try
        {
            sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(lbl_regid.Text);
            DataTable dt_registration = new DataTable();

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand("SP_ADMISSION_DETAILS_BY_REGISTRATION_ID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                     
                    cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);  

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt_registration);
                    }
                }
            }
            if (dt_registration.Rows.Count > 0)
            {
                lbl_message.Text = "";
                REGISTRATION_ID.Text = dt_registration.Rows[0]["REGISTRATION_ID"].ToString();
                int registrationId = Convert.ToInt32(REGISTRATION_ID.Text);

                lbl_admissionclasstype.Text = dt_registration.Rows[0]["REGISTRATION_TYPE"].ToString();
                lbl_registrationYear.Text = dt_registration.Rows[0]["REGISTRATION_YEAR"].ToString();

                COURSE_ID.Text = dt_registration.Rows[0]["COURSE_ID"].ToString();
                lblSemester.Text = dt_registration.Rows[0]["SEMESTER"].ToString();
                img_photo.ImageUrl = dt_registration.Rows[0]["PHOTOPATH"].ToString();
                coursename.Text = dt_registration.Rows[0]["CourseName"].ToString();
                studentName.Text = dt_registration.Rows[0]["STUDENT_NAME"].ToString();
                fathername.Text = dt_registration.Rows[0]["FATHERNAME"].ToString();
                dob.Text = dt_registration.Rows[0]["DOB"].ToString();


                lblgender.Text = dt_registration.Rows[0]["GENDER"].ToString();
                lblCategory.Text = dt_registration.Rows[0]["CATEGORY"].ToString();

                int courseid = Convert.ToInt32(COURSE_ID.Text);
                int semester = Convert.ToInt32(lblSemester.Text);
                int regSemId = GetRegistrationSemesterId(registrationId, semester);
                lbl_registrationSemesterId.Text = regSemId.ToString();

                dvDiscipline.Visible = false;
                if (lbl_admissionclasstype.Text.ToUpper() == "UG")
                {
                    dv_combination.Visible = true;
                    admissionHelper.setCombinationSubject(ddl_combination, COURSE_ID.Text);
                    ddl_combination.SelectedValue = dt_registration.Rows[0]["COMBINATION"].ToString();
                    
                    GetCombinationDetail(ddl_combination.SelectedValue);
                    GetCombinationDetail(ddl_combination.SelectedValue);
                    if (semester == 7 || semester == 8)
                    {
                        dvDiscipline.Visible = true;
                    }
                }
                else
                {
                    
                    dv_combination.Visible = false;
                }

                if(regSemId>-1)
                {
                    lbl_message.Text = "Student Already Registered, lateral entry is not allowed. Contact to system administrator.";
                    btnSubmit.Visible = false;
                }
            }
            else
            {
                lbl_message.Text = "No records found with this registration id";
            }

        }
        catch (Exception ee)
        {
            lbl_message.Text = "Error : "+ee.Message;
        }
    }

    private void IsPhotoAvailable(string photopath)
    {
        if (!string.IsNullOrEmpty(photopath))
        {
            fileuploadphoto.Visible = false;
            img_photo.ImageUrl = photopath;
            btn_submitphoto.Visible = false;
            img_photo.Visible = true;
            btn_changephoto.Visible = true;
        }
        else
        {
            fileuploadphoto.Visible = true;
            img_photo.Visible = false;
            btn_submitphoto.Visible = true;
            btn_changephoto.Visible = false;
        }
    }
    protected int ValidatePhotoSubmit()
    {
        if (!fileuploadphoto.HasFile)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('First Choose Passport Photo then Click on Upload Photo')", true);
            return (0);
        }
        else
        {
            return (1);
        }
    }
    protected void btn_submitphoto_Click(object sender, EventArgs e)
    {
        if (ValidatePhotoSubmit() == 1)
        {
            try
            {
                string rid = lbl_regid.Text;

                string picname = System.IO.Path.GetFileName(fileuploadphoto.PostedFile.FileName);
                string picext = System.IO.Path.GetExtension(fileuploadphoto.PostedFile.FileName).ToLower();
                int filesize = fileuploadphoto.PostedFile.ContentLength;

                if ((filesize / 1024) > 50)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('File size exceeds 50KB')", true);
                }
                else
                {
                    string saveLocation = "Admission/P" + rid + picext;
                    fileuploadphoto.PostedFile.SaveAs(MapPath(saveLocation));

                    string str_photo = "UPDATE [dbo].[ADMISSION] SET [PHOTOPATH] = @PHOTOPATH WHERE [REGISTRATION_ID] = @REGISTRATION_ID";

                    sp = new SqlParameter[2];
                    sp[0] = new SqlParameter("@PHOTOPATH", SqlDbType.VarChar, 50);
                    sp[0].Value = Server.HtmlEncode(saveLocation);

                    sp[1] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
                    sp[1].Value = Convert.ToInt32(rid);

                    using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
                    {
                        using (SqlCommand cmd = new SqlCommand(str_photo, conn))
                        {
                            cmd.CommandType = CommandType.Text;
                             
                            if (sp != null)
                            {
                                cmd.Parameters.AddRange(sp);
                            }

                            conn.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }

                    IsPhotoAvailable(saveLocation);
                }
            }
            catch (Exception ee)
            {
                Console.Write("Error on Uploading Photo " + ee.Message + "");
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error on Uploading Photo " + ee.Message + "')", true);
            }
        }
    }
    protected void btn_changephoto_Click(object sender, EventArgs e)
    {
        fileuploadphoto.Visible = true;
        img_photo.Visible = false;
        btn_submitphoto.Visible = true;
        btn_changephoto.Visible = false;
    }
    private int GetRegistrationSemesterId(int registrationId, int semester)
    {
        int result = -1;

        string query = @"SELECT REGISTRATION_SEMESTER_ID 
                         FROM ADMISSION_SEMESTER 
                         WHERE REGISTRATION_ID = @REGISTRATION_ID 
                         AND SEMESTER = @SEMESTER";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@REGISTRATION_ID", SqlDbType.Int).Value = registrationId;
                cmd.Parameters.Add("@SEMESTER", SqlDbType.Int).Value = semester;

                conn.Open();
                object value = cmd.ExecuteScalar();
                if (value != null && value != DBNull.Value)
                {
                    result = Convert.ToInt32(value);
                }
            }
        }

        return result;
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        int registrationId = Convert.ToInt32(lbl_regid.Text);

        DateTime feesDate = DateTime.ParseExact(
            txt_transferdate.Text,
            "dd-MM-yyyy",
            CultureInfo.InvariantCulture
        );

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        {
            conn.Open();
            SqlTransaction transaction = conn.BeginTransaction();

            try
            {
                // 1. Update ADMISSION table
                using (SqlCommand cmdUpdate = new SqlCommand(@"
                UPDATE ADMISSION SET 
                    COMBINATION = @COMBINATION, 
                    COMBINATION_SUBJECTS = @COMBINATION_SUBJECTS, 
                    PAID_AMT = 0,
                    DOCUMENT_VERIFICATION = 'YES',
                    DOCUMENT_ACCEPT = 'YES',
                    USER_ID = @USER_ID,
                    FEES_PAID = 'YES',
                    FEES_DATE = @FEES_DATE,
                    DISCIPLINE = @DISCIPLINE
                WHERE REGISTRATION_ID = @REGISTRATION_ID
            ", conn, transaction))
                {
                    cmdUpdate.Parameters.Add("@COMBINATION", SqlDbType.VarChar).Value = ddl_combination.SelectedValue;
                    cmdUpdate.Parameters.Add("@COMBINATION_SUBJECTS", SqlDbType.VarChar).Value = ddl_combination.SelectedItem.Text.Trim();
                    cmdUpdate.Parameters.Add("@USER_ID", SqlDbType.Int).Value = Convert.ToInt32(ddl_verifiedby.SelectedValue);
                    cmdUpdate.Parameters.Add("@FEES_DATE", SqlDbType.DateTime).Value = feesDate;
                    cmdUpdate.Parameters.Add("@REGISTRATION_ID", SqlDbType.Int).Value = registrationId;

                    if (lblSemester.Text == "7" || lblSemester.Text == "8")
                        cmdUpdate.Parameters.Add("@DISCIPLINE", SqlDbType.Int).Value = Convert.ToInt32(ddl_discipline.SelectedValue);
                    else
                        cmdUpdate.Parameters.Add("@DISCIPLINE", SqlDbType.Int).Value = DBNull.Value;

                    cmdUpdate.ExecuteNonQuery();
                }

                // 2. Get REGISTRATION_SEMESTER_ID
                int regSemId = admissionHelper.getId("ADMISSION_SEMESTER", "REGISTRATION_SEMESTER_ID");

                // 3. Call Stored Procedure (Update Mode)
                using (SqlCommand cmdSpUpdate = new SqlCommand("SP_INSERT_UPDATE_ADMISSION_SEMESTER", conn, transaction))
                {
                    cmdSpUpdate.CommandType = CommandType.StoredProcedure;

                    cmdSpUpdate.Parameters.Add("@REGISTRATION_SEMESTER_ID", SqlDbType.Int).Value = regSemId;

                    // Mandatory params (ignored in UPDATE but required)
                    cmdSpUpdate.Parameters.Add("@REGISTRATION_ID", SqlDbType.Int).Value = registrationId;
                    cmdSpUpdate.Parameters.Add("@REGISTRATION_YEAR", SqlDbType.Int).Value = Convert.ToInt32(lbl_registrationYear.Text);
                    cmdSpUpdate.Parameters.Add("@REGISTRATION_SESSION", SqlDbType.VarChar).Value =
                        Convert.ToInt32(lblSemester.Text) % 2 == 0 ? "JAN" : "JUNE";
                    cmdSpUpdate.Parameters.Add("@REGISTRATION_STATUS", SqlDbType.VarChar).Value = "REGULAR";
                    cmdSpUpdate.Parameters.Add("@FEES_DUE_DATE", SqlDbType.DateTime).Value = feesDate;

                    cmdSpUpdate.Parameters.Add("@COURSE_ID", SqlDbType.Int).Value = Convert.ToInt32(COURSE_ID.Text);
                    cmdSpUpdate.Parameters.Add("@SEMESTER", SqlDbType.Int).Value = Convert.ToInt32(lblSemester.Text);

                    // Fee heads
                    string[] feeParams = {
                    "@TF","@LAB","@AD","@ST","@CM","@AF","@DEV","@RR","@PHY","@GEMS",
                    "@CYL","@SOCI","@SAF","@IC","@MED","@UNIONS","@LIB","@REDCROSS",
                    "@NL","@PRO","@JBS","@LEX","@AUTO","@REGFEES","@MIGRATION",
                    "@SELF","@OTHER","@PHD","@Total"
                };

                    foreach (string param in feeParams)
                    {
                        cmdSpUpdate.Parameters.Add(param, SqlDbType.Int).Value = 0;
                    }

                    cmdSpUpdate.ExecuteNonQuery();
                }

                // 4. Update ADMISSION_SEMESTER after successful SP call
                using (SqlCommand cmdUpdateSem = new SqlCommand(@"
                UPDATE ADMISSION_SEMESTER
                SET TRANSACTIONID = 'LATERAL',
                    FEES_PAID = 'YES',
                    FEES_DATE = @FEES_DATE,
                    PAID_AMT = 0
                WHERE REGISTRATION_SEMESTER_ID = @REGISTRATION_SEMESTER_ID
            ", conn, transaction))
                {
                    cmdUpdateSem.Parameters.Add("@FEES_DATE", SqlDbType.DateTime).Value = feesDate;
                    cmdUpdateSem.Parameters.Add("@REGISTRATION_SEMESTER_ID", SqlDbType.Int).Value = regSemId;

                    cmdUpdateSem.ExecuteNonQuery();
                }

                // 5. Delete existing subjects
                DeleteSubjectsBySemester(regSemId);

                transaction.Commit();
                lbl_message.Text = "Student details transferred successfully";
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                lbl_message.Text = "Error while Student Record Update: " + ex.Message;
                throw;
            }
        }
    }


    public void DeleteSubjectsBySemester(int registrationSemesterId)
    {
        string query = @"DELETE FROM ADMISSION_SEMESTER_SUBJECT 
                     WHERE REGISTRATION_SEMESTER_ID = @REGISTRATION_SEMESTER_ID";

        SqlConnection conn = new SqlConnection(Connection.My_Connection());
        SqlCommand cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@REGISTRATION_SEMESTER_ID", registrationSemesterId);

        conn.Open();
        cmd.ExecuteNonQuery();   // ✅ Executes the DELETE query
        conn.Close();
    }
    private void GetCombinationDetail(string combination)
    {
        DataRow dr = admissionHelper.getCombinationDetail(combination);
        lbl_combinationId.Text = dr["COMBINATION_ID"].ToString();
        lbl_group.Text = dr["COMBINATION_GROUP"].ToString();
        GetDSESbujects(Convert.ToInt32(lbl_combinationId.Text));
    }

    private void GetDSESbujects(int combinationId)
    {
        DataTable dt = admissionHelper.getCombinationSubject(combinationId);
        ddl_discipline.DataSource = dt;
        ddl_discipline.DataValueField = "SUBJECT_ID";
        ddl_discipline.DataTextField = "SUBJECT_NAME";
        ddl_discipline.DataBind();
    }
    protected void ddl_combination_SelectedIndexChanged(object sender, EventArgs e)
    {
        string combination = ddl_combination.SelectedValue.ToString();
        int courseId = Convert.ToInt32(COURSE_ID.Text);
        int semester = Convert.ToInt32(lblSemester.Text);

        GetCombinationDetail(combination);
    }
}