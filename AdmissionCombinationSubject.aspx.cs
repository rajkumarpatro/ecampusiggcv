using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class AdmissionCombinationSubject : System.Web.UI.Page
{
    SqlParameter[] sp = null;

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
            CombinationStatus();
        }
    }

    protected void CombinationStatus()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand("SP_COMBINATION_SUBJECT_MAPPING_STATUS", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt_data = new DataTable();
                        da.Fill(dt_data);

                        gv_combination.DataSource = dt_data;
                        gv_combination.DataBind();
                    }
                }
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in Combination & Status " + ee.Message + "')", true);
        }
    }

    protected void GetAllSubject(int combinationId)
    {
        //Only chnage SUBJECT_ID NOT IN to Discipline = 1 AND SUBJECT_ID NOT IN
        try
        {
            string str_query = @"
            SELECT SUBJECT_ID, SUBJECT_NAME, SUBJECT_TYPE 
                FROM ADMISSION_SUBJECT 
                WHERE Discipline = 1   
                AND SUBJECT_ID NOT IN (
                SELECT SUBJECT_ID 
                FROM ADMISSION_COMBINATION_SUBJECT 
                WHERE COMBINATION_ID = @COMBINATION_ID
            ) 
            ORDER BY SUBJECT_NAME";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(str_query, conn))
                {
                    cmd.Parameters.AddWithValue("@COMBINATION_ID", combinationId);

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
            // Log error here
        }
    }

    protected void GetCourseSubject(int combinationId)
    {
        try
        {
            string str_query = @"
            SELECT SUBJECT_ID, SUBJECT_NAME, SUBJECT_TYPE 
            FROM ADMISSION_SUBJECT 
            WHERE SUBJECT_ID IN (
                SELECT SUBJECT_ID 
                FROM ADMISSION_COMBINATION_SUBJECT 
                WHERE COMBINATION_ID = @COMBINATION_ID
            ) 
            ORDER BY SUBJECT_NAME";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(str_query, conn))
                {
                    cmd.Parameters.AddWithValue("@COMBINATION_ID", combinationId);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt_data = new DataTable();
                        da.Fill(dt_data);

                        gv_coursesubject.DataSource = dt_data;
                        gv_coursesubject.DataBind();

                        
                    }
                }
            }
        }
        catch (Exception ee)
        {
            // Log error here
        }
    }

    protected void img_add_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btnsave = sender as ImageButton;
            GridViewRow gvrow = (GridViewRow)btnsave.NamingContainer;

            int sub_id = Convert.ToInt32(gv_allsubjects.DataKeys[gvrow.RowIndex]["SUBJECT_ID"].ToString());
            int combinationId = Convert.ToInt32(lbl_combination.Text);

             

            string str_query = @"
            INSERT INTO ADMISSION_COMBINATION_SUBJECT (COMBINATION_ID, SUBJECT_ID) 
            VALUES (@COMBINATION_ID, @SUBJECT_ID)";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(str_query, conn))
                {
                    cmd.Parameters.AddWithValue("@COMBINATION_ID", combinationId);
                    cmd.Parameters.AddWithValue("@SUBJECT_ID", sub_id);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
             

            CombinationStatus();
            GetAllSubject(combinationId);
            GetCourseSubject(combinationId);
        }
        catch (Exception ee)
        {
            // Log error here
        }
    }

    protected void img_remove_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btnsave = sender as ImageButton;
            GridViewRow gvrow = (GridViewRow)btnsave.NamingContainer;

            int sub_id = Convert.ToInt32(gv_coursesubject.DataKeys[gvrow.RowIndex]["SUBJECT_ID"]);
            int combinationId = Convert.ToInt32(lbl_combination.Text);

            string str_query = @"
            DELETE FROM ADMISSION_COMBINATION_SUBJECT 
            WHERE COMBINATION_ID = @COMBINATION_ID AND SUBJECT_ID = @SUBJECT_ID";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(str_query, conn))
                {
                    cmd.Parameters.AddWithValue("@COMBINATION_ID", combinationId);
                    cmd.Parameters.AddWithValue("@SUBJECT_ID", sub_id);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            CombinationStatus();
            GetAllSubject(combinationId);
            GetCourseSubject(combinationId);
        }
        catch (Exception ee)
        {
            // Log error here
        }
    }


    protected void lnk_combination_Click(object sender, EventArgs e)
    {
        LinkButton btnedit = sender as LinkButton;
        GridViewRow gvrow = (GridViewRow)btnedit.NamingContainer;

        lbl_combination.Text = gv_combination.DataKeys[gvrow.RowIndex].Values["COMBINATION_ID"].ToString();
        string combination = gv_combination.DataKeys[gvrow.RowIndex].Values["COMBINATION"].ToString();
        lbl_selectedCombination.Text = combination + " - "+ gv_combination.DataKeys[gvrow.RowIndex].Values["COMBINATION_SUBJECTS"].ToString();
        int combinationId = Convert.ToInt32(lbl_combination.Text);
        GetAllSubject(combinationId);
        GetCourseSubject(combinationId);

    }
}