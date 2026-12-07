using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class StudentSemsterCredit : System.Web.UI.Page
{
    AdmissionHelper admissionHelper = new AdmissionHelper();
    UIHelper uiHelper = new UIHelper();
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
            ddl_part.Items.Clear();
            for (int i = 1; i <= 8; i++)
            {
                ddl_part.Items.Add(new ListItem(i.ToString(), i.ToString()));
            }
            admissionHelper.setAdmissionClassType(ddl_admissionclasstype);
            admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
            admissionHelper.setCombinationSubject(ddl_combination, ddl_admissionclass.SelectedValue);
            ddl_combination.Items.Insert(0, new ListItem("Select", "0"));

        }
    }
    protected void btn_Search_Click(object sender, EventArgs e)
    {
        SearchList();
    }
    protected void SearchList()
    {
        try
        {
            string query = @"
        SELECT 
            A.REGISTRATION_ID,
            A.COMBINATION,
            A.COMBINATION_SUBJECTS,
            A.REGISTRATION_YEAR,
            A.STUDENT_NAME,
            A.FATHERNAME,
            A.GENDER,
            A.CATEGORY,
            A.MOBILENO,
            A.ADMISSION_NUMBER,

            C.CourseName,
            ADS.CREDITS,
ADS.REMARK,
            ISNULL(ADS.BALANCE_AMT,0) AS BALANCE_AMT
        FROM ADMISSION A
        INNER JOIN tbl_Course C 
            ON A.COURSE_ID = C.CourseId
        INNER JOIN ADMISSION_SEMESTER ADS 
            ON ADS.REGISTRATION_ID = A.REGISTRATION_ID
        WHERE 
            ADMISSION_CANCEL IS NULL
            AND ISNULL(ADS.FEES_PAID,'NO') = 'YES'
            AND A.COURSE_ID = @CourseId
            AND A.SEMESTER = @Semester";

            // Optional Combination filter
            if (ddl_combination.SelectedValue != "0")
            {
                query += " AND A.COMBINATION = @Combination";
            }

            query += " ORDER BY A.ADMISSION_NUMBER";


            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // Required params
                    cmd.Parameters.Add("@CourseId", SqlDbType.Int)
                        .Value = Convert.ToInt32(ddl_admissionclass.SelectedValue);

                    cmd.Parameters.Add("@Semester", SqlDbType.Int)
                        .Value = Convert.ToInt32(ddl_part.SelectedValue);

                    // Optional param
                    if (ddl_combination.SelectedValue != "0")
                    {
                        cmd.Parameters.Add("@Combination", SqlDbType.VarChar, 50)
                            .Value = ddl_combination.SelectedValue;
                    }

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        // Extra column
                        dt.Columns.Add("ROW_COLOR", typeof(string));

                        // Find duplicates
                        var duplicateGroups = dt.AsEnumerable()
                            .Where(r => !string.IsNullOrWhiteSpace(r.Field<string>("ADMISSION_NUMBER")))
                            .GroupBy(r => r.Field<string>("ADMISSION_NUMBER").Trim())
                            .Where(g => g.Count() > 1)
                            .SelectMany(g => g)
                            .ToList();


                        foreach (DataRow row in dt.Rows)
                        {
                            string admNo = row["ADMISSION_NUMBER"].ToString().Trim();

                            int balanceAmt = row["BALANCE_AMT"] == DBNull.Value
                                            ? 0
                                            : Convert.ToInt32(row["BALANCE_AMT"]);

                            if (string.IsNullOrEmpty(admNo))
                            {
                                row["ROW_COLOR"] = "YELLOW";
                            }
                            else if (balanceAmt > 0 || duplicateGroups.Contains(row))
                            {
                                row["ROW_COLOR"] = "RED";
                            }
                        }


                        gv_admission.DataSource = dt;
                        gv_admission.DataBind();


                        int totalRecords = dt.Rows.Count;

                        int nonEligibleCount = dt.AsEnumerable()
                            .Count(r => r["ROW_COLOR"] != DBNull.Value
                                     && r["ROW_COLOR"].ToString() == "RED");

                        int eligibleCount = totalRecords - nonEligibleCount;

                         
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
                "alert('Error in Search: " + ex.Message + "')",
                true
            );
        }
    }


    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setCombinationSubject(ddl_combination, ddl_admissionclass.SelectedValue);
        ddl_combination.Items.Insert(0, new ListItem("Select", "0"));
    }

  

    protected void gv_admission_RowDataBound(object sender, GridViewRowEventArgs e) 
    {

    }

    protected void ddl_admissionclasstype_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
    }

    protected void btn_Credit_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("REGISTRATION_ID", typeof(int));
            dt.Columns.Add("CREDITS", typeof(int));
            dt.Columns.Add("REMARK", typeof(string));

            foreach (GridViewRow row in gv_admission.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    int regId = Convert.ToInt32(gv_admission.DataKeys[row.RowIndex].Value);

                    TextBox txtCredit = (TextBox)row.FindControl("txtCREDITS");
                    TextBox txtRemark = (TextBox)row.FindControl("txtREMARK");

                    int credit = 0;

                    if (!string.IsNullOrWhiteSpace(txtCredit.Text))
                    {
                        int.TryParse(txtCredit.Text.Trim(), out credit);
                    }

                    string remark = "";
                    if (txtRemark != null)
                        remark = txtRemark.Text.Trim();

                    dt.Rows.Add(regId, credit, remark);
                }
            }

            if (dt.Rows.Count == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                    "alert('No records found to update.');", true);
                return;
            }

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand("SP_INSERT_AND_UPDATE_STUDENTCREDITS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 120;

                    SqlParameter tvp = cmd.Parameters.Add("@CreditData", SqlDbType.Structured);
                    tvp.TypeName = "CreditType";
                    tvp.Value = dt;

                    con.Open();

                    int rows = cmd.ExecuteNonQuery();

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                        "alert('Credits Updated Successfully. Rows Affected : " + rows + "');", true);
                }
            }

            SearchList();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                "alert('Error : " + ex.Message.Replace("'", "") + "');", true);
        }
    }


}