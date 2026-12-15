using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
 
public partial class AdmissionApproveStatus : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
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
            if (!IsPostBack)
            {
                admissionHelper.setAdmissionAllClassType(ddl_admissionclasstype);

                admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
                ddl_admissionclass.Items.Insert(0, new ListItem("Select", "0"));
                for (int i = 1; i <= 8; i++)
                {
                    ddl_part.Items.Add(new ListItem(i.ToString(), i.ToString()));
                }
            }

        }

    }

    protected void ClearMyPage()
    {


    }



    protected void grid_product_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "EditRow")
        {
            string abcId = e.CommandArgument.ToString();
            ScriptManager.RegisterClientScriptBlock(this, GetType(), "", "alert('Edit ABC_ID: " + abcId + "')", true);
        }

        if (e.CommandName == "UpdateRow")
        {
            try
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = grid_product.Rows[rowIndex];

                string REGISTRATION_ID = grid_product.DataKeys[rowIndex].Values["REGISTRATION_ID"].ToString();
                int SEMESTER = Convert.ToInt32(grid_product.DataKeys[rowIndex].Values["SEMESTER"]);

                TextBox txtFeesDifference = (TextBox)row.FindControl("txtFeesDifference");
                TextBox txtSettlementDate = (TextBox)row.FindControl("txtSettlementDate");
                DropDownList ddlSettlementStatus = (DropDownList)row.FindControl("ddlSettlementStatus");
                DropDownList ddlSettlementMode = (DropDownList)row.FindControl("ddlSettlementMode");

                decimal feesDiff;
                object feesDiffParam = decimal.TryParse(txtFeesDifference.Text.Trim(), out feesDiff) ? (object)feesDiff : DBNull.Value;

                DateTime settlementDate;
                object settlementDateParam = DateTime.TryParse(txtSettlementDate.Text.Trim(), out settlementDate) ? (object)settlementDate : DBNull.Value;

                object settlementStatusParam = string.IsNullOrEmpty(ddlSettlementStatus.SelectedValue) ? (object)DBNull.Value : ddlSettlementStatus.SelectedValue;
                object settlementModeParam = string.IsNullOrEmpty(ddlSettlementMode.SelectedValue) ? (object)DBNull.Value : ddlSettlementMode.SelectedValue;

                string query = @"UPDATE ADMISSION_SEMESTER SET
                                FEES_DIFFERENCE_AMOUNT = @FEES_DIFFERENCE_AMOUNT,
                                SETTLEMENT_DATE = @SETTLEMENT_DATE,
                                SETTLEMENT_STATUS = @SETTLEMENT_STATUS,
                                SETTLEMENT_MODE = @SETTLEMENT_MODE
                             WHERE REGISTRATION_ID = @REGISTRATION_ID
                               AND SEMESTER = @SEMESTER";

                using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@FEES_DIFFERENCE_AMOUNT", SqlDbType.Decimal).Value = feesDiffParam;
                    cmd.Parameters.Add("@SETTLEMENT_DATE", SqlDbType.Date).Value = settlementDateParam;
                    cmd.Parameters.Add("@SETTLEMENT_STATUS", SqlDbType.VarChar, 50).Value = settlementStatusParam;
                    cmd.Parameters.Add("@SETTLEMENT_MODE", SqlDbType.VarChar, 50).Value = settlementModeParam;
                    cmd.Parameters.Add("@REGISTRATION_ID", SqlDbType.VarChar, 50).Value = REGISTRATION_ID;
                    cmd.Parameters.Add("@SEMESTER", SqlDbType.Int).Value = SEMESTER;

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        btn_search_Click(null, EventArgs.Empty);
                        ScriptManager.RegisterClientScriptBlock(this, GetType(), "", "alert('Record updated successfully.');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, GetType(), "", "alert('No matching semester record found.');", true);
                    }
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message.Replace("\\", "\\\\").Replace("'", "\\'");
                ScriptManager.RegisterClientScriptBlock(this, GetType(), "", "alert('Error: " + error + "');", true);
            }
        }
    }

    protected void grid_product_PG_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "EditRow")
        {
            string abcId = e.CommandArgument.ToString();
            ScriptManager.RegisterClientScriptBlock(this, GetType(), "", "alert('Edit ABC_ID: " + abcId + "')", true);
        }
    }


    protected void btn_search_Click(object sender, EventArgs e)
    {
        try
        {
            string course = ddl_admissionclass.SelectedValue;
            string semester = ddl_part.SelectedValue;
            string regType = ddl_admissionclasstype.SelectedValue;
            string combination = ddl_combination.SelectedValue;
            string feesStatus = ddlFeesStatus.SelectedValue;
            string sp_name = ddl_admissionclasstype.SelectedValue == "UG" ? "SP_GET_VERIFIED_STUDENT_SUBJECTS" : "SP_GET_PG_VERIFIED_STUDENT_SUBJECTS";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(sp_name, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                     
                    cmd.Parameters.AddWithValue("@REGISTRATION_TYPE", string.IsNullOrEmpty(regType) ? "0" : regType);
                    cmd.Parameters.AddWithValue("@COURSE_ID", string.IsNullOrEmpty(course) ? "0" : course);
                    cmd.Parameters.AddWithValue("@SEMESTER", string.IsNullOrEmpty(semester) ? "0" : semester);
                    cmd.Parameters.AddWithValue("@COMBINATION", string.IsNullOrEmpty(combination) ? "0" : combination);

                    if (feesStatus == "YES" || feesStatus == "NO")
                        cmd.Parameters.AddWithValue("@FEES_STATUS", feesStatus);
                    else
                        cmd.Parameters.AddWithValue("@FEES_STATUS", DBNull.Value);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (sp_name == "SP_GET_VERIFIED_STUDENT_SUBJECTS")
                        {
                            grid_product.Visible = true;
                            grid_product.DataSource = dt;
                            grid_product.DataBind();

                            grid_product_PG.Visible = false;
                            grid_product_PG.DataSource = null;
                            grid_product_PG.DataBind();
                        }
                        else
                        {
                            grid_product_PG.Visible = true;
                            grid_product_PG.DataSource = dt;
                            grid_product_PG.DataBind();

                            grid_product.Visible = false;
                            grid_product.DataSource = null;
                            grid_product.DataBind();
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(
                this,
                this.GetType(),
                "",
                "alert('Error : " + ex.Message.Replace("'", "") + "');",
                true);
        }
    }
    protected void ddlVerifyStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        btn_search_Click(sender, e);
    }

    protected void imgbtn_edit_Click(object sender, ImageClickEventArgs e)
    {

    }

    protected void lnk_Compulsory_Click(object sender, EventArgs e)
    {
    }
     
    protected void ddl_admissionclasstype_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
    }
    protected void ddl_part_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setCombinationSubject(ddl_combination, ddl_admissionclass.SelectedValue);
        ddl_combination.Items.Insert(0, new ListItem("Select", "0"));
    }
    protected void ddlFeesStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        btn_search_Click(sender, e);
    }

    private DataTable GetStudentData()
    {
        string sp_name = ddl_admissionclasstype.SelectedValue == "UG"
            ? "SP_ADMISSION_STUDENT_EXPORT_FEES_PAID_OR_NOT"
            : "SP_ADMISSION_PG_STUDENT_EXPORT_FEES_PAID_OR_NOT";

        DataTable dt = new DataTable();

        object regType = (string.IsNullOrWhiteSpace(ddl_admissionclasstype.SelectedValue) || ddl_admissionclasstype.SelectedValue == "0")
            ? (object)DBNull.Value
            : ddl_admissionclasstype.SelectedValue.Trim();

        int parsedCourseId = 0;
        object courseId = (int.TryParse(ddl_admissionclass.SelectedValue, out parsedCourseId) && parsedCourseId > 0)
            ? (object)parsedCourseId
            : (object)DBNull.Value;

        int parsedSemester = 0;
        object semester = (int.TryParse(ddl_part.SelectedValue, out parsedSemester) && parsedSemester > 0)
            ? (object)parsedSemester
            : (object)DBNull.Value;

        string feesStatus = string.IsNullOrWhiteSpace(ddlFeesStatus.SelectedValue)
            ? "ALL"
            : ddlFeesStatus.SelectedValue.Trim();

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(sp_name, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@REGISTRATION_TYPE", SqlDbType.NVarChar, 20).Value = regType;
                cmd.Parameters.Add("@COURSE_ID", SqlDbType.Int).Value = courseId;
                cmd.Parameters.Add("@SEMESTER", SqlDbType.Int).Value = semester;
                cmd.Parameters.Add("@FEES_STATUS", SqlDbType.NVarChar, 10).Value = feesStatus;

                if (sp_name == "SP_ADMISSION_STUDENT_EXPORT_FEES_PAID_OR_NOT")
                {
                    // Replace DBNull.Value with your combination dropdown value if you have one
                    object combination = DBNull.Value;
                    cmd.Parameters.Add("@COMBINATION", SqlDbType.NVarChar, 100).Value = combination;
                }

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }

        return dt;
    }

    protected void btnExportExcel_Click(object sender, EventArgs e)
    {
        DataTable dt = GetStudentData();

        if (dt == null || dt.Rows.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('No Data Found');", true);
            return;
        }

        string classType = string.IsNullOrWhiteSpace(ddl_admissionclasstype.SelectedValue) || ddl_admissionclasstype.SelectedValue == "0"
            ? "ALL"
            : ddl_admissionclasstype.SelectedValue.Trim();

        string semesterPart = string.IsNullOrWhiteSpace(ddl_part.SelectedValue) || ddl_part.SelectedValue == "0"
            ? "AllSem"
            : "Sem" + ddl_part.SelectedValue.Trim();

        string feesPart = string.IsNullOrWhiteSpace(ddlFeesStatus.SelectedValue)
            ? "ALL"
            : ddlFeesStatus.SelectedValue.Trim();

        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmm");
        string fileName = string.Format("Admission_{0}_{1}_Fees-{2}_{3}.xls", classType, semesterPart, feesPart, timestamp);

        GridView gv = new GridView();
        gv.AutoGenerateColumns = true;
        gv.DataSource = dt;
        gv.DataBind();

        // Prevent Excel from turning long IDs/numbers into scientific notation
        for (int i = 0; i < gv.Rows.Count; i++)
        {
            for (int j = 0; j < gv.Rows[i].Cells.Count; j++)
            {
                string cellText = Server.HtmlDecode(gv.Rows[i].Cells[j].Text).Trim();
                long numericValue = 0;
                if (cellText.Length >= 10 && long.TryParse(cellText, out numericValue))
                {
                    gv.Rows[i].Cells[j].Attributes.Add("style", "mso-number-format:\\@;");
                }
            }
        }

        string gridHtml = "";
        using (StringWriter sw = new StringWriter())
        {
            using (HtmlTextWriter hw = new HtmlTextWriter(sw))
            {
                gv.HeaderStyle.BackColor = System.Drawing.Color.LightGray;
                gv.HeaderStyle.Font.Bold = true;
                gv.RenderControl(hw);
                gridHtml = sw.ToString();
            }
        }

        string htmlDoc = "<html><head><meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\" /></head><body>"
            + gridHtml
            + "</body></html>";

        byte[] preamble = System.Text.Encoding.UTF8.GetPreamble();
        byte[] bodyBytes = System.Text.Encoding.UTF8.GetBytes(htmlDoc);

        Response.Clear();
        Response.ClearHeaders();
        Response.ClearContent();
        Response.Buffer = true;
        Response.AddHeader("content-disposition", "attachment;filename=" + fileName);
        Response.ContentType = "application/vnd.ms-excel";
        Response.ContentEncoding = System.Text.Encoding.UTF8;
        Response.HeaderEncoding = System.Text.Encoding.UTF8;
        Response.Charset = "utf-8";

        Response.BinaryWrite(preamble);
        Response.BinaryWrite(bodyBytes);
        Response.Flush();
        Response.SuppressContent = true;
        HttpContext.Current.ApplicationInstance.CompleteRequest();
    }

    public override void VerifyRenderingInServerForm(Control control)
    { 
    }

    
}