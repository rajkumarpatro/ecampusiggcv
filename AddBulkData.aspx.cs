using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AddBulkData : System.Web.UI.Page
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
                admissionHelper.setGender(ddl_gender);
                admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
                ddl_admissionclass.Items.Insert(0, new ListItem("Select", "0"));
                for (int i = 1; i <= 8; i++)
                {
                    ddl_part.Items.Add(new ListItem(i.ToString(), i.ToString()));
                }
                ClearMyPage();
            }
            else Response.Redirect("adminlogin.aspx");
        }
    }

    protected void ClearMyPage()
    {
        txt_ABCIDSearch.Text = "";
    }

    private string GetTableName()
    {
        return "ADMISSION";
    }

    private string GetSPName()
    {
        return "SP_INSERT_ADMISSION_STUDENTS";
    }

    protected void GetDetails()
    {
        try
        {
            string tableName = GetTableName();
            string str_query = string.Format(@"SELECT ABC_ID, STUDENT_NAME, FATHERNAME, GENDER, CATEGORY, MOBILENO, PASSWORD, VERIFY, MERIT_BY, 'Regular' AS STUDENT_TYPE FROM [{0}] ORDER BY ABC_ID", tableName);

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
            string errScript = string.Format("alert('{0}');", HttpUtility.JavaScriptStringEncode(ex.Message));
            ScriptManager.RegisterStartupScript(this, GetType(), "", errScript, true);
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

            string tableName = GetTableName();
            StringBuilder query = new StringBuilder(string.Format(@"SELECT ABC_ID, STUDENT_NAME, FATHERNAME, GENDER, COMBINATION, CATEGORY, MOBILENO, PASSWORD, VERIFY, MERIT_BY, 'Regular' AS STUDENT_TYPE FROM [{0}] WHERE 1 = 1", tableName));

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;

                    // 1. Registration Type Filter
                    if (!string.IsNullOrEmpty(regType) && regType != "0" && regType != "-1")
                    {
                        query.Append(" AND UPPER(ISNULL(REGISTRATION_TYPE, '')) = UPPER(@REGISTRATION_TYPE)");
                        cmd.Parameters.Add("@REGISTRATION_TYPE", SqlDbType.VarChar, 50).Value = regType;
                    }

                    // 2. Course Filter
                    int courseId;
                    if (!string.IsNullOrEmpty(course) && course != "0" && course != "-1" && int.TryParse(course, out courseId))
                    {
                        query.Append(" AND COURSE_ID = @COURSE_ID");
                        cmd.Parameters.Add("@COURSE_ID", SqlDbType.Int).Value = courseId;
                    }

                    // 3. Semester Filter
                    int semId;
                    if (!string.IsNullOrEmpty(semester) && semester != "0" && semester != "-1" && int.TryParse(semester, out semId))
                    {
                        query.Append(" AND SEMESTER = @SEMESTER");
                        cmd.Parameters.Add("@SEMESTER", SqlDbType.Int).Value = semId;
                    }

                    // 4. Combination Filter
                    if (!string.IsNullOrEmpty(combination) && combination != "0" && combination != "-1")
                    {
                        query.Append(" AND COMBINATION = @COMBINATION");
                        cmd.Parameters.Add("@COMBINATION", SqlDbType.VarChar, 50).Value = combination;
                    }

                    // 5. Verification Status Filter
                    if (verifyStatus == "0")
                    {
                        query.Append(" AND (VERIFY = 0 OR VERIFY IS NULL)");
                    }
                    else if (verifyStatus == "1")
                    {
                        query.Append(" AND VERIFY = 1");
                    }

                    // 6. ABC ID Filter
                    if (!string.IsNullOrEmpty(abcId))
                    {
                        query.Append(" AND ABC_ID = @ABC_ID");
                        cmd.Parameters.Add("@ABC_ID", SqlDbType.VarChar, 50).Value = abcId;
                    }

                    query.Append(" ORDER BY STUDENT_NAME");

                    cmd.CommandText = query.ToString();

                    DataTable dt = new DataTable();

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        conn.Open();
                        da.Fill(dt);
                    }

                    grid_product.DataSource = dt;
                    grid_product.DataBind();

                    string script = string.Format("alert('Records Found : {0}');", dt.Rows.Count);
                    ScriptManager.RegisterStartupScript(this, GetType(), "msg", script, true);
                }
            }
        }
        catch (Exception ex)
        {
            string errScript = string.Format("alert('{0}');", HttpUtility.JavaScriptStringEncode(ex.Message));
            ScriptManager.RegisterStartupScript(this, GetType(), "err", errScript, true);
        }
    }

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            string tableName = GetTableName();

            // 1. Sanitize/Validate Table Name against SQL Injection
            string[] allowedTables = { "ADMISSION" };
            if (!Array.Exists(allowedTables, t => t.Equals(tableName, StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception("Invalid database table detected.");
            }

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                con.Open();

                // 2. Duplicate Check
                string chkQuery = string.Format(@"SELECT COUNT(1) FROM [{0}] WHERE ABC_ID = @NEWABC AND ABC_ID <> @OLDABC", tableName);
                using (SqlCommand chk = new SqlCommand(chkQuery, con))
                {
                    chk.Parameters.Add("@NEWABC", SqlDbType.VarChar, 50).Value = txt_ABCID.Text.Trim();
                    chk.Parameters.Add("@OLDABC", SqlDbType.VarChar, 50).Value = hfOldABCID.Value;

                    if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "dup", "alert('ABC ID already exists');", true);
                        return;
                    }
                }

                // 3. Perform Update
                string updateQuery = string.Format(@"UPDATE [{0}] 
            SET ABC_ID=@NEWABC, STUDENT_NAME=@NAME, FATHERNAME=@FATHER, CATEGORY=@CATEGORY, 
                MOBILENO=@MOBILE, PASSWORD=@PASSWORD, GENDER=@GENDER, REGISTRATION_TYPE=@REGISTRATION_TYPE, 
                COURSE_ID=@COURSE_ID, SEMESTER=@SEMESTER 
            WHERE ABC_ID=@OLDABC", tableName);

                using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                {
                    cmd.Parameters.Add("@NEWABC", SqlDbType.VarChar, 50).Value = txt_ABCID.Text.Trim();
                    cmd.Parameters.Add("@NAME", SqlDbType.NVarChar, 100).Value = txt_StudentName.Text.Trim();
                    cmd.Parameters.Add("@FATHER", SqlDbType.NVarChar, 100).Value = txt_FatherName.Text.Trim();
                    cmd.Parameters.Add("@CATEGORY", SqlDbType.VarChar, 50).Value = txt_Category.Text.Trim();
                    cmd.Parameters.Add("@MOBILE", SqlDbType.VarChar, 15).Value = txt_Mobile.Text.Trim();
                    cmd.Parameters.Add("@PASSWORD", SqlDbType.VarChar, 100).Value = txt_Password.Text.Trim();
                    cmd.Parameters.Add("@GENDER", SqlDbType.VarChar, 20).Value = ddl_gender.SelectedValue;
                    cmd.Parameters.Add("@REGISTRATION_TYPE", SqlDbType.VarChar, 50).Value = ddl_admissionclasstype.SelectedValue;
                    cmd.Parameters.Add("@COURSE_ID", SqlDbType.Int).Value = Convert.ToInt32(ddl_admissionclass.SelectedValue);
                    cmd.Parameters.Add("@SEMESTER", SqlDbType.Int).Value = Convert.ToInt32(ddl_part.SelectedValue);
                    cmd.Parameters.Add("@OLDABC", SqlDbType.VarChar, 50).Value = hfOldABCID.Value;

                    cmd.ExecuteNonQuery();
                }
            }

            // 4. UI Reset
            ResetFormControls();
            btn_search_Click(null, null);

            ScriptManager.RegisterStartupScript(this, GetType(), "succ", "alert('Record Updated Successfully');", true);
        }
        catch (Exception ex)
        {
            string errScript = string.Format("alert('{0}');", HttpUtility.JavaScriptStringEncode(ex.Message));
            ScriptManager.RegisterStartupScript(this, GetType(), "err", errScript, true);
        }
    }

    protected void grid_product_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "EditRow")
        {
            try
            {
                string abcId = Convert.ToString(e.CommandArgument);
                string tableName = GetTableName();

                // 1. Sanitize/Validate Table Name against SQL Injection
                string[] allowedTables = { "ADMISSION" };
                if (!Array.Exists(allowedTables, t => t.Equals(tableName, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new Exception("Invalid database table detected.");
                }

                using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
                {
                    string query = string.Format(@"SELECT ABC_ID, STUDENT_NAME, FATHERNAME, CATEGORY, 
                                                MOBILENO, PASSWORD, GENDER, REGISTRATION_TYPE, 
                                                COURSE_ID, SEMESTER 
                                             FROM [{0}] WHERE ABC_ID = @ABC_ID", tableName);

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@ABC_ID", SqlDbType.VarChar, 50).Value = abcId;
                        con.Open();

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                pnlUpdate.Visible = true;
                                btnUpdate.Visible = true;

                                hfOldABCID.Value = dr["ABC_ID"] != DBNull.Value ? dr["ABC_ID"].ToString() : string.Empty;

                                txt_ABCID.Text = dr["ABC_ID"] != DBNull.Value ? dr["ABC_ID"].ToString() : string.Empty;
                                txt_StudentName.Text = dr["STUDENT_NAME"] != DBNull.Value ? dr["STUDENT_NAME"].ToString() : string.Empty;
                                txt_FatherName.Text = dr["FATHERNAME"] != DBNull.Value ? dr["FATHERNAME"].ToString() : string.Empty;
                                txt_Category.Text = dr["CATEGORY"] != DBNull.Value ? dr["CATEGORY"].ToString() : string.Empty;
                                txt_Mobile.Text = dr["MOBILENO"] != DBNull.Value ? dr["MOBILENO"].ToString() : string.Empty;
                                txt_Password.Text = dr["PASSWORD"] != DBNull.Value ? dr["PASSWORD"].ToString() : string.Empty;

                                BindDropDownList(ddl_gender, dr["GENDER"]);
                                BindDropDownList(ddl_admissionclasstype, dr["REGISTRATION_TYPE"]);

                                if (!string.IsNullOrEmpty(ddl_admissionclasstype.SelectedValue))
                                {
                                    admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
                                }

                                BindDropDownList(ddl_admissionclass, dr["COURSE_ID"]);
                                BindDropDownList(ddl_part, dr["SEMESTER"]);
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "notfound", "alert('Record not found.');", true);
                                return;
                            }
                        }
                    }
                }

                ScriptManager.RegisterStartupScript(this, GetType(), "scroll", "window.scrollTo(0,0);", true);
            }
            catch (Exception ex)
            {
                string errScript = string.Format("alert('{0}');", HttpUtility.JavaScriptStringEncode(ex.Message));
                ScriptManager.RegisterStartupScript(this, GetType(), "err", errScript, true);
            }
        }
    }

    // Helper method for Form Reset
    private void ResetFormControls()
    {
        btnUpdate.Visible = false;
        pnlUpdate.Visible = false;

        txt_ABCID.Text = string.Empty;
        txt_StudentName.Text = string.Empty;
        txt_FatherName.Text = string.Empty;
        txt_Category.Text = string.Empty;
        txt_Mobile.Text = string.Empty;
        txt_Password.Text = string.Empty;

        if (ddl_gender.Items.Count > 0) ddl_gender.SelectedIndex = 0;
        if (ddl_admissionclasstype.Items.Count > 0) ddl_admissionclasstype.SelectedIndex = 0;
        if (ddl_admissionclass.Items.Count > 0) ddl_admissionclass.SelectedIndex = 0;
        if (ddl_part.Items.Count > 0) ddl_part.SelectedIndex = 0;
    }

    // Helper method to safely set DropDownList values without exceptions
    private void BindDropDownList(DropDownList ddl, object dbValue)
    {
        if (ddl == null || dbValue == DBNull.Value || dbValue == null) return;

        string val = dbValue.ToString().Trim();
        ddl.ClearSelection();

        ListItem itemByVal = ddl.Items.FindByValue(val);
        if (itemByVal != null)
        {
            itemByVal.Selected = true;
            return;
        }

        ListItem itemByText = ddl.Items.FindByText(val);
        if (itemByText != null)
        {
            itemByText.Selected = true;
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
            string combination = ddl_combination.SelectedValue;

            // Form level basic validation
            if (courseId == "0" || semester == "0" || regType == "0")
            {
                ScriptManager.RegisterClientScriptBlock(this, GetType(), "valErr", "alert('Please select Course, Semester and Course Type');", true);
                return;
            }

            if (grid_record.Rows.Count == 0)
            {
                ScriptManager.RegisterClientScriptBlock(this, GetType(), "emptyErr", "alert('No data found in grid');", true);
                return;
            }

            string spName = GetSPName();

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (GridViewRow row in grid_record.Rows)
                        {
                            // Ensure grid row has enough columns
                            if (row.Cells.Count < 7) continue;

                            string abcId = SafeSubstring(HttpUtility.HtmlDecode(row.Cells[0].Text).Trim(), 20);
                            string name = SafeSubstring(HttpUtility.HtmlDecode(row.Cells[1].Text).Trim().ToUpper(), 50);
                            string father = SafeSubstring(HttpUtility.HtmlDecode(row.Cells[2].Text).Trim().ToUpper(), 50);

                            string gender = HttpUtility.HtmlDecode(row.Cells[3].Text).Trim();
                            gender = SafeSubstring(gender, 6);

                            string category = SafeSubstring(HttpUtility.HtmlDecode(row.Cells[4].Text).Trim(), 10);

                            string mobileRaw = HttpUtility.HtmlDecode(row.Cells[5].Text).Trim();
                            string mobile = System.Text.RegularExpressions.Regex.Replace(mobileRaw, @"[^\d]", "");
                            mobile = SafeSubstring(mobile, 10);

                            string password = SafeSubstring(HttpUtility.HtmlDecode(row.Cells[6].Text).Trim(), 20);

                            if (string.IsNullOrEmpty(abcId)) continue;

                            using (SqlCommand cmd = new SqlCommand(spName, conn, transaction))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;

                                cmd.Parameters.AddWithValue("@ABC_ID", abcId);
                                cmd.Parameters.AddWithValue("@STUDENT_NAME", name);
                                cmd.Parameters.AddWithValue("@FATHERNAME", father);
                                cmd.Parameters.AddWithValue("@GENDER", gender);
                                cmd.Parameters.AddWithValue("@CATEGORY", category);
                                cmd.Parameters.AddWithValue("@MOBILENO", mobile);
                                cmd.Parameters.AddWithValue("@PASSWORD", password);
                                cmd.Parameters.AddWithValue("@COURSE_ID", courseId);
                                cmd.Parameters.AddWithValue("@SEMESTER", semester);
                                cmd.Parameters.AddWithValue("@REGISTRATION_TYPE", regType);

                                if (string.IsNullOrEmpty(combination) || combination == "0" || combination == "-1")
                                {
                                    cmd.Parameters.AddWithValue("@COMBINATION", DBNull.Value);
                                }
                                else
                                {
                                    cmd.Parameters.AddWithValue("@COMBINATION", combination);
                                }

                                cmd.Parameters.AddWithValue("@ACTION", "INSERT");

                                SqlParameter output = new SqlParameter("@RESULT", SqlDbType.VarChar, 20)
                                {
                                    Direction = ParameterDirection.Output
                                };
                                cmd.Parameters.Add(output);

                                cmd.ExecuteNonQuery();

                                string message = output.Value != null ? output.Value.ToString() : string.Empty;

                                if (message.Equals("INSERTED", StringComparison.OrdinalIgnoreCase))
                                {
                                    insertedCount++;
                                }
                                else if (message.Equals("EXISTS", StringComparison.OrdinalIgnoreCase))
                                {
                                    duplicateIds.Add(abcId);
                                }
                            }
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw ex;
                    }
                }
            }

            string duplicateMsg = duplicateIds.Count > 0 ? "\\nDuplicate ABC_IDs:\\n" + string.Join(", ", duplicateIds) : string.Empty;
            string msgStr = string.Format("alert('Inserted: {0}{1}');", insertedCount, duplicateMsg);

            ScriptManager.RegisterClientScriptBlock(this, GetType(), "alert", msgStr, true);

            grid_record.DataSource = null;
            grid_record.DataBind();

            btn_search_Click(null, null);
        }
        catch (Exception ex)
        {
            string cleanMsg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
            cleanMsg = cleanMsg.Replace("'", "\\'").Replace("\r", "").Replace("\n", " ");

            ScriptManager.RegisterClientScriptBlock(this, GetType(), "err", string.Format("alert('Error Details: {0}');", cleanMsg), true);
        }
    }

    private string SafeSubstring(string input, int maxLength)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;
        return input.Length <= maxLength ? input : input.Substring(0, maxLength);
    }

    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect("AddBulkData.aspx");
    }

    protected void ddl_admissionclasstype_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
    }

    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_admissionclasstype.SelectedValue == "UG")
        {
            admissionHelper.setCombinationSubject(ddl_combination, ddl_admissionclass.SelectedValue);
            ddl_combination.Items.Insert(0, new ListItem("Select", "0"));
        }
    }

    protected void ddl_ddl_admissionclassupdate_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
    }

    protected void ddl_admissionclassupdate_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_admissionclasstype.SelectedValue == "UG")
        {
            admissionHelper.setCombinationSubject(ddl_combination, ddl_admissionclass.SelectedValue);
            ddl_combination.Items.Insert(0, new ListItem("Select", "0"));
        }
    }

    protected void chkverify_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            CheckBox chk = (CheckBox)sender;
            GridViewRow row = (GridViewRow)chk.NamingContainer;

            string abcId = grid_product.DataKeys[row.RowIndex].Value.ToString();
            int verify = chk.Checked ? 1 : 0;

            string meritBy = Session["User_name"] != null ? Session["User_name"].ToString() : string.Empty;

            string tableName = GetTableName();

            string[] allowedTables = { "ADMISSION" };
            if (!Array.Exists(allowedTables, t => t.Equals(tableName, StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception("Invalid database table detected.");
            }

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                string query = string.Format(@"UPDATE [{0}] 
                                           SET VERIFY = @VERIFY, 
                                               MERIT_BY = CASE WHEN @VERIFY = 1 THEN @MERIT_BY ELSE NULL END 
                                           WHERE ABC_ID = @ABC_ID", tableName);

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@VERIFY", SqlDbType.Int).Value = verify;
                    cmd.Parameters.Add("@MERIT_BY", SqlDbType.VarChar, 100).Value = (object)meritBy ?? DBNull.Value;
                    cmd.Parameters.Add("@ABC_ID", SqlDbType.VarChar, 50).Value = abcId;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            btn_search_Click(null, null);

            ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('Verification updated successfully');", true);
        }
        catch (Exception ex)
        {
            string errScript = string.Format("alert('{0}');", HttpUtility.JavaScriptStringEncode(ex.Message));
            ScriptManager.RegisterStartupScript(this, GetType(), "err", errScript, true);
        }
    }
}