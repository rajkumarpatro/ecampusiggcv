using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class OtherFeesDetailsReport : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    AdmissionHelper admissionHelper = new AdmissionHelper();
    sql_operations op = new sql_operations();
    SendMsg msg = new SendMsg();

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
            LoadFeesType();

            txt_from_date.Text = DateTime.Now.ToString("01-MM-yyyy");
            txt_to_date.Text = DateTime.Now.ToString("dd-MM-yyyy");

            LoadReport();
        }
    }

    private void LoadFeesType()
    {
        try
        {
            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT 
                    FEES_TYPE_ID,
                    FEES_TYPE_SHORT_NAME
                FROM OTHER_FEES_TYPE
                ORDER BY FEES_ORDER", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                DataRow dr = dt.NewRow();
                dr["FEES_TYPE_ID"] = 0;
                dr["FEES_TYPE_SHORT_NAME"] = "ALL";

                dt.Rows.InsertAt(dr, 0);

                ddl_fees_type.DataSource = dt;
                ddl_fees_type.DataTextField = "FEES_TYPE_SHORT_NAME";
                ddl_fees_type.DataValueField = "FEES_TYPE_ID";
                ddl_fees_type.DataBind();
            }
        }
        catch (Exception ex)
        {
            lbl_message.Text = ex.Message;
        }
    }

    private void LoadReport()
    {
        try
        {
            lbl_message.Text = "";
            lbl_TotalAmount.Text = "";

            if (string.IsNullOrWhiteSpace(txt_from_date.Text))
            {
                lbl_message.Text = "Please Select From Date";
                return;
            }

            if (string.IsNullOrWhiteSpace(txt_to_date.Text))
            {
                lbl_message.Text = "Please Select To Date";
                return;
            }

            DateTime fromDate;
            DateTime toDate;

            if (!DateTime.TryParseExact(txt_from_date.Text.Trim(), "dd-MM-yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out fromDate))
            {
                lbl_message.Text = "Invalid From Date";
                return;
            }

            if (!DateTime.TryParseExact(txt_to_date.Text.Trim(), "dd-MM-yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out toDate))
            {
                lbl_message.Text = "Invalid To Date";
                return;
            }

            int feesTypeId = 0;
            string feesFundName = "";
            string adjusted = "";

            if (!string.IsNullOrEmpty(ddl_fees_type.SelectedValue))
            {
                feesTypeId = Convert.ToInt32(ddl_fees_type.SelectedValue);
            }

            if (!string.IsNullOrEmpty(ddl_fees_fund_name.SelectedValue))
            {
                if (ddl_fees_fund_name.SelectedValue != "All")
                    feesFundName = ddl_fees_fund_name.SelectedValue;
            }

            if (!string.IsNullOrEmpty(dll_Adjusted.SelectedValue))
            {
                adjusted = dll_Adjusted.SelectedValue;
            }

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(@"

                SELECT
                    OFD.FEES_DETAILS_ID,
                    R.REGISTRATION_ID,
                    R.STUDENT_NAME,
                    R.FATHERNAME,
                    C.CourseName,
                    OFT.FEES_TYPE_SHORT_NAME, 
                    OFD.AMT,
                    OFD.TRANSACTION_DATE,
                    OFT.FEES_FUND_NAME,
                    OFD.ADJUSTED

                FROM OTHER_FEES_DETAILS OFD

                INNER JOIN OTHER_FEES_TYPE OFT
                    ON OFD.FEES_TYPE_ID = OFT.FEES_TYPE_ID

                INNER JOIN ADMISSION R
                    ON OFD.REGISTRATION_ID = R.REGISTRATION_ID

                INNER JOIN TBL_COURSE C
                    ON R.COURSE_ID = C.CourseId

                WHERE
                    CAST(OFD.TRANSACTION_DATE AS DATE)
                    BETWEEN @FROM_DATE AND @TO_DATE

                    AND
                    (
                        @FEES_TYPE_ID = 0
                        OR OFD.FEES_TYPE_ID = @FEES_TYPE_ID
                    )

                    AND
                    (
                        @FEES_FUND_NAME = ''
                        OR OFT.FEES_FUND_NAME = @FEES_FUND_NAME
                    )

                    AND
                    (
                        @ADJUSTED = ''
                        OR OFD.ADJUSTED = CAST(@ADJUSTED AS BIT)
                    )

                ORDER BY OFD.TRANSACTION_DATE DESC

            ", con))
                {
                    cmd.Parameters.Add("@FROM_DATE", SqlDbType.Date).Value = fromDate;
                    cmd.Parameters.Add("@TO_DATE", SqlDbType.Date).Value = toDate;
                    cmd.Parameters.Add("@FEES_TYPE_ID", SqlDbType.Int).Value = feesTypeId;
                    cmd.Parameters.Add("@FEES_FUND_NAME", SqlDbType.VarChar, 50).Value = feesFundName;
                    cmd.Parameters.Add("@ADJUSTED", SqlDbType.VarChar, 5).Value = adjusted;

                    DataTable dt = new DataTable();

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }

                    gv_report.DataSource = dt;
                    gv_report.DataBind();

                    lbl_message.Text = "Total Records : " + dt.Rows.Count;

                    decimal totalAmount = 0;

                    if (dt.Rows.Count > 0)
                    {
                        object obj = dt.Compute("SUM(AMT)", "");

                        if (obj != DBNull.Value)
                        {
                            totalAmount = Convert.ToDecimal(obj);
                        }
                    }

                    lbl_TotalAmount.Text = "Total Amount : " + totalAmount.ToString("N2");
                }
            }
        }
        catch (Exception ex)
        {
            lbl_message.Text = ex.Message;
        }
    }
    protected void btn_search_Click(object sender, EventArgs e)
    {
        LoadReport();
    }

    protected void btn_reset_Click(object sender, EventArgs e)
    {
        ddl_fees_type.SelectedIndex = 0;
        ddl_fees_fund_name.SelectedIndex = 0;
        dll_Adjusted.SelectedIndex = 0;

        txt_from_date.Text = DateTime.Now.ToString("01-MM-yyyy");
        txt_to_date.Text = DateTime.Now.ToString("dd-MM-yyyy");

        LoadReport();
    }


    protected void chkAdjusted_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chk = (CheckBox)sender;
        GridViewRow row = (GridViewRow)chk.NamingContainer;

        int feesDetailsId = Convert.ToInt32(gv_report.DataKeys[row.RowIndex].Value);

        bool adjusted = chk.Checked;

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "UPDATE OTHER_FEES_DETAILS SET ADJUSTED=@ADJUSTED WHERE FEES_DETAILS_ID=@ID", con);

            cmd.Parameters.Add("@ADJUSTED", SqlDbType.Bit).Value = adjusted;
            cmd.Parameters.Add("@ID", SqlDbType.Int).Value = feesDetailsId;

            cmd.ExecuteNonQuery();
        }

        lbl_message.Text = "Updated Successfully.";

        LoadReport();
    }

    protected void btn_download_Click(object sender, EventArgs e)
    {
        if (gv_report.Rows.Count == 0)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('No Data Found');", true);
            return;
        }

        DataTable dt = new DataTable();

        foreach (TableCell cell in gv_report.HeaderRow.Cells)
            dt.Columns.Add(HttpUtility.HtmlDecode(cell.Text.Trim()));


        for (int r = 0; r < gv_report.Rows.Count; r++)
        {
            GridViewRow row = gv_report.Rows[r];
            DataRow dr = dt.NewRow();

            for (int i = 0; i < row.Cells.Count; i++)
                dr[i] = (i == 0) ? (r + 1).ToString() : HttpUtility.HtmlDecode(row.Cells[i].Text.Trim());

            dt.Rows.Add(dr);
        }

        string courseName = Request.QueryString["courseName"] ?? "Course";
        string semester = Request.QueryString["semester"] ?? "Semester";
        string subjectName = Request.QueryString["subjectName"] ?? "Subject";

        string fileName = string.Format("{0}-{1}-{2}_{3}.xlsx",
            courseName, semester, subjectName, DateTime.Now.ToString("yyyyMMdd_HHmm"));

        ExcelExportHelper.ExportDataTableToXlsx(Response, dt, "AdmissionReport", fileName);
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        //required to avoid the runtime error "  
        //Control 'GridView1' of type 'GridView' must be placed inside a form tag with runat=server."  
    }

}