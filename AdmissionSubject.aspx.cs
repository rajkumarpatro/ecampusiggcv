using System;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdmissionSubject : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
             
            GetDetails();
        }
         
    }

    protected void ClearMyPage()
    {
        GetDetails();
        txt_subject.Text = "";
        txt_selffinance.Text = "0";
    }

    protected void GetDetails()
    {
        try
        {
            string str_query = @"
                                SELECT 
    A.SUBJECT_ID, 
    A.SUBJECT_NAME, 
    A.SUBJECT_TYPE, 
    A.SELF_FINANCE, 
    A.MAPPED_SUBECT_ID,
    B.SUBJECT_NAME AS MAPPED_SUBJECT_NAME, 
    A.SEMESTER, 
    A.ADDITIONAL_EXAM_FEES, 
    A.Discipline
FROM ADMISSION_SUBJECT A 
LEFT JOIN ADMISSION_SUBJECT B 
    ON A.MAPPED_SUBECT_ID = B.SUBJECT_ID 
ORDER BY A.Discipline DESC ,A.SEMESTER ";

            DataTable dt_data = new DataTable();

                    using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
                    {
                        using (SqlCommand cmd = new SqlCommand(str_query, conn))
                        {
                            cmd.CommandType = CommandType.Text;

                            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                            {
                                conn.Open();
                                da.Fill(dt_data);
                            }
                        }
                    }

                    /* Bind GridView */
                    grid_product.DataSource = dt_data;
                    grid_product.DataBind();

                    // Dropdown → Only NULL Records
                    DataView dv = new DataView(dt_data);
                    dv.RowFilter = "Discipline = 1";

                    ddl_mappedSubject.DataSource = dv;
                    ddl_mappedSubject.DataTextField = "SUBJECT_NAME";
                    ddl_mappedSubject.DataValueField = "SUBJECT_ID";
                    ddl_mappedSubject.DataBind();

            /* Insert default item */
            ddl_mappedSubject.Items.Insert(0, new ListItem("Select", "0"));

        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('" + ee.Message + "')", true);
        }
    }
      
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        {
            conn.Open();
            SqlTransaction transaction = conn.BeginTransaction();

            try
            {
                int subjectId;

                // 🔹 Generate SUBJECT_ID if not editing
                if (!string.IsNullOrEmpty(lbl_id.Text))
                {
                    subjectId = Convert.ToInt32(lbl_id.Text);
                }
                else
                {
                    using (SqlCommand idCmd = new SqlCommand(
                        "SELECT ISNULL(MAX(SUBJECT_ID), 0) + 1 FROM ADMISSION_SUBJECT",
                        conn, transaction))
                    {
                        subjectId = Convert.ToInt32(idCmd.ExecuteScalar());
                    }
                }

                using (SqlCommand cmd = new SqlCommand(
                    "SP_INSERT_OR_UPDATE_ADMISSION_SUBJECT", conn, transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // 🔹 Parameters
                    cmd.Parameters.Add("@SUBJECT_ID", SqlDbType.Int).Value = subjectId;
                    cmd.Parameters.Add("@SUBJECT_NAME", SqlDbType.NVarChar).Value = txt_subject.Text.Trim();
                    cmd.Parameters.Add("@SUBJECT_TYPE", SqlDbType.NVarChar).Value = ddl_type.SelectedValue;
                    cmd.Parameters.Add("@SELF_FINANCE", SqlDbType.Int).Value = Convert.ToInt32(txt_selffinance.Text);

                    // 🔹 MAPPED_SUBECT_ID (nullable)
                    if (ddl_mappedSubject.SelectedValue == "0" ||
                        string.IsNullOrWhiteSpace(ddl_mappedSubject.SelectedValue))
                    {
                        cmd.Parameters.Add("@MAPPED_SUBECT_ID", SqlDbType.Int).Value = DBNull.Value;
                    }
                    else
                    {
                        cmd.Parameters.Add("@MAPPED_SUBECT_ID", SqlDbType.Int)
                                       .Value = Convert.ToInt32(ddl_mappedSubject.SelectedValue);
                    }

                    cmd.Parameters.Add("@SEMESTER", SqlDbType.Int)
                                   .Value = Convert.ToInt32(ddl_semester.SelectedValue);

                    cmd.Parameters.Add("@ADDITIONAL_EXAM_FEES", SqlDbType.Int)
                                   .Value = Convert.ToInt32(txt_additionalExamFees.Text);
                      
                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();
                ClearMyPage();

                ScriptManager.RegisterClientScriptBlock(
                    this, this.GetType(), "",
                    "alert('Subject saved successfully');", true);

                Response.Redirect("AdmissionSubject.aspx");
            }
            catch (Exception ex)
            {
                try { transaction.Rollback(); } catch { }

                ScriptManager.RegisterClientScriptBlock(
                    this, this.GetType(), "",
                    "alert('Error: " + ex.Message.Replace("'", "") + "');", true);
            }
        }

    }

    protected void imgbtn_edit_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btnedit = (ImageButton)sender;
            GridViewRow gvrow = (GridViewRow)btnedit.NamingContainer;

            int rowIndex = gvrow.RowIndex;
            if (grid_product.DataKeys[rowIndex] == null)
                return;
             
            object objSubjectId = grid_product.DataKeys[rowIndex].Values["SUBJECT_ID"];
            object objSubjectType = grid_product.DataKeys[rowIndex].Values["SUBJECT_TYPE"];
            object objSemester = grid_product.DataKeys[rowIndex].Values["SEMESTER"];
            object mappedSubjectObj = grid_product.DataKeys[rowIndex].Values["MAPPED_SUBECT_ID"];
            object objSubjectName = grid_product.DataKeys[rowIndex].Values["SUBJECT_NAME"];
            object objSelfFinance = grid_product.DataKeys[rowIndex].Values["SELF_FINANCE"];
            object objExamFees = grid_product.DataKeys[rowIndex].Values["ADDITIONAL_EXAM_FEES"];
             
            string subjectId = (objSubjectId != null) ? objSubjectId.ToString() : string.Empty;
            string subjectType = (objSubjectType != null) ? objSubjectType.ToString() : string.Empty;
            string semester = (objSemester != null) ? objSemester.ToString() : string.Empty;
             
            lbl_id.Text = subjectId;
            txt_subject.Text = (objSubjectName != null) ? objSubjectName.ToString() : string.Empty;
            txt_selffinance.Text = (objSelfFinance != null) ? objSelfFinance.ToString() : string.Empty;
            txt_additionalExamFees.Text = (objExamFees != null) ? objExamFees.ToString() : string.Empty;
             
            if (ddl_type.Items.FindByValue(subjectType) != null)
            {
                ddl_type.SelectedValue = subjectType;
            }

            if (ddl_semester.Items.FindByValue(semester) != null)
            {
                ddl_semester.SelectedValue = semester;
            }

            if (mappedSubjectObj != null && mappedSubjectObj != DBNull.Value)
            {
                string mappedId = mappedSubjectObj.ToString();
                if (ddl_mappedSubject.Items.FindByValue(mappedId) != null)
                {
                    ddl_mappedSubject.SelectedValue = mappedId;
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "EditError",
                "alert('Edit load failed: " + ex.Message.Replace("'", "") + "')", true);
        }
    }

    protected void chkDiscipline_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chk = (CheckBox)sender;
        GridViewRow row = (GridViewRow)chk.NamingContainer;

        int subjectId = Convert.ToInt32(grid_product.DataKeys[row.RowIndex].Value);
        bool disciplineStatus = chk.Checked;

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            SqlCommand cmd = new SqlCommand(
                "UPDATE ADMISSION_SUBJECT SET Discipline=@Discipline WHERE SUBJECT_ID=@ID",
                con);

            cmd.Parameters.AddWithValue("@Discipline", disciplineStatus);
            cmd.Parameters.AddWithValue("@ID", subjectId);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        // 🔥 Custom Message
        string message = disciplineStatus
            ? "Discipline Added Successfully ✅"
            : "Discipline Removed Successfully ❌";

        ScriptManager.RegisterStartupScript(
            this, this.GetType(),
            "msg",
            "alert('" + message + "');",
            true);
    }

    protected void lnk_Compulsory_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton lnkupdate = sender as LinkButton;
            GridViewRow gvrow = (GridViewRow)lnkupdate.NamingContainer;

            // Toggle SUBJECT_TYPE
            string str_enabledisable = (lnkupdate.Text == "TH") ? "PR" : "TH";

            string str_update = @"
            UPDATE ADMISSION_SUBJECT 
            SET SUBJECT_TYPE = @SUBJECT_TYPE 
            WHERE SUBJECT_ID = @SUBJECT_ID";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(str_update, conn))
                {
                    cmd.CommandType = CommandType.Text;

                    cmd.Parameters.Add("@SUBJECT_TYPE", SqlDbType.VarChar)
                                   .Value = str_enabledisable;

                    cmd.Parameters.Add("@SUBJECT_ID", SqlDbType.Int)
                                   .Value = Convert.ToInt32(
                                       grid_product.DataKeys[gvrow.RowIndex].Values["SUBJECT_ID"]);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            ScriptManager.RegisterClientScriptBlock(
                this, this.GetType(), "",
                "alert('Subject details updated successfully');", true);

            GetDetails();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(
                this, this.GetType(), "",
                "alert('Error: " + ex.Message.Replace("'", "") + "');", true);
        }
    }
     
    protected void btnimport_Click(object sender, EventArgs e)
    {
        try
        {
            string path = Server.MapPath("~/App_Data/") + fileuploadExcel.FileName;
            fileuploadExcel.SaveAs(path);
            string a = fileuploadExcel.PostedFile.FileName;

            OleDbConnection con_excel = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + path + ";Extended Properties=Excel 8.0");

            con_excel.Open();
            DataTable dtExcelSchema;
            dtExcelSchema = con_excel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
            string SheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
            con_excel.Close();

            OleDbDataAdapter adpt = new OleDbDataAdapter("SELECT * FROM [" + SheetName + "]", con_excel);
            DataSet ds = new DataSet();
            adpt.Fill(ds, "tbl_temp");

            grid_record.DataSource = ds.Tables["tbl_temp"];
            grid_record.DataBind();
        }
        catch (Exception ex)
        {
            Utilities.ShowMessage(ex.Message + "!!", msg, MessageType.Danger);
        }

    }


    protected void btnsubmit_Click(object sender, EventArgs e)
    {
        try
        {
            int savedCount = 0;

            if (grid_record.Rows.Count > 0)
            {
                int nextSubjectId;

                /* 🔹 Get starting SUBJECT_ID (MAX + 1) */
                using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT ISNULL(MAX(SUBJECT_ID), 0) + 1 FROM ADMISSION_SUBJECT", conn))
                    {
                        conn.Open();
                        nextSubjectId = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }

                /* 🔹 Loop through Grid rows */
                for (int i = 0; i < grid_record.Rows.Count; i++)
                {
                    string subjectName = Server.HtmlDecode(
                        grid_record.Rows[i].Cells[0].Text).Trim();

                    // Skip empty rows
                    if (string.IsNullOrEmpty(subjectName) || subjectName == "\u00A0")
                        continue;

                    string selfFinanceText = Server.HtmlDecode(
                        grid_record.Rows[i].Cells[1].Text).Trim();

                    string subjectType = Server.HtmlDecode(
                        grid_record.Rows[i].Cells[2].Text).Trim();

                    string semester = Server.HtmlDecode(
                        grid_record.Rows[i].Cells[3].Text).Trim();

                    using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
                    {
                        conn.Open();
                        using (SqlTransaction transaction = conn.BeginTransaction())
                        {
                            try
                            {
                                using (SqlCommand cmd =
                                    new SqlCommand("SP_INSERT_OR_UPDATE_ADMISSION_SUBJECT", conn, transaction))
                                {
                                    cmd.CommandType = CommandType.StoredProcedure;

                                    cmd.Parameters.Add("@SUBJECT_ID", SqlDbType.Int)
                                                   .Value = nextSubjectId;

                                    cmd.Parameters.Add("@SUBJECT_NAME", SqlDbType.VarChar)
                                                   .Value = subjectName.ToUpper();

                                    cmd.Parameters.Add("@SUBJECT_TYPE", SqlDbType.VarChar)
                                                   .Value = subjectType.ToUpper();

                                    cmd.Parameters.Add("@SELF_FINANCE", SqlDbType.Int)
                                                   .Value = Convert.ToInt32(selfFinanceText);

                                    cmd.Parameters.Add("@SEMESTER", SqlDbType.Int)
                                                   .Value = Convert.ToInt32(semester);

                                    cmd.Parameters.Add("@ADDITIONAL_EXAM_FEES", SqlDbType.Int)
                                                   .Value = 0;

                                    cmd.ExecuteNonQuery();
                                }

                                transaction.Commit();
                                savedCount++;
                                nextSubjectId++; // increment for next row
                            }
                            catch (Exception ex)
                            {
                                transaction.Rollback();
                                throw new Exception(
                                    "Row " + (i + 1) + " insert failed: " + ex.Message);
                            }
                        }
                    }
                }

                ScriptManager.RegisterClientScriptBlock(
                    this, this.GetType(), "",
                    "alert('" + savedCount + " Record(s) Inserted Successfully');", true);

                grid_record.DataSource = null;
                grid_record.DataBind();
            }
        }
        catch (Exception ex)
        {
            Utilities.ShowMessage("Error: " + ex.Message, msg, MessageType.Danger);
        }
    }
     
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect("AdmissionSubject.aspx");
    }

    protected void imgbtn_delete_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btndelete = (ImageButton)sender;
            GridViewRow gvrow = (GridViewRow)btndelete.NamingContainer;
             
            int subjectId = Convert.ToInt32(
                grid_product.DataKeys[gvrow.RowIndex].Values["SUBJECT_ID"]);

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                string query = "DELETE FROM ADMISSION_SUBJECT WHERE SUBJECT_ID = @SUBJECT_ID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.CommandType = CommandType.Text;

                    cmd.Parameters.Add("@SUBJECT_ID", SqlDbType.Int).Value = subjectId;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
             
            GetDetails();

            ScriptManager.RegisterClientScriptBlock(
                this,
                this.GetType(),
                "",
                "alert('Record deleted successfully');",
                true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(
                this,
                this.GetType(),
                "",
                "alert('Delete failed: " + ex.Message.Replace("'", "") + "');",
                true);
        }
    }
}