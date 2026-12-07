using CCA.Util;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI;
public partial class TrackPrivateAdmissionPendingTransaction : System.Web.UI.Page
{
    AdmissionHelper admissionHelper = new AdmissionHelper();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            UpdateAdmissionData();
            GetPendingTransactions();

        }
    }


    public void UpdateAdmissionData()
    {
        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            con.Open();

            using (SqlTransaction transaction = con.BeginTransaction())
            {
                try
                {
                    // Query 1
                    string query1 = @"
                    UPDATE PVT_ADMISSION
                    SET ADMISSION_NUMBER = NULL
                    WHERE ADMISSION_NUMBER LIKE '%nbsp%'";

                    using (SqlCommand cmd1 = new SqlCommand(query1, con, transaction))
                    {
                        cmd1.ExecuteNonQuery();
                    }

                    // Query 2
                    string query2 = @"
                    UPDATE A
                    SET
                        A.FEES_PAID = S.FEES_PAID,
                        A.PAID_AMT  = S.PAID_AMT,
                        A.FEES_DATE = S.FEES_DATE
                    FROM PVT_ADMISSION A
                    INNER JOIN PVT_ADMISSION_SEMESTER S
                        ON A.REGISTRATION_ID = S.REGISTRATION_ID
                        AND A.SEMESTER = S.SEMESTER
                        AND A.COURSE_ID = S.COURSE_ID
                    WHERE S.FEES_PAID = 'YES'
                      AND A.FEES_PAID IS NULL";

                    using (SqlCommand cmd2 = new SqlCommand(query2, con, transaction))
                    {
                        cmd2.ExecuteNonQuery();
                    }

                    // Both queries successful
                    transaction.Commit();
                }
                catch
                {
                    // If any query fails, rollback both
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }


    private void GetPendingTransactions()
    {
        StringBuilder statusLog = new StringBuilder();
        DataTable dtResult = new DataTable();


        try
        {
            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            using (SqlCommand cmd = new SqlCommand("SP_PVT_PENDING_TRANSACTION", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    conn.Open();
                    da.Fill(dtResult);

                    foreach (DataRow dr in dtResult.Rows)
                    {
                        string orderNumber = dr["ORDER_ID"].ToString();

                        try
                        {
                            DataTable transactionDetails = GetAdmissionTransactionDetails(orderNumber);

                            if (transactionDetails.Rows.Count > 0)
                            {
                                PaymentEnquiry(orderNumber, transactionDetails, statusLog);
                            }
                            else
                            {
                                statusLog.AppendLine("Order : " + orderNumber + " --> NOT FOUND<br/>");
                            }
                        }
                        catch (Exception ex)
                        {
                            statusLog.AppendLine("Order : " + orderNumber + " --> ERROR : "+ ex.Message +"<br/>");

                            // Log the exception
                            // Log.Error(ex);
                        }
                    }
                }
            }

            lblmsg.Text = statusLog.ToString();
        }
        catch (Exception ex)
        {
            lblmsg.Text = ex.Message;
        }
    }


    private void PaymentEnquiry(string orderNumber, DataTable transactionDetails, StringBuilder statusLog)
    {
        string registrationId = "";
        int amt = 0;
        string paymentDate = "";
        int courseId = 0;
        int semester = 0;
        string registrationType = "";
        string bankResponse = "";
        string referenceNo = "";
        string orderStatus = "";

        try
        {
            DataRow row = transactionDetails.Rows[0];

            registrationId = row["REGISTRATION_ID"].ToString();
            amt = Convert.ToInt32(row["AMT"]);
            paymentDate = row["TRANSACTION_ATTEMPT"].ToString();
            courseId = Convert.ToInt32(row["COURSE_ID"]);
            semester = Convert.ToInt32(row["SEMESTER"]);
            registrationType = row["REGISTRATION_TYPE"].ToString();

            string accessCode = Connection.accessCode();
            string workingKey = Connection.workingKey();

            string orderStatusQueryJson = "{ \"order_no\":\"" + orderNumber + "\" }";
            string queryUrl = "https://api.ccavenue.com/apis/servlet/DoWebTrans";

            CCACrypto ccaCrypto = new CCACrypto();
            string encJson = ccaCrypto.Encrypt(orderStatusQueryJson, workingKey);

            string authQueryUrlParam = "enc_request=" + encJson +
                                       "&access_code=" + accessCode +
                                       "&command=orderStatusTracker&request_type=JSON&response_type=JSON";

            string message = postPaymentRequestToGateway(queryUrl, authQueryUrlParam);

            NameValueCollection param = getResponseMap(message);

            string status = "";
            string encResJson = "";

            if (param != null && param.Count == 2)
            {
                for (int i = 0; i < param.Count; i++)
                {
                    if ("status".Equals(param.Keys[i]))
                        status = param[i];

                    if ("enc_response".Equals(param.Keys[i]))
                        encResJson = param[i];
                }

                if (status == "0")
                {
                    string ResJson = ccaCrypto.Decrypt(encResJson, workingKey);

                    JavaScriptSerializer js = new JavaScriptSerializer();
                    var resultDict = js.Deserialize<Dictionary<string, object>>(ResJson);

                    if (resultDict.ContainsKey("Order_Status_Result"))
                    {
                        var innerDict = resultDict["Order_Status_Result"] as Dictionary<string, object>;

                        if (innerDict != null)
                        {
                            orderStatus = innerDict.ContainsKey("order_status") ? innerDict["order_status"].ToString() : "";
                            referenceNo = innerDict.ContainsKey("reference_no") ? innerDict["reference_no"].ToString() : "";
                            bankResponse = innerDict.ContainsKey("order_bank_response") ? innerDict["order_bank_response"].ToString() : "";
                            string orderDateTime = innerDict.ContainsKey("order_date_time") ? innerDict["order_date_time"].ToString() : "";

                            statusLog.AppendLine("Order : " + orderNumber +
                                                 " | Status : " + orderStatus +
                                                 " | Bank Response : " + bankResponse +
                                                 " | Date : " + orderDateTime + "<br/>");

                            if (orderStatus.ToUpper() == "SHIPPED")
                            {
                                statusLog.AppendLine("Order : " + orderNumber + " --> SUCCESS<br/>");

                                SuccessfullTransaction(
                                    registrationId,
                                    referenceNo,
                                    registrationType,
                                    courseId,
                                    semester,
                                    orderNumber,
                                    referenceNo,
                                    bankResponse,
                                    amt,
                                    paymentDate);
                            }
                            else if (orderStatus.ToUpper() == "FAILURE" ||
                             orderStatus.ToUpper() == "FAILED" ||
                             orderStatus.ToUpper() == "UNSUCCESSFUL" ||
                             orderStatus.ToUpper() == "ABORTED" ||
                             orderStatus.ToUpper() == "CANCELLED" ||
                             orderStatus.ToUpper() == "TIMEOUT")
                            {
                                statusLog.AppendLine("Order : " + orderNumber + " --> FAILED<br/>");

                                FailedTransaction(orderNumber, orderStatus, referenceNo, registrationId);
                            }
                            else
                            {
                                statusLog.AppendLine("Order : " + orderNumber +
                                                     " --> OTHER STATUS : " +
                                                     orderStatus + "<br/>");
                            }
                        }
                        else
                        {
                            statusLog.AppendLine("Order : " + orderNumber + " --> Order_Status_Result is NULL<br/>");
                        }
                    }
                    else
                    {
                        statusLog.AppendLine("Order : " + orderNumber + " --> Order_Status_Result not found in response<br/>");
                    }
                }
                else if (status == "1")
                {
                    statusLog.AppendLine("Order : " + orderNumber + " --> API FAILURE<br/>");

                    FailedTransaction(orderNumber, "FAILURE", "0", registrationId);
                }
                else
                {
                    statusLog.AppendLine("Order : " + orderNumber +
                                         " --> Unknown API Status : " + status + "<br/>");
                }
            }
            else
            {
                statusLog.AppendLine("Order : " + orderNumber +
                                     " --> Invalid response received from CCAvenue<br/>");
            }
        }
        catch (Exception ex)
        {
            statusLog.AppendLine(
                "Order : " + orderNumber +
                " --> Exception : " + ex.ToString() +
                "<br/>");

            statusLog.AppendLine(
                "Payment Parameters --> " +
                "RegistrationId: " + registrationId +
                " | ReferenceNo: " + (string.IsNullOrEmpty(registrationId) ? "" : referenceNo) +
                " | RegistrationType: " + registrationType +
                " | CourseId: " + courseId +
                " | Semester: " + semester +
                " | OrderNumber: " + orderNumber +
                " | Amount: " + amt +
                " | PaymentDate: " + paymentDate +
                " | BankResponse: " + bankResponse +
                "<br/>");
        }
    }
    private string postPaymentRequestToGateway(string queryUrl, string urlParam)
    {
        string message = "";
        try
        {
            // Force TLS 1.2 (required by most modern HTTPS endpoints)
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            WebRequest request = WebRequest.Create(queryUrl);
            HttpWebRequest httpRequest = (HttpWebRequest)request;

            httpRequest.Method = "POST";
            httpRequest.ContentType = "application/x-www-form-urlencoded";
            httpRequest.UserAgent = "Mozilla/5.0";

            using (var streamWriter = new StreamWriter(httpRequest.GetRequestStream()))
            {
                streamWriter.Write(urlParam);
                streamWriter.Flush();
            }

            using (var response = (HttpWebResponse)httpRequest.GetResponse())
            using (var stream = response.GetResponseStream())
            using (var reader = new StreamReader(stream))
            {
                message = reader.ReadToEnd();
            }
        }
        catch (Exception ex)
        {
            lblmsg.Text = "Error: " + ex.Message;
            Console.WriteLine("Exception occurred: " + ex);
        }

        return message;
    }



    private NameValueCollection getResponseMap(String message)
    {
        NameValueCollection Params = new NameValueCollection();
        if (message != null && !"".Equals(message))
        {
            string[] segments = message.Split('&');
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
        }
        return Params;
    }


    private void SuccessfullTransaction(string registrationId, string trackingId,
        string registrationType, int courseId, int semester, string orderId, string bankRefNo, string orderStatus,
        int actualAmount, string formattedTransDate)
    {
        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        {
            conn.Open();
            SqlTransaction transaction = conn.BeginTransaction();

            try
            {
                // Call your update method inside the transaction
                admissionHelper.UpdateAdmissionPaymentStatus(
                    conn, transaction, registrationId, trackingId, actualAmount, formattedTransDate,
                    registrationType, courseId, semester, orderId, bankRefNo, orderStatus);

                // Commit transaction
                transaction.Commit();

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



    private void FailedTransaction(string orderNumber, string orderStatus, string bankRefNo, string registrationId)
    {
        string formattedTransDate = DateTime.Now.ToString("dd-MM-yyyy");
        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        {
            conn.Open();
            SqlTransaction transaction = conn.BeginTransaction();

            try
            {
                // 3. Update ADMISSION_TRANSACTION table
                string str_update_transaction = @"UPDATE PVT_ADMISSION_TRANSACTION 
                                      SET TRANSACTION_CHECK = 1, 
                                          TRANSACTION_STATUS = @TRANSACTION_STATUS, 
                                          TRANSACTION_END = @Now, 
                                          TRANSACTION_IN_PROCESS = 1,
                                          BANK_REFERENCE = @BANK_REFERENCE,
                                          TRACKING_ID = @TrackId
                                      WHERE REGISTRATION_ID = @RegId AND ORDER_ID = @ORDER_ID";

                using (SqlCommand cmd3 = new SqlCommand(str_update_transaction, conn, transaction))
                {
                    cmd3.Parameters.AddWithValue("@TRANSACTION_STATUS", orderStatus.ToUpper());
                    cmd3.Parameters.AddWithValue("@Now", DateTime.ParseExact(formattedTransDate, "dd-MM-yyyy", CultureInfo.InvariantCulture));
                    cmd3.Parameters.AddWithValue("@BANK_REFERENCE", bankRefNo);
                    cmd3.Parameters.AddWithValue("@TrackId", "0");
                    cmd3.Parameters.AddWithValue("@RegId", registrationId);
                    cmd3.Parameters.AddWithValue("@ORDER_ID", orderNumber);
                    cmd3.ExecuteNonQuery();
                }

                // Commit transaction
                transaction.Commit();

                //Response.Redirect("AdmissionVerifiedStudent.aspx?rid=" + uiHelper.encrypt(lblreg.Text));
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

    private DataTable GetAdmissionTransactionDetails(string orderId)
    {
        DataTable dtResult = new DataTable();

        string connectionString = Connection.My_Connection(); // Replace with your actual connection string method

        string query = @"
            SELECT TOP 1
                ADT.REGISTRATION_ID, 
                ADT.AMT, 
                CONVERT(VARCHAR(10), ADT.TRANSACTION_ATTEMPT, 105) AS TRANSACTION_ATTEMPT, 
                ADS.COURSE_ID, 
                ADS.SEMESTER, 
                A.REGISTRATION_TYPE
            FROM dbo.PVT_ADMISSION_TRANSACTION AS ADT
            INNER JOIN dbo.PVT_ADMISSION_SEMESTER AS ADS 
                ON ADT.REGISTRATION_ID = ADS.REGISTRATION_ID
            INNER JOIN dbo.PVT_ADMISSION AS A 
                ON ADS.REGISTRATION_ID = A.REGISTRATION_ID 
                AND ADS.COURSE_ID = A.COURSE_ID 
                AND ADT.REGISTRATION_ID = A.REGISTRATION_ID
            WHERE ADS.FEES_PAID IS NULL 
                AND ADT.ORDER_ID = @OrderId ORDER BY SEMESTER DESC";

        using (SqlConnection conn = new SqlConnection(connectionString))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@OrderId", orderId);

            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dtResult);
            }
        }

        return dtResult;
    }
}