using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class StudentLogin : System.Web.UI.Page
{
    AdmissionHelper admissionHelper = new AdmissionHelper();
    UIHelper uiHelper = new UIHelper();
    SendMsg msg = new SendMsg();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string rawQuery = Request.QueryString["type"];

            if (string.IsNullOrEmpty(rawQuery))
            {
                pnlStudentType.Visible = true;
                lbl_StudentType.Text = "";
            }
            else
            {
                pnlStudentType.Visible = false;

                string studentType = uiHelper.DecryptData(rawQuery);

                if (string.IsNullOrEmpty(studentType))
                    studentType = uiHelper.DecryptData(Server.UrlDecode(rawQuery));

                if (studentType.Equals("regular", StringComparison.OrdinalIgnoreCase))
                    lbl_StudentType.Text = "Regular";
                else if (studentType.Equals("private", StringComparison.OrdinalIgnoreCase))
                    lbl_StudentType.Text = "Private";
                else
                    lbl_StudentType.Text = "";
            }
        }
    }

    protected void RedirectStudent(object sender, EventArgs e)
    {
        LinkButton btn = (LinkButton)sender;
        string userType = btn.CommandArgument;
        string targetPage = btn.CommandName;

        string encryptedValue = uiHelper.EncryptData(userType);

        string urlParam = Server.UrlEncode(encryptedValue);

        if (targetPage == "Login")
        {
            Response.Redirect(string.Format("StudentLogin.aspx?type={0}", urlParam));
        }
        else
        {
            Response.Redirect(string.Format("AdmissionRegistration.aspx?type={0}", urlParam));
        }
    }

    protected void btn_login_Click(object sender, EventArgs e)
    {
        string abcId = txt_abcid.Text.Trim();
        string password = txt_password.Text.Trim();
        string studentType = "";

        // URL type available
        if (!string.IsNullOrEmpty(Request.QueryString["type"]))
        {
            studentType = lbl_StudentType.Text.Trim();
        }
        else
        {
            // URL type not available, use RadioButton selection
            if (rblStudentType.SelectedValue == "")
            {
                ShowAlert("Please select Student Type: Regular or Private.");
                return;
            }

            studentType = rblStudentType.SelectedValue;
            lbl_StudentType.Text = studentType;
        }

        if (string.IsNullOrEmpty(abcId) || string.IsNullOrEmpty(password))
        {
            ShowAlert("Please enter both ABC ID and Password.");
            return;
        }

        if (studentType != "Regular" && studentType != "Private")
        {
            ShowAlert("Invalid Student Type.");
            return;
        }

        LoginProcess(abcId, password);
    }

    private void LoginProcess(string abcId, string password)
    {
        string studentType = lbl_StudentType.Text;
        string spName = (studentType == "Private") ? "SP_PVT_STUDENT_LOGIN" : "SP_STUDENT_LOGIN";

        DataTable dtAuth = GetLoginData(spName, abcId, password);

        if (dtAuth != null && dtAuth.Rows.Count > 0)
        {
            int regId = Convert.ToInt32(dtAuth.Rows[0]["REGISTRATION_ID"]);

            DataTable dtFullProfile = GetFullStudentDetails(regId, studentType);

            if (dtFullProfile != null && dtFullProfile.Rows.Count > 0)
            {
                if (!dtFullProfile.Columns.Contains("STUDENT_TYPE"))
                {
                    dtFullProfile.Columns.Add("STUDENT_TYPE", typeof(string));
                }

                foreach (DataRow row in dtFullProfile.Rows)
                {
                    row["STUDENT_TYPE"] = studentType.ToUpper();
                }
                dtFullProfile.AcceptChanges();

                Session["student"] = dtFullProfile;
                Session["StudentType"] = studentType.ToUpper();

                Response.Redirect("StudentDashboard.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            else
            {
                ShowAlert("Student profile details could not be retrieved.");
            }
        }
        else
        {
            ShowAlert("Invalid ABC ID, Password, or Student Type selection.");
        }
    }

    private DataTable GetFullStudentDetails(int registrationId, string studentType)
    {
        DataTable dt = new DataTable();
        // Regular ke liye SP_LOGIN_DETAILS aur Private ke liye SP_PVT_STUDENT_LOGIN_DETAILS
        string spName = (studentType == "Private") ? "SP_PVT_STUDENT_LOGIN_DETAILS" : "SP_LOGIN_DETAILS";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(spName, conn))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
        }
        return dt;
    }

    protected void lnkNewRegistration_Click(object sender, EventArgs e)
    {
        string studentType = string.Empty;

        if (lbl_StudentType != null && !string.IsNullOrEmpty(lbl_StudentType.Text))
        {
            string rawType = lbl_StudentType.Text.ToLower();
            studentType = rawType.Contains("private") || rawType.Contains("pvt") ? "private" : "regular";
        }

        if (!string.IsNullOrEmpty(studentType))
        {
            string encryptedType = uiHelper.EncryptData(studentType);
            string urlParam = Server.UrlEncode(encryptedType);

            Response.Redirect(string.Format("AdmissionRegistration.aspx?type={0}", urlParam));
        }
        else
        {
            Response.Redirect("AdmissionRegistration.aspx");
        }
    }

    private DataTable GetLoginData(string spName, string abcId, string password)
    {
        DataTable dt = new DataTable();
        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(spName, conn))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ABC_ID", abcId);
            cmd.Parameters.AddWithValue("@PASSWORD", password);

            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
        }
        return dt;
    }

    private DataTable GetForgotPasswordDetails(string abcId)
    {
        string studentType = lbl_StudentType.Text;
        string spName = (studentType == "Private") ? "SP_PVT_STUDENT_FORGOT_PASSWORD" : "SP_STUDENT_FORGOT_PASSWORD";

        return ExecuteSingleParamSp(spName, "@ABC_ID", abcId);
    }

    private DataTable ExecuteSingleParamSp(string spName, string paramName, string paramValue)
    {
        DataTable dt = new DataTable();
        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(spName, conn))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(paramName, SqlDbType.NVarChar, 50).Value = paramValue;

            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
        }
        return dt;
    }

    private void ShowAlert(string message)
    {
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('" + message.Replace("'", "\\'") + "');", true);
    }

    protected void btn_send_Click(object sender, EventArgs e)
    {
        try
        {
            string abcId = txt_abcid.Text.Trim();

            if (string.IsNullOrWhiteSpace(abcId))
            {
                lbl_msg.Text = "Please enter ABC ID, then click forgot password";
                return;
            }

            DataTable dt_details = GetForgotPasswordDetails(abcId);

            if (dt_details != null && dt_details.Rows.Count > 0)
            {
                string mobile = dt_details.Rows[0]["MOBILENO"].ToString();
                string password = dt_details.Rows[0]["PASSWORD"].ToString();
                string name = dt_details.Rows[0]["STUDENT_NAME"].ToString();

                lbl_mobile.Text = mobile;
                lblpwd.Text = password;

                string message = "Hi " + name + ", your User ID " + abcId + " and Password " + password + ". Keep it safe for future reference. IGGCVC";
                msg.Send(message, mobile, "1707178340081450048");

                ShowAlert("Password has been sent to your registered mobile number " + mobile);
            }
            else
            {
                ShowAlert("ABC ID not found or your account is not verified for the selected Student Type.");
            }
        }
        catch (Exception ee)
        {
            ShowAlert("Error: " + ee.Message.Replace("'", "\\'"));
        }
    }
}
