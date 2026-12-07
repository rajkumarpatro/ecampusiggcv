using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdmissionCourse : System.Web.UI.Page
{
    AdmissionHelper admissionHelper = new AdmissionHelper();
    UIHelper uIHelper = new UIHelper();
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
            uIHelper.setYesNo(ddl_enable);
            GetCourseDetails();
        }
    }

    protected void GetCourseDetails()
    {
        try
        {
            string str_query = @"SELECT CourseId, CourseName, CourseType, CourseEnable, CourseCode 
                             FROM dbo.tbl_Course 
                             ORDER BY CourseType, CourseName";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(str_query, conn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt_admission = new DataTable();
                        da.Fill(dt_admission);

                        gv_enbale.DataSource = dt_admission;
                        gv_enbale.DataBind();
                    }
                }
            }
        }
        catch (Exception ee)
        {
            // Log or display error
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error loading courses: {ee.Message}')", true);
        }
    }


    protected void lnk_enabledisable_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton lnkUpdate = sender as LinkButton;
            if (lnkUpdate == null) return;

            GridViewRow row = (GridViewRow)lnkUpdate.NamingContainer;
            int courseId = Convert.ToInt32(gv_enbale.DataKeys[row.RowIndex]["CourseId"]);

            string newStatus = (lnkUpdate.Text.Trim().ToUpper() == "YES") ? "NO" : "YES";

            string query = "UPDATE tbl_Course SET CourseEnable = @CourseEnable WHERE CourseId = @CourseId";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CourseEnable", newStatus);
                cmd.Parameters.AddWithValue("@CourseId", courseId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Course status updated successfully');", true);

            GetCourseDetails();
        }
        catch (Exception ex)
        {
            // Optional: log the exception
            // LogError(ex);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('An error occurred while updating course status.');", true);
        }
    }


    private bool IsCodeExists(string newCode, string existingCode = null)
    {
        // If the code hasn’t changed, it's not a duplicate
        if (!string.IsNullOrWhiteSpace(existingCode) && newCode.Equals(existingCode, StringComparison.OrdinalIgnoreCase))
            return false;

        string query = "SELECT COUNT(1) FROM tbl_Course WHERE CourseCode = @Code AND CourseCode IS NOT NULL";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@Code", newCode);
            conn.Open();
            int count = (int)cmd.ExecuteScalar();
            return count > 0;
        }
    }
    private void ClearCourseForm()
    {
        txt_course.Text = "";
        txt_codenumber.Text = "";
        lbl_id.Text = "";
        lbl_oldCode.Text = "";
        GetCourseDetails();
    }

    protected void imgbtn_edit_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btnEdit = sender as ImageButton;
            GridViewRow gvrow = (GridViewRow)btnEdit.NamingContainer;

            // Get CourseId from DataKey
            int courseId = Convert.ToInt32(gv_enbale.DataKeys[gvrow.RowIndex]["CourseId"]);
            lbl_id.Text = courseId.ToString();

            // Get values from cells (based on column index)
            string courseName = gvrow.Cells[2].Text.Trim();
            string courseType = gvrow.Cells[1].Text.Trim();
            string courseCode = gvrow.Cells[3].Text.Trim();

            // Set values in form controls
            txt_course.Text = courseName;
            txt_codenumber.Text = courseCode;
            lbl_oldCode.Text = courseCode;

            ddl_enable.SelectedValue = gv_enbale.DataKeys[gvrow.RowIndex]["CourseEnable"].ToString();
            ddl_admissionclasstype.SelectedValue = courseType;
        }
        catch (Exception ex)
        {
            // Optional: log error
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error while editing course.');", true);
        }
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        int courseId;

        try
        {
            if (string.IsNullOrEmpty(lbl_id.Text))
            {
                courseId = admissionHelper.getId("tbl_Course", "CourseId");
                if (IsCodeExists(txt_codenumber.Text))
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('This course is already exist')", true);
                    return;
                }
            }
            else
            {
                courseId = Convert.ToInt32(lbl_id.Text);
                string newCode = txt_codenumber.Text;
                string oldCode = lbl_oldCode.Text;
                if (IsCodeExists(newCode, oldCode))
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('This course code already exists')", true);
                    return;
                }
            }

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            using (SqlCommand cmd = new SqlCommand("SP_INSERT_UPDATE_COURSE", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CourseId", courseId);
                cmd.Parameters.AddWithValue("@CourseName", txt_course.Text.Trim());
                cmd.Parameters.AddWithValue("@CourseType", ddl_admissionclasstype.SelectedValue);
                cmd.Parameters.AddWithValue("@CourseEnable", ddl_enable.SelectedValue);
                cmd.Parameters.AddWithValue("@CourseCode", txt_codenumber.Text.Trim());

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Course details updated successfully')", true);
            ClearCourseForm();
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error while insert/update " + ee.Message + "')", true);
        }


    }
}