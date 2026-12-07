using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class AdmissionTypeSubject : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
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
            ddl_part.Items.Clear();

            for (int i = 1; i <= 8; i++)
            {
                ddl_part.Items.Add(new ListItem(i.ToString(), i.ToString()));
            }

            uiHelper.setExamClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
            uiHelper.setSujectType(ddl_type);
            SetGroup();
            GetTypeSubject();
        }
    }
    protected void GetAllSubject(List<int> excludedSubjectIds)
    {
        try
        {
            if (ddl_admissionclass.SelectedValue != "0")
            {
                string baseQuery = @"
            SELECT SUBJECT_ID, SUBJECT_NAME 
            FROM ADMISSION_SUBJECT 
            WHERE 1 = 1 ";

                // Build dynamic NOT IN clause
                string notInClause = string.Empty;

                if (excludedSubjectIds != null && excludedSubjectIds.Any())
                {
                    string paramList = string.Join(",", excludedSubjectIds);
                    notInClause = @" AND SUBJECT_ID NOT IN (" + paramList + ")";
                }

                string finalQuery = baseQuery + notInClause + " ORDER BY SUBJECT_NAME";

                using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
                using (SqlCommand cmd = new SqlCommand(finalQuery, conn))
                {
                    cmd.CommandType = CommandType.Text;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt_data = new DataTable();
                        da.Fill(dt_data);

                        gv_allsubjects.DataSource = dt_data;
                        gv_allsubjects.DataBind();
                    }
                }
            }
        }
        catch (Exception ee)
        {
            // Handle/log exception
        }
    }
     
    private void SetGroup()
    {
        ddl_group.Items.Clear();
        if (ddl_admissionclass.SelectedValue == "2")
        {
            ddl_group.Items.Insert(0, new ListItem("MATHS", "MATHS"));
            ddl_group.Items.Insert(1, new ListItem("BIO", "BIO"));
        }
        else
        {
            ddl_group.Items.Insert(0, new ListItem("COMMON", "COMMON"));
        }
    }

    protected void GetTypeSubject()
    {
        try
        {
            List<int> selectedSubjectIds = new List<int>();
            selectedSubjectIds.Clear();
            string str_where = "";
            int Semester = Convert.ToInt32(ddl_part.SelectedValue);
            int CourseId = Convert.ToInt32(ddl_admissionclass.SelectedValue);

            if (ddl_admissionclass.SelectedValue != "0")
            {
                if (ddl_combination.SelectedValue != "0")
                {
                    str_where = " AND STD.COMBINATION = @COMBINATION";
                }
                if ((Semester == 7 || Semester == 8) &&
                        (CourseId == 19 || CourseId == 20))
                {
                    str_where += " AND STD.DISCIPLINE = @DISCIPLINE";
                }
                string str_query = @"
            SELECT TS.SUBJECT_ID, TS.SUBJECT_NAME, TS.SUBJECT_TYPE, STD.SUBJECT_ID, STD.SUBJECT_TYPE_ID 
            FROM ADMISSION_TYPE_SUBJECT STD 
            INNER JOIN ADMISSION_SUBJECT TS ON STD.SUBJECT_ID = TS.SUBJECT_ID 
            WHERE STD.TYPE_ID = @TYPE_ID 
              AND STD.COURSE_ID = @COURSE_ID 
              AND STD.PART = @PART 
              AND STD.COMBINATION_GROUP = @COMBINATION_GROUP " + str_where + " ORDER BY TS.SUBJECT_NAME";

                using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
                using (SqlCommand cmd = new SqlCommand(str_query, conn))
                {
                    cmd.CommandType = CommandType.Text;

                    cmd.Parameters.Add("@TYPE_ID", SqlDbType.Int).Value = Convert.ToInt32(ddl_type.SelectedValue);
                    cmd.Parameters.Add("@COURSE_ID", SqlDbType.Int).Value = CourseId;
                    cmd.Parameters.Add("@PART", SqlDbType.Int).Value = Semester;
                    cmd.Parameters.Add("@COMBINATION_GROUP", SqlDbType.VarChar, 20).Value = ddl_group.SelectedValue;

                    if (ddl_combination.SelectedValue != "0")
                        cmd.Parameters.Add("@COMBINATION", SqlDbType.VarChar, 20).Value = ddl_combination.SelectedValue;

                    if ((Semester == 7 || Semester == 8) &&
                        (CourseId == 19 || CourseId == 20))
                    {
                        cmd.Parameters.Add("@DISCIPLINE", SqlDbType.Int).Value = Convert.ToInt32(ddl_discipline.SelectedValue);
                    }

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt_data = new DataTable();
                        da.Fill(dt_data);

                        // Extract all SUBJECT_IDs into the list
                        selectedSubjectIds = dt_data.AsEnumerable()
                            .Select(row => Convert.ToInt32(row["SUBJECT_ID"]))
                            .Distinct()
                            .ToList();

                        gv_coursesubject.DataSource = dt_data;
                        gv_coursesubject.DataBind();
                    }
                }

                // Call GetAllSubject with the list of IDs
                GetAllSubject(selectedSubjectIds);
            }
        }
        catch (Exception ex)
        {
            // Handle/log exception
        }
    }
     
    protected void img_add_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btnsave = sender as ImageButton;
            GridViewRow gvrow = (GridViewRow)btnsave.NamingContainer;
            int CourseId = Convert.ToInt32(ddl_admissionclass.SelectedValue);

            string sub_id = HttpUtility.HtmlEncode(gv_allsubjects.DataKeys[gvrow.RowIndex].Values["SUBJECT_ID"].ToString());

            string str_query = @"
            INSERT INTO [dbo].[ADMISSION_TYPE_SUBJECT] 
                ([TYPE_ID], [SUBJECT_ID], [COURSE_ID], [PART], [COMBINATION_GROUP], [COMBINATION],DISCIPLINE) 
            VALUES 
                (@TYPE_ID, @SUBJECT_ID, @COURSE_ID, @PART, @COMBINATION_GROUP, @COMBINATION, @DISCIPLINE)";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            using (SqlCommand cmd = new SqlCommand(str_query, conn))
            {
                cmd.CommandType = CommandType.Text;

                cmd.Parameters.Add("@TYPE_ID", SqlDbType.Int).Value = Convert.ToInt32(ddl_type.SelectedValue);
                cmd.Parameters.Add("@SUBJECT_ID", SqlDbType.Int).Value = Convert.ToInt32(sub_id);
                cmd.Parameters.Add("@COURSE_ID", SqlDbType.Int).Value = CourseId;
                cmd.Parameters.Add("@PART", SqlDbType.Int).Value = Convert.ToInt32(ddl_part.SelectedValue);
                cmd.Parameters.Add("@COMBINATION_GROUP", SqlDbType.VarChar, 20).Value = ddl_group.SelectedValue;

                // Handle COMBINATION column: insert null if dropdown value is null/empty/zero
                if (string.IsNullOrWhiteSpace(ddl_combination.SelectedValue) || ddl_combination.SelectedValue == "0")
                {
                    cmd.Parameters.Add("@COMBINATION", SqlDbType.VarChar, 20).Value = DBNull.Value;
                }
                else
                {
                    cmd.Parameters.Add("@COMBINATION", SqlDbType.VarChar, 20).Value = ddl_combination.SelectedValue;
                }

                // Handle DISCIPLINE column: insert null if Semester is other than 7 or 8
                if ((ddl_part.SelectedValue == "7" || ddl_part.SelectedValue == "8") &&
                    (CourseId == 19 || CourseId == 20))
                {
                    cmd.Parameters.Add("@DISCIPLINE", SqlDbType.Int).Value = ddl_discipline.SelectedValue;
                }
                else
                {
                    cmd.Parameters.Add("@DISCIPLINE", SqlDbType.Int).Value = DBNull.Value;
                }

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            GetTypeSubject();
        }
        catch (Exception ex)
        {
            // Log or display error appropriately
            // Example: lblError.Text = "Error: " + ex.Message;
        }
    }

    protected void img_remove_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btnsave = sender as ImageButton;
            GridViewRow gvrow = (GridViewRow)btnsave.NamingContainer;

            int sub_id = Convert.ToInt32(
                gv_coursesubject.DataKeys[gvrow.RowIndex]["SUBJECT_TYPE_ID"]
            );

            string str_query = "DELETE FROM [dbo].[ADMISSION_TYPE_SUBJECT] WHERE SUBJECT_TYPE_ID = @SUBJECT_TYPE_ID";

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(str_query, con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@SUBJECT_TYPE_ID", sub_id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }

            GetTypeSubject(); // Refresh Grid
        }
        catch (Exception ex)
        {
            // Error dekhne ke liye (debug time me helpful)
            Response.Write(ex.Message);
        }
    }
     
    protected void ddl_type_SelectedIndexChanged(object sender, EventArgs e)
    { 
        GetTypeSubject();
    }

    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        SetGroup();

        GetTypeSubject();
        ddl_combination.Items.Clear();
        admissionHelper.setCombinationSubject(ddl_combination, ddl_admissionclass.SelectedValue);
        ddl_combination.Items.Insert(0, new ListItem("Select", "0"));
        GetDiscipline(Convert.ToInt32(ddl_admissionclass.SelectedValue));
    }

    protected void ddl_part_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetDiscipline(Convert.ToInt32(ddl_admissionclass.SelectedValue));
        GetTypeSubject();
    }

    private void GetDiscipline(int CourseId)
    {
        ddl_discipline.Items.Clear();
        if ((ddl_part.SelectedValue == "7" || ddl_part.SelectedValue == "8") &&
            (CourseId == 19 || CourseId == 20))
        {
            DataTable dtDiscipline = admissionHelper.GetDisciplineSubjects(CourseId);

            ddl_discipline.DataSource = dtDiscipline;
            ddl_discipline.DataTextField = "SUBJECT_NAME";
            ddl_discipline.DataValueField = "SUBJECT_ID";
            ddl_discipline.DataBind();
        }
    }

    protected void ddl_group_SelectedIndexChanged(object sender, EventArgs e)
    {

        GetTypeSubject();
    }

    protected void ddl_combination_SelectedIndexChanged(object sender, EventArgs e)
    {

        GetTypeSubject();
    }

    protected void ddl_discipline_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetTypeSubject();
    }

}
 