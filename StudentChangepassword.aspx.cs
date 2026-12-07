using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class StudentChangepassword : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    AdmissionHelper admissionHelper = new AdmissionHelper();

    SqlConnection con = new SqlConnection(Connection.My_Connection());

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["student"] == null)
            {
                Response.Redirect("StudentLogin.aspx");
                return;
            }

            DataTable dtStudent = Session["student"] as DataTable;

            if (dtStudent == null || dtStudent.Rows.Count == 0)
            {
                Response.Redirect("StudentLogin.aspx");
                return;
            } 
        }
    }

    protected void btn_change_password_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtStudent = Session["student"] as DataTable;

            string registrationId = dtStudent.Rows[0]["REGISTRATION_ID"].ToString();

            string oldPassword = txt_oldpass.Text.Trim();
            string newPassword = txt_newpass.Text.Trim();

            con.Open();
             
            SqlCommand cmdCheck = new SqlCommand( "SELECT COUNT(*) FROM ADMISSION WHERE REGISTRATION_ID=@REGISTRATION_ID AND PASSWORD=@OLDPASS", con);

            cmdCheck.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
            cmdCheck.Parameters.AddWithValue("@OLDPASS", oldPassword);

            int count = Convert.ToInt32(cmdCheck.ExecuteScalar());

            if (count > 0)
            { 
                SqlCommand cmdUpdate = new SqlCommand( "UPDATE ADMISSION SET PASSWORD=@NEWPASS WHERE REGISTRATION_ID=@REGISTRATION_ID", con);

                cmdUpdate.Parameters.AddWithValue("@NEWPASS", newPassword);
                cmdUpdate.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

                int result = cmdUpdate.ExecuteNonQuery();

                if (result > 0)
                {
                    lbl_msg.Text = "Password Changed Successfully";
                    lbl_msg.ForeColor = System.Drawing.Color.Green;

                    txt_oldpass.Text = "";
                    txt_newpass.Text = "";
                    txt_confirmpass.Text = "";
                }
                else
                {
                    lbl_msg.Text = "Password Not Changed";
                    lbl_msg.ForeColor = System.Drawing.Color.Red;
                }
            }
            else
            {
                lbl_msg.Text = "Old Password Incorrect";
                lbl_msg.ForeColor = System.Drawing.Color.Red;
            }
        }
        catch (Exception ex)
        {
            lbl_msg.Text = ex.Message;
            lbl_msg.ForeColor = System.Drawing.Color.Red;
        }
        finally
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }
    }
}