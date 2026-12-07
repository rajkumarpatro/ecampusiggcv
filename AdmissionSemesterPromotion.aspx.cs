using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdmissionSemesterPromotion : System.Web.UI.Page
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


                        lblTotal.Text = "Total Records: " + totalRecords;
                        lblEligible.Text = "Eligible to Promote: " + eligibleCount;
                        lblNotEligible.Text = "Not Eligible: " + nonEligibleCount;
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


    

    protected void gv_admission_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string color = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ROW_COLOR"));

            CheckBox chkPromote = (CheckBox)e.Row.FindControl("chk_promote");

            // Default: checked
            chkPromote.Checked = true; //uncomment on production

            if (color == "YELLOW")
            {
                e.Row.BackColor = System.Drawing.Color.LightYellow;
            }
            else if (color == "RED")
            {
                e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#ffcccc");

                // Unchecked checkbox for RED rows
                chkPromote.Checked = false; //uncomment on production
            }
            // Disable Checkbox
            chkPromote.Enabled = false; //uncomment on production
        }
    }



    protected void ddl_admissionclasstype_SelectedIndexChanged(object sender, EventArgs e)
    {
        admissionHelper.setAdmissionAllClass(ddl_admissionclass, ddl_admissionclasstype.SelectedValue);
    }

    protected void ddl_admissionclass_SelectedIndexChanged(object sender, EventArgs e)
    {

        admissionHelper.setCombinationEnabledSubject(ddl_combination, ddl_admissionclass.SelectedValue);

    }
    protected void btn_promote_Click(object sender, EventArgs e)
    {
        int successCount = 0;
        int failedCount = 0;
        if (gv_admission.Rows.Count == 0)
            return;
        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            con.Open();

            foreach (GridViewRow row in gv_admission.Rows)
            {
                if (row.RowType != DataControlRowType.DataRow)
                    continue;

                CheckBox chkPromote = (CheckBox)row.FindControl("chk_promote");

                if (chkPromote != null && chkPromote.Checked)
                {
                    int registrationId = Convert.ToInt32(
                        gv_admission.DataKeys[row.RowIndex].Value
                    );

                    string gender = ((HiddenField)row.FindControl("hdnGender")).Value;
                    string category = ((HiddenField)row.FindControl("hdnCategory")).Value;

                    SqlTransaction tran = con.BeginTransaction();

                    try
                    {
                        PromoteStudent(registrationId, gender, category, tran);
                        tran.Commit();
                        successCount++;
                    }
                    catch
                    {
                        tran.Rollback();
                        failedCount++;
                     
                    }
                }
            }
        }

        ScriptManager.RegisterClientScriptBlock(
            this, this.GetType(), "",
            "alert('Promotion completed. Success: " + successCount +
            ", Failed: " + failedCount + "');",
            true
        );
        SearchList();
    }

    private void PromoteStudent(int registrationId, string gender, string category, SqlTransaction tran)
    {
        int admissionYear = admissionHelper.enabledSession();
        int courseId = Convert.ToInt32(ddl_admissionclass.SelectedValue);
        int nextSem = Convert.ToInt32(ddl_part.SelectedValue) + 1;

        bool isEvenSem = (nextSem % 2 == 0);
        string session = isEvenSem ? "JAN" : "JUNE";


        // =================================================
        // 1. UPDATE ADMISSION
        // =================================================
        using (SqlCommand cmdUpd = new SqlCommand(@"
        UPDATE ADMISSION
        SET SEMESTER = @SEMESTER,
            ACTION = 'UPDATE',
            DATETIMESTAMP = GETDATE()
        WHERE REGISTRATION_ID = @REGISTRATION_ID",
            tran.Connection, tran))
        {
            cmdUpd.Parameters.AddWithValue("@SEMESTER", nextSem);
            cmdUpd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
            cmdUpd.ExecuteNonQuery();
        }


        // =================================================
        // 2. FEES VARIABLES
        // =================================================
        int tf = 0, lab = 0, ad = 0, st = 0, cm = 0, af = 0, dev = 0, rr = 0;
        int phy = 0, gems = 0, cyl = 0, soci = 0, saf = 0, ic = 0, med = 0;
        int unions = 0, lib = 0, redcross = 0, nl = 0, pro = 0, jbs = 0;
        int lex = 0, auto = 0, regfees = 0, migration = 0, self = 0;
        int other = 0, phd = 0;


        // =================================================
        // 3. LOAD FEES (ODD SEM ONLY)
        // =================================================
        if (!isEvenSem)
        {
            DataTable dtFees = new DataTable();

            using (SqlCommand cmd = new SqlCommand("SP_ADMISSION_FEES",
                                                  tran.Connection, tran))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@COURSE_ID", SqlDbType.Int).Value = courseId;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dtFees);
                }
            }

            if (dtFees.Rows.Count == 0)
                throw new Exception("Fees not configured");

            DataRow f = dtFees.Rows[0];

            tf = Convert.ToInt32(f["TF"]);
            lab = Convert.ToInt32(f["LAB"]);
            ad = Convert.ToInt32(f["AD"]);
            st = Convert.ToInt32(f["ST"]);
            cm = Convert.ToInt32(f["CM"]);
            af = Convert.ToInt32(f["AF"]);
            dev = Convert.ToInt32(f["DEV"]);
            rr = Convert.ToInt32(f["RR"]);
            phy = Convert.ToInt32(f["PHY"]);
            gems = Convert.ToInt32(f["GEMS"]);
            cyl = Convert.ToInt32(f["CYL"]);
            soci = Convert.ToInt32(f["SOCI"]);
            saf = Convert.ToInt32(f["SAF"]);
            ic = Convert.ToInt32(f["IC"]);
            med = Convert.ToInt32(f["MED"]);
            unions = Convert.ToInt32(f["UNIONS"]);
            lib = Convert.ToInt32(f["LIB"]);
            redcross = Convert.ToInt32(f["REDCROSS"]);
            nl = Convert.ToInt32(f["NL"]);
            pro = Convert.ToInt32(f["PRO"]);
            jbs = Convert.ToInt32(f["JBS"]);
            lex = Convert.ToInt32(f["LEX"]);
            auto = Convert.ToInt32(f["AUTO"]);
            regfees = Convert.ToInt32(f["REGFEES"]);
            migration = Convert.ToInt32(f["MIGRATION"]);
            self = Convert.ToInt32(f["SELF"]);
            other = Convert.ToInt32(f["OTHER"]);
            phd = Convert.ToInt32(f["PHD"]);


            // Fee Rules
            if (gender == "FEMALE" || category == "SC" || category == "ST")
                tf = 0;

            if (gender == "FEMALE")
                lab = 0;

            if (nextSem != 1)
            {
                cm = 0;
                auto = 0;
            }
        }


        // =================================================
        // 4. TOTAL
        // =================================================
        int total =
            tf + lab + ad + st + cm + af + dev + rr + phy + gems + cyl +
            soci + saf + ic + med + unions + lib + redcross + nl + pro +
            jbs + lex + auto + regfees + migration + self + other + phd;


        // =================================================
        // 5. INSERT ADMISSION_SEMESTER
        // =================================================
        int regSemId = admissionHelper.getId(
            "ADMISSION_SEMESTER",
            "REGISTRATION_SEMESTER_ID");

        using (SqlCommand cmdSem = new SqlCommand(
            "SP_INSERT_UPDATE_ADMISSION_SEMESTER",
            tran.Connection, tran))
        {
            cmdSem.CommandType = CommandType.StoredProcedure;

            cmdSem.Parameters.AddWithValue("@REGISTRATION_SEMESTER_ID", regSemId);
            cmdSem.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
            cmdSem.Parameters.AddWithValue("@COURSE_ID", courseId);
            cmdSem.Parameters.AddWithValue("@SEMESTER", nextSem);
            cmdSem.Parameters.AddWithValue("@REGISTRATION_YEAR", admissionYear);
            cmdSem.Parameters.AddWithValue("@REGISTRATION_SESSION", session);
            cmdSem.Parameters.AddWithValue("@REGISTRATION_STATUS", "REGULAR");

            cmdSem.Parameters.AddWithValue("@TF", tf);
            cmdSem.Parameters.AddWithValue("@LAB", lab);
            cmdSem.Parameters.AddWithValue("@AD", ad);
            cmdSem.Parameters.AddWithValue("@ST", st);
            cmdSem.Parameters.AddWithValue("@CM", cm);
            cmdSem.Parameters.AddWithValue("@AF", af);
            cmdSem.Parameters.AddWithValue("@DEV", dev);
            cmdSem.Parameters.AddWithValue("@RR", rr);
            cmdSem.Parameters.AddWithValue("@PHY", phy);
            cmdSem.Parameters.AddWithValue("@GEMS", gems);
            cmdSem.Parameters.AddWithValue("@CYL", cyl);
            cmdSem.Parameters.AddWithValue("@SOCI", soci);
            cmdSem.Parameters.AddWithValue("@SAF", saf);
            cmdSem.Parameters.AddWithValue("@IC", ic);
            cmdSem.Parameters.AddWithValue("@MED", med);
            cmdSem.Parameters.AddWithValue("@UNIONS", unions);
            cmdSem.Parameters.AddWithValue("@LIB", lib);
            cmdSem.Parameters.AddWithValue("@REDCROSS", redcross);
            cmdSem.Parameters.AddWithValue("@NL", nl);
            cmdSem.Parameters.AddWithValue("@PRO", pro);
            cmdSem.Parameters.AddWithValue("@JBS", jbs);
            cmdSem.Parameters.AddWithValue("@LEX", lex);
            cmdSem.Parameters.AddWithValue("@AUTO", auto);
            cmdSem.Parameters.AddWithValue("@REGFEES", regfees);
            cmdSem.Parameters.AddWithValue("@MIGRATION", migration);
            cmdSem.Parameters.AddWithValue("@SELF", self);
            cmdSem.Parameters.AddWithValue("@OTHER", other);
            cmdSem.Parameters.AddWithValue("@PHD", phd);

            cmdSem.Parameters.AddWithValue("@Total", total);

            cmdSem.Parameters.AddWithValue("@FEES_DUE_DATE",
                DateTime.ParseExact(txt_duedate.Text, "dd-MM-yyyy",
                CultureInfo.InvariantCulture));

            cmdSem.ExecuteNonQuery();
        }


        // =================================================
        // 6. INSERT ADMISSION_SEMESTER_FEES (ODD ONLY)
        // =================================================
        if (!isEvenSem)
        {
            int feesId = 0;

            // Generate ID from DB (No Helper)
            using (SqlCommand cmdGetId = new SqlCommand(@"
            SELECT ISNULL(MAX(REGISTRATION_SEMESTER_FEES_ID),0)+1
            FROM ADMISSION_SEMESTER_FEES",
                tran.Connection, tran))
            {
                feesId = Convert.ToInt32(cmdGetId.ExecuteScalar());
            }


            using (SqlCommand cmdFees = new SqlCommand(
                "SP_INSERT_UPDATE_ADMISSION_SEMESTER_FEES",
                tran.Connection, tran))
            {
                cmdFees.CommandType = CommandType.StoredProcedure;

                // Use generated ID ✅
                cmdFees.Parameters.AddWithValue("@REGISTRATION_SEMESTER_FEES_ID", feesId);

                cmdFees.Parameters.AddWithValue("@REGISTRATION_SEMESTER_ID", regSemId);
                cmdFees.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                cmdFees.Parameters.AddWithValue("@COURSE_ID", courseId);
                cmdFees.Parameters.AddWithValue("@SEMESTER", nextSem);

                cmdFees.Parameters.AddWithValue("@TF", tf);
                cmdFees.Parameters.AddWithValue("@LAB", lab);
                cmdFees.Parameters.AddWithValue("@AD", ad);
                cmdFees.Parameters.AddWithValue("@ST", st);
                cmdFees.Parameters.AddWithValue("@CM", cm);
                cmdFees.Parameters.AddWithValue("@AF", af);
                cmdFees.Parameters.AddWithValue("@DEV", dev);
                cmdFees.Parameters.AddWithValue("@RR", rr);
                cmdFees.Parameters.AddWithValue("@PHY", phy);
                cmdFees.Parameters.AddWithValue("@GEMS", gems);
                cmdFees.Parameters.AddWithValue("@CYL", cyl);
                cmdFees.Parameters.AddWithValue("@SOCI", soci);
                cmdFees.Parameters.AddWithValue("@SAF", saf);
                cmdFees.Parameters.AddWithValue("@IC", ic);
                cmdFees.Parameters.AddWithValue("@MED", med);
                cmdFees.Parameters.AddWithValue("@UNIONS", unions);
                cmdFees.Parameters.AddWithValue("@LIB", lib);
                cmdFees.Parameters.AddWithValue("@REDCROSS", redcross);
                cmdFees.Parameters.AddWithValue("@NL", nl);
                cmdFees.Parameters.AddWithValue("@PRO", pro);
                cmdFees.Parameters.AddWithValue("@JBS", jbs);
                cmdFees.Parameters.AddWithValue("@LEX", lex);
                cmdFees.Parameters.AddWithValue("@AUTO", auto);
                cmdFees.Parameters.AddWithValue("@REGFEES", regfees);
                cmdFees.Parameters.AddWithValue("@MIGRATION", migration);
                cmdFees.Parameters.AddWithValue("@SELF", self);
                cmdFees.Parameters.AddWithValue("@OTHER", other);
                cmdFees.Parameters.AddWithValue("@PHD", phd);

                cmdFees.Parameters.AddWithValue("@total", total);

                cmdFees.Parameters.AddWithValue("@FEES_DUE_DATE",
                    DateTime.ParseExact(txt_duedate.Text,
                    "dd-MM-yyyy",
                    CultureInfo.InvariantCulture));

                cmdFees.ExecuteNonQuery();
            }
        }
    }


    protected void btnExportExcel_Click(object sender, EventArgs e)
    {
        SearchList(); // latest data load

        Response.Clear();
        Response.Buffer = true;
        Response.AddHeader("content-disposition", "attachment;filename=AdmissionList.xls");
        Response.Charset = "";
        Response.ContentType = "application/vnd.ms-excel";

        gv_admission.AllowPaging = false;
        gv_admission.DataBind();

        // Header style
        gv_admission.HeaderRow.BackColor = System.Drawing.Color.LightGray;

        // Remove checkbox text issue (optional)
        foreach (GridViewRow row in gv_admission.Rows)
        {
            // Agar checkbox hai first column me
            if (row.Cells[0].Controls.Count > 0)
            {
                CheckBox chk = row.Cells[0].Controls[0] as CheckBox;
                row.Cells[0].Text = chk != null && chk.Checked ? "Yes" : "No";
            }
        }

        using (System.IO.StringWriter sw = new System.IO.StringWriter())
        {
            using (HtmlTextWriter hw = new HtmlTextWriter(sw))
            {
                gv_admission.RenderControl(hw);

                string style = @"<style>
                table { border-collapse: collapse; }
                th { background-color: #d9d9d9; font-weight: bold; }
                td, th { border: 1px solid black; padding: 5px; text-align: center; }
            </style>";

                Response.Write(style);
                Response.Output.Write(sw.ToString());
                Response.Flush();
                Response.End();
            }
        }
    }

}