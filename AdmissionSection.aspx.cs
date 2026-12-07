using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdmissionSection : System.Web.UI.Page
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
        txt_section.Text = "";
        btn_submit.Visible = true;
        btn_edit.Visible = false;
    }

    protected void GetDetails()
    {
        try
        {
            string str_query = "SELECT [SECTION_ID],[SECTION] FROM [dbo].[TBL_SECTION] ORDER BY SECTION_ID";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(str_query, conn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt_data = new DataTable();
                        da.Fill(dt_data);

                        gv_section.DataSource = dt_data;
                        gv_section.DataBind();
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
            string str_insert = "INSERT INTO [dbo].[TBL_SECTION] ([SECTION]) VALUES (@SECTION)";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(str_insert, conn))
                {
                    cmd.Parameters.Add("@SECTION", SqlDbType.VarChar, 150).Value = Server.HtmlEncode(txt_section.Text.ToUpper());

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Section Added Successfully')", true);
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
            string str_update = "UPDATE [dbo].[TBL_SECTION] SET [SECTION]=@SECTION WHERE [SECTION_ID]=@SECTION_ID";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(str_update, conn))
                {
                    cmd.Parameters.Add("@SECTION", SqlDbType.NVarChar, 200).Value = Server.HtmlEncode(txt_section.Text.ToUpper());
                    cmd.Parameters.Add("@SECTION_ID", SqlDbType.Int).Value = Convert.ToInt32(lbl_id.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Section Details Updated Successfully')", true);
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
        lbl_id.Text = gv_section.DataKeys[gvrow.RowIndex].Values["SECTION_ID"].ToString();
        txt_section.Text = gvrow.Cells[2].Text;
        btn_edit.Visible = true;
        btn_submit.Visible = false;
    }
}