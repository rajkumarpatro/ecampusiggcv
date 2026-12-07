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

            Response.Clear();
            Response.Buffer = true;
            Response.ClearContent();
            Response.ClearHeaders();
            Response.Charset = "";

            string FileName = "AllDatesFeesSummary_" + ddl_year.SelectedItem.Text + ".xls";

            using (StringWriter strwritter = new StringWriter())
            {
                using (HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter))
                {
                    Response.Cache.SetCacheability(HttpCacheability.NoCache);
                    Response.ContentType = "application/vnd.ms-excel";
                    Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);
                     
                    htmltextwrtter.Write("<table style='width:100%; border:0;'>");
                    htmltextwrtter.Write("<tr><td colspan='12' align='center' style='font-size:16px; font-weight:bold;'>Private Student All Dates Fees Details</td></tr>");
                    htmltextwrtter.Write("<tr><td colspan='12' align='right' style='font-size:11px; font-weight:bold;'>Download Date: " + DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss") + "</td></tr>");
                    htmltextwrtter.Write("<tr><td colspan='12'></td></tr>");
                    htmltextwrtter.Write("</table>"); 
                    grid_product.GridLines = GridLines.Both;
                    grid_product.HeaderStyle.Font.Bold = true;
                     
                    grid_product.RenderControl(htmltextwrtter);

                    Response.Write(strwritter.ToString());
                    Response.Flush();
                    Response.End();
                }
            }
        }
        catch (Exception ex)
        {
            if (!(ex is System.Threading.ThreadAbortException))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ExportError", "alert('Error Exporting Data: " + ex.Message.Replace("'", "\\'") + "')", true);
            }
        }
    }
    public override void VerifyRenderingInServerForm(Control control)
    {

    }
}