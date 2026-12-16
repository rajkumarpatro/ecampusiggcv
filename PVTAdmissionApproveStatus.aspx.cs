using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PVTAdmissionApproveStatus : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    AdmissionHelper admissionHelper = new AdmissionHelper();
    SemestersubjectsHelper semestersubjectshelper = new SemestersubjectsHelper();
   
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["admin"] != null)
            {
                DataTable dt_admin = Session["admin"] as DataTable;
                admissionHelper.setAdmissionAllClassType(ddl_admissionclasstype);

                admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
                ddl_admissionclass.Items.Insert(0, new ListItem("Select", "0"));
                semestersubjectshelper.BindPart(ddl_part); 
            }
            else
            {
                Response.Redirect("adminlogin.aspx");
            } 
        } 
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

                string query = @"UPDATE PVT_ADMISSION_SEMESTER SET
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
            string sp_name = regType == "UG"
                ? "SP_GET_VERIFIED_PVT_STUDENT_SUBJECTS"
                : "SP_GET_PG_VERIFIED_PVT_STUDENT_SUBJECTS";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(sp_name, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (sp_name == "SP_GET_VERIFIED_PVT_STUDENT_SUBJECTS")
                    {
                        cmd.Parameters.AddWithValue("@REGISTRATION_TYPE", string.IsNullOrEmpty(regType) ? "0" : regType);
                        cmd.Parameters.AddWithValue("@COURSE_ID", string.IsNullOrEmpty(course) ? "0" : course);
                        cmd.Parameters.AddWithValue("@SEMESTER", string.IsNullOrEmpty(semester) ? "0" : semester);
                        cmd.Parameters.AddWithValue("@COMBINATION", (string.IsNullOrEmpty(combination) || combination == "0") ? "0" : combination);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@REGISTRATION_TYPE", string.IsNullOrEmpty(regType) ? "PG" : regType);
                        cmd.Parameters.AddWithValue("@COURSE_ID", (string.IsNullOrEmpty(course) || course == "0") ? "" : course);
                        cmd.Parameters.AddWithValue("@SEMESTER", (string.IsNullOrEmpty(semester) || semester == "0") ? "" : semester);
                    }

                    if (feesStatus == "YES" || feesStatus == "NO")
                    {
                        cmd.Parameters.AddWithValue("@FEES_STATUS", feesStatus);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@FEES_STATUS", DBNull.Value);
                    }

                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        conn.Open();
                        da.Fill(dt);
                    }

                    if (sp_name == "SP_GET_VERIFIED_PVT_STUDENT_SUBJECTS")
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
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(
                this,
                this.GetType(),
                "",
                "alert('Error : " + ex.Message.Replace("'", "\\'") + "');",
                true);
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
     
    protected void grid_product_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        { 
            DataRowView drv = e.Row.DataItem as DataRowView;
            if (drv != null && drv["total"] != DBNull.Value)
            {
                decimal totalValue = Convert.ToDecimal(drv["total"]);

                if (totalValue < 830)
                {
                    e.Row.BackColor = System.Drawing.Color.Yellow;
                }
            }
        }
    } 

    protected void gv_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            for (int i = 0; i < e.Row.Cells.Count; i++)
            {
                string cellText = Server.HtmlDecode(e.Row.Cells[i].Text).Trim();
                long numericValue = 0;
                if (cellText.Length >= 10 && long.TryParse(cellText, out numericValue))
                {
                    e.Row.Cells[i].Attributes.Add("style", "mso-number-format:\\@;");
                }
            }
        }
    }
     
    private DataTable GetStudentData()
    {
        DataTable dt = new DataTable();

        string sp = "SP_PVT_ADMISSION_STUDENT_EXPORT_FEES_PAID_OR_NOT";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(sp, con))
        {
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@REGISTRATION_TYPE", ddl_admissionclasstype.SelectedValue);
            cmd.Parameters.AddWithValue("@COURSE_ID", ddl_admissionclass.SelectedValue == "0" ? (object)DBNull.Value : ddl_admissionclass.SelectedValue);
            cmd.Parameters.AddWithValue("@SEMESTER", ddl_part.SelectedValue == "0" ? (object)DBNull.Value : ddl_part.SelectedValue);
            cmd.Parameters.AddWithValue("@FEES_STATUS", string.IsNullOrEmpty(ddlFeesStatus.SelectedValue) ? "ALL" : ddlFeesStatus.SelectedValue);

            if (ddl_admissionclasstype.SelectedValue == "UG")
                cmd.Parameters.AddWithValue("@COMBINATION", string.IsNullOrEmpty(ddl_combination.SelectedValue) ? (object)DBNull.Value : ddl_combination.SelectedValue);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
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

        string classType = string.IsNullOrWhiteSpace(ddl_admissionclasstype.SelectedValue) || ddl_admissionclasstype.SelectedValue == "" ? "ALL" : ddl_admissionclasstype.SelectedValue.Trim();

        string semesterPart = string.IsNullOrWhiteSpace(ddl_part.SelectedValue) || ddl_part.SelectedValue == "" ? "AllSem" : "Sem" + ddl_part.SelectedValue.Trim();

        string feesPart = string.IsNullOrWhiteSpace(ddlFeesStatus.SelectedValue) ? "ALL" : ddlFeesStatus.SelectedValue.Trim();

        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmm");
        string fileName = string.Format("Admission_Fees_Pay_{0}_{1}_Fees-{2}_{3}.xlsx", classType, semesterPart, feesPart, timestamp);

        ExcelExportHelper.ExportDataTableToXlsx(Response, dt, "Admission Details", fileName);
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
    } 

}