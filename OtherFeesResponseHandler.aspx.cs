using System;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Globalization;
using CCA.Util;
public partial class OtherFeesResponseHandler : System.Web.UI.Page
{
    AdmissionHelper admissionHelper = new AdmissionHelper();
    public string registrationType = "";
    public string admissionNumber = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Form["encResp"] == null) Response.Redirect("index.aspx");
        string workingKey = Connection.workingKey(); //put in the 32bit alpha numeric key in the quotes provided here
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
        string transDateRaw = Params["trans_date"]; // format: dd/MM/yyyy or dd/MM/yyyy hh:mm:ss

        // ✅ Parse merchant_param5 (e.g., TEST|MALE|GEN|5|3|1307|PG)
        string motherName = "", gender = "", category = "", courseId = "", semester = "", actualAmount = "", transactionId = "", otherFeesDetailId = "";
        if (!string.IsNullOrEmpty(merchantParam5))
        {
            string[] parts = merchantParam5.Split('|');
            if (parts.Length >= 5)
            {
                motherName = parts[0];
                gender = parts[1];
                category = parts[2];
                courseId = parts[3];
                semester = parts[4]; 
                actualAmount = parts[5];
                registrationType = parts[6];
                transactionId = parts[7];
                otherFeesDetailId = parts[8];
            }
        }

        var dtFeesTypeDetails = admissionHelper.GetOtherFeesTypeDetails(Convert.ToInt32(otherFeesDetailId));
        lblFeesType.Text = dtFeesTypeDetails.Rows[0]["FEES_TYPE_FULL_NAME"].ToString();
        string feesTypeId = dtFeesTypeDetails.Rows[0]["FEES_TYPE_ID"].ToString();

        // ✅ Convert trans_date to dd-MM-yyyy
        string formattedTransDate = DateTime.Now.ToString("dd-MM-yyyy");
          
        if (orderStatus.ToUpper() == "SUCCESS")
        {
            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    //if its partial payment then need to update AdmissionSemester table
                    if (feesTypeId == "1")
                    {
                        admissionHelper.UpdateAdmissionSemesterBalance(conn, transaction, registrationId, semester, Convert.ToInt32(actualAmount), formattedTransDate);
                    }

                    //Update OTHER_FEES_DETAILS after successful transaction
                    admissionHelper.UpdateOtherFeesDetails(conn, transaction, Convert.ToInt32(otherFeesDetailId), transactionId, orderId, bankRefNo, trackingId, formattedTransDate);

                    //Update OTHER_FEES_TRANSACTION for transaction details
                    admissionHelper.UpdateOtherFeesTransaction(conn, transaction, Convert.ToInt32(otherFeesDetailId), transactionId, bankRefNo, trackingId, formattedTransDate);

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
                    lbltranscationdate.Text = formattedTransDate;
                    lbltransactionid.Text = orderId;
                    dv_feespaid.Visible = true;
                    dv_failed.Visible = false;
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
            dv_failed.Visible = true;
            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 3. Update OTHER_FEES_TRANSACTION table ON FAILURE
                    string str_update_transaction = @"
                                UPDATE OTHER_FEES_TRANSACTION 
                                SET 
                                    TRANSACTION_CHECK = 1,
                                    TRANSACTION_STATUS = @TRANSACTION_STATUS,
                                    TRANSACTION_END = @TRANSACTION_END,
                                    TRANSACTION_IN_PROCESS = 1,
                                    BANK_REFERENCE = @BANK_REFERENCE,
                                    TRACKING_ID = @TRACKING_ID
                                WHERE FEES_DETAILS_ID = @FEES_DETAILS_ID 
                                  AND TRANSACTIONID = @TRANSACTIONID";

                    using (SqlCommand cmd3 = new SqlCommand(str_update_transaction, conn, transaction))
                    {
                        cmd3.Parameters.AddWithValue("@TRANSACTION_STATUS", orderStatus.ToUpper());
                        cmd3.Parameters.AddWithValue("@TRANSACTION_END",
                            DateTime.ParseExact(formattedTransDate, "dd-MM-yyyy", CultureInfo.InvariantCulture));

                        cmd3.Parameters.AddWithValue("@BANK_REFERENCE", bankRefNo ?? "");
                        cmd3.Parameters.AddWithValue("@TRACKING_ID", trackingId ?? "");

                        cmd3.Parameters.AddWithValue("@FEES_DETAILS_ID", otherFeesDetailId); // MUST MATCH QUERY
                        cmd3.Parameters.AddWithValue("@TRANSACTIONID", transactionId);   // MUST MATCH QUERY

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
    }
}
