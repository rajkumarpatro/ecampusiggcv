using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.IO;
using System.Drawing;
using System;
using System.Data;
using System.Data.SqlClient; 
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PVTAdmissionSelectedsubjectReport : System.Web.UI.Page
{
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
            }
            else
            {
                Response.Redirect("adminlogin.aspx");
                return;
            }

            admissionHelper.setAdmissionAllClassType(ddl_admissionclasstype);

            admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
            ddl_admissionclass.Items.Insert(0, new ListItem("Select", ""));
            semestersubjectshelper.BindPart(ddl_part);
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
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Edit ABC_ID: " + abcId + "')", true);
        }
    }

    protected void grid_product_PG_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "EditRow")
        {
            string abcId = e.CommandArgument.ToString();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Edit ABC_ID: " + abcId + "')", true);
        }
    }

    protected void btn_search_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = GetStudentData();
            string regType = ddl_admissionclasstype.SelectedValue;

            int selectedSem = (!string.IsNullOrEmpty(ddl_part.SelectedValue))
                ? Convert.ToInt32(ddl_part.SelectedValue)
                : 0;

            if (regType == "PG")
            {
                grid_product_PG.Visible = true;
                grid_product_PG.DataSource = dt;
                grid_product_PG.DataBind();

                grid_product.Visible = false;
                grid_product.DataSource = null;
                grid_product.DataBind();
            }
            else
            {
                grid_product.Visible = true;
                ConfigureGridColumnsBySemester(grid_product, selectedSem);
                grid_product.DataSource = dt;
                grid_product.DataBind();

                grid_product_PG.Visible = false;
                grid_product_PG.DataSource = null;
                grid_product_PG.DataBind();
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

    protected void imgbtn_edit_Click(object sender, ImageClickEventArgs e)
    {
    }

    protected void lnk_Compulsory_Click(object sender, EventArgs e)
    {
    }

    protected void ddl_admissionclasstype_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
        if (ddl_admissionclass.Items.FindByValue("0") == null)
        {
            ddl_admissionclass.Items.Insert(0, new ListItem("Select", "0"));
        }
    }

    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
    }

    protected void ddl_part_SelectedIndexChanged(object sender, EventArgs e)
    {
    }

    protected void ddlFeesStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        btn_search_Click(sender, e);
    }

    private DataTable GetStudentData()
    {
        DataTable dt = new DataTable();

        string regTypeVal = ddl_admissionclasstype.SelectedValue;
        object regTypeParam = (string.IsNullOrEmpty(regTypeVal) || regTypeVal == "0")
            ? (object)DBNull.Value
            : regTypeVal.Trim();

        int courseIdInt = (!string.IsNullOrEmpty(ddl_admissionclass.SelectedValue))
            ? Convert.ToInt32(ddl_admissionclass.SelectedValue)
            : 0;
        object courseIdParam = (courseIdInt > 0) ? (object)courseIdInt : (object)DBNull.Value;

        int semesterInt = (!string.IsNullOrEmpty(ddl_part.SelectedValue))
            ? Convert.ToInt32(ddl_part.SelectedValue)
            : 0;
        object semesterParam = (semesterInt > 0) ? (object)semesterInt : (object)DBNull.Value;

        string feesVal = ddlFeesStatus.SelectedValue;
        object feesStatusParam = string.IsNullOrEmpty(feesVal) ? "ALL" : feesVal.Trim();

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand("SP_PVT_ADMISSION_STUDENT_SELECTED_SUBJECT", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@REGISTRATION_TYPE", SqlDbType.NVarChar, 20).Value = regTypeParam;
                cmd.Parameters.Add("@COURSE_ID", SqlDbType.Int).Value = courseIdParam;
                cmd.Parameters.Add("@SEMESTER", SqlDbType.Int).Value = semesterParam;
                cmd.Parameters.Add("@FEES_STATUS", SqlDbType.NVarChar, 10).Value = feesStatusParam;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }

        return dt;
    }

    private void ConfigureGridColumnsBySemester(GridView gv, int semester)
    {
        string[] sem12Cols = { "Sem1_VAC_Subject", "Sem1_GE_Subject", "Sem2_SEC_Subject", "Sem2_GE_Subject" };
        string[] sem34Cols = { "Sem3_VAC_Subject", "Sem3_GE_Subject", "Sem3_DSE_Subject", "Sem4_SEC_Subject", "Sem4_GE_Subject", "Sem4_DSE_Subject" };

        for (int i = 0; i < gv.Columns.Count; i++)
        {
            BoundField bf = gv.Columns[i] as BoundField;
            if (bf != null)
            {
                if (Array.IndexOf(sem12Cols, bf.DataField) >= 0)
                {
                    bf.Visible = (semester == 0 || semester >= 2);
                }
                else if (Array.IndexOf(sem34Cols, bf.DataField) >= 0)
                {
                    bf.Visible = (semester == 0 || semester >= 5);
                }
            }
        }
    }

    private void FilterDataTableColumnsBySemester(DataTable dt, int semester)
    {
        if (semester == 1)
        {
            string[] colsToRemove = {
                "Sem1_VAC_Subject", "Sem1_GE_Subject",
                "Sem2_SEC_Subject", "Sem2_GE_Subject",
                "Sem3_VAC_Subject", "Sem3_GE_Subject", "Sem3_DSE_Subject",
                "Sem4_SEC_Subject", "Sem4_GE_Subject", "Sem4_DSE_Subject"
            };

            for (int i = 0; i < colsToRemove.Length; i++)
            {
                if (dt.Columns.Contains(colsToRemove[i]))
                    dt.Columns.Remove(colsToRemove[i]);
            }
        }
        else if (semester == 3)
        {
            string[] colsToRemove = {
                "Sem3_VAC_Subject", "Sem3_GE_Subject", "Sem3_DSE_Subject",
                "Sem4_SEC_Subject", "Sem4_GE_Subject", "Sem4_DSE_Subject"
            };

            for (int i = 0; i < colsToRemove.Length; i++)
            {
                if (dt.Columns.Contains(colsToRemove[i]))
                    dt.Columns.Remove(colsToRemove[i]);
            }
        }
    }




    protected void btnExportExcel_Click(object sender, EventArgs e)
    {
        DataTable dt = GetStudentData();

        if (dt == null || dt.Rows.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('No Data Found');", true);
            return;
        }

        int selectedSem = !string.IsNullOrEmpty(ddl_part.SelectedValue) ? Convert.ToInt32(ddl_part.SelectedValue) : 0;
        FilterDataTableColumnsBySemester(dt, selectedSem);

        string classType = string.IsNullOrEmpty(ddl_admissionclasstype.SelectedValue) || ddl_admissionclasstype.SelectedValue == "0" ? "ALL" : ddl_admissionclasstype.SelectedValue.Trim();
        string semesterPart = selectedSem == 0 ? "AllSem" : "Sem" + selectedSem;
        string feesPart = string.IsNullOrEmpty(ddlFeesStatus.SelectedValue) ? "ALL" : ddlFeesStatus.SelectedValue.Trim();
        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmm");
        string fileName = string.Format("Private_SelectedSubjects_{0}_{1}_Fees-{2}_{3}.xlsx", classType, semesterPart, feesPart, timestamp);

        byte[] fileBytes;

        using (ExcelPackage package = new ExcelPackage())
        {
            ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("SelectedSubjects");
            worksheet.Cells["A1"].LoadFromDataTable(dt, true);

            using (ExcelRange header = worksheet.Cells[1, 1, 1, dt.Columns.Count])
            {
                header.Style.Font.Bold = true;
                header.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                header.Style.Fill.PatternType = ExcelFillStyle.Solid;
                header.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
            }

            if (worksheet.Dimension != null)
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            fileBytes = package.GetAsByteArray();
        }

        Response.Clear();
        Response.ClearHeaders();
        Response.ClearContent();
        Response.Buffer = true;
        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        Response.AddHeader("Content-Disposition", "attachment; filename=\"" + fileName + "\"");
        Response.AddHeader("Content-Length", fileBytes.Length.ToString());
        Response.BinaryWrite(fileBytes);
        Response.Flush();
        Response.SuppressContent = true;

        HttpContext.Current.ApplicationInstance.CompleteRequest();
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

    public override void VerifyRenderingInServerForm(Control control)
    {
    }
}