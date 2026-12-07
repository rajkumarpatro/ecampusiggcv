using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class StudentTCRegister : System.Web.UI.Page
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

                GetDetails(); 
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
     
    protected void GetDetails()
    {
        try
        {
            string str_query = @"
                                SELECT
                                    ROW_NUMBER() OVER(ORDER BY REGISTRATION_ID) AS SR_NO, REGISTRATION_ID, ADMISSION_NUMBER, 
                                    ENROLLMENT_NUMBER, STUDENT_NAME, FATHER_NAME, MOTHER_NAME, DOB, FATHER_OCCUPATION, CATEGORY, 
                                    CASTE, RELIGION, PERMANENT_ADDRESS, LOCAL_ADDRESS, SUBJECT_NAME, CLASS10_DOCUMENT, CLASS12_DOCUMENT, 
                                    GRADE_AVAILABLE, AADHAR_NUMBER, MOBILE_NUMBER, EMAIL_ID, EXITED, EXIT_DATE, STUDENT_SIGNATURE
                                FROM ADMISSION
                                WHERE 1=1 ";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                 
                if (ddl_tcissued.SelectedValue != "ALL")
                {
                    str_query += " AND ISNULL(EXITED,'NO')=@EXITED";
                    cmd.Parameters.AddWithValue("@EXITED", ddl_tcissued.SelectedValue);
                }

                str_query += " ORDER BY STUDENT_NAME";

                cmd.CommandText = str_query;

                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                gvAdmission.DataSource = dt;
                gvAdmission.DataBind();
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('" + ex.Message.Replace("'", "") + "');", true);
        }
    }

    protected void gvAdmission_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Save")
        {
            GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;

            string registrationId = e.CommandArgument.ToString();

            DropDownList ddlExited = (DropDownList)row.FindControl("ddlExited");
            TextBox txtExitDate = (TextBox)row.FindControl("txtExitDate");

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                SqlCommand cmd = new SqlCommand(
                    @"UPDATE ADMISSION
                  SET EXITED=@EXITED,
                      EXIT_DATE=@EXIT_DATE
                  WHERE REGISTRATION_ID=@REGISTRATION_ID", con);

                cmd.Parameters.AddWithValue("@EXITED", ddlExited.SelectedValue);

                if (string.IsNullOrWhiteSpace(txtExitDate.Text))
                    cmd.Parameters.AddWithValue("@EXIT_DATE", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@EXIT_DATE", Convert.ToDateTime(txtExitDate.Text));

                cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            btn_search_Click(null, null);

            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                "alert('Record Saved Successfully');", true);
        }
    }

    protected void btn_search_Click(object sender, EventArgs e)
    {
        try
        {
            string course = ddl_admissionclass.SelectedValue;
            string semester = ddl_part.SelectedValue;
            string regType = ddl_admissionclasstype.SelectedValue; 
            string tcIssued = ddl_tcissued.SelectedValue;

            string query = @" SELECT
                                    ROW_NUMBER() OVER(ORDER BY REGISTRATION_ID) AS SR_NO,
                                    REGISTRATION_ID, ADMISSION_NUMBER, ENROLLMENT_NUMBER, ABC_ID,
                                    STUDENT_NAME, FATHER_NAME, MOBILE_NUMBER, COURSE_ID AS COURSE_NAME,
                                    COMBINATION AS COMBINATION_NAME, SEMESTER, EXITED, EXIT_DATE
                                FROM ADMISSION WHERE 1=1";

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
                 

                // TC Issued Filter
                if (tcIssued != "ALL")
                {
                    query += " AND ISNULL(EXITED,'NO')=@EXITED";
                    cmd.Parameters.AddWithValue("@EXITED", tcIssued);
                }

                query += " ORDER BY STUDENT_NAME";

                cmd.CommandText = query;

                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                gvAdmission.DataSource = dt;
                gvAdmission.DataBind();
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('" + ex.Message.Replace("'", "") + "');", true);
        }
    }

    private DataTable GetStudentData()
    {
        DataTable dt = new DataTable();

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand("SP_ADMISSION_STUDENT_EXPORT_FEES_PAID_OR_NOT", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@REGISTRATION_TYPE", ddl_admissionclasstype.SelectedValue == "0" ? (object)DBNull.Value : ddl_admissionclasstype.SelectedValue);
                cmd.Parameters.AddWithValue("@COURSE_ID", ddl_admissionclass.SelectedValue == "0" ? (object)DBNull.Value : Convert.ToInt32(ddl_admissionclass.SelectedValue));
                cmd.Parameters.AddWithValue("@SEMESTER", ddl_part.SelectedValue == "0" ? (object)DBNull.Value : Convert.ToInt32(ddl_part.SelectedValue));
                 
             
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
        }

        return dt;
    }

    protected void ddl_admissionclasstype_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
    }

    protected void ddl_part_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    
    
    protected void ddl_tcissued_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetDetails();
    }
     
    protected void btnExportExcel_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = GetStudentData();

            if (dt == null || dt.Rows.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                    "alert('No Data Found');", true);
                return;
            }

            // File Name
            string fileName = ddl_admissionclass.SelectedItem.Text.Trim();

            foreach (char c in Path.GetInvalidFileNameChars())
            {
                fileName = fileName.Replace(c.ToString(), "");
            }

            fileName = fileName.Replace(" ", "_")
                     + "_Sem_"
                     + ddl_part.SelectedValue
                     + "_AdmissionStudentReport.xls";

            // Create GridView
            GridView gv = new GridView();
            gv.AutoGenerateColumns = true;
            gv.DataSource = dt;
            gv.DataBind();

            Response.Clear();
            Response.Buffer = true;
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + fileName);

            using (StringWriter sw = new StringWriter())
            {
                HtmlTextWriter hw = new HtmlTextWriter(sw);

                gv.RenderControl(hw);

                Response.Output.Write(sw.ToString());
            }

            Response.Flush();
            Response.SuppressContent = false;
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                "alert('" + ex.Message.Replace("'", "") + "');", true);
        }
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
    }

}