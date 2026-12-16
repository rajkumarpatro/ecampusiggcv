using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office.Word;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Web.UI.WebControls;

/// <summary>
/// Summary description for UIHelper
/// </summary>
public class AdmissionHelper
{
    public AdmissionHelper()
    {
        //
        // TODO: Add constructor logic here
        //


    }

    private string conStr = Connection.My_Connection();

    // MUST BE PUBLIC
    //public bool CheckPersonalDetailsCompleted(int regId)
    //{
    //    bool isCompleted = false;

    //    using (SqlConnection con = new SqlConnection(conStr))
    //    {
    //        string query = @" SELECT COUNT(*) FROM ADMISSION WHERE REGISTRATION_ID = @RID
    //        AND FullName IS NOT NULL AND Email IS NOT NULL AND Mobile IS NOT NULL";

    //        using (SqlCommand cmd = new SqlCommand(query, con))
    //        {
    //            cmd.Parameters.AddWithValue("@RID", regId);

    //            con.Open();

    //            int count = Convert.ToInt32(cmd.ExecuteScalar());

    //            if (count > 0)
    //                isCompleted = true;
    //        }
    //    }

    //    return isCompleted;
    //}
    public DataTable Discipline()
    {
        DataTable dt = new DataTable();

        string str_query = @"SELECT SUBJECT_ID, SUBJECT_NAME 
                         FROM ADMISSION_SUBJECT 
                         WHERE DISCIPLINE = 1 
                         ORDER BY SUBJECT_NAME";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(str_query, con))
            {
                cmd.CommandType = CommandType.Text;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    con.Open();
                    da.Fill(dt);
                }
            }
        }

        return dt;
    }

    public void DeleteOtherFeesDetailsById(int feesDetailsId)
    {
        try
        {
            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(
                    "DELETE FROM OTHER_FEES_DETAILS WHERE FEES_DETAILS_ID = @FEES_DETAILS_ID", con))
                {
                    cmd.Parameters.AddWithValue("@FEES_DETAILS_ID", feesDetailsId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception)
        {
            // Optional: log exception
            throw;
        }
    }

    public DataTable GetPendingOtherFeesByRegistrationId(int registrationId)
    {
        DataTable dt = new DataTable();

        try
        {
            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(@"
                SELECT 
                    OFD.FEES_DETAILS_ID,
                    OFD.REGISTRATION_ID,
                    OFT.FEES_AMOUNT,
                    OFT.FEES_TYPE_SHORT_NAME
                FROM OTHER_FEES_DETAILS OFD
                INNER JOIN OTHER_FEES_TYPE OFT 
                    ON OFD.FEES_TYPE_ID = OFT.FEES_TYPE_ID
                WHERE OFD.REGISTRATION_ID = @REGISTRATION_ID
                  AND OFD.FEES_TYPE_ID <> 3
                  AND OFD.TRANSACTIONID IS NULL", con))
                {
                    cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
        }
        catch (Exception)
        {
            // Optional: log exception
            throw;
        }

        return dt;
    }

    public bool HasPermission(int userId, int courseId, string combination, bool isPG = false)
    {
        // Agar course PG hai, toh Combination filter ki jarurat nahi hai
        if (isPG)
        {
            combination = null;
        }

        // Smart query jo Combination NULL hone par bhi permission bypass/match kar leti hai
        string query = @"SELECT COUNT(*) 
                    FROM tbl_User_Course 
                    WHERE User_id = @UserId 
                      AND CourseId = @CourseId 
                      AND (
                          @Combination IS NULL 
                          OR Combination IS NULL 
                          OR Combination = '' 
                          OR Combination = @Combination
                      )";

        int count = 0;

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.CommandType = CommandType.Text;

                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@CourseId", courseId);
                cmd.Parameters.AddWithValue("@Combination", string.IsNullOrEmpty(combination) ? (object)DBNull.Value : combination);

                if (con.State != ConnectionState.Open)
                {
                    con.Open();
                }

                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    count = Convert.ToInt32(result);
                }
            }
        }

        return count > 0;
    }

    public DataTable CheckBalancePayment(int registrationId)
    {
        DataTable dt = new DataTable();

        try
        {
            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(@"
                SELECT SEMESTER, BALANCE_AMT, PART_PAYMENT, REGISTRATION_ID 
                FROM ADMISSION_SEMESTER 
                WHERE REGISTRATION_ID = @REGISTRATION_ID AND ISNULL(BALANCE_AMT,0)>0", con))
                {
                    cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Optional: Log exception
            throw;
        }

        return dt;
    }

    public void GetDisciplineAndSubject(int registrationId, out string discipline, out string subjectName)
    {
        discipline = null;
        subjectName = null;

        string query = @"
        SELECT A.DISCIPLINE, ADS.SUBJECT_NAME
        FROM ADMISSION A
        LEFT JOIN ADMISSION_SUBJECT ADS
            ON A.DISCIPLINE = ADS.SUBJECT_ID
        WHERE A.REGISTRATION_ID = @REGISTRATION_ID";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

            con.Open();

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    discipline = reader["DISCIPLINE"] != DBNull.Value
                        ? reader["DISCIPLINE"].ToString()
                        : null;

                    subjectName = reader["SUBJECT_NAME"] != DBNull.Value
                        ? reader["SUBJECT_NAME"].ToString()
                        : null;
                }
            }
        }
    }

    public DataTable GetSubjectsByCourseAndPartByDiscipline(int courseId, int part, string combinationGroup, int disciplineId)
    {
        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd =
            new SqlCommand("SP_GET_TYPE_SUBJECTS_BY_COURSE_SEMESTER_DISCIPLINE", conn))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PART", part);
            cmd.Parameters.AddWithValue("@COURSE_ID", courseId);
            cmd.Parameters.AddWithValue("@COMBINATION_GROUP", combinationGroup);
            cmd.Parameters.AddWithValue("@DISCIPLINE", disciplineId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt.Rows.Count > 0 ? dt : null;
        }
    }

    public int InsertOtherFeesDetails(int feesTypeId, int registrationId, int totalAmount, int unitAmount, int qty, string extraNote)
    {
        int feesDetailsId = 0;

        try
        {
            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand("SP_INSERT_OTHER_FEES_DETAILS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FEES_TYPE_ID", feesTypeId);
                    cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                    cmd.Parameters.AddWithValue("@AMT", totalAmount);
                    cmd.Parameters.AddWithValue("@UNIT_AMT", unitAmount);
                    cmd.Parameters.AddWithValue("@NUMBER_OF_UNIT", qty);
                    cmd.Parameters.AddWithValue("@EXTRA_NOTE", extraNote ?? (object)DBNull.Value);
                    SqlParameter outputId = new SqlParameter("@FEES_DETAILS_ID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outputId);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    if (outputId.Value != DBNull.Value)
                    {
                        feesDetailsId = Convert.ToInt32(outputId.Value);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error while inserting PHD Fees Details: " + ex.Message);
        }

        return feesDetailsId;
    }

    public int GetOtherFeesDetailsIdExist(int feesTypeId, int registrationId)
    {
        int result = 0;

        try
        {
            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(@"SELECT FEES_DETAILS_ID FROM OTHER_FEES_DETAILS WHERE FEES_TYPE_ID = @FEES_TYPE_ID AND REGISTRATION_ID = @REGISTRATION_ID", con))
                {
                    cmd.Parameters.AddWithValue("@FEES_TYPE_ID", feesTypeId);
                    cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

                    con.Open();
                    object obj = cmd.ExecuteScalar();

                    if (obj != null && obj != DBNull.Value)
                    {
                        result = Convert.ToInt32(obj);
                    }
                }
            }
        }
        catch (Exception)
        {
            throw; // optional: you can log it
        }

        return result; // 0 if not found
    }

    public int InsertOtherFeesDetails(int feesTypeId, int registrationId, int amount, int unitAmount, string extraNote)
    {
        int feesDetailsId = 0;

        try
        {
            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand("SP_INSERT_OTHER_FEES_DETAILS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FEES_TYPE_ID", feesTypeId);
                    cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                    cmd.Parameters.AddWithValue("@AMT", amount);
                    cmd.Parameters.AddWithValue("@EXTRA_NOTE", extraNote ?? (object)DBNull.Value);

                    SqlParameter outputId = new SqlParameter("@FEES_DETAILS_ID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outputId);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    feesDetailsId = Convert.ToInt32(outputId.Value);
                }
            }
        }
        catch (Exception)
        {
            throw; // optional: log exception
        }

        return feesDetailsId;
    }

    public DataTable OtherFeesList()
    {
        DataTable dt = new DataTable();

        try
        {
            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(@"
                SELECT FEES_TYPE_ID, 
                    FEES_TYPE_SHORT_NAME,
                    FEES_TYPE_FULL_NAME,
                    FEES_AMOUNT 
                FROM OTHER_FEES_TYPE
                WHERE FEES_TYPE_ACTIVE = 1 
                  AND FEES_TYPE_ID <> 3
                ORDER BY FEES_ORDER", con))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
        }
        catch (Exception)
        {
            // Optional: log exception
            throw;
        }

        return dt;
    }

    public DataTable GetSubjectListByRegistrationIdAndSemester(int registrationId, int semester)
    {
        string query = @"
        SELECT 
            ST.TYPE, 
            ASS.SUBJECT_ID,
            ASS.TYPE_ID, 
            UPPER(ASUB.SUBJECT_NAME) AS SUBJECT_NAME, ISNULL(ADDITIONAL_EXAM_FEES,0) AS ADDITIONAL_EXAM_FEES 
        FROM 
            ADMISSION_SEMESTER_SUBJECT ASS 
        INNER JOIN 
            ADMISSION_SEMESTER ADS ON ASS.REGISTRATION_SEMESTER_ID = ADS.REGISTRATION_SEMESTER_ID 
        INNER JOIN 
            ADMISSION_SUBJECT ASUB ON ASS.SUBJECT_ID = ASUB.SUBJECT_ID
        INNER JOIN 
            TBL_SUBJECT_TYPE ST ON ASS.TYPE_ID = ST.TYPE_ID
        WHERE 
            ADS.REGISTRATION_ID = @REGISTRATION_ID AND ADS.SEMESTER = @SEMESTER
        ORDER BY 
            ASS.TYPE_ID DESC";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
            cmd.Parameters.AddWithValue("@SEMESTER", semester);

            DataTable dt = new DataTable();
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
            return dt;
        }
    }

    public bool CheckPersonalDetailsCompleted(int registrationId)
    {
        string query = "SELECT E_MAIL FROM ADMISSION WHERE REGISTRATION_ID = @RegistrationId";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@RegistrationId", registrationId);
            conn.Open();

            object result = cmd.ExecuteScalar();

            // If result is null or DBNull, or empty string, return false
            if (result == null || result == DBNull.Value || string.IsNullOrWhiteSpace(result.ToString()))
            {
                return false;
            }

            return true;
        }
    }

    public bool CheckPhotoUploaded(int registrationId)
    {
        string query = "SELECT PHOTOPATH FROM ADMISSION WHERE REGISTRATION_ID = @RegistrationId";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@RegistrationId", registrationId);
            conn.Open();

            object result = cmd.ExecuteScalar();

            if (result == null || result == DBNull.Value || string.IsNullOrWhiteSpace(result.ToString()))
            {
                return false;
            }

            return true;
        }
    }

    public bool CheckPersonalDetailsCompleted(int registrationId, string studentType)
    {
        bool isPrivate = (!string.IsNullOrEmpty(studentType) && studentType.ToUpper().Contains("PRIVATE"));
        string tableName = isPrivate ? "PVT_ADMISSION" : "ADMISSION";

        string query = string.Format("SELECT E_MAIL FROM {0} WHERE REGISTRATION_ID = @RegistrationId", tableName);

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.Add("@RegistrationId", SqlDbType.Int).Value = registrationId;
            conn.Open();

            object result = cmd.ExecuteScalar();
            return (result != null && result != DBNull.Value && !string.IsNullOrWhiteSpace(result.ToString()));
        }
    }

    public bool CheckPhotoUploaded(int registrationId, string studentType)
    {
        bool isPrivate = (!string.IsNullOrEmpty(studentType) && studentType.ToUpper().Contains("PRIVATE"));
        string tableName = isPrivate ? "PVT_ADMISSION" : "ADMISSION";

        string query = string.Format("SELECT PHOTOPATH FROM {0} WHERE REGISTRATION_ID = @RegistrationId", tableName);

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.Add("@RegistrationId", SqlDbType.Int).Value = registrationId;
            conn.Open();

            object result = cmd.ExecuteScalar();
            return (result != null && result != DBNull.Value && !string.IsNullOrWhiteSpace(result.ToString()));
        }
    }

    public void SendEmail(string toEmail, string subject, string body)
    {
        /*  admission.sciencecollegedurg@gmail.com
                Sciencecollege@2025
            */
        string fromEmail = "admission.sciencecollegedurg@gmail.com";
        //string appPassword = "xuno jlus fxvr nalz"; // My pc
        string appPassword = "liiz lkwt rrwo siug"; // Server

        try
        {
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(fromEmail, "Indira Gandhi Govt. Arts and Commerce College");
            mail.To.Add(toEmail);
            mail.Subject = subject;
            mail.Body = body;
            mail.IsBodyHtml = true; // Set true if sending HTML

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential(fromEmail, appPassword);
            smtp.EnableSsl = true;

            smtp.Send(mail);
        }
        catch (Exception ex)
        {
            // Log error if needed
            Console.WriteLine("Error sending email: " + ex.Message);
        }
    }

    public int enabledSession()
    {
        int sessionId = 0;
        string query = @"SELECT MAX(SESSION_ID) FROM ADMISSION_SESSION WHERE SESSION_ENABLED = 'YES'";
        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.CommandType = CommandType.Text;
                conn.Open();

                object result = cmd.ExecuteScalar();
                if (result != DBNull.Value && result != null)
                {
                    sessionId = Convert.ToInt32(result);
                }
            }
        }

        return sessionId;
    }

    public int newRegistrationId()
    {
        int registrationId = 0;
        string query = @"SELECT ISNULL(MAX(REGISTRATION_ID), 10000) + 1 FROM ADMISSION";
        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.CommandType = CommandType.Text;
                conn.Open();

                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    registrationId = Convert.ToInt32(result);
                }
            }
        }

        return registrationId;
    }

    public void setEnabledAdmissionPart(DropDownList part)
    {
        part.Items.Clear();
        part.Items.Insert(0, new ListItem("1", "1"));
    }

    public void setAllAdmissionPart(DropDownList part)
    {
        part.Items.Clear();
        for (int i = 0; i < 8; i++)
        {
            string value = (i + 1).ToString();
            part.Items.Add(new ListItem(value, value));
        }
    }

    public void setAllAdmissionRegiPart(DropDownList part)
    {
        part.Items.Clear();

        part.Items.Add(new ListItem("--Select--", ""));
        part.Items.Add(new ListItem("3", "3"));
        part.Items.Add(new ListItem("5", "5"));
        //part.Items.Add(new ListItem("7", "7"));
    }

    public void setAllAdmissionRegiPartPVT(DropDownList part)
    {
        part.Items.Clear();

        part.Items.Add(new ListItem("--Select--", ""));
        part.Items.Add(new ListItem("1", "1"));
        //part.Items.Add(new ListItem("3", "3"));
        //part.Items.Add(new ListItem("5", "5"));
        //part.Items.Add(new ListItem("7", "7"));
    }

    public void setAllAdmissionRegiPartall(DropDownList part)
    {
        part.Items.Clear();

        part.Items.Add(new ListItem("--Select--", ""));
        part.Items.Add(new ListItem("1", "1"));
        part.Items.Add(new ListItem("2", "2"));
        part.Items.Add(new ListItem("3", "3"));
        part.Items.Add(new ListItem("4", "4"));
        part.Items.Add(new ListItem("5", "5"));
        part.Items.Add(new ListItem("6", "6"));
        //part.Items.Add(new ListItem("7", "7"));
    }

    public void setStudentType(DropDownList part)
    {
        part.Items.Clear();
        part.Items.Add(new ListItem("--Select--", ""));
        part.Items.Add(new ListItem("Regular", "Regular"));
        part.Items.Add(new ListItem("Private", "Private"));
    }

    public void setCATEGORYCLASSIFICATION(DropDownList part)
    {
        part.Items.Clear();
        part.Items.Add(new ListItem("None", "None") { Selected = true });
        part.Items.Add(new ListItem("Central", "Central"));
        part.Items.Add(new ListItem("State", "State"));
    }

    public void setCATEGORYCLASSIFICATIONforGEN(DropDownList part)
    {
        part.Items.Clear();
        part.Items.Add(new ListItem("None", "None") { Selected = true });
    }

    public void setGender(DropDownList part)
    {
        part.Items.Clear();

        part.Items.Add(new ListItem("--Select--", ""));
        part.Items.Add(new ListItem("Male", "Male"));
        part.Items.Add(new ListItem("Female", "Female"));
    }

    public DataTable GetDisciplineSubjects(int courseId)
    {
        DataTable dt = new DataTable();

        string query = @"
        SELECT DISTINCT 
            ASUB.SUBJECT_ID, 
            ASUB.SUBJECT_NAME
        FROM 
            TBL_COMBINATION C
        INNER JOIN 
            ADMISSION_COMBINATION_SUBJECT ACS 
                ON C.COMBINATION_ID = ACS.COMBINATION_ID
        INNER JOIN 
            ADMISSION_SUBJECT ASUB 
                ON ACS.SUBJECT_ID = ASUB.SUBJECT_ID
        WHERE 
            C.COURSE_ID = @COURSE_ID
            AND C.COMBINATION_SUBJECTS IS NOT NULL
        ORDER BY 
            ASUB.SUBJECT_NAME";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@COURSE_ID", courseId);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }

        return dt;
    }

    public DataTable GetActiveDisciplineList()
    {
        DataTable dt = new DataTable();

        string query = @"
        SELECT DISTINCT(A.DISCIPLINE) AS SUBJECT_ID, 
               ADS.SUBJECT_NAME
        FROM ADMISSION A
        INNER JOIN ADMISSION_SUBJECT ADS ON A.DISCIPLINE = ADS.SUBJECT_ID
        WHERE A.SEMESTER = 7 AND A.DISCIPLINE IS NOT NULL
        ORDER BY ADS.SUBJECT_NAME";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }

        return dt;
    }

    public void setAllSession(DropDownList ddl)
    {
        ddl.Items.Clear();
        string str_query = @"SELECT SESSION_ID, SESSION_VALUE, SESSION_ENABLED FROM ADMISSION_SESSION ORDER BY SESSION_ID DESC";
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

        ddl.DataSource = dt_data;
        ddl.DataTextField = "SESSION_VALUE";
        ddl.DataValueField = "SESSION_VALUE";
        ddl.DataBind();
    }

    public void setSection(DropDownList examclass)
    {
        DataTable dt_coursetype = new DataTable();
        string query = @"SELECT SECTION_ID, SECTION FROM TBL_SECTION  ORDER BY SECTION";
        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.CommandType = CommandType.Text;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    conn.Open();
                    da.Fill(dt_coursetype);
                }
            }
        }

        examclass.Items.Clear();
        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            examclass.Items.Add(
                new ListItem(
                    dt_coursetype.Rows[i]["SECTION"].ToString(),
                    dt_coursetype.Rows[i]["SECTION_ID"].ToString()
                ));
        }

        examclass.Items.Insert(0, new ListItem("None", "NULL"));
    }

    public void setAdmissionClassType(DropDownList ddlDropdown)
    {
        DataTable dt_coursetype = new DataTable();
        string query = @"SELECT DISTINCT COURSETYPE FROM TBL_COURSE WHERE CourseEnable = 'Yes' ORDER BY COURSETYPE DESC";
        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.CommandType = CommandType.Text;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    conn.Open();
                    da.Fill(dt_coursetype);
                }
            }
        }

        ddlDropdown.Items.Clear();

        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            ddlDropdown.Items.Add(
                new ListItem(
                    dt_coursetype.Rows[i]["COURSETYPE"].ToString(),
                    dt_coursetype.Rows[i]["COURSETYPE"].ToString()
                ));
        }
    }

    public void setAdmissionAllClass(DropDownList ddlDropdown, string CourseType)
    {
        DataTable dt = new DataTable();

        string query = @"
        SELECT CourseId, CourseName 
        FROM tbl_Course 
        WHERE CourseType = @CourseType
        ORDER BY CourseName";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            cmd.Parameters.Add("@CourseType", SqlDbType.VarChar).Value = CourseType;
            conn.Open();
            da.Fill(dt);
        }

        ddlDropdown.Items.Clear();
        foreach (DataRow row in dt.Rows)
        {
            ddlDropdown.Items.Add(
                new ListItem(row["CourseName"].ToString(), row["CourseId"].ToString()));
        }
    }

    public void setAdmissionAllClassType(DropDownList ddlDropdown)
    {
        DataTable dt = new DataTable();

        string query = @"
        SELECT DISTINCT COURSETYPE 
        FROM TBL_COURSE 
        ORDER BY COURSETYPE DESC";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            conn.Open();
            da.Fill(dt);
        }

        ddlDropdown.Items.Clear();
        foreach (DataRow row in dt.Rows)
        {
            ddlDropdown.Items.Add(
                new ListItem(row["COURSETYPE"].ToString(), row["COURSETYPE"].ToString()));
        }
    }

    public void setAdmissionClassTypeEnable(DropDownList ddlDropdown, string Studenttype)
    {
        string query = @"SELECT DISTINCT AD.R_TYPE
                     FROM dbo.TBL_COURSE C
                     INNER JOIN dbo.ADMISSION_ENABLE_DISABLE AD ON CAST(C.CourseId AS VARCHAR(50)) = AD.COURSE_ID
                     WHERE (C.CourseEnable = 'Yes' OR UPPER(C.CourseEnable) = 'TRUE')
                     AND AD.STUDENT_TYPE = @Studenttype
                     GROUP BY AD.R_TYPE
                     HAVING SUM(CASE WHEN UPPER(AD.ENABLE_DISABLE) = 'YES' THEN 1 ELSE 0 END) > 0
                     ORDER BY AD.R_TYPE DESC";

        ddlDropdown.Items.Clear();
        ddlDropdown.Items.Add(new ListItem("-- Select Class Type --", ""));

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Studenttype", Studenttype);
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        ddlDropdown.Items.Add(new ListItem(dr["R_TYPE"].ToString(), dr["R_TYPE"].ToString()));
                    }
                }
            }
        }
    }

    public void setAdmissionClassAdminEnable(DropDownList ddlDropdown, string CourseType, string Studenttype)
    {
        DataTable dt = new DataTable();

        string query = @"SELECT C.CourseId, C.CourseName 
                     FROM dbo.tbl_Course C
                     INNER JOIN dbo.ADMISSION_ENABLE_DISABLE A ON CAST(C.CourseId AS VARCHAR(50)) = A.COURSE_ID
                     WHERE C.CourseType = @CourseType AND STUDENT_TYPE = @Studenttype
                       AND A.SEMESTER IN ('1', '3', '5')
                     GROUP BY C.CourseId, C.CourseName
                     HAVING SUM(CASE WHEN A.ENABLE_DISABLE = 'NO' THEN 0 ELSE 1 END) > 0
                     ORDER BY C.CourseName";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            cmd.Parameters.AddWithValue("@CourseType", CourseType);
            cmd.Parameters.AddWithValue("@Studenttype", Studenttype);
            conn.Open();
            da.Fill(dt);
        }

        ddlDropdown.Items.Clear();
        ddlDropdown.Items.Add(new ListItem("-- Select Course --", ""));

        foreach (DataRow row in dt.Rows)
        {
            ddlDropdown.Items.Add(new ListItem(row["CourseName"].ToString(), row["CourseId"].ToString()));
        }
    }
    public void setSemesterEnable(DropDownList ddlDropdown, string courseId)
    {
        DataTable dt = new DataTable();

        string query = @"SELECT DISTINCT SEMESTER 
                    FROM dbo.ADMISSION_ENABLE_DISABLE 
                    WHERE COURSE_ID = @CourseId 
                      AND SEMESTER IN ('1', '3', '5')
                    ORDER BY SEMESTER ASC";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            cmd.Parameters.AddWithValue("@CourseId", courseId);
            conn.Open();
            da.Fill(dt);
        }

        ddlDropdown.Items.Clear();
        ddlDropdown.Items.Add(new ListItem("-- Select Semester --", ""));

        foreach (DataRow row in dt.Rows)
        {
            ddlDropdown.Items.Add(new ListItem("Semester " + row["SEMESTER"].ToString(), row["SEMESTER"].ToString()));
        }
    }

    public void setAllAdmissionRegiPartPVT(DropDownList ddlDropdown, string courseId)
    {
        DataTable dt = new DataTable();

        string query = @"SELECT DISTINCT A.SEMESTER 
                    FROM dbo.ADMISSION_ENABLE_DISABLE A
                    WHERE (LTRIM(RTRIM(A.COURSE_ID)) = @CourseId OR A.COURSE_ID = CAST(@CourseId AS VARCHAR(50)))
                      AND (
                          UPPER(A.STUDENT_TYPE) LIKE '%PVT%' 
                          OR UPPER(A.STUDENT_TYPE) LIKE '%PRIVATE%'
                      )
                      AND UPPER(A.ENABLE_DISABLE) IN ('ENABLE', 'ENABLED', 'YES', '1')
                      AND A.SEMESTER IN ('1', '3', '5')
                    ORDER BY A.SEMESTER ASC";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            cmd.Parameters.AddWithValue("@CourseId", courseId.Trim());
            conn.Open();
            da.Fill(dt);
        }

        ddlDropdown.Items.Clear();
        ddlDropdown.Items.Add(new ListItem("-- Select Semester --", ""));

        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                ddlDropdown.Items.Add(new ListItem("Semester " + row["SEMESTER"].ToString(), row["SEMESTER"].ToString()));
            }
        }
        else
        {
            ddlDropdown.Items.Add(new ListItem("Semester 1", "1"));
            ddlDropdown.Items.Add(new ListItem("Semester 3", "3"));
            ddlDropdown.Items.Add(new ListItem("Semester 5", "5"));
        }
    }

    public void setAllAdmissionRegiPart(DropDownList ddlDropdown, string courseId)
    {
        DataTable dt = new DataTable();

        string query = @"SELECT SEMESTER 
                    FROM (
                        SELECT DISTINCT 
                            A.SEMESTER, 
                            TRY_CAST(A.SEMESTER AS INT) AS SemInt
                        FROM dbo.ADMISSION_ENABLE_DISABLE A
                        WHERE (LTRIM(RTRIM(A.COURSE_ID)) = @CourseId OR A.COURSE_ID = CAST(@CourseId AS VARCHAR(50)))
                          AND (UPPER(A.STUDENT_TYPE) LIKE '%REG%')
                          AND UPPER(A.ENABLE_DISABLE) IN ('ENABLE', 'ENABLED', 'YES', '1')
                          AND A.SEMESTER IN ('1', '3', '5')
                    ) AS TempTable
                    ORDER BY SemInt ASC";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            cmd.Parameters.AddWithValue("@CourseId", courseId.Trim());
            conn.Open();
            da.Fill(dt);
        }

        ddlDropdown.Items.Clear();
        ddlDropdown.Items.Add(new ListItem("-- Select Semester --", ""));

        foreach (DataRow row in dt.Rows)
        {
            ddlDropdown.Items.Add(
                new ListItem("Semester " + row["SEMESTER"].ToString(), row["SEMESTER"].ToString())
            );
        }
    }
    public DataRow GetFeesStatus(int registrationId, int courseId, int semester)
    {
        string query = @"
    SELECT 
        FEES_PAID,
        CONVERT(VARCHAR(10), FEES_DATE, 105) AS FEES_DATE,
        PAID_AMT,
        Total AS Total,
        TRANSACTIONID,
        ORDER_ID,
        CONVERT(VARCHAR(10), FEES_DUE_DATE, 105) AS FEES_DUE_DATE
    FROM ADMISSION_SEMESTER 
    WHERE REGISTRATION_ID = @RegistrationId 
      AND COURSE_ID = @CourseId 
      AND SEMESTER = @Semester";

        DataTable dt = new DataTable();

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@RegistrationId", registrationId);
                cmd.Parameters.AddWithValue("@CourseId", courseId);
                cmd.Parameters.AddWithValue("@Semester", semester);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }

        if (dt.Rows.Count > 0)
        {
            return dt.Rows[0];
        }

        return null;
    }

    public void setAdmissionEnabledClass(DropDownList ddlDropdown, string courseType)
    {
        DataTable dt = new DataTable();

        // LEFT JOIN enforce karta hai ki Course list kabhi blank na aaye
        string query = @"SELECT DISTINCT C.CourseId, C.CourseName 
                    FROM tbl_Course C
                    LEFT JOIN dbo.ADMISSION_ENABLE_DISABLE A ON CAST(C.CourseId AS VARCHAR(50)) = A.COURSE_ID
                    WHERE C.CourseType = @CourseType 
                      AND (C.CourseEnable = 'Yes' OR C.CourseEnable = 'TRUE')
                    ORDER BY C.CourseName";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            cmd.Parameters.AddWithValue("@CourseType", courseType);
            conn.Open();
            da.Fill(dt);
        }

        ddlDropdown.Items.Clear();
        ddlDropdown.Items.Add(new ListItem("-- Select Course --", ""));

        foreach (DataRow row in dt.Rows)
        {
            ddlDropdown.Items.Add(new ListItem(row["CourseName"].ToString(), row["CourseId"].ToString()));
        }
    }

    public DataRow GetFeesStatus(int registrationId, int courseId, int semester, string studentType)
    {
        bool isPrivate = (!string.IsNullOrEmpty(studentType) && studentType.ToUpper().Contains("PRIVATE"));

        // Regular ke liye ADMISSION_SEMESTER aur Private ke liye PVT_ADMISSION_SEMESTER
        string tableName = isPrivate ? "PVT_ADMISSION_SEMESTER" : "ADMISSION_SEMESTER";

        string query = string.Format(@"SELECT 
                        FEES_PAID, 
                        CONVERT(VARCHAR(10), FEES_DATE, 105) AS FEES_DATE, 
                        PAID_AMT, 
                        Total AS Total, 
                        TRANSACTIONID, 
                        ORDER_ID, 
                        CONVERT(VARCHAR(10), FEES_DUE_DATE, 105) AS FEES_DUE_DATE
                    FROM {0} 
                    WHERE REGISTRATION_ID = @RegistrationId 
                      AND COURSE_ID = @CourseId 
                      AND SEMESTER = @Semester", tableName);

        DataTable dt = new DataTable();

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.Add("@RegistrationId", SqlDbType.Int).Value = registrationId;
            cmd.Parameters.Add("@CourseId", SqlDbType.Int).Value = courseId;
            cmd.Parameters.Add("@Semester", SqlDbType.Int).Value = semester;

            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
        }

        if (dt.Rows.Count > 0)
        {
            return dt.Rows[0];
        }

        return null;
    }

    public DataTable GetAdmissionEnabledClassCourseTypeWise(string CourseType)
    {
        DataTable dt = new DataTable();

        string query = @"SELECT CourseId, CourseName FROM tbl_Course WHERE CourseType = @CourseType AND CourseEnable = 'Yes' ORDER BY CourseName";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            cmd.Parameters.Add("@CourseType", SqlDbType.VarChar).Value = CourseType;
            conn.Open();
            da.Fill(dt);
        }

        return dt;
    }

    public DataTable GetAdmissionAllClassCourseTypeWise(string CourseType)
    {
        DataTable dt = new DataTable();

        string query = @" SELECT CourseId, CourseName FROM tbl_Course WHERE CourseType = @CourseType ORDER BY CourseName";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            cmd.Parameters.Add("@CourseType", SqlDbType.VarChar).Value = CourseType;
            conn.Open();
            da.Fill(dt);
        }

        return dt;
    }

    public void setAdmissionAllClassWithoutCourseTypeFilter(DropDownList ddlDropdown)
    {
        DataTable dt = new DataTable();

        string query = @"
        SELECT CourseId, CourseName 
        FROM tbl_Course 
        ORDER BY CourseId";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            conn.Open();
            da.Fill(dt);
        }

        ddlDropdown.Items.Clear();
        foreach (DataRow row in dt.Rows)
        {
            ddlDropdown.Items.Add(
                new ListItem(row["CourseName"].ToString(), row["CourseId"].ToString()));
        }
    }

    public void setCombinationEnabledSubject(DropDownList ddlDropdown, string courseId)
    {
        DataTable dt = new DataTable();

        string query = @"
        SELECT COMBINATION, COMBINATION_SUBJECTS 
        FROM TBL_COMBINATION 
        WHERE COURSE_ID = @CourseId
          AND COMBINATION_SUBJECTS IS NOT NULL
          AND COMBINATION_ENABLE = 'YES'
        ORDER BY COMBINATION_SUBJECTS";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            cmd.Parameters.Add("@CourseId", SqlDbType.Int).Value = Convert.ToInt32(courseId);
            conn.Open();
            da.Fill(dt);
        }

        //ddlDropdown.Items.Clear();
        ddlDropdown.DataSource = dt;
        ddlDropdown.DataTextField = "COMBINATION_SUBJECTS";
        ddlDropdown.DataValueField = "COMBINATION";
        ddlDropdown.DataBind();
    }

    public DataTable GetCombinationByCourseId(int courseId)
    {
        DataTable dt = new DataTable();

        string query = @"
                        SELECT COMBINATION, COMBINATION_SUBJECTS 
                        FROM TBL_COMBINATION 
                        WHERE COURSE_ID = @CourseId  
                          AND UPPER(COMBINATION_ENABLE) = 'YES' 
                        ORDER BY COMBINATION_SUBJECTS";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.Add("@CourseId", SqlDbType.Int).Value = courseId;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
        }

        return dt;
    }

    public void setCombinationSubject(DropDownList ddlDropdown, string courseId)
    {
        DataTable dt = new DataTable();

        string query = @"
        SELECT COMBINATION, COMBINATION_SUBJECTS 
        FROM TBL_COMBINATION 
        WHERE COURSE_ID = @CourseId
          AND COMBINATION_SUBJECTS IS NOT NULL
        ORDER BY COMBINATION_SUBJECTS";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            cmd.Parameters.Add("@CourseId", SqlDbType.Int).Value = Convert.ToInt32(courseId);
            conn.Open();
            da.Fill(dt);
        }

        ddlDropdown.Items.Clear();
        foreach (DataRow row in dt.Rows)
        {
            ddlDropdown.Items.Add(
                new ListItem(row["COMBINATION_SUBJECTS"].ToString(),
                             row["COMBINATION"].ToString()));
        }
    }

    public DataTable GetSubjectsByCourseAndPart(int courseId, int part, string combinationGroup, string combination = null)
    {
        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand("SP_GET_TYPE_SUBJECTS_BY_COURSE_SEMESTER", conn))
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PART", part);
            cmd.Parameters.AddWithValue("@COURSE_ID", courseId);
            cmd.Parameters.AddWithValue("@COMBINATION_GROUP", combinationGroup); // required

            // optional combination filter
            cmd.Parameters.AddWithValue("@COMBINATION",
                string.IsNullOrWhiteSpace(combination) ? DBNull.Value : (object)combination);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt.Rows.Count > 0 ? dt : null;
        }
    }

    public DataTable getSubjectByType(int courseId, int semester, int typeId, string combinationGroup)
    {
        DataTable dt = new DataTable();

        string query = @"
        SELECT 
            ats.SUBJECT_ID, 
            s.SUBJECT_NAME
        FROM ADMISSION_TYPE_SUBJECT ats
        INNER JOIN ADMISSION_SUBJECT s 
            ON ats.SUBJECT_ID = s.SUBJECT_ID
        WHERE 
            ats.COURSE_ID = @COURSE_ID
            AND ats.PART = @PART
            AND ats.TYPE_ID = @TYPE_ID
            AND ats.COMBINATION_GROUP = @COMBINATION_GROUP
        ORDER BY s.SUBJECT_NAME";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            cmd.Parameters.Add("@COURSE_ID", SqlDbType.Int).Value = courseId;
            cmd.Parameters.Add("@PART", SqlDbType.Int).Value = semester;
            cmd.Parameters.Add("@TYPE_ID", SqlDbType.Int).Value = typeId;
            cmd.Parameters.Add("@COMBINATION_GROUP", SqlDbType.VarChar, 50).Value = combinationGroup;

            conn.Open();
            da.Fill(dt);
        }

        return dt.Rows.Count > 0 ? dt : null;
    }

    public DataTable getCombinationSubject(int combinationId)
    {
        DataTable dt = new DataTable();

        string query = @"
        SELECT 
            s.SUBJECT_ID,
            s.SUBJECT_NAME,
            s.SUBJECT_TYPE,
            s.SELF_FINANCE
        FROM ADMISSION_COMBINATION_SUBJECT cs
        INNER JOIN ADMISSION_SUBJECT s 
            ON cs.SUBJECT_ID = s.SUBJECT_ID
        WHERE cs.COMBINATION_ID = @COMBINATION_ID";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            cmd.Parameters.Add("@COMBINATION_ID", SqlDbType.Int).Value = combinationId;

            conn.Open();
            da.Fill(dt);
        }

        return dt.Rows.Count > 0 ? dt : null;
    }

    public DataRow getCombinationDetail(string combination)
    {
        DataTable dt = new DataTable();

        string query = @" SELECT COMBINATION_ID, COMBINATION_GROUP, SECTION_ID, COMBINATION_SUBJECTS 
        FROM TBL_COMBINATION WHERE COMBINATION = @COMBINATION";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            cmd.Parameters.Add("@COMBINATION", SqlDbType.VarChar).Value = combination;

            conn.Open();
            da.Fill(dt);
        }

        return dt.Rows.Count > 0 ? dt.Rows[0] : null;
    }

    public DataTable getSection()
    {
        DataTable dt = new DataTable();

        string query = @"
        SELECT SECTION_ID, SECTION 
        FROM TBL_SECTION
        ORDER BY SECTION_ID";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            conn.Open();
            da.Fill(dt);
        }

        return dt.Rows.Count > 0 ? dt : null;
    }

    public DataTable getBatchbySection(int sectionId)
    {
        DataTable dt = new DataTable();

        string query = @"
        SELECT 
            b.BATCH_ID,
            b.SECTION_ID,
            s.SECTION,
            b.BATCH
        FROM TBL_BATCH b
        INNER JOIN TBL_SECTION s 
            ON b.SECTION_ID = s.SECTION_ID
        WHERE b.SECTION_ID = @SECTION_ID
        ORDER BY b.BATCH_ID";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            cmd.Parameters.Add("@SECTION_ID", SqlDbType.Int).Value = sectionId;

            conn.Open();
            da.Fill(dt);
        }

        return dt.Rows.Count > 0 ? dt : null;
    }

    public DataTable GetPaidFeesDetails(int registrationId)
    {
        string query = @"
        SELECT 
            SEMESTER,
            PAID_AMT,
            FEES_PAID,
            CONVERT(VARCHAR(10), FEES_DATE, 105) AS FEES_DATE,
            ISNULL(ORDER_ID, TRANSACTIONID) AS ORDER_ID
        FROM ADMISSION_SEMESTER
        WHERE REGISTRATION_ID = @RegistrationId
          AND FEES_PAID = 'YES'
          AND ISNULL(PAID_AMT, 0) <> 0 ORDER BY SEMESTER DESC";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@RegistrationId", registrationId);

            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }

    public bool IsAbcIdAlreadyAdmitted(string abcId)
    {
        string query = "SELECT 1 FROM ADMISSION WHERE ABC_ID = @AbcId AND FEES_PAID IS NOT NULL";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@AbcId", abcId);

            conn.Open();
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                return reader.HasRows; // true if at least one row is returned
            }
        }
    }

    public int getId(string tableName, string key)
    {
        int nextId = 0;

        string query = "SELECT ISNULL(MAX(" + key + "), 0) + 1 AS NextId FROM " + tableName;

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            conn.Open();
            object result = cmd.ExecuteScalar();

            if (result != null && result != DBNull.Value)
            {
                nextId = Convert.ToInt32(result);
            }
        }

        return nextId;
    }

    public void UpdateAdmissionPaymentStatus(
    SqlConnection conn,
    SqlTransaction transaction,
    string registrationId,
    string trackId,
    int paidAmt,
    string paymentDateTime,
    string registrationType,
    int courseId,
    int semester,
    string orderId,
    string bankRefNo,
    string orderStatus)
    {
        string admissionNumber = GenerateAdmissionNumber(conn, transaction, Convert.ToInt32(registrationId), semester);

        DateTime transactionDate = DateTime.ParseExact(paymentDateTime, "dd-MM-yyyy", CultureInfo.InvariantCulture);
        // 1. Update ADMISSION table
        string str_update = @"UPDATE ADMISSION 
                          SET FEES_PAID = 'YES', ADMISSION_NUMBER = @ADMISSION_NUMBER,  
                              PAID_AMT = @Amt, 
                              FEES_DATE = @Now 
                          WHERE REGISTRATION_ID = @RegId";

        using (SqlCommand cmd1 = new SqlCommand(str_update, conn, transaction))
        {
            cmd1.Parameters.AddWithValue("@ADMISSION_NUMBER", admissionNumber);
            cmd1.Parameters.AddWithValue("@Amt", paidAmt);
            cmd1.Parameters.AddWithValue("@Now", transactionDate);
            cmd1.Parameters.AddWithValue("@RegId", registrationId);
            cmd1.ExecuteNonQuery();
        }

        // 2. Update ADMISSION_SEMESTER table 
        string str_updateSemester = @"UPDATE ADMISSION_SEMESTER 
                              SET TRACKING_ID = @TrackId,
                                  TRANSACTIONID = @TransactionId, 
                                  ORDER_ID = @OrderId,
                                  BANK_REFERENCE = @BankRefNo,
                                  FEES_PAID = 'YES', 
                                  FEES_DATE = @Now, 
                                  PAID_AMT = @Amt
                              WHERE REGISTRATION_ID = @RegId
                              AND SEMESTER = @Semester";

        using (SqlCommand cmd2 = new SqlCommand(str_updateSemester, conn, transaction))
        {
            cmd2.Parameters.AddWithValue("@TrackId", trackId);
            cmd2.Parameters.AddWithValue("@TransactionId", trackId);
            cmd2.Parameters.AddWithValue("@OrderId", orderId);
            cmd2.Parameters.AddWithValue("@BankRefNo", bankRefNo);
            cmd2.Parameters.AddWithValue("@Now", transactionDate);
            cmd2.Parameters.AddWithValue("@Amt", paidAmt);
            cmd2.Parameters.AddWithValue("@RegId", registrationId);
            cmd2.Parameters.AddWithValue("@Semester", semester);

            int rows = cmd2.ExecuteNonQuery();
        }

        // 3. Update ADMISSION_TRANSACTION table
        string str_update_transaction = @"UPDATE ADMISSION_TRANSACTION
                                            SET TRANSACTION_CHECK = 1,
                                                TRANSACTION_STATUS = 'SUCCESS',
                                                TRANSACTION_END = @Now,
                                                TRANSACTION_IN_PROCESS = 1,
                                                TRACKING_ID = @TrackId,
                                                BANK_REFERENCE = @BankRefNo
                                            WHERE REGISTRATION_ID = @RegId
                                            AND ORDER_ID = @OrderId";

        using (SqlCommand cmd3 = new SqlCommand(str_update_transaction, conn, transaction))
        {
            cmd3.Parameters.AddWithValue("@Now", transactionDate);
            cmd3.Parameters.AddWithValue("@TrackId", trackId);
            cmd3.Parameters.AddWithValue("@BankRefNo", bankRefNo);
            cmd3.Parameters.AddWithValue("@RegId", registrationId);
            cmd3.Parameters.AddWithValue("@OrderId", orderId);

            int rows = cmd3.ExecuteNonQuery();
            //if (rows == 0)
            //{
            //    throw new Exception("ADMISSION_TRANSACTION not updated");
            //}
        }
    }

    public void UpdatePVTAdmissionPaymentStatus(
    SqlConnection conn,
    SqlTransaction transaction,
    string registrationId,
    string trackId,
    int paidAmt,
    string paymentDateTime,
    string registrationType,
    int courseId,
    int semester,
    string orderId,
    string bankRefNo,
    string orderStatus)
    {
        string admissionNumber = GeneratePVTAdmissionNumber(conn, transaction, Convert.ToInt32(registrationId), semester);


        DateTime transactionDate = DateTime.ParseExact(paymentDateTime, "dd-MM-yyyy", CultureInfo.InvariantCulture);
        // 1. Update ADMISSION table
        string str_update = @"UPDATE PVT_ADMISSION 
                          SET FEES_PAID = 'YES', ADMISSION_NUMBER = @ADMISSION_NUMBER,  
                              PAID_AMT = @Amt, 
                              FEES_DATE = @Now 
                          WHERE REGISTRATION_ID = @RegId";

        using (SqlCommand cmd1 = new SqlCommand(str_update, conn, transaction))
        {
            cmd1.Parameters.AddWithValue("@ADMISSION_NUMBER", admissionNumber);
            cmd1.Parameters.AddWithValue("@Amt", paidAmt);
            cmd1.Parameters.AddWithValue("@Now", transactionDate);
            cmd1.Parameters.AddWithValue("@RegId", registrationId);
            cmd1.ExecuteNonQuery();
        }

        // 2. Update ADMISSION_SEMESTER table 
        string str_updateSemester = @"UPDATE PVT_ADMISSION_SEMESTER 
                              SET TRACKING_ID = @TrackId,
                                  TRANSACTIONID = @TransactionId, 
                                  ORDER_ID = @OrderId,
                                  BANK_REFERENCE = @BankRefNo,
                                  FEES_PAID = 'YES', 
                                  FEES_DATE = @Now, 
                                  PAID_AMT = @Amt
                              WHERE REGISTRATION_ID = @RegId
                              AND SEMESTER = @Semester";

        using (SqlCommand cmd2 = new SqlCommand(str_updateSemester, conn, transaction))
        {
            cmd2.Parameters.AddWithValue("@TrackId", trackId);
            cmd2.Parameters.AddWithValue("@TransactionId", trackId);
            cmd2.Parameters.AddWithValue("@OrderId", orderId);
            cmd2.Parameters.AddWithValue("@BankRefNo", bankRefNo);
            cmd2.Parameters.AddWithValue("@Now", transactionDate);
            cmd2.Parameters.AddWithValue("@Amt", paidAmt);
            cmd2.Parameters.AddWithValue("@RegId", registrationId);
            cmd2.Parameters.AddWithValue("@Semester", semester);

            int rows = cmd2.ExecuteNonQuery();
        }

        // 3. Update ADMISSION_TRANSACTION table
        string str_update_transaction = @"UPDATE PVT_ADMISSION_TRANSACTION
                                            SET TRANSACTION_CHECK = 1,
                                                TRANSACTION_STATUS = 'SUCCESS',
                                                TRANSACTION_END = @Now,
                                                TRANSACTION_IN_PROCESS = 1,
                                                TRACKING_ID = @TrackId,
                                                BANK_REFERENCE = @BankRefNo
                                            WHERE REGISTRATION_ID = @RegId
                                            AND ORDER_ID = @OrderId";

        using (SqlCommand cmd3 = new SqlCommand(str_update_transaction, conn, transaction))
        {
            cmd3.Parameters.AddWithValue("@Now", transactionDate);
            cmd3.Parameters.AddWithValue("@TrackId", trackId);
            cmd3.Parameters.AddWithValue("@BankRefNo", bankRefNo);
            cmd3.Parameters.AddWithValue("@RegId", registrationId);
            cmd3.Parameters.AddWithValue("@OrderId", orderId);

            int rows = cmd3.ExecuteNonQuery();
            //if (rows == 0)
            //{
            //    throw new Exception("ADMISSION_TRANSACTION not updated");
            //}
        }
    }

    public string GenerateAdmissionNumber(SqlConnection conn, SqlTransaction trans, int registrationId, int semester)
    {
        string regType = "UG";
        int regYear = DateTime.Now.Year;
        int courseId = 0;

        string query = @"SELECT REGISTRATION_TYPE, REGISTRATION_YEAR, COURSE_ID, SEMESTER FROM ADMISSION WHERE REGISTRATION_ID = @REGISTRATION_ID";

        using (SqlCommand cmd = new SqlCommand(query, conn, trans))
        {
            cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                if (!dr.Read())
                    throw new Exception("Admission record not found.");

                if (dr["REGISTRATION_TYPE"] != DBNull.Value)
                    regType = dr["REGISTRATION_TYPE"].ToString().ToUpper();

                if (dr["REGISTRATION_YEAR"] != DBNull.Value)
                    regYear = Convert.ToInt32(dr["REGISTRATION_YEAR"]);

                if (dr["COURSE_ID"] != DBNull.Value)
                    courseId = Convert.ToInt32(dr["COURSE_ID"]);

                if (dr["SEMESTER"] != DBNull.Value)
                    semester = Convert.ToInt32(dr["SEMESTER"]);
            }
        }

        string yearPart = (regYear % 100).ToString("D2");
        string coursePart = courseId.ToString("D2");
        string prefix = regType + yearPart + coursePart + semester;

        string lastNumberQuery = @"SELECT ISNULL(MAX(TRY_CONVERT(INT, RIGHT(ADMISSION_NUMBER, 3))), 0) FROM ADMISSION WHERE REGISTRATION_YEAR = @YEAR AND COURSE_ID = @COURSE_ID AND SEMESTER = @SEMESTER AND ADMISSION_NUMBER LIKE @PREFIX + '%' AND LEN(ADMISSION_NUMBER) = LEN(@PREFIX) + 3";

        int lastSerialNo;

        using (SqlCommand cmd = new SqlCommand(lastNumberQuery, conn, trans))
        {
            cmd.Parameters.AddWithValue("@YEAR", regYear);
            cmd.Parameters.AddWithValue("@COURSE_ID", courseId);
            cmd.Parameters.AddWithValue("@SEMESTER", semester);
            cmd.Parameters.AddWithValue("@PREFIX", prefix);
            lastSerialNo = Convert.ToInt32(cmd.ExecuteScalar());
        }

        return prefix + (lastSerialNo + 1).ToString("D3");
    }




    public string GeneratePVTAdmissionNumber(SqlConnection conn, SqlTransaction trans, int registrationId, int semester)
    {
        string regType = "UG";
        int regYear = DateTime.Now.Year;
        int courseId = 0;

        string query = @"SELECT REGISTRATION_TYPE, REGISTRATION_YEAR, COURSE_ID, SEMESTER FROM PVT_ADMISSION WHERE REGISTRATION_ID = @REGISTRATION_ID";

        using (SqlCommand cmd = new SqlCommand(query, conn, trans))
        {
            cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                if (!dr.Read())
                    throw new Exception("PVT admission record not found.");

                if (dr["REGISTRATION_TYPE"] != DBNull.Value)
                    regType = dr["REGISTRATION_TYPE"].ToString().ToUpper();

                if (dr["REGISTRATION_YEAR"] != DBNull.Value)
                    regYear = Convert.ToInt32(dr["REGISTRATION_YEAR"]);

                if (dr["COURSE_ID"] != DBNull.Value)
                    courseId = Convert.ToInt32(dr["COURSE_ID"]);

                if (dr["SEMESTER"] != DBNull.Value)
                    semester = Convert.ToInt32(dr["SEMESTER"]);
            }
        }

        regType += "PVT";

        string yearPart = (regYear % 100).ToString("D2");
        string coursePart = courseId.ToString("D2");
        string prefix = regType + yearPart + coursePart + semester;

        string lastNumberQuery = @"SELECT ISNULL(MAX(TRY_CONVERT(INT, RIGHT(ADMISSION_NUMBER, 3))), 0) FROM PVT_ADMISSION WHERE REGISTRATION_YEAR = @YEAR AND COURSE_ID = @COURSE_ID AND SEMESTER = @SEMESTER AND ADMISSION_NUMBER LIKE @PREFIX + '%' AND LEN(ADMISSION_NUMBER) = LEN(@PREFIX) + 3";

        int lastSerialNo;

        using (SqlCommand cmd = new SqlCommand(lastNumberQuery, conn, trans))
        {
            cmd.Parameters.AddWithValue("@YEAR", regYear);
            cmd.Parameters.AddWithValue("@COURSE_ID", courseId);
            cmd.Parameters.AddWithValue("@SEMESTER", semester);
            cmd.Parameters.AddWithValue("@PREFIX", prefix);

            lastSerialNo = Convert.ToInt32(cmd.ExecuteScalar());
        }

        return prefix + (lastSerialNo + 1).ToString("D3");
    }



    public string GetAdmissionNumber(int registrationId)
    {
        string connectionString = Connection.My_Connection();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT ADMISSION_NUMBER FROM ADMISSION WHERE REGISTRATION_ID = @RegistrationId";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@RegistrationId", registrationId);

                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    return result.ToString();
                }
                return string.Empty;
            }
        }

    }

    public void SendPaymentReceiptEmail(string registrationId, int semester, int registrationYear)
    {
        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        {
            string query = @"SELECT 
                            A.REGISTRATION_ID, A.REGISTRATION_YEAR, A.STUDENT_NAME, A.FATHERNAME, A.MOTHERNAME, 
                            A.GENDER, A.DOB, A.CATEGORY, C.CourseName, A.COMBINATION, A.COMBINATION_SUBJECTS, 
                            A.E_MAIL, A.MOBILENO, A.ADMISSION_NUMBER,  
                            S.TRANSACTIONID, CONVERT(VARCHAR(10),S.FEES_DATE,105) AS FEES_DATE, S.PAID_AMT
                         FROM 
                            ADMISSION A
                         INNER JOIN 
                            ADMISSION_SEMESTER S ON A.REGISTRATION_ID = S.REGISTRATION_ID 
                            AND A.COURSE_ID = S.COURSE_ID 
                            AND A.SEMESTER = S.SEMESTER
                         INNER JOIN 
                            tbl_Course C ON A.COURSE_ID = C.CourseId
                         WHERE 
                            A.REGISTRATION_ID = @regId
                            AND S.REGISTRATION_YEAR = @regYear
                            AND S.SEMESTER = @semester";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@regId", registrationId);
            cmd.Parameters.AddWithValue("@semester", semester);
            cmd.Parameters.AddWithValue("@regYear", registrationYear);
            conn.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                string regId = reader["REGISTRATION_ID"].ToString();
                string studentName = reader["STUDENT_NAME"].ToString();
                string fatherName = reader["FATHERNAME"].ToString();
                string motherName = reader["MOTHERNAME"].ToString();
                string gender = reader["GENDER"].ToString();
                string category = reader["CATEGORY"].ToString();
                string courseName = reader["CourseName"].ToString();
                string combination = reader["COMBINATION"].ToString();
                string combinationSubject = reader["COMBINATION_SUBJECTS"].ToString();
                string mobile = reader["MOBILENO"].ToString();
                string email = reader["E_MAIL"].ToString();
                string transactionId = reader["TRANSACTIONID"].ToString();
                string transactionDate = reader["FEES_DATE"].ToString();
                string paidAmt = reader["PAID_AMT"].ToString();
                string admissionNumber = reader["ADMISSION_NUMBER"].ToString();

                string mailBody = "<div style='padding:2px; font-size:14px; font-family:Calibri; font-weight:bold; color:black;'>Download your payment receipt through login admission portal</div><br><br>" +
                    "<table width='100%' border='1' cellpadding='0' cellspacing='0' bordercolor='#000000'>" +
                    "<tr><td colspan='4' align='center' style='font-size:14px; font-family:Calibri; font-weight:bold;'><h4>Govt. V.Y.T. PG. Autonomous College, Durg</h4></td></tr>" +
                    "<tr><td colspan='4' align='center' style='font-size:14px; font-family:Calibri; font-weight:bold;'><h6>Payment Receipt for Online Admission Payment</h6></td></tr>" +
                    "<tr><td colspan='4' align='center' style='font-size:14px; font-family:Calibri; font-weight:bold;'><h6>Admission Number - " + admissionNumber + "</h6></td></tr>" +
                    "<tr>" +
                    "<td><b>Registration No:</b><br />" + regId + "</td>" +
                    "<td><b>Name:</b><br />" + studentName + "</td>" +
                    "<td><b>Father Name:</b><br />" + fatherName + "</td>" +
                    "<td><b>Gender:</b><br />" + gender + "</td>" +
                    "</tr>" +
                    "<tr>" +
                    "<td><b>Category:</b><br />" + category + "</td>" +
                    "<td><b>Course Name:</b><br />" + courseName + "</td>" +
                    "<td><b>Combination:</b><br />" + combination + "</td>" +
                    "<td><b>Combination Subject:</b><br />" + combinationSubject + "</td>" +
                    "</tr>" +
                    "<tr>" +
                    "<td><b>Mobile No.:</b><br />" + mobile + "</td>" +
                    "<td><b>Amount Paid:</b><br />Rs. " + paidAmt + " /-</td>" +
                    "<td><b>Transaction Date:</b><br />" + transactionDate + "</td>" +
                    "<td><b>Transaction ID:</b><br />" + transactionId + "</td>" +
                    "</tr>" +
                    "<tr><td colspan='4' align='center' style='font-size:14px; font-family:Calibri; font-weight:bold;'>" +
                    "<h6>Your payment is successful. Take a print of your receipt for future reference.</h6></td></tr>" +
                    "</table>";

                SendEmail(email, "Online Admission Payment Receipt", mailBody);
            }
        }
    }

    public int InsertOtherFeesDetails(int feesTypeId, int registrationId, int totalAmount, string extraNote)
    {
        int feesDetailsId = 0;

        try
        {
            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand("SP_INSERT_OTHER_FEES_DETAILS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FEES_TYPE_ID", feesTypeId);
                    cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                    cmd.Parameters.AddWithValue("@AMT", totalAmount);
                    cmd.Parameters.AddWithValue("@EXTRA_NOTE", extraNote ?? (object)DBNull.Value);
                    SqlParameter outputId = new SqlParameter("@FEES_DETAILS_ID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outputId);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    if (outputId.Value != DBNull.Value)
                    {
                        feesDetailsId = Convert.ToInt32(outputId.Value);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error while inserting PHD Fees Details: " + ex.Message);
        }

        return feesDetailsId;
    }

    public DataTable GetOtherFeesTypeDetails(int otherFeesDetailId)
    {
        string query = @" SELECT OFT.FEES_TYPE_FULL_NAME, OFT.FEES_TYPE_ID
        FROM OTHER_FEES_TYPE OFT
        INNER JOIN OTHER_FEES_DETAILS OFD 
            ON OFT.FEES_TYPE_ID = OFD.FEES_TYPE_ID
        WHERE OFD.FEES_DETAILS_ID = @FEES_DETAILS_ID";

        DataTable dt = new DataTable();

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@FEES_DETAILS_ID", otherFeesDetailId);

            conn.Open();
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
        }

        return dt;
    }

    public int UpdateAdmissionSemesterBalance(SqlConnection conn, SqlTransaction transaction, string registrationId, string semester, int balancePaidAmount, string paymentDateTime)
    {
        string query = @" UPDATE ADMISSION_SEMESTER 
                            SET BALANCE_AMT = 0, BALANACE_PAID_AMT = @BALANACE_PAID_AMT, BALANCE_PAYMENT_DATE = @BALANCE_PAYMENT_DATE
                            WHERE REGISTRATION_ID = @REGISTRATION_ID 
                              AND SEMESTER = @SEMESTER";
        using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
        {
            cmd.Parameters.AddWithValue("@REGISTRATION_ID", Convert.ToInt32(registrationId));
            cmd.Parameters.AddWithValue("@SEMESTER", Convert.ToInt32(semester));
            cmd.Parameters.AddWithValue("@BALANACE_PAID_AMT", balancePaidAmount);
            cmd.Parameters.AddWithValue("@BALANCE_PAYMENT_DATE", DateTime.ParseExact(paymentDateTime, "dd-MM-yyyy", CultureInfo.InvariantCulture));

            return cmd.ExecuteNonQuery(); // returns number of rows updated
        }
    }

    public int UpdateOtherFeesDetails(SqlConnection conn, SqlTransaction transaction, int feesDetailsId,
    string transactionId, string orderId, string bankReference, string trackingId, string transactionDate)
    {
        string query = @"UPDATE OTHER_FEES_DETAILS SET TRANSACTIONID = @TRANSACTIONID, ORDER_ID = @ORDER_ID,
            BANK_REFERENCE = @BANK_REFERENCE, TRACKING_ID = @TRACKING_ID, ACTION = 'UPDATE', DATETIMESTAMP = GETDATE(), TRANSACTION_DATE=@TRANSACTION_DATE
            WHERE FEES_DETAILS_ID = @FEES_DETAILS_ID";

        using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
        {
            cmd.Parameters.AddWithValue("@FEES_DETAILS_ID", feesDetailsId);
            cmd.Parameters.AddWithValue("@TRANSACTIONID", transactionId ?? "");
            cmd.Parameters.AddWithValue("@ORDER_ID", orderId ?? "");
            cmd.Parameters.AddWithValue("@BANK_REFERENCE", bankReference ?? "");
            cmd.Parameters.AddWithValue("@TRACKING_ID", trackingId ?? "");
            cmd.Parameters.AddWithValue("@TRANSACTION_DATE", DateTime.ParseExact(transactionDate, "dd-MM-yyyy", CultureInfo.InvariantCulture));

            return cmd.ExecuteNonQuery(); // returns number of rows updated
        }
    }

    public int UpdateOtherFeesTransaction(SqlConnection conn, SqlTransaction transaction, int feesDetailsId, string transactionId, string bankReference, string trackingId, string transactionEndDateTime)
    {
        string query = @"
        UPDATE OTHER_FEES_TRANSACTION 
        SET 
            TRANSACTION_CHECK = 1, TRANSACTION_STATUS='SUCCESS',
            TRANSACTION_END = @TRANSACTION_END,
            TRANSACTION_IN_PROCESS = 1,
            BANK_REFERENCE = @BANK_REFERENCE,
            TRACKING_ID = @TRACKING_ID
        WHERE FEES_DETAILS_ID = @FEES_DETAILS_ID 
          AND TRANSACTIONID = @TRANSACTIONID";

        using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
        {
            cmd.Parameters.AddWithValue("@FEES_DETAILS_ID", feesDetailsId);
            cmd.Parameters.AddWithValue("@TRANSACTIONID", transactionId ?? "");
            cmd.Parameters.AddWithValue("@BANK_REFERENCE", bankReference ?? "");
            cmd.Parameters.AddWithValue("@TRACKING_ID", trackingId ?? "");
            cmd.Parameters.AddWithValue("@TRANSACTION_END",
                DateTime.ParseExact(transactionEndDateTime, "dd-MM-yyyy", CultureInfo.InvariantCulture));

            return cmd.ExecuteNonQuery();  // number of rows updated
        }
    }


    public string GetRegistrationTypeByCourseID(int courseId)
    {
        string courseType = string.Empty;
        string query = "SELECT UPPER(CourseType) FROM tbl_Course WHERE CourseId = @CourseId";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@CourseId", courseId);
            conn.Open();

            object result = cmd.ExecuteScalar();
            if (result != null && result != DBNull.Value)
            {
                courseType = result.ToString();
            }
        }

        return courseType;
    }

    public bool IsEligibleForZeroFees(string abcId, int examId)
    {
        string query = @"SELECT 1 
                     FROM TBL_EXAM_ZERO_FEES_STUDENT 
                     WHERE EXAM_ID = @EXAM_ID 
                     AND ABC_ID = @ABC_ID";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@EXAM_ID", examId);
            cmd.Parameters.AddWithValue("@ABC_ID", abcId);

            con.Open();

            var result = cmd.ExecuteScalar();

            return result != null; // true if record exists
        }
    }

    public int newRegistrationSemesterId()
    {
        int id = 0;

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            string query = @"SELECT ISNULL(MAX(REGISTRATION_SEMESTER_ID),0)+1 
                         FROM ADMISSION_SEMESTER";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                con.Open();

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    id = Convert.ToInt32(result);
                }
            }
        }

        return id;
    }
    public int newPVTRegistrationSemesterId()
    {
        int id = 0;

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            string query = @"SELECT ISNULL(MAX(REGISTRATION_SEMESTER_ID),0)+1 
                         FROM PVT_ADMISSION_SEMESTER";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                con.Open();

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    id = Convert.ToInt32(result);
                }
            }
        }

        return id;
    }

}
