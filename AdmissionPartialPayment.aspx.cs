using System;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Web.UI;
using System.Web.UI.WebControls;
public partial class AdmissionPartialPayment : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    AdmissionHelper admissionHelper = new AdmissionHelper();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["admin"] != null)
            {
                dv_details.Visible = false;
                DataTable dt_admin = Session["admin"] as DataTable;
                ddl_verifiedby.Items.Clear();
                ddl_verifiedby.Items.Insert(0, new ListItem(dt_admin.Rows[0]["User_fullname"].ToString(), dt_admin.Rows[0]["User_id"].ToString()));
            
            }
            else
            {
                Response.Redirect("adminlogin.aspx");
            }
        }
    }
    protected void Getstudentverifydetails()
    {
        try
        {
            sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(txt_registration_number.Text);

            DataTable dt_registration = new DataTable();

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand("SP_CHECK_PAYMENT_STATUS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddRange(sp);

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

                COURSE_ID.Text = dt_registration.Rows[0]["COURSE_ID"].ToString();
                lblCombination.Text = dt_registration.Rows[0]["COMBINATION"] == null ? "" : dt_registration.Rows[0]["COMBINATION"].ToString();
                if (string.IsNullOrEmpty(COURSE_ID.Text))
                {
                    lbl_verificationstatus.Text = "Not Verified";
                    dv_details.Visible = false;
                    return;
                }
                string photoPath = dt_registration.Rows[0]["PHOTOPATH"].ToString();

                if (!string.IsNullOrWhiteSpace(photoPath))
                {
                    imgStudentPhoto.ImageUrl = "https://ecampus.iggcv.com/" + photoPath;

                }
                else
                {
                    imgStudentPhoto.ImageUrl = "~/assets/images/no-image.png";
                }
                 
                coursename.Text = dt_registration.Rows[0]["CourseName"].ToString();
                lblSem.Text = dt_registration.Rows[0]["SEMESTER"].ToString();

                int courseid = Convert.ToInt32(COURSE_ID.Text);
                int userId = Convert.ToInt32(ddl_verifiedby.SelectedValue);
                if (admissionHelper.HasPermission(userId, courseid, lblCombination.Text == "" ? null : lblCombination.Text))
                {
                    dv_details.Visible = true;
                    lbl_verificationstatus.Text = "";
                }
                else
                {
                    dv_details.Visible = false;
                    lbl_verificationstatus.Text = "You are not allowed to give permission for parital payment for " + coursename.Text + " students";
                    return;
                }

                studentName.Text = dt_registration.Rows[0]["STUDENT_NAME"].ToString();
                fathername.Text = dt_registration.Rows[0]["FATHERNAME"].ToString();
                dob.Text = dt_registration.Rows[0]["DOB"].ToString();

                string msg = "";

                lblgender.Text = dt_registration.Rows[0]["GENDER"].ToString();
                lblCategory.Text = dt_registration.Rows[0]["CATEGORY"].ToString();

                if (dt_registration.Rows.Count > 0 && dt_registration.Rows[0]["DOCUMENT_ACCEPT"].ToString() != "")
                {
                    msg = "Document Verified on " + dt_registration.Rows[0]["DOCUMENT_VERIFY_DATE"].ToString() + "";
                    dv_details.Visible = true;
                    if (dt_registration.Rows[0]["DOCUMENT_ACCEPT"].ToString() == "NO")
                    {
                        msg = msg + "<br/>Document Rejected for " + dt_registration.Rows[0]["DOCUMENT_REASON"].ToString() + "";
                    }

                    if (dt_registration.Rows[0]["FEES_PAID"].ToString() != "")
                    {

                        msg = msg + "<br/>Fees paid on " + dt_registration.Rows[0]["FEES_DATE"].ToString() + ", Amount - " + dt_registration.Rows[0]["PAID_AMT"].ToString() + "<br>Partial payment not allowed";
                        dv_details.Visible = false;
                        if (dt_registration.Rows[0]["ADMISSION_CANCEL"].ToString() != "")
                        {
                            msg = msg + "<br/>Admission Cancelled on " + dt_registration.Rows[0]["ADMISSION_CANCEL_DATE"].ToString() + ", Reason - " + dt_registration.Rows[0]["ADMISSION_CANCEL_REASON"].ToString() + "";
                        }
                    }

                }
                else
                {
                    dv_details.Visible = false;
                    lbl_verificationstatus.Text = "Document not verified, please first verify then proceed further";
                }

                lbl_verificationstatus.Text = msg;

                GetFeesDetailsByCourse(Convert.ToInt32(REGISTRATION_ID.Text));


            }
            else
            {
                lbl_message.Text = "No records found with this registration id";
                dv_details.Visible = false;
            }

        }
        catch (Exception ee)
        {
            lbl_message.Text = "An error occurred: " + ee.Message;
            dv_details.Visible = false;
        }
    }

    private bool ImageExists(string url)
    {
        try
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "HEAD";
            request.Timeout = 5000;

            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            {
                return response.StatusCode == HttpStatusCode.OK;
            }
        }
        catch
        {
            return false;
        }
    }


    protected void GetFeesDetailsByCourse(int registrationId)
    {
        try
        {
            DataTable dt_fees = new DataTable();

            // 1. SQL Query - Sirf required columns select ho rahe hain
            string query = @"SELECT REGISTRATION_SEMESTER_ID, REGISTRATION_ID, COURSE_ID, SEMESTER, REGISTRATION_YEAR, REGISTRATION_SESSION, REGISTRATION_STATUS, 
                                TF, LAB, AD, ST, UNI, PF, AF, Sports, DEV, PBF, CR, LIB, PWF, ID, CYC, IEF, CM, PW, REDCROSS, PROS, MED, JBS, MIGRATION, SELF, OTHER, PHD, Total,
                                TRANSACTIONID, FEES_PAID, FEES_DATE, FEES_DUE_DATE, PAID_AMT, BALANCE_AMT, PERMISSION_LETTER, PART_PAYMENT
                        FROM ADMISSION_SEMESTER 
                        WHERE REGISTRATION_ID = @REGISTRATION_ID AND SEMESTER = @SEMESTER";

            // 2. Direct ADO.NET Connection
            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.CommandType = CommandType.Text;

                    cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                    cmd.Parameters.AddWithValue("@SEMESTER", Convert.ToInt32(lblSem.Text));

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt_fees);
                    }
                }
            }

            // 3. UI Data Mapping
            if (dt_fees.Rows.Count > 0)
            {
                DataRow row = dt_fees.Rows[0];

                // Checks for Part Payment & Self Finance
                if (!string.IsNullOrEmpty(row["PART_PAYMENT"].ToString()))
                {
                    lbl_verificationstatus.Text = "Already part payment record updated, no more changes are allowed";
                    dv_details.Visible = false;
                    return;
                }

                if (row["SELF"].ToString() == "0")
                {
                    lbl_verificationstatus.Text = "Part payment option allowed only for self finance courses";
                    dv_details.Visible = false;
                    return;
                }

                // --- Row 1 Mapping ---
                TF.Text = GetColumnValue(row, "TF");
                LAB.Text = GetColumnValue(row, "LAB");
                AD.Text = GetColumnValue(row, "AD");
                ST.Text = GetColumnValue(row, "ST");

                // --- Row 2 Mapping ---
                UNI.Text = GetColumnValue(row, "UNI");
                PF.Text = GetColumnValue(row, "PF");
                AF.Text = GetColumnValue(row, "AF");
                PBF.Text = GetColumnValue(row, "PBF");
                Sports.Text = GetColumnValue(row, "Sports");
                DEV.Text = GetColumnValue(row, "DEV");
                CR.Text = GetColumnValue(row, "CR");
                LIB.Text = GetColumnValue(row, "LIB");
                PWF.Text = GetColumnValue(row, "PWF");
                ID.Text = GetColumnValue(row, "ID");

                // --- Row 3 Mapping ---
                CYC.Text = GetColumnValue(row, "CYC");
                IEF.Text = GetColumnValue(row, "IEF");
                CM.Text = GetColumnValue(row, "CM");
                PW.Text = GetColumnValue(row, "PW");
                REDCROSS.Text = GetColumnValue(row, "REDCROSS");
                PROS.Text = GetColumnValue(row, "PROS");
                MED.Text = GetColumnValue(row, "MED");

                // --- Row 4 Mapping ---
                JBS.Text = GetColumnValue(row, "JBS");
                MIGRATION.Text = GetColumnValue(row, "MIGRATION");
                SELF.Text = GetColumnValue(row, "SELF");
                OTHER.Text = GetColumnValue(row, "OTHER");
                PHD.Text = GetColumnValue(row, "PHD");
            }
            else
            {
                // Reset controls to "0" if record not found
                ResetFieldsToZero();
                lbl_message.Text = "No fees record found";
            }

            // 4. Total Calculations
            CalculateFeesTotal();
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Error while getting fees details: " + ee.Message.Replace("'", "") + "')", true);
        }
    }

    // Safe Helper Method to get DataRow Column Value
    private string GetColumnValue(DataRow row, string columnName)
    {
        return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value ? row[columnName].ToString() : "0";
    }

    // Reset Fields Helper Method
    private void ResetFieldsToZero()
    {
        // Row 1 (Govt)
        TF.Text = "0";
        LAB.Text = "0";
        AD.Text = "0";
        ST.Text = "0";

        // Row 2 & 3 (Non-Govt)
        UNI.Text = "0"; PF.Text = "0"; AF.Text = "0"; PBF.Text = "0";
        Sports.Text = "0"; DEV.Text = "0"; CR.Text = "0"; LIB.Text = "0";
        PWF.Text = "0"; ID.Text = "0"; CYC.Text = "0"; IEF.Text = "0";
        CM.Text = "0"; PW.Text = "0"; REDCROSS.Text = "0"; PROS.Text = "0"; MED.Text = "0";

        // Row 4 (Other)
        JBS.Text = "0";
        MIGRATION.Text = "0";
        SELF.Text = "0";
        OTHER.Text = "0";
        PHD.Text = "0";

        // Sub-totals & Grand Total Reset
        GOVT.Text = "0";
        NON_GOVT.Text = "0";
        TOTAL.Text = "0";
    }
    // Separate Calculation Logic
   
    private void CalculateFeesTotal()
    {
        // 1. Govt Fees Sum
        int govt = GetValue(TF.Text) + GetValue(LAB.Text) + GetValue(AD.Text) + GetValue(ST.Text);

        // 2. Non-Govt Fees Sum (Row 2 + Row 3)
        int nonGovt = GetValue(UNI.Text) + GetValue(PF.Text) + GetValue(AF.Text) + GetValue(PBF.Text) +
                      GetValue(Sports.Text) + GetValue(DEV.Text) + GetValue(CR.Text) + GetValue(LIB.Text) +
                      GetValue(PWF.Text) + GetValue(ID.Text) + GetValue(CYC.Text) + GetValue(IEF.Text) +
                      GetValue(CM.Text) + GetValue(PW.Text) + GetValue(REDCROSS.Text) + GetValue(PROS.Text) +
                      GetValue(MED.Text);

        // 3. Other Fees Sum
        int otherTotal = GetValue(JBS.Text) + GetValue(MIGRATION.Text) + GetValue(SELF.Text) +
                         GetValue(OTHER.Text) + GetValue(PHD.Text);

        // 4. Sub-totals and Grand Total assignment to Labels
        GOVT.Text = govt.ToString();
        NON_GOVT.Text = nonGovt.ToString();
        TOTAL.Text = (govt + nonGovt + otherTotal).ToString();
    }

    private int GetValue(string text)
    {
        int val;
        return int.TryParse(text, out val) ? val : 0;
    }


    protected void btn_check_Click(object sender, EventArgs e)
    {
        lbl_message.Text = "Start";

        Getstudentverifydetails();

        lbl_message.Text = "Completed";
    }

    private bool ValidatePage()
    {
        return true;
    }

    protected void btn_CalculateFees_Click(object sender, EventArgs e)
    {
         
        try
        {
             
            // Govt Fees
            int govt = GetValue(TF.Text) +
                       GetValue(LAB.Text) +
                       GetValue(AD.Text) +
                       GetValue(ST.Text);

            // Non Govt Fees
            int nonGovt =
                GetValue(UNI.Text) +
                GetValue(PF.Text) +
                GetValue(AF.Text) +
                GetValue(PBF.Text) +
                GetValue(Sports.Text) +
                GetValue(DEV.Text) +
                GetValue(CR.Text) +
                GetValue(LIB.Text) +
                GetValue(PWF.Text) +
                GetValue(ID.Text) +
                GetValue(CYC.Text) +
                GetValue(IEF.Text) +
                GetValue(CM.Text) +
                GetValue(PW.Text) +
                GetValue(REDCROSS.Text) +
                GetValue(PROS.Text) +
                GetValue(MED.Text);

            // Other Fees (SELF 제외)
            int otherExceptSelf =
                GetValue(JBS.Text) +
                GetValue(MIGRATION.Text) +
                GetValue(OTHER.Text) +
                GetValue(PHD.Text);

            int mandatoryFees = govt + nonGovt + otherExceptSelf;

            int actualSelf = GetValue(SELF.Text);

            int actualFees = mandatoryFees + actualSelf;

            int toBePaid;

            if (!int.TryParse(txt_tobepaid.Text, out toBePaid))
            {
                lbl_message.Text = "Please enter valid amount.";
                return;
            }

            if (toBePaid < mandatoryFees)
            {
                lbl_message.Text = "To Be Paid amount cannot be less than mandatory fees (" + mandatoryFees + ").";
                return;
            }

            if (toBePaid > actualFees)
            {
                lbl_message.Text = "To Be Paid amount cannot exceed Total Fees (" + actualFees + ").";
                return;
            }

            // SELF se kitna pay hua
            int paidSelf = toBePaid - mandatoryFees;

            if (paidSelf < 0)
                paidSelf = 0;

            if (paidSelf > actualSelf)
                paidSelf = actualSelf;

            // Remaining SELF
            int remainingSelf = actualSelf - paidSelf;

            // Balance
            int balance = actualFees - toBePaid;

            // --------------------------
            // ORIGINAL LABELS
            // --------------------------
            GOVT.Text = govt.ToString();
            NON_GOVT.Text = nonGovt.ToString();
            TOTAL.Text = actualFees.ToString();

            // --------------------------
            // PAYMENT LABELS
            // --------------------------

            // Govt
            P_TF.Text = TF.Text;
            P_LAB.Text = LAB.Text;
            P_AD.Text = AD.Text;
            P_ST.Text = ST.Text;

            // Non Govt
            P_UNI.Text = UNI.Text;
            P_PF.Text = PF.Text;
            P_AF.Text = AF.Text;
            P_PBF.Text = PBF.Text;
            P_Sports.Text = Sports.Text;
            P_DEV.Text = DEV.Text;
            P_CR.Text = CR.Text;
            P_LIB.Text = LIB.Text;
            P_PWF.Text = PWF.Text;
            P_ID.Text = ID.Text;
            P_CYC.Text = CYC.Text;
            P_IEF.Text = IEF.Text;
            P_CM.Text = CM.Text;
            P_PW.Text = PW.Text;
            P_REDCROSS.Text = REDCROSS.Text;
            P_PROS.Text = PROS.Text;
            P_MED.Text = MED.Text;

            // Other
            P_JBS.Text = JBS.Text;
            P_MIGRATION.Text = MIGRATION.Text;
            P_OTHER.Text = OTHER.Text;
            P_PHD.Text = PHD.Text;

            // SELF paid
            P_SELF.Text = paidSelf.ToString();

            // Totals
            P_GOVT.Text = govt.ToString();
            P_NON_GOVT.Text = nonGovt.ToString();
            P_TOTAL.Text = toBePaid.ToString();

            // Balance
            txt_balance.Text = balance.ToString();
            lbl_Balance.Text = balance.ToString();

            lbl_message.Text = "";
            dv_Pfees.Visible = true;
        }
        catch (Exception ex)
        {
            lbl_message.Text = ex.Message;
        }
    }


    protected void btn_verify_Click(object sender, EventArgs e)
    {
        try
        {
            if (!ValidatePage())
                return;

            int registrationId = Convert.ToInt32(REGISTRATION_ID.Text);
            int semester = Convert.ToInt32(lblSem.Text);

            int paidAmount;
            if (!int.TryParse(txt_tobepaid.Text, out paidAmount) || paidAmount <= 0)
            {
                lbl_verificationstatus.ForeColor = System.Drawing.Color.Red;
                lbl_verificationstatus.Text = "Please enter valid paid amount.";
                return;
            }

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                con.Open();
                SqlTransaction trans = con.BeginTransaction();

                try
                {
                    // 1. Database se Original SELF read karo (DB: 12000)
                    SqlCommand selfCmd = new SqlCommand(
                        @"SELECT ISNULL(SELF, 0) AS SELF 
                      FROM ADMISSION_SEMESTER 
                      WHERE REGISTRATION_ID=@REGISTRATION_ID 
                      AND SEMESTER=@SEMESTER",
                        con, trans);

                    selfCmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                    selfCmd.Parameters.AddWithValue("@SEMESTER", semester);

                    object obj = selfCmd.ExecuteScalar();
                    int originalSelf = (obj == null || obj == DBNull.Value) ? 0 : Convert.ToInt32(obj);

                    // 2. Mandatory Fees Calculation (Mandatory = 1382)
                    int govt = GetValue(GOVT.Text);
                    int nonGovt = GetValue(NON_GOVT.Text);
                    int otherExceptSelf =
                        GetValue(JBS.Text) +
                        GetValue(MIGRATION.Text) +
                        GetValue(OTHER.Text) +
                        GetValue(PHD.Text);

                    int mandatoryFees = govt + nonGovt + otherExceptSelf;
                    int actualFees = mandatoryFees + originalSelf; // 13382

                    // Validations
                    if (paidAmount < mandatoryFees)
                    {
                        trans.Rollback();
                        lbl_verificationstatus.ForeColor = System.Drawing.Color.Red;
                        lbl_verificationstatus.Text = "Paid amount cannot be less than mandatory fees (" + mandatoryFees + ").";
                        return;
                    }

                    if (paidAmount > actualFees)
                    {
                        trans.Rollback();
                        lbl_verificationstatus.ForeColor = System.Drawing.Color.Red;
                        lbl_verificationstatus.Text = "Paid amount cannot exceed Total Fees (" + actualFees + ").";
                        return;
                    }

                    // 3. Exact Calculations (Matching UI screenshot)
                    int paidSelf = paidAmount - mandatoryFees; // 7000 - 1382 = 5618
                    if (paidSelf < 0) paidSelf = 0;
                    if (paidSelf > originalSelf) paidSelf = originalSelf;

                    int remainingSelf = originalSelf - paidSelf; // 12000 - 5618 = 6382
                    int balance = actualFees - paidAmount;       // 13382 - 7000 = 6382

                    // 4. Update Query (ACTUAL_FEES ko bilkul nahi chheda hai)
                    // Note: If you want to store Paid SELF (5618) in DB instead of Remaining, change @SELF to paidSelf below.
                    SqlCommand cmd = new SqlCommand(@"
                    UPDATE ADMISSION_SEMESTER
                    SET
                        TOTAL = @TOTAL,
                        PAID_AMT = @PAID_AMT,
                        BALANCE_AMT = @BALANCE_AMT,
                        SELF = @SELF,
                        PART_PAYMENT = 'YES', 
                        DATETIMESTAMP = GETDATE()
                    WHERE REGISTRATION_ID = @REGISTRATION_ID
                    AND SEMESTER = @SEMESTER", con, trans);

                    cmd.Parameters.AddWithValue("@TOTAL", paidAmount);
                    cmd.Parameters.AddWithValue("@PAID_AMT", paidAmount);
                    cmd.Parameters.AddWithValue("@BALANCE_AMT", balance);
                    cmd.Parameters.AddWithValue("@SELF", paidSelf); // Saves 6382 (Remaining SELF)
                    cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                    cmd.Parameters.AddWithValue("@SEMESTER", semester);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        trans.Commit();

                        txt_balance.Text = balance.ToString();
                        lbl_Balance.Text = balance.ToString();
                        SELF.Text = remainingSelf.ToString();
                        P_SELF.Text = paidSelf.ToString(); // UI Label gets 5618

                        lbl_verificationstatus.ForeColor = System.Drawing.Color.Green;
                        lbl_verificationstatus.Text = "Partial Payment Saved Successfully.";

                        if (dv_details != null)
                            dv_details.Visible = false;
                    }
                    else
                    {
                        trans.Rollback();
                        lbl_verificationstatus.ForeColor = System.Drawing.Color.Red;
                        lbl_verificationstatus.Text = "No record updated.";
                    }
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    lbl_verificationstatus.ForeColor = System.Drawing.Color.Red;
                    lbl_verificationstatus.Text = ex.Message;
                }
            }
        }
        catch (Exception ex)
        {
            lbl_verificationstatus.ForeColor = System.Drawing.Color.Red;
            lbl_verificationstatus.Text = ex.Message;
        }
    }




}