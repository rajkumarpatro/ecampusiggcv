using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdmissionApproveStudents : System.Web.UI.Page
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
            }
            else
            {
                Response.Redirect("adminlogin.aspx");
            }
            if (!IsPostBack)
            {
                admissionHelper.setAdmissionAllClassType(ddl_admissionclasstype);

                admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
                ddl_admissionclass.Items.Insert(0, new ListItem("Select", "0"));
                for (int i = 1; i <= 8; i++)
                {
                    ddl_part.Items.Add(new ListItem(i.ToString(), i.ToString()));
                }
            }

        }

    }

    protected void ClearMyPage()
    {


    }

    protected void GetDetails()
    {
        try
        {
            string str_query = @"
        SELECT
            ABC_ID,
            STUDENT_NAME,
            FATHERNAME,
            GENDER,
            CATEGORY,
            MOBILENO,
            PASSWORD
        FROM ADMISSION
        WHERE ISNULL(VERIFY,0) = 1
        ORDER BY ABC_ID";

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

    //protected void btn_search_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        string course = ddl_admissionclass.SelectedValue;
    //        string semester = ddl_part.SelectedValue;
    //        string regType = ddl_admissionclasstype.SelectedValue;
    //        string combination = ddl_combination.SelectedValue;
    //        string feesStatus = ddlFeesStatus.SelectedValue;

    //        string query = @"SELECT ABC_ID, STUDENT_NAME, FATHERNAME, GENDER, COMBINATION, CATEGORY, MOBILENO, PASSWORD, FEES_PAID, PAID_AMT
    //                     FROM ADMISSION
    //                     WHERE 1=1";

    //        SqlConnection conn = new SqlConnection(Connection.My_Connection());
    //        SqlCommand cmd = new SqlCommand();
    //        cmd.Connection = conn;

    //        if (regType != "0")
    //        {
    //            query += " AND REGISTRATION_TYPE=@REGISTRATION_TYPE"; cmd.Parameters.AddWithValue("@REGISTRATION_TYPE", regType);
    //        }

    //        if (course != "0")
    //        {
    //            query += " AND COURSE_ID=@COURSE_ID"; cmd.Parameters.AddWithValue("@COURSE_ID", course);
    //        }

    //        if (semester != "0")
    //        {
    //            query += " AND SEMESTER=@SEMESTER"; cmd.Parameters.AddWithValue("@SEMESTER", semester);
    //        }

    //        if (combination != "0")
    //        {
    //            query += " AND COMBINATION=@COMBINATION"; cmd.Parameters.AddWithValue("@COMBINATION", combination);
    //        }

    //        // Fees Filter
    //        if (feesStatus == "YES")
    //        {
    //            query += " AND FEES_PAID='YES'";
    //        }
    //        else if (feesStatus == "NO")
    //        {
    //            query += " AND (FEES_PAID IS NULL OR FEES_PAID='')";
    //        }

    //        query += " ORDER BY STUDENT_NAME";

    //        cmd.CommandText = query;

    //        DataTable dt = new DataTable();

    //        SqlDataAdapter da = new SqlDataAdapter(cmd);
    //        da.Fill(dt);

    //        grid_product.DataSource = dt;
    //        grid_product.DataBind();
    //    }
    //    catch (Exception ex)
    //    {
    //        ScriptManager.RegisterClientScriptBlock(
    //            this,
    //            this.GetType(),
    //            "",
    //            "alert('Error : " + ex.Message.Replace("'", "") + "');",
    //            true);
    //    }
    //}

    protected void btn_search_Click(object sender, EventArgs e)
    {
        try
        {
            string course = ddl_admissionclass.SelectedValue;
            string semester = ddl_part.SelectedValue;
            string regType = ddl_admissionclasstype.SelectedValue;
            string combination = ddl_combination.SelectedValue;
            string feesStatus = ddlFeesStatus.SelectedValue;

            string query = @"
        SELECT
            REGISTRATION_ID,
            ABC_ID,
            STUDENT_NAME,
            FATHERNAME,
            MOTHERNAME,
            GENDER,
            CATEGORY,
            MOBILENO,
            E_MAIL,
            ADHARNUMBER,
            ADDRESS,
            COMBINATION,
            REGISTRATION_TYPE,
            SEMESTER,
            PASSWORD,
            FEES_PAID,
            PAID_AMT,
            FEES_DATE,
            VERIFY
        FROM ADMISSION 
        WHERE 1=1 AND ISNULL(VERIFY,0) = 1";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                if (regType != "0")
                {
                    query += " AND REGISTRATION_TYPE=@REGISTRATION_TYPE";
                    cmd.Parameters.AddWithValue("@REGISTRATION_TYPE", regType);
                }

                if (course != "0")
                {
                    query += " AND COURSE_ID=@COURSE_ID";
                    cmd.Parameters.AddWithValue("@COURSE_ID", course);
                }

                if (semester != "0")
                {
                    query += " AND SEMESTER=@SEMESTER";
                    cmd.Parameters.AddWithValue("@SEMESTER", semester);
                }

                if (combination != "0")
                {
                    query += " AND COMBINATION=@COMBINATION";
                    cmd.Parameters.AddWithValue("@COMBINATION", combination);
                }

                if (feesStatus == "YES")
                {
                    query += " AND FEES_PAID='YES'";
                }
                else if (feesStatus == "NO")
                {
                    query += " AND ISNULL(FEES_PAID,'') <> 'YES'";
                }

                query += " ORDER BY STUDENT_NAME";

                cmd.CommandText = query;

                DataTable dt = new DataTable();

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                da.Fill(dt);

                grid_product.DataSource = dt;
                grid_product.DataBind();
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(
                this,
                this.GetType(),
                "",
                "alert('Error : " + ex.Message.Replace("'", "") + "');",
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
     
    protected void ddl_admissionclasstype_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void ddl_part_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setCombinationSubject(ddl_combination, ddl_admissionclass.SelectedValue);
        ddl_combination.Items.Insert(0, new ListItem("Select", "0"));
    }
    protected void ddlFeesStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        btn_search_Click(sender, e);
    }

    private DataTable GetStudentData()
    {
        DataTable dt = new DataTable();

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            SqlCommand cmd = new SqlCommand("SP_ADMISSION_STUDENT_EXPORT_FEES_PAIND_OR_NOT", con);

            cmd.CommandType = CommandType.StoredProcedure; 
            cmd.Parameters.AddWithValue("@REGISTRATION_TYPE", ddl_admissionclasstype.SelectedValue == "0" ? (object)DBNull.Value : ddl_admissionclasstype.SelectedValue); 
            cmd.Parameters.AddWithValue("@COURSE_ID", Convert.ToInt32(ddl_admissionclass.SelectedValue)); 
            cmd.Parameters.AddWithValue("@SEMESTER", Convert.ToInt32(ddl_part.SelectedValue)); 
            cmd.Parameters.AddWithValue("@COMBINATION", ddl_combination.SelectedValue == "0" ? "" : ddl_combination.SelectedValue); 
            cmd.Parameters.AddWithValue("@FEES_STATUS", ddlFeesStatus.SelectedValue);

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            da.Fill(dt);
        }

        return dt;
    }
    protected void btnExportExcel_Click(object sender, EventArgs e)
    {
        DataTable dt = GetStudentData();

        GridView gv = new GridView();
        gv.DataSource = dt;
        gv.DataBind();

        Response.Clear();
        Response.Buffer = true;

        Response.AddHeader("content-disposition",
            "attachment;filename=Students.xls");

        Response.Charset = "";
        Response.ContentType = "application/vnd.ms-excel";

        StringWriter sw = new StringWriter();
        HtmlTextWriter hw = new HtmlTextWriter(sw);

        gv.RenderControl(hw);

        Response.Write(sw.ToString());
        Response.End();
    }
}