using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class AdmissionSubjectDiscipline : System.Web.UI.Page
{
    AdmissionHelper admissionHelper = new AdmissionHelper();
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
            GetDiscipline();
        }
    }

    protected void GetDiscipline()
    {
        try
        {
            ddl_discipline.DataSource = admissionHelper.Discipline();
            ddl_discipline.DataTextField = "SUBJECT_NAME";
            ddl_discipline.DataValueField = "SUBJECT_ID";
            ddl_discipline.DataBind();
            ddl_discipline.Items.Insert(0, new ListItem("Select", "0"));
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('" + ee.Message + "')", true);
        }
    }

    protected void GetAllSubjects()
    {
        if (ddl_discipline.Items.Count == 0)
            return;

        int mappedSubjectId;
        if (!int.TryParse(ddl_discipline.SelectedValue, out mappedSubjectId))
            return;

        string query = @"
        SELECT A.SUBJECT_NAME,
               A.SUBJECT_ID,
               A.SEMESTER,
               A.DISCIPLINE
        FROM ADMISSION_SUBJECT A
        WHERE ISNULL(A.DISCIPLINE, 0) = 0
        AND NOT EXISTS (
            SELECT 1 
            FROM ADMISSION_SUBJECT B
            WHERE B.SUBJECT_ID = A.SUBJECT_ID
            AND B.MAPPED_SUBECT_ID = @MappedSubjectId
        )
        ORDER BY A.SUBJECT_NAME";

        SqlParameter[] param = {
        new SqlParameter("@MappedSubjectId", SqlDbType.Int)
        {
            Value = mappedSubjectId
        }
    };

        DataTable dt_data = new DataTable();

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.Add("@MappedSubjectId", SqlDbType.Int).Value = mappedSubjectId;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt_data);
                }
            }
        }

        gv_allsubjects.DataSource = dt_data;
        gv_allsubjects.DataBind();
    }
    protected void GetSelectedSubjects()
    {
        int mappedSubjectId;
        if (!int.TryParse(ddl_discipline.SelectedValue, out mappedSubjectId))
            return;

        string query = @"
        SELECT SUBJECT_ID, 
               SUBJECT_NAME, 
               SEMESTER 
        FROM ADMISSION_SUBJECT 
        WHERE MAPPED_SUBECT_ID = @MappedSubjectId
        ORDER BY SUBJECT_NAME";

        SqlParameter[] param = {
        new SqlParameter("@MappedSubjectId", SqlDbType.Int)
        {
            Value = mappedSubjectId
        }
    };

        DataTable dt_data = new DataTable();

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.Add("@MappedSubjectId", SqlDbType.Int).Value = mappedSubjectId;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt_data);
                }
            }
        }

        gv_coursesubject.DataSource = dt_data;
        gv_coursesubject.DataBind();
    }
    protected void ddl_discipline_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_discipline.SelectedValue == "0")
            return;

        GetAllSubjects();         
        GetSelectedSubjects();    
    }
    protected void img_add_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btn = (ImageButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            int subjectId = Convert.ToInt32(gv_allsubjects.DataKeys[row.RowIndex].Value);
            TextBox txtSemester = (TextBox)row.FindControl("txtSemester");

            object semesterValue = DBNull.Value; // default

            if (txtSemester != null && !string.IsNullOrWhiteSpace(txtSemester.Text))
            {
                semesterValue = Convert.ToInt32(txtSemester.Text);
            }

            string query = @"UPDATE ADMISSION_SUBJECT SET MAPPED_SUBECT_ID=@MAPPED_SUBECT_ID, SEMESTER=@SEMESTER WHERE SUBJECT_ID=@SUBJECT_ID";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@MAPPED_SUBECT_ID", SqlDbType.Int).Value = Convert.ToInt32(ddl_discipline.SelectedValue);
                cmd.Parameters.Add("@SEMESTER", SqlDbType.Int).Value = semesterValue;
                cmd.Parameters.Add("@SUBJECT_ID", SqlDbType.Int).Value = subjectId;
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            // Refresh both grids
            GetAllSubjects();
            GetSelectedSubjects();
        }
        catch (Exception ex)
        {
            Response.Write("<script>alert('Error: " + ex.Message.Replace("'", "") + "')</script>");
        }
    }

    protected void img_remove_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btn = (ImageButton)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            int subjectId = Convert.ToInt32(
                gv_coursesubject.DataKeys[row.RowIndex].Value);

            string query = "UPDATE ADMISSION_SUBJECT SET MAPPED_SUBECT_ID=@MAPPED_SUBECT_ID WHERE SUBJECT_ID=@SUBJECT_ID";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@MAPPED_SUBECT_ID", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@SUBJECT_ID", SqlDbType.Int).Value = subjectId;
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            GetAllSubjects();
            GetSelectedSubjects();
        }
        catch (Exception ex)
        {
            Response.Write("<script>alert('Error: " + ex.Message.Replace("'", "") + "')</script>");
        }
    }
}