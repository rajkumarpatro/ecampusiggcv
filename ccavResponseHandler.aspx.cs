using CCA.Util;
using System;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Globalization; 

public partial class ccavResponseHandler : System.Web.UI.Page
{
    AdmissionHelper admissionHelper = new AdmissionHelper();
    SendMsg msg = new SendMsg();
    public string registrationType = "";
    public string admissionNumber = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) 
        {
             
        }
        if (Request.Form["encResp"] == null) Response.Redirect("index.aspx");
        string workingKey = Connection.workingKey(); 
        CCACrypto ccaCrypto = new CCACrypto();
        string encResponse = ccaCrypto.Decrypt(Request.Form["encResp"], workingKey);
        NameValueCollection Params = new NameValueCollection();
        string[] segments = encResponse.Split('&');
        foreach (string seg in segments)
        {
            string[] parts = seg.Split('=');
            if (parts.Length > 0)
            {
                string Key = parts[0].Trim();
                string Value = parts[1].Trim();
                Params.Add(Key, Value);
            }
        }

        //for (int i = 0; i < Params.Count; i++)
        //{
        //    Response.Write(Params.Keys[i] + " = " + Params[i] + "<br>");
        //}

        // ✅ Extract specific fields
        string studentName = Params["billing_name"];
        string orderId = Params["order_id"];  
        string trackingId = Params["tracking_id"];
        string bankRefNo = Params["bank_ref_no"];
        string orderStatus = Params["order_status"];
        string amount = Params["amount"];
        string billingTel = Params["billing_tel"];
        string billingEmail = Params["billing_email"];
        string registrationId = Params["merchant_param1"];
        string courseName = Params["merchant_param2"];
        string fatherName = Params["merchant_param4"];
        string abcId = Params["merchant_param3"];
        string merchantParam5 = Params["merchant_param5"];
        string transDateRaw = Params["trans_date"]; 

        // ✅ Parse merchant_param5 (e.g., TEST|MALE|GEN|5|3|1307|PG)
        string motherName = "", gender = "", category = "", courseId = "", semester = "", actualAmount="", combination = "", combinationSubject = "" ;
        if (!string.IsNullOrEmpty(merchantParam5))
        {
            string[] parts = merchantParam5.Split('|');
            if (parts.Length >= 9)
            {
                motherName = parts[0];
                gender = parts[1];
                category = parts[2];
                courseId = parts[3];
                semester = parts[4];
                actualAmount = parts[5];
                registrationType = parts[6];
                combination = parts[7];
                combinationSubject = parts[8];
            }
        }

        // ✅ Convert trans_date to dd-MM-yyyy
        string formattedTransDate = DateTime.Now.ToString("dd-MM-yyyy");
        if (!string.IsNullOrEmpty(transDateRaw))
        {
            DateTime dt;
            if (DateTime.TryParseExact(transDateRaw, "dd/MM/yyyy HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out dt) ||
                DateTime.TryParseExact(transDateRaw, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out dt))
            {
                formattedTransDate = dt.ToString("dd-MM-yyyy");
            }
        }

        if (orderStatus.ToUpper() == "SUCCESS")
        {
            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {   
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // Call your update method inside the transaction
                    admissionHelper.UpdateAdmissionPaymentStatus(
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

                    lbl_id.Text = registrationId;
                    studentName1.Text = studentName;
                    fathername1.Text = fatherName;
                    lblgender1.Text = gender;
                    lblCategory1.Text = category;
                    coursename1.Text = courseName;
                    lbl_mobile1.Text = billingTel;
                    lblpaidamt.Text = actualAmount;
                    lblCombination1.Text = combination;
                    lblCombinationSubject1.Text = combinationSubject; 
                    lbltranscationdate.Text = formattedTransDate; 
                    lbl_trackingId.Text = trackingId;  
                    lbltransactionid.Text = orderId; 
                    string transactionsID = GetTransactionIDByOrderId(orderId); 
                    lbl_TxsnId.Text = transactionsID;

                    dv_feespaid.Visible = true;
                    dv_print_reciept.Visible = true;
                    dv_failed.Visible = false;
                    dv_failed_print.Visible = false;

                    GetAdmissionNumber(Convert.ToInt32(registrationId));

                    if ((courseId == "1" || courseId == "2" || courseId == "3") && semester == "1")
                    {
                        string link = "";
                        if (courseId == "1") // for BA
                        {
                            link = "CMCFlkaNA8CI8NEYV9aSjd";
                        }
                        else if (courseId == "2") //for B.Sc.
                        {
                            link = "BWHgSk4P6Ch0ygsd3FrFem";
                        }
                        else if (courseId == "3") // for B.Com
                        {
                            link = "J7oKSWAHqhEKOjObGP6pwU";
                        }

                        string message = @"Congrats! " + studentName + "! Admission successful. Admission No: " + lblAdmissionNumber.Text + ". Click on link https://chat.whatsapp.com/" + link + " to join college whatsapp group. IGGCVC";
                        msg.Send(message, lbl_mobile1.Text, "1707178340104798516");
                    }
                    else
                    {
                        string message = @"Congrats! " + studentName + "! Admission successful. Admission No: " + lblAdmissionNumber.Text ;
                        msg.Send(message, lbl_mobile1.Text, "1707178340104798516");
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
        }
        else
        {
            dv_feespaid.Visible = false;
            dv_print_reciept.Visible = false;
            dv_failed.Visible = true;
            dv_failed_print.Visible = true;
            // Failed Receipt Data
            studentName2.Text = studentName;
            lblFailedRegNo.Text = registrationId;
            lblOrderId.Text = orderId;
            lblFailedTrackingId.Text = trackingId;
            lblOrderStatus.Text = orderStatus;
            lblFailedAmount.Text = actualAmount;
            lblFailedCourse.Text = courseName;
            lblFailedMobile.Text = billingTel;

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    string str_update_transaction = @"
            UPDATE ADMISSION_TRANSACTION
            SET TRANSACTION_CHECK = 1,
                TRANSACTION_STATUS = @Status,
                TRANSACTION_END = GETDATE(),
                TRANSACTION_IN_PROCESS = 1,
                TRACKING_ID = @TrackId,
                BANK_REFERENCE = @BankRefNo
            WHERE REGISTRATION_ID = @RegId
            AND ORDER_ID = @OrderId";

                    using (SqlCommand cmd3 = new SqlCommand(str_update_transaction, conn, transaction))
                    {
                        cmd3.Parameters.AddWithValue("@Status", orderStatus.ToUpper());
                        cmd3.Parameters.AddWithValue("@TrackId", trackingId);
                        cmd3.Parameters.AddWithValue("@BankRefNo", bankRefNo);
                        cmd3.Parameters.AddWithValue("@RegId", registrationId);
                        cmd3.Parameters.AddWithValue("@OrderId", orderId);

                        cmd3.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }


    private string GetTransactionIDByOrderId(string orderId)
    {
        string tid = "";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            string query = @"SELECT TOP 1 TRANSACTIONID
                         FROM ADMISSION_TRANSACTION
                         WHERE ORDER_ID = @ORDER_ID";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ORDER_ID", orderId);

            con.Open();

            object obj = cmd.ExecuteScalar();

            if (obj != null && obj != DBNull.Value)
            {
                tid = obj.ToString();
            }
        }

        return tid;
    }
    private void GetAdmissionNumber(int registrationId)
    {
        string connectionString = Connection.My_Connection();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT ADMISSION_NUMBER FROM ADMISSION WHERE REGISTRATION_ID = @RegistrationId";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@RegistrationId", registrationId);

                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    lblAdmissionNumber.Text = result.ToString();
                    admissionNumber = result.ToString();
                }
            }
        }

    }

}
