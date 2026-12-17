using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PVTAdmissionAllDatesFeesReport : System.Web.UI.Page
{
    AdmissionHelper admissionHelper = new AdmissionHelper();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) 
        {
            admissionHelper.setAllSession(ddl_year);
            GetData();
        }
    }

    protected void ddl_year_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetData();
    }

    protected void GetData()
    {
        try
        {
            DataTable dt_data = new DataTable();

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand("PVT_ADMISSION_ALL_DATE_WISE_FEES_DETAILS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@YEAR", ddl_year.SelectedValue);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt_data);
                    }
                }
            }

            grid_product.DataSource = dt_data;
            grid_product.DataBind();

            if (dt_data.Rows.Count > 0 && grid_product.FooterRow != null)
            {
                grid_product.FooterRow.Cells[0].Text = "TOTAL";

                Dictionary<string, int> columnMap = new Dictionary<string, int>()
                {
                    { "PR_FEES", 7 },
                    { "NPR_FEES", 8 },
                    { "JBS", 9 },
                    { "FORWARDING", 10 },
                    { "TOTAL", 11 }
                };

                foreach (KeyValuePair<string, int> item in columnMap)
                {
                    if (dt_data.Columns.Contains(item.Key) && item.Value < grid_product.FooterRow.Cells.Count)
                    {
                        object sum = dt_data.Compute("SUM(" + item.Key + ")", "");
                        grid_product.FooterRow.Cells[item.Value].Text =
                            (sum == DBNull.Value || sum == null) ? "0" : Convert.ToDecimal(sum).ToString("0");
                    }
                }
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "LoadError", "alert('Error in Load: " + ee.Message.Replace("'", "\\'") + "')", true);
        }
    }

    protected void ShowAllColumns()
    {
        foreach (DataControlField col in grid_product.Columns)
        {
            col.Visible = true;
        }
    }

    protected void btn_all_Click(object sender, EventArgs e)
    {
        ShowAllColumns();
    }

    protected void btn_download_Click(object sender, EventArgs e)
    {
        try
        {
            GetData();

            DataTable dt = new DataTable();

            foreach (TableCell cell in grid_product.HeaderRow.Cells)
                dt.Columns.Add(HttpUtility.HtmlDecode(cell.Text.Trim()));

            for (int r = 0; r < grid_product.Rows.Count; r++)
            {
                GridViewRow row = grid_product.Rows[r];
                DataRow dr = dt.NewRow();

                for (int i = 0; i < row.Cells.Count; i++)
                    dr[i] = (i == 0) ? (r + 1).ToString() : HttpUtility.HtmlDecode(row.Cells[i].Text.Trim());

                dt.Rows.Add(dr);
            } 
            dt.Rows.Add("Private Student All Dates Fees Details");

            string fileName = "Private_All_DatesFeesSummary_" + ddl_year.SelectedItem.Text + ".xlsx";

            ExcelExportHelper.ExportDataTableToXlsx(Response, dt, "Fees Summary", fileName);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "ExportError", "alert('Error Exporting Data: " + ex.Message.Replace("'", "\\'") + "');", true);
        }
    }
     
    public override void VerifyRenderingInServerForm(Control control)
    {

    }
}