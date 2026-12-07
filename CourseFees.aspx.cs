using System;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CourseFees : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["admin"] == null)
            {
                Response.Redirect("adminlogin.aspx");
            }
            BindGrid();
        }
    }

    public void BindGrid()
    {
        try
        {
            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                string query = @"SELECT 
                                    AF.FEES_ID, AF.COURSE_ID, C.CourseName, 
                                    AF.TF, AF.LAB, AF.AD, AF.ST, AF.UNI, AF.PF, AF.AF, AF.PBF, 
                                    AF.Sports, AF.DEV, AF.CR, AF.LIB, AF.PWF, AF.ID, AF.CYC, AF.IEF,
                                    AF.CM, AF.PW, AF.RED, AF.PROS, AF.MED, AF.JBS, AF.SELF, AF.MIGRATION, AF.OTHER, AF.PHD, AF.Total
                                FROM ADMISSION_FEES AF
                                LEFT JOIN tbl_Course C ON AF.COURSE_ID = C.CourseId";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvFees.DataSource = dt;
                gvFees.DataBind();
            }
        }
        catch (Exception ex)
        {
            ShowAlert("Error loading main grid: " + ex.Message);
        }
    }

    // STEP 1: READ EXCEL & SHOW IN PREVIEW GRID
    protected void btnImport_Click(object sender, EventArgs e)
    {
        if (!fuExcel.HasFile)
        {
            ShowAlert("Kripya pehle Excel file select karein!");
            return;
        }

        string ext = Path.GetExtension(fuExcel.FileName).ToLower();
        if (ext != ".xls" && ext != ".xlsx")
        {
            ShowAlert("Sirf .xls aur .xlsx format support hota hai.");
            return;
        }

        try
        {
            string path = Server.MapPath("~/Uploads/");
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);

            string filePath = path + Path.GetFileName(fuExcel.FileName);
            fuExcel.SaveAs(filePath);

            DataTable dtExcel = ReadExcelToDataTable(filePath, ext);

            if (dtExcel != null && dtExcel.Rows.Count > 0)
            {
                // Save preview data into Session
                Session["ImportData"] = dtExcel;

                // Bind to Preview Grid
                gvPreview.DataSource = dtExcel;
                gvPreview.DataBind();

                pnlPreview.Visible = true;
                btnSubmit.Enabled = true;

                ShowAlert("Excel Data loaded! Verify grid below and click Submit.");
            }
            else
            {
                ShowAlert("Excel File Khali hai.");
            }

            if (File.Exists(filePath)) File.Delete(filePath);
        }
        catch (Exception ex)
        {
            ShowAlert("Import Error: " + ex.Message);
        }
    }

    // STEP 2: SUBMIT PREVIEW DATA TO DATABASE (UPSERT LOGIC)
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        DataTable dtExcel = Session["ImportData"] as DataTable;

        if (dtExcel == null || dtExcel.Rows.Count == 0)
        {
            ShowAlert("Preview grid me data nahi hai. Pehle Import button press karein.");
            return;
        }

        try
        {
            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                con.Open();

                foreach (DataRow row in dtExcel.Rows)
                {
                    // Dynamic Column Mapping (Flexible checking for Header Names)
                    int feesId = GetFlexInt(row, "ID", "FEES_ID", "FEES ID");
                    int courseId = GetFlexInt(row, "COURSE_ID", "COURSE ID", "CourseId");

                    // Agar Excel me Course Name hai par Course ID nahi, to DB se Course Name se ID nikalne ka fallback
                    if (courseId == 0 && dtExcel.Columns.Contains("COURSE NAME"))
                    {
                        string courseName = row["COURSE NAME"].ToString().Trim();
                        courseId = GetCourseIdByName(courseName, con);
                    }

                    int tf = GetFlexInt(row, "TF");
                    int lab = GetFlexInt(row, "LAB");
                    int ad = GetFlexInt(row, "AD");
                    int st = GetFlexInt(row, "ST");
                    int uni = GetFlexInt(row, "UNI");
                    int pf = GetFlexInt(row, "PF");
                    int af = GetFlexInt(row, "AF");
                    int pbf = GetFlexInt(row, "PBF");
                    int sports = GetFlexInt(row, "SPORTS", "Sports");
                    int dev = GetFlexInt(row, "DEV");
                    int cr = GetFlexInt(row, "CR");
                    int lib = GetFlexInt(row, "LIB", "LIB ");
                    int pwf = GetFlexInt(row, "PWF", "PWF ");
                    int idCard = GetFlexInt(row, "ID CARD", "ID", "IDCARD");
                    int cyc = GetFlexInt(row, "CYC");
                    int ief = GetFlexInt(row, "IEF");
                    int cm = GetFlexInt(row, "CM");
                    int pw = GetFlexInt(row, "PW");
                    int red = GetFlexInt(row, "RED");
                    int pros = GetFlexInt(row, "PROS");
                    int med = GetFlexInt(row, "MED");
                    int jbs = GetFlexInt(row, "JBS");
                    int self = GetFlexInt(row, "SELF");
                    int migration = GetFlexInt(row, "MIGRATION");
                    int other = GetFlexInt(row, "OTHER");
                    int phd = GetFlexInt(row, "PHD");

                    int total = GetFlexInt(row, "TOTAL", "Total");
                    if (total == 0)
                    {
                        total = tf + lab + ad + st + uni + pf + af + pbf + sports + dev + cr + lib + pwf + idCard + cyc + ief + cm + pw + red + pros + med + jbs + self + migration + other + phd;
                    }

                    // Database UPDATE / INSERT Query
                    string query = @"
                    IF EXISTS (SELECT 1 FROM ADMISSION_FEES WHERE FEES_ID = @FEES_ID OR (COURSE_ID = @COURSE_ID AND @FEES_ID = 0))
                    BEGIN
                        UPDATE ADMISSION_FEES SET
                            COURSE_ID = ISNULL(NULLIF(@COURSE_ID, 0), COURSE_ID),
                            TF = @TF, LAB = @LAB, AD = @AD, ST = @ST, UNI = @UNI, PF = @PF, AF = @AF,
                            PBF = @PBF, Sports = @Sports, DEV = @DEV, CR = @CR, LIB = @LIB, PWF = @PWF,
                            ID = @ID, CYC = @CYC, IEF = @IEF, CM = @CM, PW = @PW, RED = @RED, PROS = @PROS,
                            MED = @MED, JBS = @JBS, SELF = @SELF, MIGRATION = @MIGRATION, OTHER = @OTHER,
                            PHD = @PHD, Total = @Total
                        WHERE FEES_ID = @FEES_ID OR (COURSE_ID = @COURSE_ID AND @FEES_ID = 0)
                    END
                    ELSE
                    BEGIN
                        INSERT INTO ADMISSION_FEES
                        (COURSE_ID, TF, LAB, AD, ST, UNI, PF, AF, PBF, Sports, DEV, CR, LIB, PWF, ID, CYC, IEF, CM, PW, RED, PROS, MED, JBS, SELF, MIGRATION, OTHER, PHD, Total)
                        VALUES
                        (@COURSE_ID, @TF, @LAB, @AD, @ST, @UNI, @PF, @AF, @PBF, @Sports, @DEV, @CR, @LIB, @PWF, @ID, @CYC, @IEF, @CM, @PW, @RED, @PROS, @MED, @JBS, @SELF, @MIGRATION, @OTHER, @PHD, @Total)
                    END";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@FEES_ID", feesId);
                        cmd.Parameters.AddWithValue("@COURSE_ID", courseId);
                        cmd.Parameters.AddWithValue("@TF", tf);
                        cmd.Parameters.AddWithValue("@LAB", lab);
                        cmd.Parameters.AddWithValue("@AD", ad);
                        cmd.Parameters.AddWithValue("@ST", st);
                        cmd.Parameters.AddWithValue("@UNI", uni);
                        cmd.Parameters.AddWithValue("@PF", pf);
                        cmd.Parameters.AddWithValue("@AF", af);
                        cmd.Parameters.AddWithValue("@PBF", pbf);
                        cmd.Parameters.AddWithValue("@Sports", sports);
                        cmd.Parameters.AddWithValue("@DEV", dev);
                        cmd.Parameters.AddWithValue("@CR", cr);
                        cmd.Parameters.AddWithValue("@LIB", lib);
                        cmd.Parameters.AddWithValue("@PWF", pwf);
                        cmd.Parameters.AddWithValue("@ID", idCard);
                        cmd.Parameters.AddWithValue("@CYC", cyc);
                        cmd.Parameters.AddWithValue("@IEF", ief);
                        cmd.Parameters.AddWithValue("@CM", cm);
                        cmd.Parameters.AddWithValue("@PW", pw);
                        cmd.Parameters.AddWithValue("@RED", red);
                        cmd.Parameters.AddWithValue("@PROS", pros);
                        cmd.Parameters.AddWithValue("@MED", med);
                        cmd.Parameters.AddWithValue("@JBS", jbs);
                        cmd.Parameters.AddWithValue("@SELF", self);
                        cmd.Parameters.AddWithValue("@MIGRATION", migration);
                        cmd.Parameters.AddWithValue("@OTHER", other);
                        cmd.Parameters.AddWithValue("@PHD", phd);
                        cmd.Parameters.AddWithValue("@Total", total);

                        cmd.ExecuteNonQuery();
                    }
                }
            }

            Session["ImportData"] = null;
            pnlPreview.Visible = false;
            btnSubmit.Enabled = false;

            BindGrid();
            ShowAlert("Excel data database me UPDATE ho gaya hai!");
        }
        catch (Exception ex)
        {
            ShowAlert("Error: " + ex.Message);
        }
    }
    // Multi-Column Name Checking Helper Function
    private int GetFlexInt(DataRow row, params string[] colNames)
    {
        foreach (string col in colNames)
        {
            // Direct column check
            if (row.Table.Columns.Contains(col) && row[col] != DBNull.Value)
            {
                int val;
                if (int.TryParse(row[col].ToString().Trim(), out val))
                    return val;
            }

            // Case-insensitive / Trimmed Space check
            foreach (DataColumn dc in row.Table.Columns)
            {
                if (dc.ColumnName.Trim().Equals(col.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    if (row[dc] != DBNull.Value)
                    {
                        int val;
                        if (int.TryParse(row[dc].ToString().Trim(), out val))
                            return val;
                    }
                }
            }
        }
        return 0;
    }

    // Course Name Se Course ID Fetch Karne Ka Function (Fallback)
    private int GetCourseIdByName(string courseName, SqlConnection con)
    {
        try
        {
            string q = "SELECT CourseId FROM tbl_Course WHERE LTRIM(RTRIM(CourseName)) = @cName";
            using (SqlCommand cmd = new SqlCommand(q, con))
            {
                cmd.Parameters.AddWithValue("@cName", courseName.Trim());
                object obj = cmd.ExecuteScalar();
                if (obj != null && obj != DBNull.Value)
                {
                    return Convert.ToInt32(obj);
                }
            }
        }
        catch { }
        return 0;
    }
    // HELPER METHODS
    private DataTable ReadExcelToDataTable(string filePath, string ext)
    {
        string conStr = (ext == ".xls")
            ? "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + filePath + ";Extended Properties='Excel 8.0;HDR=YES;IMEX=1;'"
            : "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + filePath + ";Extended Properties='Excel 12.0 Xml;HDR=YES;IMEX=1;'";

        using (OleDbConnection connExcel = new OleDbConnection(conStr))
        {
            connExcel.Open();
            DataTable dtSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
            string sheetName = dtSchema.Rows[0]["TABLE_NAME"].ToString();

            using (OleDbCommand cmd = new OleDbCommand("SELECT * FROM [" + sheetName + "]", connExcel))
            {
                using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
    }

    private int GetIntVal(DataRow row, string colName)
    {
        if (row.Table.Columns.Contains(colName) && row[colName] != DBNull.Value)
        {
            int val;
            if (int.TryParse(row[colName].ToString(), out val)) return val;
        }
        return 0;
    }

    private void ShowAlert(string msg)
    {
        ScriptManager.RegisterStartupScript(this, GetType(), "msg", "alert('" + msg.Replace("'", "") + "');", true);
    }

    protected void btnDownload_Click(object sender, EventArgs e)
    {
        // Existing download logic
    }
}