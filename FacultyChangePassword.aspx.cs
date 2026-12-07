using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class FacultyChangePassword : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    AdmissionHelper admissionHelper = new AdmissionHelper();

    SqlConnection con = new SqlConnection(Connection.My_Connection());

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["admin"] != null)
            {
                DataTable dt_admin = Session["admin"] as DataTable;
            }
            else
            {
                Response.Redirect("adminlogin.aspx");
            }
        }
    }

    protected void btn_change_password_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dt_admin = Session["admin"] as DataTable;

            if (dt_admin == null || dt_admin.Rows.Count == 0)
            {
                Response.Redirect("adminlogin.aspx");
                return;
            }

            string userId = dt_admin.Rows[0]["User_id"].ToString();

            string oldPassword = txt_oldpass.Text.Trim();
            string newPassword = txt_newpass.Text.Trim();

            con.Open();

            SqlCommand cmdCheck = new SqlCommand("SELECT COUNT(*) FROM tbl_User_login WHERE User_id=@User_id AND User_password=@OLDPASS", con);

            cmdCheck.Parameters.AddWithValue("@User_id", userId);
            cmdCheck.Parameters.AddWithValue("@OLDPASS", oldPassword);

            int count = Convert.ToInt32(cmdCheck.ExecuteScalar());

            if (count > 0)
            { 
                SqlCommand cmdUpdate = new SqlCommand( "UPDATE tbl_User_login SET User_password=@NEWPASS WHERE User_id=@User_id", con);

                cmdUpdate.Parameters.AddWithValue("@NEWPASS", newPassword);
                cmdUpdate.Parameters.AddWithValue("@User_id", userId);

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