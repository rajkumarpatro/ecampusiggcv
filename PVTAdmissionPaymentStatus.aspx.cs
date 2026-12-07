using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;  

public partial class PVTAdmissionPaymentStatus : System.Web.UI.Page
{
    SqlParameter[] sp = null; 
    AdmissionHelper admissionHelper = new AdmissionHelper();
    SendMsg msgg = new SendMsg();

    public string AdmissionNumber = "";
    public string admissionNumber = "";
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
            ClearMyPage();
        }
    }

   
    protected void ClearMyPage()
    {
        lbl_name.Text = "-";
        lbl_part.Text = "-";
        lbl_paid.Text = "-";
        lbl_course.Text = "-";
        txt_registration.Text = "";
        txt_transaction_date.Text = "";
        txt_transaction_id.Text = "";
    }

    protected void GetDetails()
    {
        try
        { 
            if (txt_registration.Text == "")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Please Enter Registration Number')", true);
                return;
            }

            //string str_query = @"SELECT dbo.ADMISSION.REGISTRATION_ID, dbo.ADMISSION.REGISTRATION_TYPE, dbo.ADMISSION_SEMESTER.Total, dbo.ADMISSION.COURSE_ID,
            //            dbo.ADMISSION.STUDENT_NAME, dbo.ADMISSION.COURSE_ID, dbo.ADMISSION.SEMESTER, dbo.ADMISSION.REGISTRATION_TYPE, dbo.ADMISSION.FEES_PAID, 
            //             dbo.ADMISSION.FEES_DATE, dbo.ADMISSION.MOBILENO, dbo.tbl_Course.CourseName, dbo.ADMISSION_SEMESTER.TRANSACTIONID
            //            FROM dbo.ADMISSION INNER JOIN
            //             dbo.tbl_Course ON dbo.ADMISSION.COURSE_ID = dbo.tbl_Course.CourseId INNER JOIN
            //             dbo.ADMISSION_SEMESTER ON dbo.ADMISSION.REGISTRATION_ID = dbo.ADMISSION_SEMESTER.REGISTRATION_ID AND dbo.tbl_Course.CourseId = dbo.ADMISSION_SEMESTER.COURSE_ID AND 
            //             dbo.ADMISSION.SEMESTER = dbo.ADMISSION_SEMESTER.SEMESTER
            //            WHERE dbo.ADMISSION.REGISTRATION_ID = @REGISTRATION_ID";

            string str_query = @"SELECT a.REGISTRATION_ID, a.REGISTRATION_TYPE, s.Total, a.COURSE_ID, a.STUDENT_NAME, a.SEMESTER, a.FEES_PAID, a.FEES_DATE,
                                a.MOBILENO, c.CourseName, s.TRANSACTIONID                    
                             FROM dbo.PVT_ADMISSION a 
                             INNER JOIN dbo.tbl_Course c ON a.COURSE_ID = c.CourseId 
                             INNER JOIN dbo.PVT_ADMISSION_SEMESTER s ON a.REGISTRATION_ID = s.REGISTRATION_ID 
                                 AND c.CourseId = s.COURSE_ID 
                                 AND a.SEMESTER = s.SEMESTER                    
                             WHERE a.REGISTRATION_ID = @REGISTRATION_ID";

            sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(txt_registration.Text);

            DataTable dt_data = new DataTable();

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(str_query, con))
                {
                    cmd.CommandType = CommandType.Text;

                    if (sp != null)
                    {
                        cmd.Parameters.AddRange(sp); // same parameters you were passing
                    }

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt_data);
                    }
                }
            }


            if (dt_data.Rows.Count > 0)
            {
                lbl_name.Text = dt_data.Rows[0]["STUDENT_NAME"].ToString();
                lbl_registrationtype.Text = dt_data.Rows[0]["REGISTRATION_TYPE"].ToString();
                lbl_course.Text = dt_data.Rows[0]["CourseName"].ToString();
                lbl_courseid.Text = dt_data.Rows[0]["COURSE_ID"].ToString(); 
                lbl_part.Text = dt_data.Rows[0]["SEMESTER"].ToString();
                lbl_fees.Text = dt_data.Rows[0]["Total"].ToString();
                lbl_mobile1.Text = dt_data.Rows[0]["MOBILENO"].ToString();

                if (dt_data.Rows[0]["FEES_PAID"].ToString().ToUpper() == "YES")
                {
                    lbl_paid.Text = "YES";
                    lbl_paid.ForeColor = System.Drawing.Color.Green;

                    txt_transaction_id.Text = dt_data.Rows[0]["TRANSACTIONID"].ToString();
                    txt_transaction_date.Text = dt_data.Rows[0]["FEES_DATE"].ToString();                    
                }
                else
                {
                    lbl_paid.Text = "NO";
                    lbl_paid.ForeColor = System.Drawing.Color.Red;

                    txt_transaction_id.Text = "";
                    txt_transaction_date.Text = "";
                }
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('This Registration Id is Not Exist')", true);
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('" + ee.Message + "')", true);
        }
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            if (lbl_course.Text != "-" && lbl_name.Text != "-")
            {

                
                string orderStatus = "SUCCESS";
                string studentName = lbl_name.Text;
                string trackingId = txt_transaction_id.Text.ToString();
                string orderId = trackingId;
                string bankRefNo = trackingId;
                string courseName = lbl_course.Text;
                string registrationType = lbl_registrationtype.Text;
                string registrationId = txt_registration.Text.Trim();
                int actualAmount = Convert.ToInt32(lbl_fees.Text); 
                int courseId = Convert.ToInt32(lbl_courseid.Text); 
                int semester = Convert.ToInt32(lbl_part.Text);
                string formattedTransDate = txt_transaction_date.Text;

                using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        // Call your update method inside the transaction
                        admissionHelper.UpdatePVTAdmissionPaymentStatus(
                        conn,
                        transaction,
                        registrationId,
                        trackingId,
                        Convert.ToInt32(actualAmount),
                        formattedTransDate,
                        registrationType,
                        Convert.ToInt32(courseId),
                        Convert.ToInt32(semester),
                        orderId,
                        bankRefNo,
                        orderStatus);

                        // Commit transaction
                        transaction.Commit();

                        GetAdmissionNumber(Convert.ToInt32(registrationId));

                        if ((courseName == "B.A." || courseName == "B.Sc." || courseName == "B.Com.") && semester== 1)
                        {
                            string link = "";
                            if (courseName == "B.A.")
                            {
                                link = "HQH4gR121BNLKbcI6fHqDr";
                            }
                            else if (courseName == "B.Sc.")
                            {
                                link = "Fbu623yQqmj0Tnf0gs9clC";
                            }
                            else if (courseName == "B.Com.")
                            {
                                link = "FzIeYAGpNi07MeKv2vKECG";
                            }

                            string message = "Congrats! " + studentName + "! Admission successful. Admission No: " + admissionNumber + ". Click on link https://chat.whatsapp.com/" + link + " to join college WhatsApp group. IGGCVC";
                            msgg.Send(message, lbl_mobile1.Text, "1707178340104798516");
                        }

                    }
                    catch (Exception ex)
                    {
                        // Rollback on error
                        transaction.Rollback();
                        //lblErr.Visible = true;
                        //lblErr.Text = ex.Message;
                        throw; // Or handle/log the exception
                    }
                }

                ClearMyPage();
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Please Enter Registration Number and Click on Check Button')", true);
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('" + ee.Message + "')", true);
        }
    }

    private void GetAdmissionNumber(int registrationId)
    {
        string connectionString = Connection.My_Connection();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT ADMISSION_NUMBER FROM PVT_ADMISSION WHERE REGISTRATION_ID = @RegistrationId";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@RegistrationId", registrationId);

                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    AdmissionNumber = result.ToString();
                    string admissionNumber = result.ToString();
                }
            }
        }

    }

    protected void btn_check_Click(object sender, EventArgs e)
    {
        GetDetails();
    }
}