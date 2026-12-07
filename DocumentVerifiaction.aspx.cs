using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class DocumentVerifiaction : System.Web.UI.Page
{
    AdmissionHelper admissionHelper = new AdmissionHelper();
    SendMsg msg = new SendMsg();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["admin"] == null)
            {
                Response.Redirect("adminlogin.aspx");
                return;
            }

            admissionHelper.setAdmissionAllClassType(ddl_admissionclasstype);
            admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);

            ddl_admissionclass.Items.Insert(0, new ListItem("Select", "0"));

            ddl_part.Items.Clear();
            ddl_part.Items.Insert(0, new ListItem("Select", "0"));

            for (int i = 1; i <= 8; i++)
            {
                ddl_part.Items.Add(new ListItem(i.ToString(), i.ToString()));
            }

            txt_ABCIDSearch.Text = "";
        }
    }

    // Helper method to get dynamic target table name
    private string GetTargetTable()
    {
        return "[dbo].[ADMISSION]";
    }

    protected void btn_search_Click(object sender, EventArgs e)
    {
        try
        {
            // 1. Semester Validation
            if (ddl_part.SelectedValue == "0" || string.IsNullOrEmpty(ddl_part.SelectedValue))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "semester", "alert('Please select semester.');", true);
                ddl_part.Focus();
                return;
            }

            string course = ddl_admissionclass.SelectedValue;
            string semester = ddl_part.SelectedValue;
            string regType = ddl_admissionclasstype.SelectedValue;
            string combination = ddl_combination.SelectedValue;
            string abcId = txt_ABCIDSearch.Text.Trim();
            string documentStatus = ddlVerifyStatus.SelectedValue;

            // Target table based on Regular vs PVT filter
            string targetTable = GetTargetTable();

            // Base Query Setup
            StringBuilder query = new StringBuilder();
            query.AppendFormat(@"
            SELECT REGISTRATION_ID, ABC_ID, DOCUMENT_ACCEPT, DOCUMENT_REASON, FEES_DUE_DATE, 
                   STUDENT_NAME, GENDER, DOB, FATHERNAME, CATEGORY, FEES_PAID, MOBILENO, MERIT_BY 
            FROM {0} 
            WHERE VERIFY = 1", targetTable);

             

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = conn;

                // Registration Type Filter
                if (regType != "0" && !string.IsNullOrEmpty(regType))
                {
                    query.Append(" AND UPPER(REGISTRATION_TYPE) = UPPER(@REGISTRATION_TYPE)");
                    cmd.Parameters.AddWithValue("@REGISTRATION_TYPE", regType);
                }

                // Course Filter
                int courseId;
                if (course != "0" && int.TryParse(course, out courseId))
                {
                    query.Append(" AND COURSE_ID = @COURSE_ID");
                    cmd.Parameters.AddWithValue("@COURSE_ID", courseId);
                }

                // Semester Filter
                int semesterId;
                if (int.TryParse(semester, out semesterId))
                {
                    query.Append(" AND SEMESTER = @SEMESTER");
                    cmd.Parameters.AddWithValue("@SEMESTER", semesterId);
                }

                // Combination Filter
                if (combination != "0" && !string.IsNullOrEmpty(combination))
                {
                    query.Append(" AND COMBINATION = @COMBINATION");
                    cmd.Parameters.AddWithValue("@COMBINATION", combination);
                }

                // ABC ID Filter
                if (!string.IsNullOrWhiteSpace(abcId))
                {
                    query.Append(" AND ABC_ID = @ABC_ID");
                    cmd.Parameters.AddWithValue("@ABC_ID", abcId);
                }

                // Document Status Filter
                if (documentStatus == "1")
                {
                    query.Append(" AND DOCUMENT_VERIFICATION = 'Yes'");
                }
                else if (documentStatus == "0")
                {
                    query.Append(" AND ISNULL(DOCUMENT_VERIFICATION, 'No') = 'No'");
                }

                query.Append(" ORDER BY STUDENT_NAME");

                cmd.CommandText = query.ToString();
                DataTable dt = new DataTable();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }

                grid_product.DataSource = dt;
                grid_product.DataBind();
            }
        }
        catch (Exception ex)
        {
            string safeMsg = ex.Message.Replace("'", @"\'").Replace("\r\n", " ");
            ScriptManager.RegisterStartupScript(this, GetType(), "err", "alert('" + safeMsg + "');", true);
        }
    }

    private void SaveRow(int rowIndex)
    {
        GridViewRow row = grid_product.Rows[rowIndex];

        int registrationId = Convert.ToInt32(grid_product.DataKeys[rowIndex].Value);

        DropDownList ddlAccept = (DropDownList)row.FindControl("ddlAccept");
        TextBox txtReason = (TextBox)row.FindControl("txtReason");
        TextBox txtFeesDueDate = (TextBox)row.FindControl("txtFeesDueDate");
        string studentName = grid_product.DataKeys[rowIndex].Values["STUDENT_NAME"].ToString();
        string mobileNumber = grid_product.DataKeys[rowIndex].Values["MOBILENO"].ToString();

        string accept = ddlAccept.SelectedValue;
        string verifyBy = Session["User_name"] != null ? Session["User_name"].ToString() : "";

        if (accept == "Yes" && string.IsNullOrWhiteSpace(txtFeesDueDate.Text))
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('Please select Fees Due Date.');", true);
            return;
        }

        string targetTable = GetTargetTable();

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand())
        {
            cmd.Connection = con;

            cmd.CommandText = string.Format(@"
                UPDATE {0}
                SET DOCUMENT_ACCEPT = @DOCUMENT_ACCEPT,
                    DOCUMENT_VERIFICATION = @DOCUMENT_VERIFICATION,
                    DOCUMENT_REASON = @DOCUMENT_REASON,
                    DOCUMENT_VERIFY_DATE = GETDATE(),
                    DOCUMENT_VERIFY_BY = CASE
                                            WHEN @DOCUMENT_VERIFICATION = 'Yes'
                                            THEN @DOCUMENT_VERIFY_BY
                                            ELSE NULL
                                         END,
                    FEES_DUE_DATE = @FEES_DUE_DATE
                WHERE REGISTRATION_ID = @REGISTRATION_ID", targetTable);

            cmd.Parameters.AddWithValue("@DOCUMENT_ACCEPT", accept);
            cmd.Parameters.AddWithValue("@DOCUMENT_VERIFICATION", accept);
            cmd.Parameters.AddWithValue("@DOCUMENT_REASON", txtReason.Text.Trim());
            cmd.Parameters.AddWithValue("@DOCUMENT_VERIFY_BY", verifyBy);
            cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

            cmd.Parameters.Add("@FEES_DUE_DATE", SqlDbType.DateTime);

            if (accept == "Yes")
            {
                cmd.Parameters["@FEES_DUE_DATE"].Value = Convert.ToDateTime(txtFeesDueDate.Text);
            }
            else
            {
                cmd.Parameters["@FEES_DUE_DATE"].Value = DBNull.Value;
            }

            con.Open();
            cmd.ExecuteNonQuery();

            // Send SMS after verification
            if (ddl_part.SelectedValue == "1" && accept == "Yes")
            {
                string message = @"Hi " + studentName + ", your application for " + ddl_admissionclass.SelectedItem.Text + " is verified, complete your registration form & pay fees via student portal https://ecampus.iggcv.com before " + txtFeesDueDate.Text + " to confirm admission. Your User Id and Password is your ABC ID. IGGCVC";
                msg.Send(message, mobileNumber, "1707178359169967014");
            }
            else if(ddl_part.SelectedValue == "3" && accept == "Yes" || ddl_part.SelectedValue == "5" && accept == "Yes")
            {
                string message = @"Hi " + studentName + ", your application for " + ddl_admissionclass.SelectedItem.Text + " is verified, complete your registration form & pay fees via student portal https://ecampus.iggcv.com before " + txtFeesDueDate.Text + " to confirm admission.";
                msg.Send(message, mobileNumber, "1707178359169967014");
            }
        }
    }

    protected void grid_product_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "SaveRow")
        {
            SaveRow(Convert.ToInt32(e.CommandArgument));
            btn_search_Click(null, null);
        }
    }

    protected void btnSaveAll_Click(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < grid_product.Rows.Count; i++)
            {
                GridViewRow row = grid_product.Rows[i];
                DropDownList ddlAccept = (DropDownList)row.FindControl("ddlAccept");
                TextBox txtFeesDueDate = (TextBox)row.FindControl("txtFeesDueDate");

                if (ddlAccept.SelectedValue == "Yes" && string.IsNullOrWhiteSpace(txtFeesDueDate.Text))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('Please select Fees Due Date for all verified students.');", true);
                    return;
                }
            }

            for (int i = 0; i < grid_product.Rows.Count; i++)
            {
                SaveRow(i);
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('All records saved successfully.');", true);
            btn_search_Click(null, null);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "err", "alert('" + ex.Message.Replace("'", "") + "');", true);
        }
    }

    
    protected void ddlVerifyStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        btn_search_Click(sender, e);
    }

    protected void ddl_admissionclasstype_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
    }

    protected void grid_product_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DropDownList ddlAccept = (DropDownList)e.Row.FindControl("ddlAccept");
            HiddenField hfAccept = (HiddenField)e.Row.FindControl("hfAccept");

            if (ddlAccept != null && hfAccept != null)
            {
                if (!string.IsNullOrEmpty(hfAccept.Value))
                {
                    ddlAccept.SelectedValue = hfAccept.Value;
                }
            }
        }
    }

    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_admissionclasstype.SelectedValue == "UG")
        {
            admissionHelper.setCombinationSubject(ddl_combination, ddl_admissionclass.SelectedValue);
            ddl_combination.Items.Insert(0, new ListItem("Select", "0"));
        }
    }
}