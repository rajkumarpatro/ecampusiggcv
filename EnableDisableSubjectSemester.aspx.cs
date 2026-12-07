using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class EnableDisableSubjectSemester : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["admin"] == null)
            {
                Response.Redirect("adminlogin.aspx");
            }

            GetAdmissionEnableDisableData();
        }
    }

    // Grid Data Bind (Filter: REGULAR / PRIVATE / ALL)
    protected void GetAdmissionEnableDisableData()
    {
        try
        {
            string selectedStudentType = ddl_filterStudentType.SelectedValue;

            string query = @"SELECT 
                                A.R_TYPE, 
                                A.COURSE_ID, 
                                C.CourseName, 
                                A.SEMESTER, 
                                A.STUDENT_TYPE,
                                A.ENABLE_DISABLE 
                             FROM dbo.ADMISSION_ENABLE_DISABLE A
                             INNER JOIN dbo.tbl_Course C ON A.COURSE_ID = CAST(C.CourseId AS VARCHAR(50))
                             WHERE A.SEMESTER IN ('1', '3', '5')";

            if (selectedStudentType != "ALL")
            {
                query += " AND A.STUDENT_TYPE = @STUDENT_TYPE";
            }

            query += " ORDER BY A.R_TYPE, A.STUDENT_TYPE, C.CourseName, CAST(A.SEMESTER AS INT)";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (selectedStudentType != "ALL")
                    {
                        cmd.Parameters.AddWithValue("@STUDENT_TYPE", selectedStudentType);
                    }

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gv_enbale.DataSource = dt;
                        gv_enbale.DataBind();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error loading data: " + ex.Message.Replace("'", "\\'") + "')", true);
        }
    }

    // Filter Change Event
    protected void Filter_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetAdmissionEnableDisableData();
    }

    // Grid Status (YES / NO) Click Toggle Event
    protected void lnk_enabledisable_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton lnkUpdate = sender as LinkButton;
            GridViewRow row = (GridViewRow)lnkUpdate.NamingContainer;

            string rType = gv_enbale.DataKeys[row.RowIndex]["R_TYPE"].ToString();
            string courseId = gv_enbale.DataKeys[row.RowIndex]["COURSE_ID"].ToString();
            string semester = gv_enbale.DataKeys[row.RowIndex]["SEMESTER"].ToString();
            string studentType = gv_enbale.DataKeys[row.RowIndex]["STUDENT_TYPE"].ToString();

            string currentStatus = lnkUpdate.Text.Trim().ToUpper();
            string newStatus = (currentStatus == "YES") ? "NO" : "YES";

            string query = @"UPDATE dbo.ADMISSION_ENABLE_DISABLE 
                             SET ENABLE_DISABLE = @ENABLE_DISABLE 
                             WHERE R_TYPE = @R_TYPE 
                               AND COURSE_ID = @COURSE_ID 
                               AND SEMESTER = @SEMESTER 
                               AND STUDENT_TYPE = @STUDENT_TYPE";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ENABLE_DISABLE", newStatus);
                    cmd.Parameters.AddWithValue("@R_TYPE", rType);
                    cmd.Parameters.AddWithValue("@COURSE_ID", courseId);
                    cmd.Parameters.AddWithValue("@SEMESTER", semester);
                    cmd.Parameters.AddWithValue("@STUDENT_TYPE", studentType);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            GetAdmissionEnableDisableData();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error updating status: " + ex.Message.Replace("'", "\\'") + "')", true);
        }
    }
}