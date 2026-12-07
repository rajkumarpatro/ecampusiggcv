using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdmissionNumberEdit : System.Web.UI.Page
{
    AdmissionHelper admissionHelper = new AdmissionHelper();
    UIHelper uiHelper = new UIHelper();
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
            //admissionHelper.setAllSession(ddl_year);
            ddl_part.Items.Clear();
            for (int i = 1; i <= 8; i++)
            {
                ddl_part.Items.Add(new ListItem(i.ToString(), i.ToString()));
            }
            admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
            admissionHelper.setCombinationSubject(ddl_combination, ddl_admissionclass.SelectedValue);
            ddl_combination.Items.Insert(0, new ListItem("Select", "0"));
            
        }
    }
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        SearchList();
    }

    protected void imgbtn_edit_Click(object sender, EventArgs e)
    {
        try
        {
            ImageButton btn_update = sender as ImageButton;
            GridViewRow gvrow = (GridViewRow)btn_update.NamingContainer;
            string rid = gv_admission.DataKeys[gvrow.RowIndex].Values["REGISTRATION_ID"].ToString();
            string url = "AdmissionEditPersonalDetails.aspx?rid=" + uiHelper.encrypt(rid.ToString());
            string script = "window.open('" + url + "', '_blank');";
            ClientScript.RegisterStartupScript(this.GetType(), "OpenNewTab", script, true);
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in Edit')", true);
        }
    }

    protected void imgbtn_subject_Click(object sender, EventArgs e)
    {
        try
        {

            ImageButton btn_subject = sender as ImageButton;
            GridViewRow gvrow = (GridViewRow)btn_subject.NamingContainer;
            string rid = gv_admission.DataKeys[gvrow.RowIndex].Values["REGISTRATION_ID"].ToString();

            string url = "EditRecordSubjectBatch.aspx?rid=" + uiHelper.encrypt(rid.ToString());
            string script = "window.open('" + url + "', '_blank');";
            ClientScript.RegisterStartupScript(this.GetType(), "OpenNewTabSubject", script, true);

        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in Edit')", true);
        }
    }
    protected void SearchList()
    {
        try
        {
            string str_where = "";

            if (ddl_combination.SelectedValue != "0")
            {
                str_where += " AND A.COMBINATION='" + ddl_combination.SelectedValue + "'";
            }

            string str_query = @"SELECT A.REGISTRATION_YEAR, 
           A.REGISTRATION_ID, A.COMBINATION, A.COMBINATION_SUBJECTS, A.REGISTRATION_YEAR, 
            CASE 
                WHEN A.ROLL_NUMBER IS NULL 
                     THEN SUBSTRING(A.ADMISSION_NUMBER, 3, LEN(A.ADMISSION_NUMBER) - 2)
                ELSE A.ROLL_NUMBER 
            END AS ROLL_NUMBER,
            A.STUDENT_NAME, A.FATHERNAME, A.GENDER, A.CATEGORY, A.MOBILENO, 
            A.ADMISSION_NUMBER, C.CourseName
        FROM 
            ADMISSION A
        INNER JOIN 
            tbl_Course C ON A.COURSE_ID = C.CourseId
        WHERE  ADMISSION_CANCEL IS NULL
          AND ISNULL(FEES_PAID,'NO')='YES' 
          AND COURSE_ID=" + ddl_admissionclass.SelectedValue +
              //" AND A.REGISTRATION_YEAR=" + ddl_year.SelectedValue +
              " AND SEMESTER=" + ddl_part.SelectedValue + str_where +
              " ORDER BY A.ADMISSION_NUMBER";

            DataTable dt = new DataTable();
            string connectionString = Connection.My_Connection();  

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(str_query, connection))
                {
                    command.CommandType = CommandType.Text;

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            // Add extra column to mark duplicates/missing
            dt.Columns.Add("ROW_COLOR", typeof(string));

            // Find duplicates
            var duplicateGroups = dt.AsEnumerable()
                .Where(row => !string.IsNullOrWhiteSpace(row.Field<string>("ADMISSION_NUMBER")))
                .GroupBy(row => row.Field<string>("ADMISSION_NUMBER").Trim())
                .Where(g => g.Count() > 1)
                .SelectMany(g => g);

            foreach (DataRow row in dt.Rows)
            {
                string admNo = row["ADMISSION_NUMBER"].ToString();
                if (string.IsNullOrEmpty(admNo))
                {
                    row["ROW_COLOR"] = "YELLOW";
                }
                else if (duplicateGroups.Contains(row))
                {
                    row["ROW_COLOR"] = "RED";
                }
            }

            gv_admission.DataSource = dt;
            gv_admission.DataBind();
        }
        catch (Exception)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in Search')", true);
        }
    }

    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setCombinationSubject(ddl_combination, ddl_admissionclass.SelectedValue);
        ddl_combination.Items.Insert(0, new ListItem("Select", "0"));
    }

    protected void gv_admission_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string color = "";
            object colorObj = DataBinder.Eval(e.Row.DataItem, "ROW_COLOR");

            if (colorObj != null && colorObj != DBNull.Value)
            {
                color = colorObj.ToString();
            }

            if (color == "YELLOW")
            {
                e.Row.BackColor = System.Drawing.Color.LightYellow;
            }
            else if (color == "RED")
            {
                // Light red background
                e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#ffcccc");
            }
        }
    }


    protected void ddl_admissionclasstype_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
    }

    protected void imgbtn_save_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btnsave = sender as ImageButton;
            GridViewRow gvrow = (GridViewRow)btnsave.NamingContainer;

            TextBox txtname = gvrow.FindControl("txtEditAdmissionNumber") as TextBox;

            string newAdmissionNumber = txtname.Text.Trim();
            string reg_id = HttpUtility.HtmlEncode(gv_admission.DataKeys[gvrow.RowIndex].Values["REGISTRATION_ID"].ToString());

            if (string.IsNullOrEmpty(newAdmissionNumber))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Admission number cannot be empty.')", true);
                return;
            }

            string connStr = Connection.My_Connection();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Check if the new admission number already exists for another student
                string checkQuery = @"SELECT COUNT(*) 
                                  FROM ADMISSION 
                                  WHERE ADMISSION_NUMBER = @ADMISSION_NUMBER 
                                  AND REGISTRATION_ID != @REGISTRATION_ID";

                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@ADMISSION_NUMBER", newAdmissionNumber);
                    checkCmd.Parameters.AddWithValue("@REGISTRATION_ID", reg_id);

                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Admission number already exists.')", true);
                        return;
                    }
                }

                // If not exists, update the record
                string updateQuery = @"UPDATE ADMISSION 
                                   SET ADMISSION_NUMBER = @ADMISSION_NUMBER 
                                   WHERE REGISTRATION_ID = @REGISTRATION_ID";

                using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                {
                    updateCmd.Parameters.AddWithValue("@ADMISSION_NUMBER", newAdmissionNumber);
                    updateCmd.Parameters.AddWithValue("@REGISTRATION_ID", reg_id);

                    updateCmd.ExecuteNonQuery();
                }

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Record updated successfully.')", true);
            }

            // Optional: Rebind the GridView if needed
            //SearchList();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in update: " + ex.Message.Replace("'", "") + "')", true);
        }
    }
    //protected void imgbtn_roll_no_Click(object sender, ImageClickEventArgs e)
    //{
    //    try
    //    {
    //        ImageButton btnsave = sender as ImageButton;
    //        GridViewRow gvrow = (GridViewRow)btnsave.NamingContainer;

    //        TextBox txtname = gvrow.FindControl("txtEditRollNumber") as TextBox;

    //        string newAdmissionNumber = txtname.Text.Trim();
    //        string reg_id = HttpUtility.HtmlEncode(gv_admission.DataKeys[gvrow.RowIndex].Values["REGISTRATION_ID"].ToString());

    //        if (string.IsNullOrEmpty(newAdmissionNumber))
    //        {
    //            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Roll number cannot be empty.')", true);
    //            return;
    //        }

    //        string connStr = Connection.My_Connection();

    //        using (SqlConnection conn = new SqlConnection(connStr))
    //        {
    //            conn.Open();

    //            // Check if the new admission number already exists for another student
    //            string checkQuery = @"SELECT COUNT(*) 
    //                              FROM ADMISSION 
    //                              WHERE ROLL_NUMBER = @ROLL_NUMBER 
    //                              AND REGISTRATION_ID != @REGISTRATION_ID";

    //            using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
    //            {
    //                checkCmd.Parameters.AddWithValue("@ROLL_NUMBER", newAdmissionNumber);
    //                checkCmd.Parameters.AddWithValue("@REGISTRATION_ID", reg_id);

    //                int count = (int)checkCmd.ExecuteScalar();

    //                if (count > 0)
    //                {
    //                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Roll number already exists.')", true);
    //                    return;
    //                }
    //            }

    //            // If not exists, update the record
    //            string updateQuery = @"UPDATE ADMISSION 
    //                               SET ROLL_NUMBER = @ROLL_NUMBER 
    //                               WHERE REGISTRATION_ID = @REGISTRATION_ID";

    //            using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
    //            {
    //                updateCmd.Parameters.AddWithValue("@ROLL_NUMBER", newAdmissionNumber);
    //                updateCmd.Parameters.AddWithValue("@REGISTRATION_ID", reg_id);

    //                updateCmd.ExecuteNonQuery();
    //            }

    //            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Record updated successfully.')", true);
    //        }

    //        // Optional: Rebind the GridView if needed
    //        //SearchList();
    //    }
    //    catch (Exception ex)
    //    {
    //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error in update: " + ex.Message.Replace("'", "") + "')", true);
    //    }
    //}


}