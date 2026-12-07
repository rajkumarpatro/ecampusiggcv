using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdmissionCombination : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    AdmissionHelper admissionHelper = new AdmissionHelper();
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
            uiHelper.setExamClass(ddl_admissionclass, "UG");
            uiHelper.setGroup(ddl_group);
            admissionHelper.setSection(ddl_section); 
            ClearMyPage();
            txt_codenumber.Text = "";
            SetGroup(); // first time load ke liye 
        }
    }
    protected void ClearMyPage()
    {
        GetDetails();
        txt_totalhp.Value = "";
        txt_codenumber.Text = "";
        txt_codenumber.Text = "";
        btn_submit.Visible = true;
        btn_edit.Visible = false;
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

    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        SetGroup(); 
    }
    

    protected void GetDetails()
    {
        try
        {
            string str_query = @"SELECT dbo.TBL_COMBINATION.COMBINATION_ID, dbo.TBL_COMBINATION.COMBINATION, dbo.TBL_COMBINATION.Non_PR_Fees, dbo.TBL_COMBINATION.PR_Fees, COMBINATION_CODE_NUMBER, COMBINATION_GROUP, dbo.tbl_Course.CourseName, 
                                COURSE_ID, COMBINATION_SUBJECTS, ISNULL(dbo.TBL_COMBINATION.SECTION_ID,0) as SECTION_ID, [dbo].[TBL_SECTION].SECTION, COMBINATION_ENABLE 
                                FROM dbo.TBL_COMBINATION INNER JOIN
                                dbo.tbl_Course ON dbo.TBL_COMBINATION.COURSE_ID = dbo.tbl_Course.CourseId
                                LEFT OUTER JOIN [TBL_SECTION] ON TBL_COMBINATION.SECTION_ID=[dbo].[TBL_SECTION].SECTION_ID
                                where dbo.TBL_COMBINATION.COMBINATION_ID<>0 and COMBINATION_SUBJECTS IS NOT NULL ORDER BY coursename, dbo.TBL_COMBINATION.COMBINATION";
            DataTable dt_data = new DataTable();

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(str_query, con))
                {
                    cmd.CommandType = CommandType.Text;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt_data);
                    }
                }
            }

            grid_product.DataSource = dt_data;
            grid_product.DataBind();

        }
        catch (Exception ee)
        {

        }
    }

    protected void btn_UpdateFees_Click(object sender, EventArgs e)
    {
        try
        { 
            Button btn = (Button)sender;
            GridViewRow row = (GridViewRow)btn.NamingContainer;
             
            int combinationId = Convert.ToInt32(grid_product.DataKeys[row.RowIndex].Values["COMBINATION_ID"]);
             
            TextBox txtPRFees = (TextBox)row.FindControl("txt_PR_Fees");
            TextBox txtNonPRFees = (TextBox)row.FindControl("txt_Non_PR_Fees");
             
            decimal prFees = 0;
            if (txtPRFees != null)
            {
                decimal.TryParse(txtPRFees.Text, out prFees);
            }

            decimal nonPrFees = 0;
            if (txtNonPRFees != null)
            {
                decimal.TryParse(txtNonPRFees.Text, out nonPrFees);
            }

            string updateQuery = @"UPDATE dbo.TBL_COMBINATION 
                               SET PR_Fees = @PR_Fees, Non_PR_Fees = @Non_PR_Fees 
                               WHERE COMBINATION_ID = @COMBINATION_ID";

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                {
                    cmd.Parameters.AddWithValue("@PR_Fees", prFees);
                    cmd.Parameters.AddWithValue("@Non_PR_Fees", nonPrFees);
                    cmd.Parameters.AddWithValue("@COMBINATION_ID", combinationId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            GetDetails();
        }
        catch (Exception ex)
        {
            // Log or handle error here
        }
    }

    protected void lnk_enabledisable_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton lnkupdate = sender as LinkButton;
            GridViewRow gvrow = (GridViewRow)lnkupdate.NamingContainer;

            string newStatus = (lnkupdate.Text == "YES") ? "NO" : "YES";
            int courseId = Convert.ToInt32(grid_product.DataKeys[gvrow.RowIndex].Values["COMBINATION_ID"]);

            string query = "UPDATE TBL_COMBINATION SET COMBINATION_ENABLE = @COMBINATION_ENABLE WHERE COMBINATION_ID = @COMBINATION_ID";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@COMBINATION_ENABLE", newStatus);
                cmd.Parameters.AddWithValue("@COMBINATION_ID", courseId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Updated successfully')", true);

            GetDetails();
        }
        catch (Exception ex)
        {
            // Log the exception or show a meaningful message
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error: " + ex.Message + "')", true);
        }
    }
    protected void ddl_filter_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetDetails();
    }
    protected void imgbtn_edit_Click(object sender, ImageClickEventArgs e)
    {
        ImageButton btnedit = sender as ImageButton;
        GridViewRow gvrow = (GridViewRow)btnedit.NamingContainer;

        lbl_id.Text = grid_product.DataKeys[gvrow.RowIndex].Values["COMBINATION_ID"].ToString();
        string section = grid_product.DataKeys[gvrow.RowIndex].Values["SECTION_ID"].ToString();
        string combinationGroup = grid_product.DataKeys[gvrow.RowIndex].Values["COMBINATION_GROUP"].ToString();

        if (section != "0") ddl_section.SelectedValue = section.ToString();

        txt_totalhp.Value = gvrow.Cells[3].Text;
        txt_codenumber.Text = gvrow.Cells[4].Text;
        lbl_oldCode.Text = gvrow.Cells[4].Text;
        txt_subject.Value = gvrow.Cells[5].Text;
        ddl_admissionclass.SelectedValue = grid_product.DataKeys[gvrow.RowIndex].Values["COURSE_ID"].ToString();
        if (ddl_group.Items.FindByValue(combinationGroup) != null)
        {
            ddl_group.SelectedValue = combinationGroup;
        }

        btn_edit.Visible = true;
        btn_submit.Visible = false;
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        if (IsCombinationCodeExists(txt_codenumber.Text))
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('This combination is already exist')", true);
            return;
        }

        try
        {
            int combinationId = op.generate_id_sql("SELECT ISNULL(MAX(COMBINATION_ID), 0) FROM TBL_COMBINATION");

            string query = @"INSERT INTO TBL_COMBINATION 
                         (COMBINATION_ID, COMBINATION, COURSE_ID, COMBINATION_SUBJECTS, COMBINATION_ENABLE, SECTION_ID, COMBINATION_GROUP, COMBINATION_CODE_NUMBER)
                         VALUES 
                         (@COMBINATION_ID, @COMBINATION, @COURSE_ID, @COMBINATION_SUBJECTS, 'YES', @SECTION_ID, @COMBINATION_GROUP, @COMBINATION_CODE_NUMBER)";

            SqlParameter[] parameters = GetCombinationParameters(combinationId);

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddRange(parameters);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Combination code Added Successfully')", true);
            ClearMyPage();

            Response.Redirect("AdmissionCombination.aspx");
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error: " + ex.Message + "')", true);
        }
    }

    private bool IsCombinationCodeExists(string newCode, string existingCode = null)
    {
        // If the code hasn’t changed, it's not a duplicate
        if (!string.IsNullOrWhiteSpace(existingCode) && newCode.Equals(existingCode, StringComparison.OrdinalIgnoreCase))
            return false;

        string query = "SELECT COUNT(1) FROM TBL_COMBINATION WHERE COMBINATION_CODE_NUMBER = @Code AND COMBINATION_CODE_NUMBER IS NOT NULL";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@Code", newCode);
            conn.Open();
            int count = (int)cmd.ExecuteScalar();
            return count > 0;
        }
    }

    protected void btn_edit_Click(object sender, EventArgs e)
    {
        string newCode = txt_codenumber.Text;
        string oldCode = lbl_oldCode.Text;
        if (IsCombinationCodeExists(newCode, oldCode))
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('This combination code already exists')", true);
            return;
        }

        try
        {
            string query = @"UPDATE TBL_COMBINATION 
                         SET COMBINATION = @COMBINATION,
                             COURSE_ID = @COURSE_ID,
                             COMBINATION_SUBJECTS = @COMBINATION_SUBJECTS,
                             SECTION_ID = @SECTION_ID,
                             COMBINATION_GROUP = @COMBINATION_GROUP,
                             COMBINATION_CODE_NUMBER = @COMBINATION_CODE_NUMBER
                         WHERE COMBINATION_ID = @COMBINATION_ID";

            int combinationId = Convert.ToInt32(lbl_id.Text);
            SqlParameter[] parameters = GetCombinationParameters(combinationId);

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddRange(parameters);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Combination Details Updated Successfully')", true);
            ClearMyPage();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error: " + ex.Message + "')", true);
        }
    }

    private SqlParameter[] GetCombinationParameters(int? combinationId = null)
    {
        List<SqlParameter> parameters = new List<SqlParameter>();

        if (combinationId.HasValue)
        {
            parameters.Add(new SqlParameter("@COMBINATION_ID", SqlDbType.Int) { Value = combinationId.Value });
        }

        parameters.Add(new SqlParameter("@COMBINATION", SqlDbType.NVarChar, 200)
        {
            Value = Server.HtmlEncode(txt_totalhp.Value)
        });

        parameters.Add(new SqlParameter("@COURSE_ID", SqlDbType.Int)
        {
            Value = Convert.ToInt32(ddl_admissionclass.SelectedValue)
        });

        parameters.Add(new SqlParameter("@COMBINATION_SUBJECTS", SqlDbType.NVarChar, 200)
        {
            Value = Server.HtmlEncode(txt_subject.Value)
        });

        parameters.Add(new SqlParameter("@SECTION_ID", SqlDbType.Int)
        {
            Value = ddl_section.SelectedValue == "NULL" ? (object)DBNull.Value : Convert.ToInt32(ddl_section.SelectedValue)
        });

        parameters.Add(new SqlParameter("@COMBINATION_GROUP", SqlDbType.VarChar, 20)
        {
            Value = Server.HtmlEncode(ddl_group.SelectedValue)
        });

        parameters.Add(new SqlParameter("@COMBINATION_CODE_NUMBER", SqlDbType.VarChar, 20)
        {
            Value = Server.HtmlEncode(txt_codenumber.Text)
        });

        return parameters.ToArray();
    }

}