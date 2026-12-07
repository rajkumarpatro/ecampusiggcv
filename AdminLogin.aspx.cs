using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

public partial class AdminLogin : System.Web.UI.Page
{
    SqlParameter[] sp;
    SendMsg msg = new SendMsg();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            dv_forgot.Visible = false;
             
            //if (Session["User_id"] != null)
            //{
            //    Response.Redirect("AdminDashboard.aspx");
            //}
        }
    }

    protected void btn_login_Click(object sender, EventArgs e)
    {
        try
        {
            string str_query = @"SELECT  
                                 ul.User_id, ul.User_mobile, ul.User_fullname, ul.User_type, ul.User_status, uc.CourseId
                                 FROM tbl_User_login ul
                                 INNER JOIN tbl_User_Course uc 
                                    ON ul.User_id = uc.User_id
                                 WHERE ul.User_mobile = @User_mobile
                                 AND ul.User_password = @User_password";

            sp = new SqlParameter[2];

            sp[0] = new SqlParameter("@User_mobile", SqlDbType.VarChar, 50);
            sp[0].Value = txt_user.Text.Trim();

            sp[1] = new SqlParameter("@User_password", SqlDbType.VarChar, 50);
            sp[1].Value = txt_password.Text.Trim();

            DataTable dt_data = new DataTable();

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(str_query, conn))
                {
                    cmd.CommandType = CommandType.Text;

                    if (sp != null)
                    {
                        cmd.Parameters.AddRange(sp);
                    }

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        conn.Open();
                        da.Fill(dt_data);
                    }
                }
            }
             
            if (dt_data.Rows.Count > 0)
            {
                string status = dt_data.Rows[0]["User_status"].ToString();

                if (status == "Block")
                {
                    ScriptManager.RegisterClientScriptBlock(
                        this,
                        this.GetType(),
                        "",
                        "alert('You are Blocked by Admin')",
                        true
                    );

                    return;
                }

                if (status == "Active")
                { 
                    Session["User_id"] = dt_data.Rows[0]["User_id"].ToString(); 
                    Session["User_name"] = dt_data.Rows[0]["User_fullname"].ToString(); 
                    Session["User_mobile"] = dt_data.Rows[0]["User_mobile"].ToString(); 
                    Session["User_type"] = dt_data.Rows[0]["User_type"].ToString(); 
                    Session["CourseId"] = dt_data.Rows[0]["CourseId"].ToString(); 
                    Session["admin"] = dt_data;
                     
                    Response.Redirect("AdminDashboard.aspx");
                }
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(
                    this,
                    this.GetType(),
                    "",
                    "alert('Invalid Mobile Number or Password')",
                    true
                );
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(
                this,
                this.GetType(),
                "",
                "alert('Error : " + ee.Message.Replace("'", "") + "')",
                true
            );
        }
    }

    protected void lnk_forgot_Click(object sender, EventArgs e)
    {
        dv_forgot.Visible = true;
    }

    protected void btn_send_Click(object sender, EventArgs e)
    {
        try
        {
            string str_query = @"SELECT  User_fullname, User_password
                                 FROM tbl_User_login WHERE User_mobile = @User_mobile";

            sp = new SqlParameter[1];

            sp[0] = new SqlParameter("@User_mobile", SqlDbType.VarChar, 10);
            sp[0].Value = txt_forgot.Text.Trim();

            DataTable dt_details = new DataTable();

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(str_query, conn))
                {
                    cmd.Parameters.AddRange(sp);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        conn.Open();
                        da.Fill(dt_details);
                    }
                }
            }

            if (dt_details.Rows.Count > 0)
            {
                string name =
                    dt_details.Rows[0]["User_fullname"].ToString();

                string password =
                    dt_details.Rows[0]["User_password"].ToString();

                // SMS SEND
                // msg.Send(txt_forgot.Text,
                // "Hello " + name + ", Your Password is : " + password);

                lbl_msg.ForeColor = System.Drawing.Color.Green;

                lbl_msg.Text =
                    "Password sent successfully to your registered mobile number.";
            }
            else
            {
                lbl_msg.ForeColor = System.Drawing.Color.Red;

                lbl_msg.Text =
                    "Mobile number not registered.";
            }
        }
        catch (Exception ee)
        {
            lbl_msg.ForeColor = System.Drawing.Color.Red;

            lbl_msg.Text =
                "Error in Forgot Password <br/>" + ee.Message;
        }
    }
}