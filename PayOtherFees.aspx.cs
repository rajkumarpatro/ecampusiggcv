using CCA.Util;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
public partial class PayOtherFees : System.Web.UI.Page
{
    CCACrypto ccaCrypto = new CCACrypto();
    UIHelper uiHelper = new UIHelper(); 
    SqlParameter[] sp = null; 
    AdmissionHelper admissionHelper = new AdmissionHelper();

    public int registrationId = 0;
    public int courseId = 0;
    public int semesterId = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["fdid"] == null)
                Response.Redirect("dashboard.aspx");
            if (Session["student"] != null)
            {
                DataTable dtStudent = Session["student"] as DataTable;
                registrationId = Convert.ToInt32(dtStudent.Rows[0]["REGISTRATION_ID"]);
                courseId = Convert.ToInt32(dtStudent.Rows[0]["COURSE_ID"]);
                semesterId = Convert.ToInt32(dtStudent.Rows[0]["SEMESTER"]);

                lblCourseId.Text = courseId.ToString();
                lblSemester.Text = semesterId.ToString();
                lblRegistrationType.Text = dtStudent.Rows[0]["REGISTRATION_TYPE"].ToString();
                lbl_id.Text = dtStudent.Rows[0]["REGISTRATION_ID"].ToString();

                LoadBasicDetails(lbl_id.Text);
                lblOtherFeesDetailId.Text = uiHelper.Decrypt(Request.QueryString["fdid"].ToString());
                LoadOtherFeesDetails();
            }
            else
            {
                Response.Redirect("StudentLogin.aspx");
            }
        }
    }

    //private void LoadOtherFeesDetails()
    //{
    //    var dtDetails = GetOtherFeesDetails(Convert.ToInt32(lblOtherFeesDetailId.Text));
    //    if(dtDetails.Rows.Count > 0)
    //    {
    //        lblFeesType.Text = dtDetails.Rows[0]["FEES_TYPE_FULL_NAME"].ToString();
    //        lblFeesTypeId.Text = dtDetails.Rows[0]["FEES_TYPE_ID"].ToString();
    //        lblAmt.Text = dtDetails.Rows[0]["AMT"].ToString();
    //    }
    //}
    private void LoadOtherFeesDetails()
    {
        try
        {
            int feesDetailsId = Convert.ToInt32(lblOtherFeesDetailId.Text);

            DataTable dtDetails = GetOtherFeesDetails(feesDetailsId);

            if (dtDetails != null && dtDetails.Rows.Count > 0)
            {
                DataRow row = dtDetails.Rows[0];

                lblFeesType.Text = row["FEES_TYPE_FULL_NAME"].ToString();
                lblFeesTypeId.Text = row["FEES_TYPE_ID"].ToString(); 

                lblAmt.Text = row["AMT"] != DBNull.Value ? row["AMT"].ToString() : "0";
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "",
                "alert('Error loading fees details: " + ex.Message + "')", true);
        }
    }

    private DataTable GetOtherFeesDetails(int feesDetailsId)
    {
        DataTable dt = new DataTable();

        try
        {
            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(@"
                SELECT OFD.AMT, OFD.FEES_TYPE_ID, OFT.FEES_TYPE_FULL_NAME
                FROM OTHER_FEES_DETAILS OFD
                INNER JOIN OTHER_FEES_TYPE OFT 
                    ON OFD.FEES_TYPE_ID = OFT.FEES_TYPE_ID
                WHERE OFD.FEES_DETAILS_ID = @FEES_DETAILS_ID", con))
                {
                    cmd.Parameters.AddWithValue("@FEES_DETAILS_ID", feesDetailsId);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
        }
        catch (Exception)
        {
            throw;  // Optional: add logging
        }

        return dt;
    }
     
    protected void LoadBasicDetails(string rid)
    {
        try
        {

            SqlParameter[] sp = new SqlParameter[1];

            sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(rid);

            DataTable dt_details = new DataTable();

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand("SP_ADMISSION_DETAILS_BY_REGISTRATION_ID", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (sp != null && sp.Length > 0)
                    {
                        cmd.Parameters.AddRange(sp);
                    }

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt_details);
                    }
                }
            }
            int registrationId = Convert.ToInt32(dt_details.Rows[0]["REGISTRATION_ID"].ToString());
            int sem = Convert.ToInt32(dt_details.Rows[0]["SEMESTER"].ToString());

            lblAbcId.Text = dt_details.Rows[0]["ABC_ID"].ToString();
            lblExamCourse.Text = dt_details.Rows[0]["CourseName"].ToString();

            lblStudentName.Text = dt_details.Rows[0]["STUDENT_NAME"].ToString();
            lblFatherName.Text = dt_details.Rows[0]["FATHERNAME"].ToString();
            lblAdmissionNumber.Text = dt_details.Rows[0]["ADMISSION_NUMBER"].ToString();

            lblMotherName.Text = dt_details.Rows[0]["MOTHERNAME"].ToString();
            lblGender.Text = dt_details.Rows[0]["GENDER"].ToString();
            lblDOB.Text = dt_details.Rows[0]["DOB"].ToString();

            lblCategory.Text = dt_details.Rows[0]["CATEGORY"].ToString();
            lblEmail.Text = dt_details.Rows[0]["E_MAIL"].ToString();
            lblMobileNumber.Text = dt_details.Rows[0]["MOBILENO"].ToString();

            lblAddress.Text = dt_details.Rows[0]["ADDRESS"].ToString();
            lblPin.Text = dt_details.Rows[0]["PINCODE"].ToString();
            lblDistrict.Text = dt_details.Rows[0]["DIST_NAME"].ToString();
            lblAadharNumber.Text = dt_details.Rows[0]["ADHARNUMBER"].ToString();

        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error on Load " + ee.Message + "')", true);
        }
    }
    protected void btn_payfees_Click(object sender, EventArgs e)
    {
        string transctionId = DateTime.Now.Ticks.ToString(); // Generate TID based on timestamp
        string orderId = lbl_id.Text + DateTime.Now.ToString("ddMMhhmmssfff");
        string redirectUrl = Request.Url.Scheme + "://" + Request.Url.Authority + "/OtherFeesResponseHandler.aspx";

        string ccaRequest = "";

        ccaRequest += "tid=" + transctionId + "&";
        ccaRequest += "merchant_id=" + Connection.merchantId() + "&";
        ccaRequest += "order_id=" + orderId + "&";
        ccaRequest += "amount=" + Convert.ToDecimal(lblAmt.Text).ToString("F2") + "&";
        ccaRequest += "currency=INR&";
        ccaRequest += "redirect_url=" + redirectUrl + "&";
        ccaRequest += "cancel_url=" + redirectUrl + "&";
        ccaRequest += "billing_name=" + lblStudentName.Text + "&";
        ccaRequest += "billing_address=" + lblAddress.Text + "&";
        ccaRequest += "billing_city=" + lblDistrict.Text + "&";
        ccaRequest += "billing_state=Chhattisgarh&";
        ccaRequest += "billing_zip=" + lblPin.Text + "&";
        ccaRequest += "billing_country=India&";
        ccaRequest += "billing_tel=" + lblMobileNumber.Text + "&";
        ccaRequest += "billing_email=" + lblEmail.Text + "&";
        //optional paramters
        ccaRequest += "delivery_name=&";
        ccaRequest += "delivery_address=&";
        ccaRequest += "delivery_city=&";
        ccaRequest += "delivery_state=&";
        ccaRequest += "delivery_zip=&";
        ccaRequest += "delivery_country=&";
        ccaRequest += "delivery_tel=&";
        ccaRequest += "merchant_param1=&";
        ccaRequest += "merchant_param2=&";
        ccaRequest += "merchant_param3=&";
        ccaRequest += "merchant_param4=&";
        ccaRequest += "merchant_param5=&";

        ccaRequest += "merchant_param1=" + lbl_id.Text + "&";
        ccaRequest += "merchant_param2=" + lblExamCourse.Text + " Semester " + lblSemester.Text + "" + "&";
        ccaRequest += "merchant_param3=" + lblAbcId.Text + "&";
        ccaRequest += "merchant_param4=" + lblFatherName.Text + "&";
        ccaRequest += "merchant_param5=" + lblMotherName.Text + "|" + lblGender.Text + "|" + lblCategory.Text + "|" + lblCourseId.Text + "|" + lblSemester.Text + "|" + lblAmt.Text + "|" + lblRegistrationType.Text + "|" + transctionId + "|" + lblOtherFeesDetailId.Text + "&";
        ccaRequest += "promo_code=&";
        ccaRequest += "customer_identifier=" + lbl_id.Text + "&";
        ccaRequest += "language=EN";

        string encRequest = ccaCrypto.Encrypt(ccaRequest.ToString(), Connection.workingKey());

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            string query = @"
        INSERT INTO OTHER_FEES_TRANSACTION 
        (FEES_DETAILS_ID, TRANSACTIONID, REGISTRATION_ID, AMT, 
         TRANSACTION_CHECK, TRANSACTION_ATTEMPT, TRANSACTION_IN_PROCESS, ORDER_ID)
        VALUES 
        (@FEES_DETAILS_ID, @TRANSACTIONID, @REGISTRATION_ID, @AMT, 
         0, GETDATE(), 0, @ORDER_ID)";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@FEES_DETAILS_ID", Convert.ToInt32(lblOtherFeesDetailId.Text));
                cmd.Parameters.AddWithValue("@TRANSACTIONID", transctionId);
                cmd.Parameters.AddWithValue("@REGISTRATION_ID", Convert.ToInt32(lbl_id.Text));
                cmd.Parameters.AddWithValue("@AMT", Convert.ToDecimal(lblAmt.Text));
                cmd.Parameters.AddWithValue("@ORDER_ID", orderId);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        string actionUrl = Connection.actionUrl();

        string html = "<html>" +
            "<head><title>Redirecting to CCAvenue...</title></head>" +
            "<body onload='document.forms[\"ccavenue\"].submit();'>" +
            "<form name='ccavenue' method='post' action='" + actionUrl + "'>" +
            "<input type='hidden' name='encRequest' value='" + encRequest + "' />" +
            "<input type='hidden' name='access_code' value='" + Connection.accessCode() + "' />" +
            "<noscript><input type='submit' value='Click to proceed' /></noscript>" +
            "</form>" +
            "</body>" +
            "</html>";

        Response.Clear();
        Response.ContentType = "text/html";
        Response.Write(html);
        Response.End();
    }
}
