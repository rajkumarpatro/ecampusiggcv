using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class AdmissionDateWiseFeesSummary : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    AdmissionHelper admissionHelper = new AdmissionHelper();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            int yearindex = 0;
            admissionHelper.setAllSession(ddl_year);
        }
    }

    protected void btnsearch_Click(object sender, EventArgs e)
    {
        GetData();
    }

    protected void GetData()
    {
        try
        {
            SqlParameter[] sp =
            {
            new SqlParameter("@REGISTRATION_YEAR", SqlDbType.Int)
            {
                Value = Convert.ToInt32(ddl_year.SelectedValue)
            }
        };

            DataTable dt_data = new DataTable();

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand("SP_ADMISSION_DATE_WISE_FEES_SUMMARY", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddRange(sp);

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
                // Exact Column Index Mapping based on GridView structure
                Dictionary<string, int> columnMap = new Dictionary<string, int>()
            {
                { "STUDENT", 2 },
                { "TF", 3 },
                { "LAB", 4 },
                { "AD", 5 },
                { "ST", 6 },
                { "UNI", 7 },
                { "PF", 8 },
                { "AF", 9 },
                { "SPORTS", 10 },
                { "DEV", 11 },
                { "PBF", 12 },
                { "CR", 13 },
                { "LIB", 14 },
                { "PWF", 15 },
                { "ID", 16 },
                { "CYC", 17 },
                { "IEF", 18 },
                { "CM", 19 },
                { "PW", 20 },
                { "REDCROSS", 21 },
                { "PROS", 22 },
                { "MED", 23 },
                { "JBS", 24 },
                { "MIGRATION", 25 },
                { "SELF", 26 },
                { "OTHER", 27 },
                { "PHD", 28 },
                { "TOTAL", 29 }
            };

                foreach (KeyValuePair<string, int> item in columnMap)
                {
                    if (dt_data.Columns.Contains(item.Key))
                    {
                        object total = dt_data.Compute("SUM(" + item.Key + ")", "");

                        if (item.Value < grid_product.FooterRow.Cells.Count)
                        {
                            grid_product.FooterRow.Cells[item.Value].Text =
                                total == DBNull.Value ? "0" : Convert.ToDecimal(total).ToString("0");
                        }
                    }
                }

                grid_product.FooterRow.Cells[1].Text = "Grand Total";
                grid_product.FooterRow.Cells[1].Font.Bold = true;
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock( this, this.GetType(), "errKey", "alert('Error : " + ex.Message.Replace("'", "") + "')", true);
        }
    }

    protected void btn_download_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();

        foreach (TableCell cell in grid_product.HeaderRow.Cells)
            dt.Columns.Add(Server.HtmlDecode(cell.Text).Trim());

        foreach (GridViewRow row in grid_product.Rows)
        {
            DataRow dr = dt.NewRow();

            for (int i = 0; i < row.Cells.Count; i++)
            {
                string cellValue = Server.HtmlDecode(row.Cells[i].Text).Trim();

                if (dt.Columns[i].ColumnName.Trim().Equals("DATE", StringComparison.OrdinalIgnoreCase))
                {
                    HyperLink lnkDate = row.Cells[i].FindControl("lnkDate") as HyperLink;

                    if (lnkDate != null)
                    {
                        cellValue = lnkDate.Text.Trim();

                        if (string.IsNullOrEmpty(cellValue))
                        {
                            string url = lnkDate.NavigateUrl;
                            Match match = Regex.Match(url, @"[?&]dt=([^&]+)", RegexOptions.IgnoreCase);

                            if (match.Success)
                                cellValue = HttpUtility.UrlDecode(match.Groups[1].Value);
                        }
                    }
                    else
                    {
                        Match match = Regex.Match(cellValue, @"[?&]dt=([^&'""\s>]+)", RegexOptions.IgnoreCase);

                        if (match.Success)
                            cellValue = HttpUtility.UrlDecode(match.Groups[1].Value);
                    }
                }

                dr[i] = cellValue;
            }

            dt.Rows.Add(dr);
        }

        string fileName = "Regular_DateWiseFeesSummary-" + DateTime.Now.ToString("dd-MM-yyyy") + ".xlsx";
        ExcelExportHelper.ExportDataTableToXlsx(Response, dt, "Fees Summary", fileName);
    }

    public override void VerifyRenderingInServerForm(Control control)
    { 
    }
     
}