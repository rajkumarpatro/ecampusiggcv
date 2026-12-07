using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdmissionUser : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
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
             
                GetCourse();
                GetDetails();
                ClearMyPage();
             

        }
    }

    protected void ClearMyPage()
    {
        GetDetails();
        GetCourse();
        txt_password.Text = "";
        txt_full_name.Text = "";
        txt_mobile_number.Text = "";
        txt_emailid.Text = "";
        btn_submit.Visible = true;
        btn_edit.Visible = false;
    }

    protected void GetCourse()
    {
        try
        {
            DataTable dt_course = new DataTable();

            string query = @"SELECT COURSEID, COURSENAME 
                         FROM TBL_COURSE 
                         ORDER BY COURSETYPE DESC, COURSENAME";

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.CommandType = CommandType.Text;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        con.Open();
                        da.Fill(dt_course);
                        con.Close();
                    }
                }
            }

            gv_Course.DataSource = dt_course;
            gv_Course.DataBind();
        }
        catch (Exception ex)
        { 
            Response.Write(ex.Message);
        }
    }


    protected void GetDetails()
    {
        try
        {
            DataTable dt_data = new DataTable();

            string str_query = @"SELECT 
                                User_id,
                                User_name,
                                User_password,
                                User_fullname,
                                User_mobile,
                                User_email,
                                User_type,
                                User_status
                             FROM dbo.tbl_User_login
                             ORDER BY User_id";

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(str_query, con))
                {
                    cmd.CommandType = CommandType.Text;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        con.Open();
                        da.Fill(dt_data);
                        con.Close();
                    }
                }
            }

            gv_user.DataSource = dt_data;
            gv_user.DataBind();
        }
        catch (Exception ex)
        {
            // Debug ke liye error dikhao (abhi ke liye)
            Response.Write(ex.Message);
        }
    }


    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            int user_id = 0;

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                con.Open();

                // =======================
                // 1. Generate New User ID
                // =======================
                string idQuery = "SELECT ISNULL(MAX(User_id),0) + 1 FROM tbl_User_login";

                using (SqlCommand cmdId = new SqlCommand(idQuery, con))
                {
                    user_id = Convert.ToInt32(cmdId.ExecuteScalar());
                }

                // =======================
                // 2. Insert User
                // =======================
                string insertUser = @"INSERT INTO dbo.tbl_User_login
                                (User_id,User_name,User_password,User_fullname,
                                 User_mobile,User_email,User_type,User_status)
                                VALUES
                                (@User_id,@User_name,@User_password,@User_fullname,
                                 @User_mobile,@User_email,@User_type,@User_status)";

                using (SqlCommand cmd = new SqlCommand(insertUser, con))
                {
                    cmd.Parameters.AddWithValue("@User_id", user_id);
                    cmd.Parameters.AddWithValue("@User_name", "");
                    cmd.Parameters.AddWithValue("@User_password", txt_password.Text.Trim());
                    cmd.Parameters.AddWithValue("@User_fullname", txt_full_name.Text.Trim());
                    cmd.Parameters.AddWithValue("@User_mobile", txt_mobile_number.Text.Trim());
                    cmd.Parameters.AddWithValue("@User_email", txt_emailid.Text.Trim());
                    cmd.Parameters.AddWithValue("@User_type", ddl_user_type.SelectedValue);
                    cmd.Parameters.AddWithValue("@User_status", ddl_user_status.SelectedValue);

                    cmd.ExecuteNonQuery();
                }

                // =======================
                // 3. Insert User Courses
                // =======================
                foreach (GridViewRow row in gv_Course.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        CheckBox chk = row.FindControl("chk_course") as CheckBox;

                        if (chk != null && chk.Checked)
                        {
                            int courseId = Convert.ToInt32(
                                gv_Course.DataKeys[row.RowIndex]["CourseId"]
                            );

                            string insertCourse =
                                "INSERT INTO tbl_User_Course (User_id, CourseId) VALUES (@User_id,@CourseId)";

                            using (SqlCommand cmdCourse = new SqlCommand(insertCourse, con))
                            {
                                cmdCourse.Parameters.AddWithValue("@User_id", user_id);
                                cmdCourse.Parameters.AddWithValue("@CourseId", courseId);

                                cmdCourse.ExecuteNonQuery();
                            }
                        }
                    }
                }

                con.Close();
            }

            // =======================
            // 4. Success Message
            // =======================
            ScriptManager.RegisterClientScriptBlock(
                this, this.GetType(), "", "alert('User Added Successfully')", true);

            ClearMyPage();
        }
        catch (Exception ex)
        {
            // Error show (debug time)
            Response.Write(ex.Message);
        }
    }


    protected void btn_edit_Click(object sender, EventArgs e)
    {
        try
        {
            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                con.Open();

                // =========================
                // 1. Update User Table
                // =========================
                string updateUser = @"UPDATE dbo.tbl_User_login 
                                SET  
                                    User_name=@User_name,
                                    User_password=@User_password,
                                    User_fullname=@User_fullname,
                                    User_mobile=@User_mobile,
                                    User_email=@User_email,
                                    User_type=@User_type,
                                    User_status=@User_status
                                WHERE User_id=@User_id";

                using (SqlCommand cmd = new SqlCommand(updateUser, con))
                {
                    cmd.Parameters.AddWithValue("@User_name", "");
                    cmd.Parameters.AddWithValue("@User_password", txt_password.Text.Trim());
                    cmd.Parameters.AddWithValue("@User_fullname", txt_full_name.Text.Trim());
                    cmd.Parameters.AddWithValue("@User_mobile", txt_mobile_number.Text.Trim());
                    cmd.Parameters.AddWithValue("@User_email", txt_emailid.Text.Trim());
                    cmd.Parameters.AddWithValue("@User_type", ddl_user_type.SelectedValue);
                    cmd.Parameters.AddWithValue("@User_status", ddl_user_status.SelectedValue);
                    cmd.Parameters.AddWithValue("@User_id", Convert.ToInt32(lbl_id.Text));

                    cmd.ExecuteNonQuery();
                }

                // =========================
                // 2. Delete Old Courses
                // =========================
                string deleteCourse = "DELETE FROM tbl_User_Course WHERE User_id=@User_id";

                using (SqlCommand cmdDel = new SqlCommand(deleteCourse, con))
                {
                    cmdDel.Parameters.AddWithValue("@User_id", Convert.ToInt32(lbl_id.Text));
                    cmdDel.ExecuteNonQuery();
                }

                // =========================
                // 3. Insert New Courses
                // =========================
                foreach (GridViewRow row in gv_Course.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        CheckBox chk = row.FindControl("chk_course") as CheckBox;

                        if (chk != null && chk.Checked)
                        {
                            int courseId = Convert.ToInt32(
                                gv_Course.DataKeys[row.RowIndex]["CourseId"]
                            );

                            string insertCourse =
                                "INSERT INTO tbl_User_Course (CourseId,User_id) VALUES (@CourseId,@User_id)";

                            using (SqlCommand cmdIns = new SqlCommand(insertCourse, con))
                            {
                                cmdIns.Parameters.AddWithValue("@CourseId", courseId);
                                cmdIns.Parameters.AddWithValue("@User_id", Convert.ToInt32(lbl_id.Text));

                                cmdIns.ExecuteNonQuery();
                            }
                        }
                    }
                }

                con.Close();
            }

            // =========================
            // 4. Success Message
            // =========================
            ScriptManager.RegisterClientScriptBlock(
                this, this.GetType(), "", "alert('User Details Updated Successfully')", true);

            ClearMyPage();
        }
        catch (Exception ex)
        {
            // Debug purpose
            Response.Write(ex.Message);
        }
    }


    protected void imgbtn_edit_Click(object sender, ImageClickEventArgs e)
    {
        ImageButton btnedit = sender as ImageButton;
        GridViewRow gvrow = (GridViewRow)btnedit.NamingContainer;

        ClearMyPage();

        // 1. Fill User Data
        lbl_id.Text = gv_user.DataKeys[gvrow.RowIndex]["User_id"].ToString();
        txt_password.Text = gv_user.DataKeys[gvrow.RowIndex]["User_password"].ToString();
        txt_full_name.Text = gv_user.DataKeys[gvrow.RowIndex]["User_fullname"].ToString();
        txt_mobile_number.Text = gv_user.DataKeys[gvrow.RowIndex]["User_mobile"].ToString();
        txt_emailid.Text = gv_user.DataKeys[gvrow.RowIndex]["User_email"].ToString();

        ddl_user_type.SelectedValue =
            gv_user.DataKeys[gvrow.RowIndex]["User_type"].ToString();

        ddl_user_status.SelectedValue =
            gv_user.DataKeys[gvrow.RowIndex]["User_status"].ToString();

        // 2. Get User Courses
        DataTable dt_course = new DataTable();

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT CourseId FROM tbl_User_Course WHERE User_id=@User_id", con))
            {
                cmd.Parameters.AddWithValue("@User_id", Convert.ToInt32(lbl_id.Text));

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    con.Open();
                    da.Fill(dt_course);
                    con.Close();
                }
            }
        }

        // 3. Check Selected Courses
        foreach (GridViewRow row in gv_Course.Rows)
        {
            if (row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chk = row.FindControl("chk_course") as CheckBox;

                if (chk == null) continue;

                int gridCourseId = Convert.ToInt32(
                    gv_Course.DataKeys[row.RowIndex]["CourseId"]
                );

                foreach (DataRow dr in dt_course.Rows)
                {
                    if (gridCourseId == Convert.ToInt32(dr["CourseId"]))
                    {
                        chk.Checked = true;
                        break;
                    }
                }
            }
        }

        // 4. Button Control
        btn_edit.Visible = true;
        btn_submit.Visible = false;
    }


}