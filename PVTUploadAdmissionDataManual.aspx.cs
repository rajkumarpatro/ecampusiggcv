using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI.WebControls;
using System.Web.UI;
public partial class PVTUploadAdmissionDataManual : System.Web.UI.Page
{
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
            admissionHelper.setAdmissionAllClassType(ddl_admissionclasstype);
            uiHelper.setCategory(ddl_category);
            uiHelper.setGender(ddl_gender);
            admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
            //admissionHelper.setAllAdmissionPart(ddl_part);
            for (int i = 1; i <= 8; i++)
            {
                ddl_part.Items.Add(new ListItem(i.ToString(), i.ToString()));
            }

            CheckSem();
        }
    }

    private void ClearMyPage()
    {
        txt_fname.Text = "";
        txtabcdid.Text = "";
        txt_mname.Text = "";
        txt_password.Text = "";
        txt_rollnumber.Text = "";
        txt_studenName.Text = ""; 
        txt_mobile.Text = "";
        txt_emailid.Text = "";
        ddl_medium.Text = "";
        ddl_admitted.Text = "";
        msg.Visible = false;
    }
    
    protected void ddl_admissionclasstype_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
    }
     
    protected void btn_add_Click(object sender, EventArgs e)
    {
        string abcIdRaw = txtabcdid.Text;

        string abcId = Server.HtmlEncode(abcIdRaw);

        bool isEmptyOrBlank =
            string.IsNullOrEmpty(abcId)
            || abcId == "\u00A0";

        if (!isEmptyOrBlank && admissionHelper.IsAbcIdAlreadyAdmitted(abcId) && string.IsNullOrEmpty(lbl_id.Text))
        {
            ScriptManager.RegisterClientScriptBlock( this, this.GetType(), "", "alert('Record Already Exists')", true);

            return;
        }

        string regType = ddl_admissionclasstype.SelectedValue; 
        int courseId = Convert.ToInt32( ddl_admissionclass.SelectedValue); 
        int sem = Convert.ToInt32( ddl_part.SelectedValue); 
        bool isPGThirdSem = regType == "PG" && sem == 3; 
        bool isSeventhSemBCABCom = sem == 7 && (courseId == 21 || courseId == 22);

        if (regType == "UG" && sem == 7 && courseId != 21 && courseId != 22  && txt_marks_obtained.Text == "")
        {
            lbl_msg.ForeColor = System.Drawing.Color.Red; 
            lbl_msg.Text = "Please enter marks obtained"; 
            return;
        }

        int regId;

        if (!string.IsNullOrEmpty(lbl_id.Text))
        {
            regId = Convert.ToInt32(lbl_id.Text);
        }
        else
        {
            regId = admissionHelper.getId( "ADMISSION", "REGISTRATION_ID");
        }

        try
        {
            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                conn.Open();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string category = ddl_category.SelectedValue;
                        string gender = ddl_gender.SelectedValue;

                        using (SqlCommand cmd = new SqlCommand("SP_INSERT_OR_UPDATE_PVT_ADMISSION_BY_ADMIN", conn, transaction))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            // C# 5.0 Compatible Parameter Binding matching the SP sequence exactly
                            cmd.Parameters.Add("@REGISTRATION_TYPE", SqlDbType.VarChar, 10).Value = regType;
                            cmd.Parameters.Add("@REGISTRATION_ID", SqlDbType.Int).Value = regId;
                            cmd.Parameters.Add("@COURSE_ID", SqlDbType.Int).Value = courseId;
                            cmd.Parameters.Add("@SEMESTER", SqlDbType.Int).Value = sem;
                            cmd.Parameters.Add("@STUDENT_NAME", SqlDbType.VarChar, 200).Value = Server.HtmlEncode(txt_studenName.Text.ToUpper());
                            cmd.Parameters.Add("@FATHERNAME", SqlDbType.VarChar, 200).Value = Server.HtmlEncode(txt_fname.Text.ToUpper());
                            cmd.Parameters.Add("@MOTHERNAME", SqlDbType.VarChar, 200).Value = Server.HtmlEncode(txt_mname.Text.ToUpper());
                            cmd.Parameters.Add("@GENDER", SqlDbType.VarChar, 10).Value = gender;
                            cmd.Parameters.Add("@CATEGORY", SqlDbType.VarChar, 50).Value = category;

                            // C# 5.0 compatible null check for dropdown/textbox fields
                            object studyMediumVal = (ddl_medium.SelectedValue == "") ? DBNull.Value : (object)ddl_medium.SelectedValue;
                            cmd.Parameters.Add("@STUDY_MEDIUM", SqlDbType.VarChar, 20).Value = studyMediumVal;

                            cmd.Parameters.Add("@ABC_ID", SqlDbType.VarChar, 50).Value = Server.HtmlEncode(txtabcdid.Text.ToUpper());
                            cmd.Parameters.Add("@ROLL_NUMBER", SqlDbType.VarChar, 50).Value = txt_rollnumber.Text;

                            object mobileVal = (txt_mobile.Text.Trim() == "") ? DBNull.Value : (object)Server.HtmlEncode(txt_mobile.Text);
                            cmd.Parameters.Add("@MOBILENO", SqlDbType.VarChar, 20).Value = mobileVal;

                            object emailVal = (txt_emailid.Text.Trim() == "") ? DBNull.Value : (object)Server.HtmlEncode(txt_emailid.Text);
                            cmd.Parameters.Add("@E_MAIL", SqlDbType.VarChar, 150).Value = emailVal;

                            cmd.Parameters.Add("@PASSWORD", SqlDbType.VarChar, 50).Value = Server.HtmlEncode(txt_password.Text);
                            cmd.Parameters.Add("@SECTION_ID", SqlDbType.Int).Value = DBNull.Value;
                            cmd.Parameters.Add("@BATCH_ID", SqlDbType.Int).Value = DBNull.Value;

                            cmd.ExecuteNonQuery();
                        }
                        transaction.Commit();

                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Record Add/Edit Successfully')", true);

                        ClearMyPage();
                        getDetail();
                    }
                    catch (Exception innerEx)
                    {
                        transaction.Rollback();
                        lbl_msg.ForeColor = System.Drawing.Color.Red;
                        lbl_msg.Text = innerEx.Message;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lbl_msg.ForeColor = System.Drawing.Color.Red; 
            lbl_msg.Text = ex.Message;
        }
    }


    protected void getDetail()
    {
        string str_query = "";

        if (ddl_admitted.SelectedValue == "YES")
            str_query = " AND FEES_PAID='YES' AND ADMISSION_CANCEL IS NULL";

        try
        {
            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {

                string query = @"SELECT 
                                [REGISTRATION_ID], 
                                MARKS, 
                                STUDY_MEDIUM, 
                                MOBILENO, 
                                E_MAIL, 
                                REGISTRATION_TYPE, 
                                COURSE_ID, 
                                PASSWORD, 
                                [STUDENT_NAME], 
                                [FATHERNAME], 
                                [MOTHERNAME], 
                                [GENDER], 
                                [CATEGORY], 
                                [ABC_ID], 
                                [FEES_DUE_DATE],
                                [ROLL_NUMBER] 
                             FROM [dbo].[PVT_ADMISSION] 
                             WHERE REGISTRATION_YEAR = @REGISTRATION_YEAR 
                             AND COURSE_ID = @COURSE_ID 
                             AND SEMESTER = @SEMESTER "
                                 + str_query +
                                 " ORDER BY STUDENT_NAME";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@REGISTRATION_YEAR", admissionHelper.enabledSession());
                    cmd.Parameters.AddWithValue("@COURSE_ID", Convert.ToInt32(ddl_admissionclass.SelectedValue));
                    cmd.Parameters.AddWithValue("@SEMESTER", Convert.ToInt32(ddl_part.SelectedValue));

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            grid_record.DataSource = dt;
                            grid_record.DataBind();
                            lbl_msg.Text = "";
                        }
                        else
                        {
                            grid_record.DataSource = null;
                            grid_record.DataBind();
                            lbl_msg.Text = "No record found.";
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lbl_msg.Text = "Error in search: " + ex.Message;
        }
    }

    protected void imgbtn_edit_Click(object sender, ImageClickEventArgs e)
    { 
        ImageButton btnedit = sender as ImageButton;
        GridViewRow row = (GridViewRow)btnedit.NamingContainer;
        int index = row.RowIndex;
         
        lbl_id.Text = grid_record.DataKeys[index].Values["REGISTRATION_ID"].ToString();
         
        object rollVal = grid_record.DataKeys[index].Values["ROLL_NUMBER"];
        txt_rollnumber.Text = (rollVal != null) ? rollVal.ToString() : "";
         
        Label lblName = row.FindControl("lbl_StudentName") as Label;
        if (lblName != null)
        {
            txt_studenName.Text = lblName.Text.Trim();
        }

        Label lblGender = row.FindControl("lbl_Gender") as Label;
        if (lblGender != null && ddl_gender.Items.FindByValue(lblGender.Text.Trim()) != null)
        {
            ddl_gender.SelectedValue = lblGender.Text.Trim();
        }
         
        txtabcdid.Text = GetCellText(row, 4);
        txt_fname.Text = GetCellText(row, 5);
        txt_mname.Text = GetCellText(row, 6);
        txt_password.Text = GetCellText(row, 10);
        txt_mobile.Text = GetCellText(row, 12);
        txt_emailid.Text = GetCellText(row, 13);

        // 4. Dropdowns fill karna
        string category = GetCellText(row, 8);
        if (ddl_category.Items.FindByValue(category) != null)
        {
            ddl_category.SelectedValue = category;
        }

        string medium = GetCellText(row, 11).ToUpper();
        if (ddl_medium.Items.FindByValue(medium) != null)
        {
            ddl_medium.SelectedValue = medium;
        }
    }
 

    private string GetCellText(GridViewRow row, int cellIndex)
    {
        return row.Cells[cellIndex].Text.Replace("&nbsp;", "").Trim();
    }


    protected void btnsearch_Click(object sender, EventArgs e)
    {
        getDetail();
    }

    protected void ddl_part_SelectedIndexChanged(object sender, EventArgs e)
    {
        CheckSem();
    }

    private void CheckSem()
    {
        if (ddl_admissionclasstype.SelectedValue == "UG" && ddl_part.SelectedValue == "7")
        {
            dvSeventhSem.Visible = true;
        }
        else
        {
            dvSeventhSem.Visible = false;
        }
    }

}