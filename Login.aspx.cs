using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Net;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
public partial class Login : System.Web.UI.Page
{
    AdmissionHelper admissionHelper = new AdmissionHelper();
    UIHelper uiHelper = new UIHelper();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ddlSemester.Items.Clear();
            for (int i = 1; i <= 8; i++)
            {
                ddlSemester.Items.Add(new ListItem(i.ToString(), i.ToString()));
            } 
            //GetOtherFeesPendingTransactions(); 
        }
    }
    protected void btn_login_Click(object sender, EventArgs e)
    {
        string abcId = txt_abcid.Text.Trim();
        int semester = Convert.ToInt32(ddlSemester.SelectedValue);
        LoginProcess(abcId, semester);
    }

    private void LoginProcess(string abcId, int semester)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            using (SqlCommand cmd = new SqlCommand("SP_STUDENT_LOGIN", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@ABC_ID", SqlDbType.NVarChar, 50).Value = abcId.Trim();
                cmd.Parameters.Add("@REGISTRATION_YEAR", SqlDbType.Int).Value = admissionHelper.enabledSession(); // or selected year
                cmd.Parameters.Add("@SEMESTER", SqlDbType.Int).Value = semester == 0 ? (object)DBNull.Value : semester;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt_details = new DataTable();
                da.Fill(dt_details);

                if (dt_details.Rows.Count > 0)
                {
                    string regId = dt_details.Rows[0]["REGISTRATION_ID"].ToString();
                    if (dt_details.Rows[0]["PASSWORD"].ToString() == txt_password.Text)
                    {
                        string encryptedId = uiHelper.encrypt(regId);
                        DataTable dtLogin = GetLoginDetails(Convert.ToInt32(regId));
                        if (dtLogin.Rows.Count > 0)
                        {
                            Session.Add("student", dtLogin);
                            Response.Redirect("StudentDashboard.aspx");

                            //if (dtLogin.Rows[0]["SEMESTER"].ToString()=="5" || dtLogin.Rows[0]["SEMESTER"].ToString() == "3")
                            //{
                            //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Temporarily closed for sometime')", true);
                            //}
                            //else
                            //{
                            //    Session.Add("student", dtLogin);
                            //    Response.Redirect("Dashboard.aspx");
                            //}

                        }
                        else
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('You are not allowed to login here')", true);
                        }

                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Incorrect Password Entered')", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Your details are not matching with our records')", true);
                }
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in login process. Contact the college office: " + ee.Message.Replace("'", "\\'") + "')", true);
        }
    }
     
    private DataTable GetLoginDetails(int registrationId)
    {
        DataTable dt = new DataTable();
        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand("SP_LOGIN_DETAILS", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }

        return dt;
    }


}