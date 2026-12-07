using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PVTAdmissionDateWiseFeesDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["dt"] != null && !string.IsNullOrWhiteSpace(Request.QueryString["dt"]))
            {
                GetData();
            }
            else
            {
                Response.Redirect("admindashboard.aspx");
            }
        }
    }

    protected void GetData()
    {
        try
        {
            string feesdate = Request.QueryString["dt"];
            if (string.IsNullOrWhiteSpace(feesdate)) return;

            SqlParameter[] sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@FEES_DATE", SqlDbType.VarChar, 10)
            {
                Value = feesdate.Trim()
            };

            DataTable dt_data = new DataTable();

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand("PVT_ADMISSION_DATE_WISE_FEES_DETAILS", con))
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

     
    public override void VerifyRenderingInServerForm(Control control)
    {
        // Required for GridView Excel export
    }

    protected void btn_download_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Clear();
            Response.Buffer = true;
            Response.ClearContent();
            Response.ClearHeaders();
            Response.Charset = "";

            string dtQuery = Request.QueryString["dt"] != null ? Request.QueryString["dt"].ToString() : "Details";
            string FileName = "DateWiseFeesDetails-" + dtQuery + ".xls";

            using (StringWriter strwritter = new StringWriter())
            {
                using (HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter))
                {
                    Response.Cache.SetCacheability(HttpCacheability.NoCache);
                    Response.ContentType = "application/vnd.ms-excel";
                    Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);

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
}