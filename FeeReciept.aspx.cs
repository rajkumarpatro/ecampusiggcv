using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

public partial class FeeReciept : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    AdmissionHelper admissionHelper = new AdmissionHelper();
    public string rid = "";
    public string registrationType = "";
    public string admissionNumber = "";

    // Exposed properties for Repeater
    public string RegistrationId { get; set; }
    public string StudentName { get; set; }
    public string FatherName { get; set; }
    public string Gender { get; set; }
    public string Category { get; set; }
    public string CourseName { get; set; }
    public string MobileNo { get; set; }
    public string AdmissionNumber { get; set; }
    public string RegistrationType { get; set; }
    public string Combination { get; private set; }
    public string Combination_suject { get; private set; }
    public string SEMESTER { get; private set; } 

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["student"] == null)
        {
            Response.Redirect("StudentLogin.aspx");
            return;
        }

        if (!IsPostBack)
        {
            LoadStudentFromSession();
            BindFeeReceipts();

            this.Title = "Registration Id - " + RegistrationId;
        } 
    }

    private void LoadStudentFromSession()
    {
        DataTable dtStudent = Session["student"] as DataTable;

        if (dtStudent == null || dtStudent.Rows.Count == 0)
        {
            Response.Redirect("StudentLogin.aspx");
            return;
        }

        RegistrationId = dtStudent.Rows[0]["REGISTRATION_ID"].ToString();
    }

    private void BindFeeReceipts()
    {
        DataTable dtStudent = Session["student"] as DataTable;

        if (dtStudent == null || dtStudent.Rows.Count == 0)
            return;

        int registrationId = Convert.ToInt32(dtStudent.Rows[0]["REGISTRATION_ID"]);

        // Session मधून StudentType मिळवणे (Default 'REGULAR' ठेवलं आहे)
        string studentType = Session["StudentType"] != null ? Session["StudentType"].ToString() : "REGULAR";

        
        // Dynamic Table Select करण्यासाठी studentType पास केला आहे
        DataTable dt = GetPaidFeesDetails(registrationId, studentType);

        if (dt != null && dt.Rows.Count > 0)
        {
            rptFeeReceipts.DataSource = dt;
            rptFeeReceipts.DataBind();
        }
        else
        {
            ShowPaymentAlert(studentType);
        } 

    }

    public DataTable GetPaidFeesDetails(int registrationId, string studentType)
    {
        DataTable dt = new DataTable();

        string admissionTable = (studentType == "PRIVATE") ? "PVT_ADMISSION" : "ADMISSION";
        string semesterTable = (studentType == "PRIVATE") ? "PVT_ADMISSION_SEMESTER" : "ADMISSION_SEMESTER";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {

            string query = string.Format(@"
            SELECT
                A.REGISTRATION_ID,
                A.ADMISSION_NUMBER,
                A.STUDENT_NAME,
                A.STUDENT_TYPE,
                A.FATHERNAME,
                A.GENDER,
                A.CATEGORY,
                C.CourseName,
                A.MOBILENO,
                A.COMBINATION,
                A.COMBINATION_SUBJECTS,
                S.SEMESTER,
                S.PAID_AMT,
                S.FEES_DATE,
                S.ORDER_ID,
                S.TRANSACTIONID,
                S.TRACKING_ID
            FROM {0} A
            INNER JOIN tbl_Course C ON A.COURSE_ID = C.CourseId
            INNER JOIN {1} S ON A.REGISTRATION_ID = S.REGISTRATION_ID
            WHERE A.REGISTRATION_ID = @REGISTRATION_ID AND S.FEES_PAID = 'YES'
            ORDER BY S.SEMESTER", admissionTable, semesterTable);

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }

        return dt;
    }

    private void ShowPaymentAlert(string studentType)
    {

        string targetPage = (studentType == "PRIVATE") ? "PvtPreviewApplication.aspx" : "PreviewApplication.aspx";

        string script = string.Format(@"
        <script type='text/javascript'>
            Swal.fire({{
                icon: 'warning',
                title: 'Payment Pending',
                text: 'You have not paid the fees yet. Please complete the payment to generate the receipt.',
                confirmButtonText: 'Pay your fees',
                allowOutsideClick: false
            }}).then((result) => {{
                if (result.isConfirmed) {{
                    window.location.href = '{0}';
                }}
            }});
        </script>", targetPage);

        ClientScript.RegisterStartupScript(this.GetType(), "paymentAlert", script);
    }
}