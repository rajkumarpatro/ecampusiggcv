using CCA.Util;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PreviewApplication : System.Web.UI.Page
{
    CCACrypto ccaCrypto = new CCACrypto();
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    AdmissionHelper admissionHelper = new AdmissionHelper();
    public string registrationDate = "";
    public string father = "";
    public string studentName = "";
    public string admissionclass = "";
    public string rid = "";
    public string subjects = "";
    public string registrationType = "";
    public string semester = "";
    public bool pvt;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            lblTid.Text = DateTime.Now.Ticks.ToString();

            if (Session["student"] != null)
            {
                dv_notes.Visible = false;
                DataTable dtStudent = Session["student"] as DataTable;

                if (dtStudent != null && dtStudent.Rows.Count > 0)
                {
                    DataRow row = dtStudent.Rows[0];

                    lbl_id.Text = row["REGISTRATION_ID"].ToString();

                    if (dtStudent.Columns.Contains("SEMESTER"))
                        lblSemester.Text = row["SEMESTER"].ToString();

                    if (dtStudent.Columns.Contains("COURSE_ID"))
                        lblCourseId.Text = row["COURSE_ID"].ToString();

                    // Session se Student Type fetch karein (Fallback: Table column ya REGULAR)
                    string studentType = Session["StudentType"] != null
                        ? Session["StudentType"].ToString()
                        : (dtStudent.Columns.Contains("STUDENT_TYPE") ? row["STUDENT_TYPE"].ToString() : "REGULAR");

                    lblRegistrationType.Text = studentType;

                    if (dtStudent.Columns.Contains("PHOTOPATH"))
                        lblPhotoPath.Text = row["PHOTOPATH"].ToString();

                    // Private/Regular me Combination column safe check
                    if (dtStudent.Columns.Contains("COMBINATION") && row["COMBINATION"] != DBNull.Value)
                        lblCombination.Text = row["COMBINATION"].ToString();

                    string rid = lbl_id.Text;
                    int regId = Convert.ToInt32(rid);

                    CheckVerifyStatus();

                    bool alert = false;
                    string msg = "";
                    string redirectUrl = "";
                    string confirmButtonText = "";


                    if (!admissionHelper.CheckPersonalDetailsCompleted(regId, studentType))
                    {
                        alert = true;
                        msg = "You have not completed your Personal Details. Complete that first then upload photo, then preview application";
                        redirectUrl = "personaldetails.aspx";
                        confirmButtonText = "Go to Personal Details";
                    }
                    else if (!admissionHelper.CheckPhotoUploaded(regId, studentType))
                    {
                        alert = true;
                        msg = "You have not uploaded your photo. Complete that first then preview application";
                        redirectUrl = "ChangePhoto.aspx";
                        confirmButtonText = "Go to Upload Photo";
                    }

                    if (alert)
                    {
                        string script = string.Format(@"
                        <script type='text/javascript'>
                            Swal.fire({{
                                icon: 'warning',
                                title: 'Incomplete Details',
                                text: '{0}',
                                confirmButtonText: '{1}',
                                allowOutsideClick: false
                            }}).then((result) => {{
                                if (result.isConfirmed) {{
                                    window.location.href = '{2}';
                                }}
                            }});
                        </script>", msg, confirmButtonText, redirectUrl);

                        ClientScript.RegisterStartupScript(this.GetType(), "swalRedirect", script);
                        return;
                    }

                    // Sub-methods calling with studentType parameter
                    Getdetails(rid, studentType);
                    GetFeesDate(rid, studentType);

                    this.Title = "Registration Id - " + lbl_id.Text;
                }
            }
            else
            {
                Response.Redirect("StudentLogin.aspx");
            }
        }
    }

    private string GetValidPhotoUrl(string basePhotoPath)
    {
        if (string.IsNullOrWhiteSpace(basePhotoPath))
        {
            return ResolveUrl("~/images/no-img-avatar.png");
        }

        string cleanPath = basePhotoPath.TrimStart('~', '/', '\\');
        string physicalPath = Server.MapPath("~/" + cleanPath);

        if (File.Exists(physicalPath))
        {
            return ResolveUrl("~/" + cleanPath) + "?v=" + DateTime.Now.Ticks;
        }

        return "https://ecampus.iggcv.com/" + cleanPath + "?v=" + DateTime.Now.Ticks;
    }

    protected void Getdetails(string rid, string studentType)
    {
        try
        {
            DataTable dt_details = new DataTable();
            int regId = Convert.ToInt32(rid);

            bool isPrivate = (!string.IsNullOrEmpty(studentType) && studentType.ToUpper().Contains("PRIVATE"));
            pvt = isPrivate;
            // Student Type ke aadhar par SP Routing
            string primarySp = isPrivate ? "SP_PVT_ADMISSION_DETAILS_BY_REGISTRATION_ID" : "SP_ADMISSION_DETAILS_BY_REGISTRATION_ID";

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            using (SqlCommand cmd = new SqlCommand(primarySp, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@REGISTRATION_ID", SqlDbType.Int).Value = regId;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt_details);
                }
            }

            if (dt_details.Rows.Count == 0)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('No record found for this Registration ID.')", true);
                return;
            }

            DataRow row = dt_details.Rows[0];

            if (string.IsNullOrEmpty(row["PHOTOPATH"].ToString()))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Form Not Completed, Please check form and Check whether Photo is uploaded or not then proceed')", true);
            }

            int registrationId = Convert.ToInt32(row["REGISTRATION_ID"]);
            int sem = Convert.ToInt32(row["SEMESTER"]);

            registrationType = row["REGISTRATION_TYPE"].ToString();
            lbl_id.Text = registrationId.ToString();

            if (dt_details.Columns.Contains("ABC_ID"))
                lbl_abcid.Text = row["ABC_ID"].ToString();

            semester = sem.ToString();

            if (dt_details.Columns.Contains("COMBINATION_SUBJECTS"))
                subjects = row["COMBINATION_SUBJECTS"].ToString();

            if (dt_details.Columns.Contains("DIST_NAME")) lbl_district.Text = row["DIST_NAME"].ToString();
            if (dt_details.Columns.Contains("MINORITY")) lbl_minority.Text = row["MINORITY"].ToString();
            if (dt_details.Columns.Contains("DOMICILE")) lbl_domicile.Text = row["DOMICILE"].ToString();
            if (dt_details.Columns.Contains("RELIGION")) lbl_religion.Text = row["RELIGION"].ToString();
            if (dt_details.Columns.Contains("CATEGORY")) lbl_category.Text = row["CATEGORY"].ToString();
            if (dt_details.Columns.Contains("BPL")) lbl_bpl.Text = row["BPL"].ToString();
            if (dt_details.Columns.Contains("GENDER")) lbl_gender.Text = row["GENDER"].ToString();

            if (dt_details.Columns.Contains("CourseName"))
            {
                admissionclass = row["CourseName"].ToString();
                lblCourseName.Text = row["CourseName"].ToString();
            }

            if (dt_details.Columns.Contains("COURSE_ID"))
            {
                lblCourseId.Text = row["COURSE_ID"].ToString();
            }

            studentName = row["STUDENT_NAME"].ToString();
            lblStudent.Text = row["STUDENT_NAME"].ToString();
            lbl_dob.Text = row["DOB"].ToString();

            if (dt_details.Columns.Contains("PHYSICALLY")) lbl_dob_words.Text = row["PHYSICALLY"].ToString();
            if (dt_details.Columns.Contains("MARITAL_STATUS")) lbl_marital.Text = row["MARITAL_STATUS"].ToString();
            if (dt_details.Columns.Contains("PINCODE")) lbl_pin.Text = row["PINCODE"].ToString();
            if (dt_details.Columns.Contains("BLOOD_GROUP")) lbl_bloodgroup.Text = row["BLOOD_GROUP"].ToString();

            father = row["FATHERNAME"].ToString();
            lblFather.Text = row["FATHERNAME"].ToString();

            if (dt_details.Columns.Contains("MOTHERNAME")) lbl_mother.Text = row["MOTHERNAME"].ToString();
            if (dt_details.Columns.Contains("ADDRESS")) lbl_address.Text = row["ADDRESS"].ToString();
            if (dt_details.Columns.Contains("LOCAL_ADDRESS")) lbl_localaddress.Text = row["LOCAL_ADDRESS"].ToString();
            if (dt_details.Columns.Contains("LOCAL_PINCODE")) lbl_localpin.Text = row["LOCAL_PINCODE"].ToString();
            if (dt_details.Columns.Contains("LOCAL_DIST_NAME")) lbl_localdistrict.Text = row["LOCAL_DIST_NAME"].ToString();
            if (dt_details.Columns.Contains("ADDRESS")) lbl_address1.Text = row["ADDRESS"].ToString();
            if (dt_details.Columns.Contains("E_MAIL")) lbl_emailid.Text = row["E_MAIL"].ToString();
            if (dt_details.Columns.Contains("MOBILENO"))
            {
                lbl_mobile.Text = row["MOBILENO"].ToString();
                lbl_contact2.Text = row["MOBILENO"].ToString();
            }
            if (dt_details.Columns.Contains("ADHARNUMBER")) lbl_aadharnumber.Text = row["ADHARNUMBER"].ToString();
            if (dt_details.Columns.Contains("DATETIMESTAMP")) lblRegistrationDate.Text = row["DATETIMESTAMP"].ToString();
            if (dt_details.Columns.Contains("ADMITTED_IN_OTHER")) lblAdmittedInOther.Text = row["ADMITTED_IN_OTHER"].ToString();
            if (dt_details.Columns.Contains("STUDY_MEDIUM")) lbl_study_medium.Text = row["STUDY_MEDIUM"].ToString();

            string photoPathFromDb = row["PHOTOPATH"].ToString();
            img_photo.ImageUrl = GetValidPhotoUrl(photoPathFromDb);

            if (sem == 7 && dt_details.Columns.Contains("DISCIPLINE") && !string.IsNullOrEmpty(row["DISCIPLINE"].ToString()))
            {
                int disciplineId = Convert.ToInt32(row["DISCIPLINE"]);
                string disciplineSubject = GetSubjectNameById(disciplineId);
                lblDisciplineVerified.Text = "Verified in Discipline- " + disciplineSubject;
            }

            // Sub-method calling with studentType
            GetSelectedSubject(registrationId, sem, studentType);
            GetChoiceSubjectByRegistrationId(registrationId);

            // Fetch Passing Exams SP
            DataTable dt_passing = new DataTable();
            string passingSp = isPrivate ? "SP_GET_PVT_PASSING_EXAMS_BY_REGISTRATION_ID" : "SP_GET_PASSING_EXAMS_BY_REGISTRATION_ID";

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            using (SqlCommand cmd = new SqlCommand(passingSp, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@REGISTRATION_ID", SqlDbType.Int).Value = registrationId;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt_passing);
                }
            }

            if (dt_passing.Rows.Count > 0)
            {
                trPassingExam.Visible = true;
                gv_passing_exam.Visible = true;
                gv_passing_exam.DataSource = dt_passing;
                gv_passing_exam.DataBind();
            }
            else
            {
                trPassingExam.Visible = false;
                gv_passing_exam.Visible = false;
            }

            // Common Course Table
            DataTable dt_course = new DataTable();
            string query_course = @"SELECT A.COURSE_ID, C.CourseName 
                                FROM ADMISSION_COURSE AS A 
                                INNER JOIN tbl_Course C ON A.COURSE_ID = C.CourseId 
                                WHERE A.REGISTRATION_ID = @REGISTRATION_ID 
                                ORDER BY C.CourseName";

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            using (SqlCommand cmd = new SqlCommand(query_course, con))
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.Add("@REGISTRATION_ID", SqlDbType.Int).Value = registrationId;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt_course);
                }
            }
            gv_course.DataSource = dt_course;
            gv_course.DataBind();

            int courseId = 0;
            int.TryParse(lblCourseId.Text, out courseId);

            DataRow feesResult = admissionHelper.GetFeesStatus(Convert.ToInt32(rid), courseId, sem, studentType);
            if (feesResult == null)
            {
                dvVerified.Visible = false;
                dvUnverified.Visible = true;
            }
            else
            {
                dvVerified.Visible = true;
                dvUnverified.Visible = false;

                if (feesResult["FEES_PAID"].ToString().Trim().ToUpper() == "NULL")
                {
                    if (pvt)
                    {

                        btn_payfeesprivate.Visible = true;
                    }
                    else btn_payfees.Visible = true;
                }
                if (feesResult["FEES_PAID"].ToString().Trim().ToUpper() == "YES")
                {
                    if (pvt)
                    {

                        btn_payfeesprivate.Visible = false;
                    }
                    else btn_payfees.Visible = false;
                    lblFeesMessage.Visible = false;
                    btn_reciept.Visible = true;
                    lblFeesPaid.ForeColor = System.Drawing.Color.Green;
                    lblFeesPaid.Text = "YES<br>" +
                                       "Paid Amount : " + feesResult["PAID_AMT"].ToString() + "<br>" +
                                       "Payment Date : " + feesResult["FEES_DATE"].ToString() + "<br>" +
                                       "ORDER ID : " + feesResult["ORDER_ID"].ToString();
                    dv_ins.Visible = false;
                }
                else
                {
                    if (pvt)
                    {
                        btn_payfeesprivate.Visible = true;

                    }
                    else btn_payfees.Visible = true;

                    btn_reciept.Visible = false;
                    lblFeesPaid.ForeColor = System.Drawing.Color.Red;
                    lblAmt.Text = feesResult["total"].ToString();
                    lblFeesPaid.Text = "NO<br>Amount to be paid: " + feesResult["total"].ToString();
                    dv_ins.Visible = true;
                }
            }
        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error on Load: " + ee.Message.Replace("'", "\\'") + "')", true);
        }
    }

    private void GetFeesDate(string rid, string studentType)
    {
        if (string.IsNullOrWhiteSpace(rid))
        {
            if (pvt)
            {

                btn_payfeesprivate.Enabled = false;
            }
            else btn_payfees.Enabled = false;

            lblFeesMessage.Text = "Invalid Registration ID.";
            return;
        }

        bool isPrivate = (!string.IsNullOrEmpty(studentType) && studentType.ToUpper().Contains("PRIVATE"));
        string tableName = isPrivate ? "PVT_ADMISSION" : "ADMISSION";

        // C# 5 Compatible string.Format
        string query = string.Format("SELECT FEES_DUE_DATE FROM {0} WHERE LTRIM(RTRIM(REGISTRATION_ID)) = @REGISTRATION_ID", tableName);

        try
        {
            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@REGISTRATION_ID", rid.Trim());
                con.Open();

                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    DateTime feesDueDate = Convert.ToDateTime(result);

                    if (DateTime.Today > feesDueDate.Date)
                    {
                        if (pvt)
                        {

                            btn_payfeesprivate.Enabled = false;
                        }
                        else btn_payfees.Enabled = false;

                        lblFeesMessage.Text = "Fees payment due date has expired.<br/>Last Date to Pay Fees: " + feesDueDate.ToString("dd-MM-yyyy");
                        feespay.Visible = true;
                    }
                    else
                    {
                        if (pvt)
                        {

                            btn_payfeesprivate.Enabled = true;
                        }
                        else btn_payfees.Enabled = true;

                        lblFeesMessage.Text = "Last Date to Pay Fees: " + feesDueDate.ToString("dd-MM-yyyy");
                        feespay.Visible = true;
                    }
                }
                else
                {
                    if (pvt)
                    {

                        btn_payfeesprivate.Enabled = false;
                    }
                    else btn_payfees.Enabled = false;

                    lblFeesMessage.Text = "Fees due date is not available.";
                }
            }
        }
        catch (Exception ex)
        {
            if (pvt)
            {
                btn_payfeesprivate.Enabled = false;
            }
            else btn_payfees.Enabled = false;

            lblFeesMessage.Text = "Error fetching fee date: " + ex.Message;
        }
    }



    protected void btn_print_Form(object sender, EventArgs e)
    {
        Response.Redirect("admissionform_print.aspx?rid=" +
                          uiHelper.encrypt(lbl_id.Text) +
                          "&sem=" + lblSemester.Text +
                          "&cid=" + lblCourseId.Text);
    }


    private string GetSubjectNameById(int subjectID)
    {
        //string subjectName = "";
        string subjectName = string.Empty;
        string connStr = Connection.My_Connection();

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            string query = "SELECT UPPER(SUBJECT_NAME) AS SUBJECT_NAME FROM ADMISSION_SUBJECT WHERE SUBJECT_ID = @SUBJECT_ID";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@SUBJECT_ID", subjectID);

                conn.Open();
                object result = cmd.ExecuteScalar();
                conn.Close();

                if (result != null && result != DBNull.Value)
                {
                    subjectName = result.ToString();
                }
            }
        }

        return subjectName;
    }

    private void GetChoiceSubjectByRegistrationId(int registrationId)
    {
        tr_choice.Visible = false;
        string query = @"
        SELECT adc.SUBJECT_ID, ast.SUBJECT_NAME, adc.CHOICE 
        FROM ADMISSION_DISCIPLINE_CHOICE adc
        INNER JOIN ADMISSION_SUBJECT ast ON adc.SUBJECT_ID = ast.SUBJECT_ID
        WHERE adc.REGISTRATION_ID = @REGISTRATION_ID
        ORDER BY adc.CHOICE";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                if (dt.Rows.Count == 3)
                {
                    lblChoice1SubjectName1.Text = dt.Rows[0]["SUBJECT_NAME"].ToString();
                    lblChoice1SubjectName2.Text = dt.Rows[1]["SUBJECT_NAME"].ToString();
                    lblChoice1SubjectName3.Text = dt.Rows[2]["SUBJECT_NAME"].ToString();
                    tr_choice.Visible = true;
                }
            }
        }
    }

    private void GetSelectedSubject(int registrationId, int semester, string studentType)
    {
        try
        {
            DataTable dt = new DataTable();
            bool isPrivate = (!string.IsNullOrEmpty(studentType) && studentType.ToUpper().Contains("PRIVATE"));

            string spName = isPrivate ? "SP_GET_PVT_SELECTED_SUBJECTS" : "SP_GET_SELECTED_SUBJECTS";

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            using (SqlCommand cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@REGISTRATION_ID", SqlDbType.Int).Value = registrationId;
                cmd.Parameters.Add("@SEMESTER", SqlDbType.Int).Value = semester;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            if (dt.Rows.Count > 0)
            {
                grid_subjects.Visible = true;
                grid_subjects.DataSource = dt;
                grid_subjects.DataBind();
                lblSubjects.Visible = true;
            }
            else
            {
                grid_subjects.Visible = false;
                lblSubjects.Visible = false;
            }
        }
        catch (Exception ex)
        {
            grid_subjects.Visible = false;
            lblSubjects.Visible = false;
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "SubjectError", "alert('Error loading subjects: " + ex.Message.Replace("'", "\\'") + "')", true);
        }
    }

    private string checkPhoto(string basePhotoPath)
    {
        string photoPath = "";
        //string photoPath = "";
        if (string.IsNullOrWhiteSpace(basePhotoPath))
        {
            photoPath = "images/no-img-avatar.png";
        }
        else
        {
            // If path doesn't start with http or https, build absolute URL from current request
            if (!basePhotoPath.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                Uri requestUrl = Request.Url;
                string baseUrl = requestUrl.GetLeftPart(UriPartial.Authority); // e.g., http://localhost:63253
                photoPath = baseUrl + "/" + basePhotoPath.TrimStart('/');          // e.g., http://localhost:63253/admission/p186.jpg
            }

            if (!IsImageUrlExists(photoPath))
            {
                string prefixedPath = "https://ecampus.iggcv.com/" + basePhotoPath.TrimStart('/');
                if (IsImageUrlExists(prefixedPath))
                {
                    photoPath = prefixedPath;
                }
                else
                {
                    photoPath = "images/no-img-avatar.png";
                }
            }
        }

        return photoPath;

    }

    protected bool IsImageUrlExists(string url)
    {
        try
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "HEAD";
            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            {
                return response.StatusCode == HttpStatusCode.OK;
            }
        }
        catch
        {
            return false;
        }
        return false;
    }

    protected void btn_reciept_Click(object sender, EventArgs e)
    {
        Response.Redirect("FeeReciept.aspx");
    }
    private string GetCombinationData(int registrationId)
    {
        string combination = "";
        string combinationSubject = "";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            string query = @"SELECT COMBINATION, COMBINATION_SUBJECTS
                         FROM ADMISSION
                         WHERE REGISTRATION_ID=@REGISTRATION_ID";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                combination = dr["COMBINATION"].ToString();
                combinationSubject = dr["COMBINATION_SUBJECTS"].ToString();
            }

            dr.Close();
        }

        return combination + "|" + combinationSubject;
    }
    protected void btn_payfees_Click(object sender, EventArgs e)
    {
        try
        {
            string regIdStr = lbl_id.Text.Trim();

            if (string.IsNullOrEmpty(regIdStr)) return;

            int registrationId = Convert.ToInt32(regIdStr);

            string combinationData = GetCombinationData(registrationId);

            string[] arr = combinationData.Split('|');

            string combination = arr.Length > 0 ? arr[0] : "";
            string combinationSubject = arr.Length > 1 ? arr[1] : "";

            decimal amount = Convert.ToDecimal(lblAmt.Text.Trim());

            string timeStamp = DateTime.Now.ToString("ddMMHHmmssfff");
            string uniqueTid = regIdStr + timeStamp;
            string orderId = regIdStr + timeStamp + "_" + Guid.NewGuid().ToString().Substring(0, 4);


            string redirectUrl = Request.Url.Scheme + "://" + Request.Url.Authority + "/ccavResponseHandler.aspx";

            StringBuilder ccaRequestParams = new StringBuilder();
            ccaRequestParams.Append("tid=" + uniqueTid + "&");
            ccaRequestParams.Append("merchant_id=" + Connection.merchantId() + "&");
            ccaRequestParams.Append("order_id=" + orderId + "&");
            ccaRequestParams.Append("amount=" + amount.ToString("F2") + "&");
            ccaRequestParams.Append("currency=INR&");
            ccaRequestParams.Append("redirect_url=" + redirectUrl + "&");
            ccaRequestParams.Append("cancel_url=" + redirectUrl + "&");
            ccaRequestParams.Append("billing_name=" + HttpUtility.UrlEncode(lblStudent.Text.Trim()) + "&");
            ccaRequestParams.Append("billing_address=" + HttpUtility.UrlEncode(lbl_address.Text.Trim()) + "&");
            ccaRequestParams.Append("billing_city=" + HttpUtility.UrlEncode(lbl_district.Text.Trim()) + "&");
            ccaRequestParams.Append("billing_state=Chhattisgarh&");
            ccaRequestParams.Append("billing_zip=" + lbl_pin.Text.Trim() + "&");
            ccaRequestParams.Append("billing_country=India&");
            ccaRequestParams.Append("billing_tel=" + lbl_mobile.Text.Trim() + "&");
            ccaRequestParams.Append("billing_email=" + HttpUtility.UrlEncode(lbl_emailid.Text.Trim()) + "&");

            ccaRequestParams.Append("delivery_name=&delivery_address=&delivery_city=&delivery_state=&delivery_zip=&delivery_country=&delivery_tel=&");

            string param5Data = lbl_mother.Text.Trim() + "|" +
                                lbl_gender.Text.Trim() + "|" +
                                lbl_category.Text.Trim() + "|" +
                                lblCourseId.Text.Trim() + "|" +
                                lblSemester.Text.Trim() + "|" +
                                amount.ToString() + "|" +
                                lblRegistrationType.Text.Trim() + "|" +
                                combination + "|" +
                                combinationSubject;

            ccaRequestParams.Append("merchant_param1=" + regIdStr + "&");
            ccaRequestParams.Append("merchant_param2=" + HttpUtility.UrlEncode(lblCourseName.Text.Trim() + " Semester " + lblSemester.Text.Trim()) + "&");
            ccaRequestParams.Append("merchant_param3=" + HttpUtility.UrlEncode(lbl_abcid.Text.Trim()) + "&");
            ccaRequestParams.Append("merchant_param4=" + HttpUtility.UrlEncode(lblFather.Text.Trim()) + "&");
            ccaRequestParams.Append("merchant_param5=" + HttpUtility.UrlEncode(param5Data) + "&");

            ccaRequestParams.Append("promo_code=&");
            ccaRequestParams.Append("customer_identifier=" + regIdStr + "&");
            ccaRequestParams.Append("language=EN");

            string encRequest = ccaCrypto.Encrypt(ccaRequestParams.ToString(), Connection.workingKey());

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                conn.Open();
                string checkQuery = @"SELECT COUNT(*) FROM ADMISSION_TRANSACTION  
                                  WHERE REGISTRATION_ID=@REGISTRATION_ID AND ORDER_ID=@ORDER_ID";

                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.Add("@REGISTRATION_ID", SqlDbType.Int).Value = registrationId;
                    checkCmd.Parameters.Add("@ORDER_ID", SqlDbType.VarChar).Value = orderId;

                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count == 0)
                    {
                        string query = @"INSERT INTO ADMISSION_TRANSACTION
                                    (REGISTRATION_ID, TRANSACTIONID, AMT, TRANSACTION_CHECK, TRANSACTION_ATTEMPT, REFUND, TRANSACTION_IN_PROCESS, ORDER_ID)
                                VALUES
                                    (@REGISTRATION_ID, @TRANSACTIONID, @AMT, @TRANSACTION_CHECK, @TRANSACTION_ATTEMPT, @REFUND, @TRANSACTION_IN_PROCESS, @ORDER_ID)";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.Add("@REGISTRATION_ID", SqlDbType.Int).Value = registrationId;
                            cmd.Parameters.Add("@TRANSACTIONID", SqlDbType.VarChar).Value = uniqueTid;
                            cmd.Parameters.Add("@AMT", SqlDbType.Decimal).Value = amount;
                            cmd.Parameters.Add("@TRANSACTION_CHECK", SqlDbType.Int).Value = 0;
                            cmd.Parameters.Add("@TRANSACTION_ATTEMPT", SqlDbType.Int).Value = 0;
                            cmd.Parameters.Add("@REFUND", SqlDbType.Int).Value = 0;
                            cmd.Parameters.Add("@TRANSACTION_IN_PROCESS", SqlDbType.Int).Value = 0;
                            cmd.Parameters.Add("@ORDER_ID", SqlDbType.VarChar).Value = orderId;

                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Transaction Already Exists');", true);
                        return;
                    }
                }
            }

            string actionUrl = Connection.actionUrl();
            string html = "<html>" +
                "<head><title>Redirecting to CCAvenue...</title></head>" +
                "<body onload='document.forms[\"ccavenue\"].submit();'>" +
                "<form name='ccavenue' method='post' action='" + actionUrl + "'>" +
                "<input type='hidden' name='encRequest' value='" + encRequest + "' />" +
                "<input type='hidden' name='access_code' value='" + Connection.accessCode() + "' />" +
                "<noscript><input type='submit' value='Click to proceed' /></noscript>" +
                "</form>" +
                "</body>" +
                "</html>";

            Response.Clear();
            Response.ContentType = "text/html";
            Response.Write(html);
            Response.Flush();

            // Use CompleteRequest instead of Response.End to bypass ThreadAbortException
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
        catch (System.Threading.ThreadAbortException)
        {
            // Explicitly catch and let ASP.NET handle the page cycle end gracefully
            throw;
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "error", "alert('Error processing payment: " + ex.Message.Replace("'", "\\'") + "');", true);
        }
    }


    private void CheckVerifyStatus()
    {
        if (Session["student"] == null)
        {
            divVerified.Visible = false;
            if (divVerifiedmsg != null) divVerifiedmsg.Visible = false;
            return;
        }

        DataTable dtStudent = Session["student"] as DataTable;

        if (dtStudent == null || dtStudent.Rows.Count == 0)
        {
            divVerified.Visible = false;
            if (divVerifiedmsg != null) divVerifiedmsg.Visible = false;
            return;
        }

        DataRow row = dtStudent.Rows[0];
        int registrationId = Convert.ToInt32(row["REGISTRATION_ID"]);
        string studentType = Session["StudentType"] != null ? Session["StudentType"].ToString() : (dtStudent.Columns.Contains("STUDENT_TYPE") ? row["STUDENT_TYPE"].ToString() : "REGULAR");

        bool isPrivate = (!string.IsNullOrEmpty(studentType) && studentType.ToUpper().Contains("PRIVATE"));
        string tableName = isPrivate ? "PVT_ADMISSION" : "ADMISSION";

        string query = string.Format("SELECT ISNULL(DOCUMENT_VERIFICATION, 'No') FROM {0} WHERE REGISTRATION_ID = @REGISTRATION_ID", tableName);

        try
        {
            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@REGISTRATION_ID", SqlDbType.Int).Value = registrationId;
                con.Open();

                object result = cmd.ExecuteScalar();
                string verify = result != null ? result.ToString() : "No";

                if (verify.Equals("Yes", StringComparison.OrdinalIgnoreCase))
                {
                    divVerified.Visible = true;
                    if (divVerifiedmsg != null) divVerifiedmsg.Visible = false;
                }
                else
                {
                    divVerified.Visible = false;
                    if (divVerifiedmsg != null) divVerifiedmsg.Visible = true;
                }
            }
        }
        catch (Exception ex)
        {
            divVerified.Visible = false;
            if (divVerifiedmsg != null) divVerifiedmsg.Visible = false;
            // Optional: Error handling logic
        }
    }

    private void BindExistingDropdownData(DropDownList ddl, int courseId, int semester, int typeId, object existingValue)
    {
        string existingSubjectId = "";

        if (existingValue != null && existingValue != DBNull.Value)
            existingSubjectId = existingValue.ToString().Trim();

        string query = @"
        SELECT DISTINCT TS.SUBJECT_ID, TS.SUBJECT_NAME
        FROM ADMISSION_TYPE_SUBJECT STD
        INNER JOIN ADMISSION_SUBJECT TS ON STD.SUBJECT_ID = TS.SUBJECT_ID
        WHERE STD.COURSE_ID = @COURSE_ID
          AND STD.PART = @PART
          AND STD.TYPE_ID = @TYPE_ID ";

        if (!string.IsNullOrEmpty(existingSubjectId))
            query += " OR TS.SUBJECT_ID = @EXISTING_SUBJECT_ID";

        query += " ORDER BY TS.SUBJECT_NAME";

        using (SqlConnection connection = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, connection))
        {
            cmd.Parameters.AddWithValue("@COURSE_ID", courseId);
            cmd.Parameters.AddWithValue("@PART", semester);
            cmd.Parameters.AddWithValue("@TYPE_ID", typeId);

            if (!string.IsNullOrEmpty(existingSubjectId)) cmd.Parameters.AddWithValue("@EXISTING_SUBJECT_ID", Convert.ToInt32(existingSubjectId));

            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddl.Items.Clear();
                ddl.DataSource = dt;
                ddl.DataTextField = "SUBJECT_NAME";
                ddl.DataValueField = "SUBJECT_ID";
                ddl.DataBind();
            }
        }

        if (!string.IsNullOrEmpty(existingSubjectId))
        {
            ListItem item = ddl.Items.FindByValue(existingSubjectId);

            if (item != null)
            {
                ddl.ClearSelection();
                item.Selected = true;
            }
        }
    }

    protected void btn_payfeesprivate_Click(object sender, EventArgs e)
    {
        try
        {
            string regIdStr = lbl_id.Text.Trim();

            if (string.IsNullOrEmpty(regIdStr)) return;

            int registrationId = Convert.ToInt32(regIdStr);

            string combinationData = GetCombinationData(registrationId);

            string[] arr = combinationData.Split('|');

            string combination = arr.Length > 0 ? arr[0] : "";
            string combinationSubject = arr.Length > 1 ? arr[1] : "";

            decimal amount = Convert.ToDecimal(lblAmt.Text.Trim());

            string timeStamp = DateTime.Now.ToString("ddMMHHmmssfff");
            string uniqueTid = regIdStr + timeStamp;
            string orderId = regIdStr + timeStamp + "_" + Guid.NewGuid().ToString().Substring(0, 4);


            string redirectUrl = Request.Url.Scheme + "://" + Request.Url.Authority + "/ccavResponseHandlerPrivate.aspx";

            StringBuilder ccaRequestParams = new StringBuilder();
            ccaRequestParams.Append("tid=" + uniqueTid + "&");
            ccaRequestParams.Append("merchant_id=" + Connection.merchantId() + "&");
            ccaRequestParams.Append("order_id=" + orderId + "&");
            ccaRequestParams.Append("amount=" + amount.ToString("F2") + "&");
            ccaRequestParams.Append("currency=INR&");
            ccaRequestParams.Append("redirect_url=" + redirectUrl + "&");
            ccaRequestParams.Append("cancel_url=" + redirectUrl + "&");
            ccaRequestParams.Append("billing_name=" + HttpUtility.UrlEncode(lblStudent.Text.Trim()) + "&");
            ccaRequestParams.Append("billing_address=" + HttpUtility.UrlEncode(lbl_address.Text.Trim()) + "&");
            ccaRequestParams.Append("billing_city=" + HttpUtility.UrlEncode(lbl_district.Text.Trim()) + "&");
            ccaRequestParams.Append("billing_state=Chhattisgarh&");
            ccaRequestParams.Append("billing_zip=" + lbl_pin.Text.Trim() + "&");
            ccaRequestParams.Append("billing_country=India&");
            ccaRequestParams.Append("billing_tel=" + lbl_mobile.Text.Trim() + "&");
            ccaRequestParams.Append("billing_email=" + HttpUtility.UrlEncode(lbl_emailid.Text.Trim()) + "&");

            ccaRequestParams.Append("delivery_name=&delivery_address=&delivery_city=&delivery_state=&delivery_zip=&delivery_country=&delivery_tel=&");

            string param5Data = lbl_mother.Text.Trim() + "|" +
                                lbl_gender.Text.Trim() + "|" +
                                lbl_category.Text.Trim() + "|" +
                                lblCourseId.Text.Trim() + "|" +
                                lblSemester.Text.Trim() + "|" +
                                amount.ToString() + "|" +
                                lblRegistrationType.Text.Trim() + "|" +
                                combination + "|" +
                                combinationSubject;

            ccaRequestParams.Append("merchant_param1=" + regIdStr + "&");
            ccaRequestParams.Append("merchant_param2=" + HttpUtility.UrlEncode(lblCourseName.Text.Trim() + " Semester " + lblSemester.Text.Trim()) + "&");
            ccaRequestParams.Append("merchant_param3=" + HttpUtility.UrlEncode(lbl_abcid.Text.Trim()) + "&");
            ccaRequestParams.Append("merchant_param4=" + HttpUtility.UrlEncode(lblFather.Text.Trim()) + "&");
            ccaRequestParams.Append("merchant_param5=" + HttpUtility.UrlEncode(param5Data) + "&");

            ccaRequestParams.Append("promo_code=&");
            ccaRequestParams.Append("customer_identifier=" + regIdStr + "&");
            ccaRequestParams.Append("language=EN");

            string encRequest = ccaCrypto.Encrypt(ccaRequestParams.ToString(), Connection.workingKey());

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                conn.Open();
                string checkQuery = @"SELECT COUNT(*) FROM PVT_ADMISSION_TRANSACTION  
                                  WHERE REGISTRATION_ID=@REGISTRATION_ID AND ORDER_ID=@ORDER_ID";

                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.Add("@REGISTRATION_ID", SqlDbType.Int).Value = registrationId;
                    checkCmd.Parameters.Add("@ORDER_ID", SqlDbType.VarChar).Value = orderId;

                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count == 0)
                    {
                        string query = @"INSERT INTO PVT_ADMISSION_TRANSACTION
                                    (REGISTRATION_ID, TRANSACTIONID, AMT, TRANSACTION_CHECK, TRANSACTION_ATTEMPT, REFUND, TRANSACTION_IN_PROCESS, ORDER_ID)
                                VALUES
                                    (@REGISTRATION_ID, @TRANSACTIONID, @AMT, @TRANSACTION_CHECK, @TRANSACTION_ATTEMPT, @REFUND, @TRANSACTION_IN_PROCESS, @ORDER_ID)";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.Add("@REGISTRATION_ID", SqlDbType.Int).Value = registrationId;
                            cmd.Parameters.Add("@TRANSACTIONID", SqlDbType.VarChar).Value = uniqueTid;
                            cmd.Parameters.Add("@AMT", SqlDbType.Decimal).Value = amount;
                            cmd.Parameters.Add("@TRANSACTION_CHECK", SqlDbType.Int).Value = 0;
                            cmd.Parameters.Add("@TRANSACTION_ATTEMPT", SqlDbType.Int).Value = 0;
                            cmd.Parameters.Add("@REFUND", SqlDbType.Int).Value = 0;
                            cmd.Parameters.Add("@TRANSACTION_IN_PROCESS", SqlDbType.Int).Value = 0;
                            cmd.Parameters.Add("@ORDER_ID", SqlDbType.VarChar).Value = orderId;

                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Transaction Already Exists');", true);
                        return;
                    }
                }
            }

            string actionUrl = Connection.actionUrl();
            string html = "<html>" +
                "<head><title>Redirecting to CCAvenue...</title></head>" +
                "<body onload='document.forms[\"ccavenue\"].submit();'>" +
                "<form name='ccavenue' method='post' action='" + actionUrl + "'>" +
                "<input type='hidden' name='encRequest' value='" + encRequest + "' />" +
                "<input type='hidden' name='access_code' value='" + Connection.accessCode() + "' />" +
                "<noscript><input type='submit' value='Click to proceed' /></noscript>" +
                "</form>" +
                "</body>" +
                "</html>";

            Response.Clear();
            Response.ContentType = "text/html";
            Response.Write(html);
            Response.Flush();

            // Use CompleteRequest instead of Response.End to bypass ThreadAbortException
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
        catch (System.Threading.ThreadAbortException)
        {
            // Explicitly catch and let ASP.NET handle the page cycle end gracefully
            throw;
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "error", "alert('Error processing payment: " + ex.Message.Replace("'", "\\'") + "');", true);
        }
    }



}
