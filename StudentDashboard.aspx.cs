using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class StudentDashboard : System.Web.UI.Page
{
    AdmissionHelper admissionHelper = new AdmissionHelper(); 
    UIHelper uiHelper = new UIHelper(); 
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["student"] == null)
            {
                Response.Redirect("StudentLogin.aspx");
                return;
            }
            balanceNote.Visible = false;
            dv_balance.Visible = false;

            DataTable dtStudent = Session["student"] as DataTable; 
            if (dtStudent != null && dtStudent.Rows.Count > 0)
            {
                DataRow studentRow = dtStudent.Rows[0];

                int registrationId = Convert.ToInt32(studentRow["REGISTRATION_ID"]);

                if (Request.QueryString["RegId"] != null)
                {
                    registrationId = Convert.ToInt32(Request.QueryString["RegId"]);
                }

                lblFeesDueDate.Text = GetColumnValue(studentRow, "FEES_DUE_DATE");
                lblPhotopath.Text = GetColumnValue(studentRow, "PHOTOPATH");
                lblRegistrationType.Text = GetColumnValue(studentRow, "REGISTRATION_TYPE");
                lbl_id.Text = GetColumnValue(studentRow, "REGISTRATION_ID");

                string studentType = "REGULAR";
                if (Request.QueryString["StudentType"] != null)
                {
                    studentType = Request.QueryString["StudentType"];
                }
                else if (dtStudent.Columns.Contains("STUDENT_TYPE") && studentRow["STUDENT_TYPE"] != DBNull.Value)
                {
                    studentType = studentRow["STUDENT_TYPE"].ToString();
                }
                else if (Session["StudentType"] != null)
                {
                    studentType = Session["StudentType"].ToString();
                }

                CheckDocumentVerification(lblstudentType.Text);
                SetRegistrationStatus();
                if(studentType == "REGULAR")
                { CheckPartialPayment(); }
                
            }
            else
            {
                Response.Redirect("StudentLogin.aspx");
            }
        }
    }
     
    private string GetColumnValue(DataRow row, string columnName)
    {
        if (row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value)
        {
            return row[columnName].ToString();
        }
        return string.Empty;
    }

    protected void LoadBasicDetails(string rid)
    {
        try
        {
            int regId = Convert.ToInt32(rid);
            DataTable dt_details = new DataTable();

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand("SP_ADMISSION_DETAILS_BY_REGISTRATION_ID", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@REGISTRATION_ID", SqlDbType.Int).Value = regId;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt_details);
                    }
                }
            }

            if (dt_details.Rows.Count > 0)
            {
                DataRow row = dt_details.Rows[0];

                int registrationId = Convert.ToInt32(row["REGISTRATION_ID"]);
                int sem = Convert.ToInt32(row["SEMESTER"]);

                lblAbcId.Text = row["ABC_ID"].ToString();
                lblSemester.Text = row["SEMESTER"].ToString();
                lblCombination.Text = row["COMBINATION"].ToString();
                lblExamCourse.Text = row["CourseName"].ToString();

                lblStudentName.Text = row["STUDENT_NAME"].ToString();
                lblFatherName.Text = row["FATHERNAME"].ToString();
                lblStatus.Text = "REGULAR";
                txtRollNumber.Text = row["ROLL_NUMBER"].ToString();
                lblAdmissionNumber.Text = row["ADMISSION_NUMBER"].ToString();

                lblMotherName.Text = row["MOTHERNAME"].ToString();
                lblGender.Text = row["GENDER"].ToString();
                lblDOB.Text = row["DOB"].ToString();

                lblCategory.Text = row["CATEGORY"].ToString();
                lblReligion.Text = row["RELIGION"].ToString();
                lblEmail.Text = row["E_MAIL"].ToString();
                lblMobileNumber.Text = row["MOBILENO"].ToString();

                lblAddress.Text = row["ADDRESS"].ToString();
                lblPin.Text = row["PINCODE"].ToString();
                lblDistrict.Text = row["DIST_NAME"].ToString();
                lblAadharNumber.Text = row["ADHARNUMBER"].ToString();
                lblmedium.Text = row["STUDY_MEDIUM"].ToString();
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error on Load " + ee.Message + "')", true);
        }
    }

    private void CheckPartialPayment()
    {
        var dtPartialPayment = admissionHelper.CheckBalancePayment(Convert.ToInt32(lbl_id.Text));
        if (dtPartialPayment != null && dtPartialPayment.Rows.Count != 0)
        {
            if (dtPartialPayment.Rows.Count > 1)
            {
                balanceNote.Visible = true;
            }

            dv_balance.Visible = true;
            lblOtherFeesAmt.Text = dtPartialPayment.Rows[0]["BALANCE_AMT"].ToString();
            lblOtherFeesAmtHindi.Text = dtPartialPayment.Rows[0]["BALANCE_AMT"].ToString();
        }
    }

    public DataTable GetSubjectsForSeventhSem(int part, int courseId, int disciplineId)
    {
        string strDisciplineFilter = string.Empty;
        if (disciplineId != 0)
            strDisciplineFilter = " AND ATS.DISCIPLINE = @DISCIPLINE";

        DataTable dt = new DataTable();

        string query = @" SELECT TST.TYPE, ATS.TYPE_ID, ATS.SUBJECT_ID, 
            UPPER(ADS.SUBJECT_NAME) AS SUBJECT_NAME, 
            ISNULL(ADDITIONAL_EXAM_FEES, 0) AS ADDITIONAL_EXAM_FEES
        FROM 
            ADMISSION_TYPE_SUBJECT ATS
        INNER JOIN 
            ADMISSION_SUBJECT ADS ON ATS.SUBJECT_ID = ADS.SUBJECT_ID
        INNER JOIN 
            TBL_SUBJECT_TYPE TST ON ATS.TYPE_ID = TST.TYPE_ID
        WHERE  
            ATS.PART = @PART AND ATS.COURSE_ID = @COURSE_ID 
            " + strDisciplineFilter + " ORDER BY TST.TYPE";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@PART", part);
                cmd.Parameters.AddWithValue("@COURSE_ID", courseId);
                if (disciplineId != 0)
                    cmd.Parameters.AddWithValue("@DISCIPLINE", disciplineId);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        } 
        return dt;
    }

    void CheckDocumentVerification(string StudentType)
    {
        string stType = (StudentType == null ? string.Empty : StudentType).Trim().ToUpper();
        bool isPrivate = stType.Contains("PVT") || stType.Contains("PRIVATE");

        string tableName = isPrivate ? "PVT_ADMISSION" : "ADMISSION";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            string query = @"SELECT ISNULL(DOCUMENT_VERIFICATION,'No')  FROM " + tableName + " WHERE REGISTRATION_ID = @REGISTRATION_ID";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@REGISTRATION_ID", lbl_id.Text);

            con.Open();

            string status = Convert.ToString(cmd.ExecuteScalar());

            if (!status.Equals("Yes", StringComparison.OrdinalIgnoreCase))
            {
                divDocumentMessage.Visible = true;
            }
            else
            {
                divDocumentMessage.Visible = false;
            }
        }
    }


    private string GetFeesPaidStatus(string Type)
    {
        string status = "NO";

        string stType = (Type == null ? string.Empty : Type).Trim().ToUpper();
        bool isPrivate = stType.Contains("PVT") || stType.Contains("PRIVATE");

        string tableName = isPrivate ? "PVT_ADMISSION" : "ADMISSION";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            string query = @"SELECT ISNULL(FEES_PAID,'NO') FROM " + tableName + " WHERE REGISTRATION_ID = @REGISTRATION_ID";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@REGISTRATION_ID", lbl_id.Text);

            con.Open();

            object result = cmd.ExecuteScalar();

            if (result != null && result != DBNull.Value)
            {
                status = result.ToString();
            }
        }

        return status;
    }

    private void SetRegistrationStatus()
    { 
        string feesPaid = GetFeesPaidStatus(lblstudentType.Text);

        if (feesPaid.Equals("YES", StringComparison.OrdinalIgnoreCase))
        {
            div_Approved.Visible = true; 
        }
        else
        {
            div_Pending.Visible = true; 
        }
    }

    protected void btn_payfees_Click(object sender, EventArgs e)
    {
        int registrationId = Convert.ToInt32(lbl_id.Text);
        int feesTypeId = 1;
        int OtherFeesAmt = Convert.ToInt32(lblOtherFeesAmt.Text); 

        int existingId = admissionHelper.GetOtherFeesDetailsIdExist(feesTypeId, registrationId);

        int feesDetailsId;

        if (existingId > 0)
        {
            // Record already exists
            feesDetailsId = existingId;
        }
        else
        {
            // Insert new record
            string note = "Partial payment of Rs. " + lblOtherFeesAmt.Text + " for " + lblExamCourse.Text + " – " + lblSemester.Text + " semester.";

            feesDetailsId = admissionHelper.InsertOtherFeesDetails(feesTypeId, registrationId, OtherFeesAmt, note);
        }

        // Redirect (common)
        Response.Redirect("PayOtherFees.aspx?fdid=" + uiHelper.encrypt(feesDetailsId.ToString()));
    }

}