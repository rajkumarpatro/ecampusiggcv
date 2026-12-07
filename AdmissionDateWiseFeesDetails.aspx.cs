using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdmissionDateWiseFeesDetails : System.Web.UI.Page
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
                using (SqlCommand cmd = new SqlCommand("ADMISSION_DATE_WISE_FEES_DETAILS", con))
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
                    { "TF", 7 },
                    { "LAB", 8 },
                    { "AD", 9 },
                    { "ST", 10 },
                    { "GOVT", 11 },

                    { "UNI", 12 },
                    { "PF", 13 },
                    { "AF", 14 },
                    { "SPORTS", 15 },
                    { "DEV", 16 },
                    { "PBF", 17 },
                    { "CR", 18 },
                    { "LIB", 19 },
                    { "PWF", 20 },
                    { "ID", 21 },
                    { "CYC", 22 },
                    { "IEF", 23 },
                    { "CM", 24 },
                    { "PW", 25 },
                    { "REDCROSS", 26 },
                    { "PROS", 27 },
                    { "MED", 28 },
                    { "OTHER", 29 },
                    { "PHD", 30 },
                    { "NONGOVT", 31 },

                    { "JBS", 32 },
                    { "MIGRATION", 33 },
                    { "SELF", 34 },
                    { "JBS_SELF_AUTO", 35 },

                    { "TOTAL", 36 }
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

    protected void btn_govt_Click(object sender, EventArgs e)
    {
        ShowAllColumns();
        // Hide Non-Govt, JBS, Self (Indices 12 to 35)
        for (int i = 12; i <= 35; i++)
        {
            grid_product.Columns[i].Visible = false;
        }
    }

    protected void btn_ngovt_Click(object sender, EventArgs e)
    {
        ShowAllColumns();
        // Hide Govt (7 to 11)
        for (int i = 7; i <= 11; i++)
        {
            grid_product.Columns[i].Visible = false;
        }
        // Hide JBS/Self (32 to 35)
        for (int i = 32; i <= 35; i++)
        {
            grid_product.Columns[i].Visible = false;
        }
    }

    protected void btn_jbs_Click(object sender, EventArgs e)
    {
        ShowAllColumns();
        // Hide Govt (7 to 11)
        for (int i = 7; i <= 11; i++)
        {
            grid_product.Columns[i].Visible = false;
        }
        // Hide Non-Govt (12 to 31)
        for (int i = 12; i <= 31; i++)
        {
            grid_product.Columns[i].Visible = false;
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