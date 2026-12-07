using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdmissionBatch : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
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
            GetDetails();
            ClearMyPage();
        }
    }

    protected void ClearMyPage()
    {
        GetDetails();
        Getsection();
        txt_batch.Text = "";
        btn_submit.Visible = true;
        btn_edit.Visible = false;
    }

    protected void GetDetails()
    {
        try
        {
            int sectionId = Convert.ToInt32(ddl_section.SelectedValue);

            string str_query = @"
            SELECT b.BATCH_ID, b.SECTION_ID, s.SECTION, b.BATCH
            FROM dbo.TBL_BATCH b
            INNER JOIN dbo.TBL_SECTION s ON b.SECTION_ID = s.SECTION_ID
            WHERE b.SECTION_ID = @SECTION_ID
            ORDER BY BATCH_ID";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(str_query, conn))
                {
                    cmd.Parameters.Add("@SECTION_ID", SqlDbType.Int).Value = sectionId;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt_data = new DataTable();
                        da.Fill(dt_data);

                        gv_batch.DataSource = dt_data;
                        gv_batch.DataBind();
                    }
                }
            }
        }
        catch (Exception ee)
        {
            // Log error here
        }
    }

    protected void Getsection()
    {
        try
        {
            string str_query = "SELECT [SECTION_ID],[SECTION] FROM [dbo].[TBL_SECTION] ORDER BY SECTION_ID ASC";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(str_query, conn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt_section = new DataTable();
                        da.Fill(dt_section);

                        ddl_section.DataSource = dt_section;
                        ddl_section.DataTextField = "SECTION";
                        ddl_section.DataValueField = "SECTION_ID";
                        ddl_section.DataBind();
                        ddl_section.Items.Insert(0, new ListItem("Select", "0"));
                    }
                }
            }
        }
        catch (Exception ee)
        {
            // Log error here
        }
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            string str_insert = @"INSERT INTO [dbo].[TBL_BATCH] ([SECTION_ID],[BATCH]) VALUES (@SECTION_ID,@BATCH)";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(str_insert, conn))
                {
                    cmd.Parameters.Add("@SECTION_ID", SqlDbType.Int).Value = Convert.ToInt32(ddl_section.SelectedValue);
                    cmd.Parameters.Add("@BATCH", SqlDbType.VarChar, 150).Value = Server.HtmlEncode(txt_batch.Text.ToUpper());

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('BATCH Added Successfully')", true);
            ClearMyPage();
        }
        catch (Exception ee)
        {
            // Log error here
        }
    }

    protected void btn_edit_Click(object sender, EventArgs e)
    {
        try
        {
            string str_update = @"UPDATE [dbo].[TBL_BATCH] 
                              SET [SECTION_ID]=@SECTION_ID, [BATCH]=@BATCH 
                              WHERE [BATCH_ID] = @BATCH_ID";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(str_update, conn))
                {
                    cmd.Parameters.Add("@SECTION_ID", SqlDbType.Int).Value = Convert.ToInt32(ddl_section.SelectedValue);
                    cmd.Parameters.Add("@BATCH", SqlDbType.NVarChar, 200).Value = Server.HtmlEncode(txt_batch.Text.ToUpper());
                    cmd.Parameters.Add("@BATCH_ID", SqlDbType.Int).Value = Convert.ToInt32(lbl_id.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('BATCH Details Updated Successfully')", true);
            ClearMyPage();
        }
        catch (Exception ee)
        {
            // Log error here
        }
    }


    protected void imgbtn_edit_Click(object sender, ImageClickEventArgs e)
    {
        ImageButton btnedit = sender as ImageButton;
        GridViewRow gvrow = (GridViewRow)btnedit.NamingContainer;
        ClearMyPage();
        lbl_id.Text = gv_batch.DataKeys[gvrow.RowIndex].Values["BATCH_ID"].ToString();
        ddl_section.SelectedValue = gv_batch.DataKeys[gvrow.RowIndex].Values["SECTION_ID"].ToString();
        txt_batch.Text = gv_batch.DataKeys[gvrow.RowIndex].Values["BATCH"].ToString();
        btn_edit.Visible = true;
        btn_submit.Visible = false;
    }


    protected void ddl_section_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetDetails();
    }
}