using System;
using System.Data;
using System.Data.SqlClient;

public partial class OtherFeesReceipt : System.Web.UI.Page
{
    // VARIABLES TO BE USED IN <%= %>
    public string ReceiptHtml = "";
    public string studentName = "";
    public string fatherName = "";
    public string gender = "";
    public string category = "";
    public string courseName = "";
    public string mobileNo = "";
    public string registrationId = "";

    public string feesType = "";
    public string extraNote = "";
    public string transDate = "";
    public string amountPaid = "";
    public string transactionId = "";
    public string orderId = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["fdid"] == null)
            {
                Response.Redirect("dashboard.aspx");
                return;
            }

            int feesDetailId = Convert.ToInt32(Request.QueryString["fdid"]);
            hdnFeesDetailId.Value = feesDetailId.ToString();

            if (Session["student"] == null)
                Response.Redirect("StudentLogin.aspx");

            LoadStudentDetails();
            LoadPaymentDetails(feesDetailId);
            BuildReceiptHtml();
        }
    }


    private void LoadStudentDetails()
    {
        DataTable dt = Session["student"] as DataTable;

        registrationId = dt.Rows[0]["REGISTRATION_ID"].ToString();
        studentName = dt.Rows[0]["STUDENT_NAME"].ToString();
        fatherName = dt.Rows[0]["FATHERNAME"].ToString();
        gender = dt.Rows[0]["GENDER"].ToString();
        category = dt.Rows[0]["CATEGORY"].ToString();
        mobileNo = dt.Rows[0]["MOBILENO"].ToString();

        courseName = dt.Rows[0]["CourseName"].ToString() +
                     " Semester " + dt.Rows[0]["SEMESTER"].ToString();
    }


    private void LoadPaymentDetails(int id)
    {
        string query = @"
        SELECT 
            OFD.AMT,
            CONVERT(VARCHAR(10), OFD.TRANSACTION_DATE, 105) AS TRANSACTION_DATE,
            OFD.TRANSACTIONID,
            OFD.ORDER_ID,
            OFD.EXTRA_NOTE,
            OFT.FEES_TYPE_FULL_NAME
        FROM OTHER_FEES_DETAILS OFD
        INNER JOIN OTHER_FEES_TYPE OFT ON OFD.FEES_TYPE_ID = OFT.FEES_TYPE_ID
        WHERE OFD.FEES_DETAILS_ID=@ID AND OFD.TRANSACTION_DATE IS NOT NULL";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@ID", id);
            DataTable dt = new DataTable();

            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                da.Fill(dt);

            feesType = dt.Rows[0]["FEES_TYPE_FULL_NAME"].ToString();
            transDate = dt.Rows[0]["TRANSACTION_DATE"].ToString();
            amountPaid = dt.Rows[0]["AMT"].ToString();
            transactionId = dt.Rows[0]["TRANSACTIONID"].ToString();
            orderId = dt.Rows[0]["ORDER_ID"].ToString();
            extraNote = dt.Rows[0]["EXTRA_NOTE"].ToString();
        }
    }




    private string HtmlEncodeValue(object value)
    {
        return System.Web.HttpUtility.HtmlEncode(
            Convert.ToString(value) ?? string.Empty
        );
    }

    private void BuildReceiptHtml()
    {
        ReceiptHtml = string.Format(@"
<div class='receipt-wrapper'>

    <div class='receipt-college'>
        <div class='receipt-college-name'>
            Indira Gandhi Government College
        </div>
        <div class='receipt-college-location'>
            Vaishali Nagar, Bhilai
        </div>
        <div class='receipt-title'>
            PAYMENT RECEIPT
        </div>
    </div>

    <div class='receipt-fee-type'>
        <strong>Payment For:</strong> {0}
        <div class='receipt-note'>{1}</div>
    </div>

    <table class='receipt-table'>
        <tr>
            <td class='receipt-label'>Registration No.</td>
            <td class='receipt-value'>{2}</td>
            <td class='receipt-label'>Student Name</td>
            <td class='receipt-value'>{3}</td>
        </tr>

        <tr>
            <td class='receipt-label'>Father Name</td>
            <td class='receipt-value'>{4}</td>
            <td class='receipt-label'>Gender</td>
            <td class='receipt-value'>{5}</td>
        </tr>

        <tr>
            <td class='receipt-label'>Category</td>
            <td class='receipt-value'>{6}</td>
            <td class='receipt-label'>Course Name</td>
            <td class='receipt-value'>{7}</td>
        </tr>

        <tr>
            <td class='receipt-label'>Mobile No.</td>
            <td class='receipt-value'>{8}</td>
            <td class='receipt-label'>Transaction Date</td>
            <td class='receipt-value'>{10}</td>
        </tr>

        <tr>
            <td class='receipt-label'>Order ID</td>
            <td class='receipt-value'>{11}</td>
            <td class='receipt-label'>Transaction ID</td>
            <td class='receipt-value'>{12}</td>
        </tr>
    </table>

    <div class='receipt-amount-section'>
        <div class='receipt-amount-label'>TOTAL AMOUNT PAID</div>
        <div class='receipt-amount'>Rs. {9}/-</div>
    </div>

    <div class='receipt-status'>
        <span class='receipt-status-icon'>&#10004;</span>
        PAYMENT SUCCESSFUL
    </div>

    <div class='receipt-footer'>
        This is a computer-generated payment receipt.
        Please keep it safe for future reference.
    </div>

     
</div>",
            HtmlEncodeValue(feesType),
            HtmlEncodeValue(extraNote),
            HtmlEncodeValue(registrationId),
            HtmlEncodeValue(studentName),
            HtmlEncodeValue(fatherName),
            HtmlEncodeValue(gender),
            HtmlEncodeValue(category),
            HtmlEncodeValue(courseName),
            HtmlEncodeValue(mobileNo),
            HtmlEncodeValue(amountPaid),
            HtmlEncodeValue(transDate),
            HtmlEncodeValue(orderId),
            HtmlEncodeValue(transactionId)
        );
    }


}
