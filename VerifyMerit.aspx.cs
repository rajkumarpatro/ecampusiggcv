using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class VerifyMerit : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    AdmissionHelper admissionHelper = new AdmissionHelper();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["admin"] != null)
            {
                DataTable dt_admin = Session["admin"] as DataTable;

                admissionHelper.setAdmissionAllClassType(ddl_admissionclasstype);

                admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
                ddl_admissionclass.Items.Insert(0, new ListItem("Select", "0"));
                for (int i = 1; i <= 8; i++)
                {
                    ddl_part.Items.Add(new ListItem(i.ToString(), i.ToString()));
                }
                ClearMyPage();
            }
            else
            {
                Response.Redirect("adminlogin.aspx");
            }
            

        }

    }

    protected void ClearMyPage()
    {
        txt_ABCIDSearch.Text = "";

    }

    protected void GetDetails()
    {
        try
        {
            string str_query = @" SELECT ABC_ID, STUDENT_NAME, FATHERNAME, GENDER, CATEGORY, MOBILENO, PASSWORD FROM ADMISSION ORDER BY ABC_ID";

            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(str_query, conn))
                {
                    cmd.CommandType = CommandType.Text; 
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        conn.Open();
                        da.Fill(dt);
                    }
                }
            }

            grid_product.DataSource = dt;
            grid_product.DataBind();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error: " + ex.Message + "')", true);
        }
    }
    protected void grid_product_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "EditRow")
        {
            string abcId = e.CommandArgument.ToString();

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Edit ABC_ID: " + abcId + "')", true);

        }
    }

    protected void btn_search_Click(object sender, EventArgs e)
    {
        try
        {
            string course = ddl_admissionclass.SelectedValue;
            string semester = ddl_part.SelectedValue;
            string regType = ddl_admissionclasstype.SelectedValue;
            string combination = ddl_combination.SelectedValue;
            string verifyStatus = ddlVerifyStatus.SelectedValue;
            string abcId = txt_ABCIDSearch.Text.Trim();

            string query = @"SELECT ABC_ID, STUDENT_NAME, FATHERNAME,
                        GENDER, COMBINATION, CATEGORY,
                        MOBILENO, PASSWORD, VERIFY
                        FROM ADMISSION
                        WHERE 1 = 1";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;

                    if (regType != "0")
                    {
                        query += " AND UPPER(REGISTRATION_TYPE)=UPPER(@REGISTRATION_TYPE)";
                        cmd.Parameters.AddWithValue("@REGISTRATION_TYPE", regType);
                    }

                    if (course != "0")
                    {
                        query += " AND COURSE_ID=@COURSE_ID";
                        cmd.Parameters.AddWithValue("@COURSE_ID", Convert.ToInt32(course));
                    }

                    if (semester != "0")
                    {
                        query += " AND SEMESTER=@SEMESTER";
                        cmd.Parameters.AddWithValue("@SEMESTER", Convert.ToInt32(semester));
                    }

                    if (combination != "0")
                    {
                        query += " AND COMBINATION=@COMBINATION";
                        cmd.Parameters.AddWithValue("@COMBINATION", combination);
                    }

                    if (verifyStatus == "0")
                    {
                        query += " AND (VERIFY = 0 OR VERIFY IS NULL)";
                    }
                    else if (verifyStatus == "1")
                    {
                        query += " AND VERIFY = 1";
                    }

                    if (!string.IsNullOrEmpty(abcId))
                    {
                        query += " AND ABC_ID = @ABC_ID";
                        cmd.Parameters.AddWithValue("@ABC_ID", abcId);
                    }
                    query += " ORDER BY STUDENT_NAME";

                    cmd.CommandText = query;

                    DataTable dt = new DataTable();

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        conn.Open();
                        da.Fill(dt);
                    }

                    grid_product.DataSource = dt;
                    grid_product.DataBind();

                    ScriptManager.RegisterStartupScript(
                        this,
                        GetType(),
                        "msg",
                        "alert('Records Found : " + dt.Rows.Count + "');",
                        true);
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                "err",
                "alert('" + ex.Message.Replace("'", "") + "');",
                true);
        }
    }
    protected void ddlVerifyStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        btn_search_Click(sender, e);
    }

    protected void imgbtn_edit_Click(object sender, ImageClickEventArgs e)
    {

    }

    protected void lnk_Compulsory_Click(object sender, EventArgs e)
    {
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
            int insertedCount = 0;
            List<string> duplicateIds = new List<string>();

            string courseId = ddl_admissionclass.SelectedValue;
            string semester = ddl_part.SelectedValue;
            string regType = ddl_admissionclasstype.SelectedValue;
            string combination = ddl_combination.SelectedValue; // 🔥 NEW

            if (courseId == "0" || semester == "0" || regType == "0")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "",
                    "alert('Please select Course, Semester and Course Type');", true);
                return;
            }

            if (grid_record.Rows.Count == 0)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "",
                    "alert('No data found in grid');", true);
                return;
            }

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                conn.Open();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        for (int i = 0; i < grid_record.Rows.Count; i++)
                        {
                            GridViewRow row = grid_record.Rows[i];

                            if (row.Cells.Count < 7)
                                continue;

                            string abcId = row.Cells[0].Text.Trim();
                            string name = row.Cells[1].Text.Trim();
                            string father = row.Cells[2].Text.Trim();
                            string gender = row.Cells[3].Text.Trim();
                            string category = row.Cells[4].Text.Trim();
                            string mobile = row.Cells[5].Text.Trim();
                            string password = row.Cells[6].Text.Trim();

                            if (string.IsNullOrEmpty(abcId) || abcId == "&nbsp;")
                                continue;

                            using (SqlCommand cmd = new SqlCommand("SP_INSERT_ADMISSION_STUDENTS", conn, transaction))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;

                                cmd.Parameters.AddWithValue("@ABC_ID", abcId);
                                cmd.Parameters.AddWithValue("@STUDENT_NAME", name.ToUpper());
                                cmd.Parameters.AddWithValue("@FATHERNAME", father.ToUpper());
                                cmd.Parameters.AddWithValue("@GENDER", gender);
                                cmd.Parameters.AddWithValue("@CATEGORY", category);
                                cmd.Parameters.AddWithValue("@MOBILENO", mobile);
                                cmd.Parameters.AddWithValue("@PASSWORD", password);
                                cmd.Parameters.AddWithValue("@COURSE_ID", courseId);
                                cmd.Parameters.AddWithValue("@SEMESTER", semester);
                                cmd.Parameters.AddWithValue("@REGISTRATION_TYPE", regType);

                                // 🔥 MAIN FIX (Combination)
                                if (string.IsNullOrEmpty(combination) || combination == "0")
                                    cmd.Parameters.AddWithValue("@COMBINATION", DBNull.Value);
                                else
                                    cmd.Parameters.AddWithValue("@COMBINATION", combination);

                                cmd.Parameters.AddWithValue("@ACTION", "INSERT");

                                SqlParameter output = new SqlParameter("@RESULT", SqlDbType.VarChar, 20);
                                output.Direction = ParameterDirection.Output;
                                cmd.Parameters.Add(output);

                                cmd.ExecuteNonQuery();

                                string message = output.Value != null ? output.Value.ToString() : "";

                                if (message == "INSERTED")
                                    insertedCount++;
                                else if (message == "EXISTS")
                                    duplicateIds.Add(abcId);
                            }
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("Transaction Failed: " + ex.Message);
                    }
                }
            }

            string duplicateMsg = "";

            if (duplicateIds.Count > 0)
            {
                duplicateMsg = "\\nDuplicate ABC_IDs:\\n" + string.Join(", ", duplicateIds);
            }

            string msgStr = "alert('Inserted: " + insertedCount + duplicateMsg + "');";

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", msgStr, true);

            grid_record.DataSource = null;
            grid_record.DataBind();

            GetDetails();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "",
                "alert('System Error: " + ex.Message.Replace("'", "") + "');", true);
        }
    }

    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect("AdmissionSudentList.aspx");
    }
    protected void ddl_admissionclasstype_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
    }
    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(ddl_admissionclasstype.SelectedValue =="UG")
        {
            admissionHelper.setCombinationSubject(ddl_combination, ddl_admissionclass.SelectedValue);
            ddl_combination.Items.Insert(0, new ListItem("Select", "0"));
        }
        
    }

    protected void chkverify_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chk = (CheckBox)sender;

        GridViewRow row = (GridViewRow)chk.NamingContainer;

        string abcId = grid_product.DataKeys[row.RowIndex].Value.ToString();

        int verify = chk.Checked ? 1 : 0;

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            string query = @"UPDATE ADMISSION
                         SET VERIFY=@VERIFY
                         WHERE ABC_ID=@ABC_ID";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@VERIFY", verify);
            cmd.Parameters.AddWithValue("@ABC_ID", abcId);

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }

    
}