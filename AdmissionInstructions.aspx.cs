using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdmissionInstructions : System.Web.UI.Page
{
    SqlParameter[] sp = null;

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
            Clear();
              
        }
    }

    protected void GetCategory()
    {
        try
        {
            string query = "SELECT PAGE FROM TBL_INSTRUCTIONS";

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt_category = new DataTable();
                        da.Fill(dt_category);

                        ddl_category.DataSource = dt_category;
                        ddl_category.DataTextField = "PAGE";
                        ddl_category.DataValueField = "PAGE";
                        ddl_category.DataBind();

                        ddl_category.Items.Insert(0, new ListItem("Select", "0"));
                    }
                }
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(
                this,
                this.GetType(),
                "",
                "alert('Error in GetCategory " + ee.Message + "')",
                true
            );
        }
    }


    protected void GetInstruction()
    {
        try
        {
            string query = "SELECT INSTRUCTION FROM TBL_INSTRUCTIONS WHERE PAGE = @PAGE";

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PAGE", ddl_category.SelectedValue);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt_ins = new DataTable();
                        da.Fill(dt_ins);

                        if (dt_ins.Rows.Count > 0)
                        {
                            string instruction = dt_ins.Rows[0]["INSTRUCTION"].ToString();

                            span_ins.InnerHtml = instruction;
                            txt_ins.Content = instruction;

                            btn_update.Visible = true;
                            btn_done.Visible = false;
                            span_ins.Visible = true;
                            txt_ins.Visible = false;
                        }
                        else
                        {
                            btn_update.Visible = false;
                            btn_done.Visible = false;
                            span_ins.Visible = false;
                            txt_ins.Visible = false;
                        }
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
                "alert('Error in GetInstruction: " + ex.Message + "')",
                true
            );
        }
    }


    protected void Clear()
    {
        GetCategory();

        GetInstruction();
    }
    protected void btn_update_Click(object sender, EventArgs e)
    {
        btn_update.Visible = false;
        btn_done.Visible = true;
        span_ins.Visible = false;
        txt_ins.Visible = true;
    }
    protected void btn_done_Click(object sender, EventArgs e)
    {
        try
        {
            string query = @"UPDATE [dbo].[TBL_INSTRUCTIONS] 
                         SET [INSTRUCTION] = @INSTRUCTION 
                         WHERE PAGE = @PAGE";

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // Parameters
                    cmd.Parameters.Add("@INSTRUCTION", SqlDbType.NVarChar).Value = txt_ins.Content;
                    cmd.Parameters.Add("@PAGE", SqlDbType.VarChar, 50).Value = ddl_category.SelectedValue;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            ScriptManager.RegisterClientScriptBlock(
                this,
                this.GetType(),
                "",
                "alert('Instructions Updated Successfully')",
                true
            );

            Clear();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(
                this,
                this.GetType(),
                "",
                "alert('Error: " + ex.Message + "')",
                true
            );
        }
    }

    protected void ddl_category_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetInstruction();
    }
}