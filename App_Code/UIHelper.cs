using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.UI.WebControls;

/// <summary>
/// Summary description for UIHelper
/// </summary>
public class UIHelper
{
    static string[] MONTHS = { "JAN", "FEB", "MAR", "APR", "MAY", "JUNE", "JULY", "AUG", "SEPT", "OCT", "NOV", "DEC" };

    static string[] BLOOD_GROUPS = { "--Select--", "Not Known", "A+", "B+", "A-", "B-", "AB+", "AB-", "O+", "O-", };
    static string[] STATES = { "Chhattisgarh", "Andhra Pradesh", "Madhya Pradesh", "Telangana" };
    
    static string[] GROUP = { "COMMON", "MATHS", "BIO" };

    //static string[] GENDER = { "MALE (पुरुष)", "FEMALE (महिला)","तृतीय लिंग (Third Gender)" };
    static string[] GENDER = { "MALE","FEMALE" };
    static string[] RELIGION = { "--Select--", "Hindu", "Muslim", "Sikh", "Christn.", "Boudh", "Parsi", "Jain" };
    static string[] CATEGORY = { "--Select--", "GENERAL", "SC", "ST", "OBC"};
    static string[] CATEGORYCLASSIFICATION  = { "--Select--", "Central", "State" };
    static string[] YESNO = { "NO", "YES" };
    static string[] MARITALSTATUS = { "UNMARRIED", "MARRIED" };
    static string[] RURALURBAN = { "Rural (ग्रामीण)", "Urban (शहरी)" };
    static string[] QUALIFICATION = { "5th", "8th", "10th", "12th", "ITI", "Diploma", "Graduate", "Post Graduate", "Ph.D", "None" };
    static string[] OCCUPATION = { "Goverment Job", "Private Job", "Self Employee", "Business", "House Wife", "None" };

    static string[] BANKNAME = { "Select Your Bank",
                                   "Allahabad Bank",
                                    "Andhra Bank",
                                    "Axis Bank",
                                    "Bandhan Bank",
                                    "Bank of Baroda",
                                    "Bank of India",
                                    "Bank of Maharashtra",
                                    "Canara Bank",
                                    "Central Bank of India",
                                    "Corporation Bank",
                                    "Chhattisgarh Rajya Gramin Bank",
                                    "Dena Bank",
                                    "HDFC Bank",
                                    "Indian Bank",
                                    "Indian Overseas Bank",
                                    "ICICI Bank",
                                    "Industrial Development Bank OF india (IDBI Bank)",
                                    "Kotak mahindra Bank",
                                    "Oriental Bank of Commerce",
                                    "Punjab & Sind Bank",
                                    "Punjab National Bank",
                                    "Syndicate Bank",
                                    "State Bank of India",
                                    "UCO Bank",
                                    "Union Bank of India",
                                    "United Bank of India",
                                    "Vijaya Bank",
                                    "Yes Bank"};
    
    static string[] INDIANSTATES = {
    "Select State", "Andhra Pradesh", "Arunachal Pradesh", "Assam", "Bihar",
    "Chhattisgarh", "Goa", "Gujarat", "Haryana", "Himachal Pradesh",
    "Jharkhand", "Karnataka", "Kerala", "Madhya Pradesh", "Maharashtra",
    "Manipur", "Meghalaya", "Mizoram", "Nagaland", "Odisha", "Punjab",
    "Rajasthan", "Sikkim", "Tamil Nadu", "Telangana", "Tripura",
    "Uttar Pradesh", "Uttarakhand", "West Bengal", "Andaman and Nicobar Islands",
    "Chandigarh", "Dadra and Nagar Haveli and Daman and Diu", "Delhi",
    "Jammu and Kashmir", "Ladakh", "Lakshadweep", "Puducherry"
};
    private static Random random = new Random();
    public static string RandomString(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        return new string(Enumerable.Repeat(chars, length)
          .Select(s => s[random.Next(s.Length)]).ToArray());
    }

    public UIHelper()
    {
        //
        // TODO: Add constructor logic here
        //

    }

    public void setExamClass(DropDownList examclass, string CourseType)
    {
        DataTable dt_coursetype = new DataTable();
        string query = @"SELECT CourseId, CourseName FROM tbl_Course WHERE CourseType = @CourseType ORDER BY CourseName";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.Add("@CourseType", SqlDbType.VarChar).Value = CourseType;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    conn.Open();
                    da.Fill(dt_coursetype);
                }
            }
        }

        /* Bind DropDownList */
        examclass.Items.Clear();

        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            examclass.Items.Add(
                new ListItem(
                    dt_coursetype.Rows[i]["CourseName"].ToString(),
                    dt_coursetype.Rows[i]["CourseId"].ToString()
                ));
        }

        /* Insert default item */
        examclass.Items.Insert(0, new ListItem("Select", "0"));

    }
        
    public void setSujectType(DropDownList subjectType)
    {
        DataTable dt_coursetype = new DataTable();

        string query = @"SELECT TYPE_ID, TYPE FROM TBL_SUBJECT_TYPE   WHERE active = 1  ORDER BY TYPE_ID";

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

        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            subjectType.Items.Add(
                new ListItem(
                    dt_coursetype.Rows[i]["TYPE"].ToString(),
                    dt_coursetype.Rows[i]["TYPE_ID"].ToString()
                ));
        }
    }


    public string encrypt(string encryptString)
    {
        try
        {
            string EncryptionKey = "ravisolutions89";
            byte[] clearBytes = Encoding.Unicode.GetBytes(encryptString);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] {  
            0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76  
        });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    encryptString = Convert.ToBase64String(ms.ToArray());
                }
            }
            return encryptString;
        }
        catch (Exception ee)
        {
            return ("");
        }
    }

    public string Decrypt(string cipherText)
    {
        try
        {
            string EncryptionKey = "ravisolutions89";
            cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] {  
            0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76  
        });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }
        catch (Exception ee)
        {
            return ("");
        }
    }

    public string EncryptData(string plainText)
    {
        if (string.IsNullOrEmpty(plainText))
            return string.Empty;

        try
        {
            string EncryptionKey = "ravisolutions89";
            byte[] clearBytes = Encoding.Unicode.GetBytes(plainText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] {
                0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76
            });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }
        catch
        {
            return string.Empty;
        }
    }

    public string DecryptData(string cipherText)
    {
        // NullReferenceException handling
        if (string.IsNullOrEmpty(cipherText))
            return string.Empty;

        try
        {
            string EncryptionKey = "ravisolutions89";
            cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes = Convert.FromBase64String(cipherText);

            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] {
                0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76
            });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    return Encoding.Unicode.GetString(ms.ToArray());
                }
            }
        }
        catch
        {
            return string.Empty;
        }
    }


    public void setDate(DropDownList day, DropDownList month, DropDownList year)
    {
        /** Set Day */
        for (int i = 1; i <= 31; i++)
        {
            day.Items.Add(new ListItem("" + i, "" + i));
        }

        /** Set Month */
        for (int i = 0; i < UIHelper.MONTHS.Length; i++)
        {
            month.Items.Add(new ListItem(UIHelper.MONTHS[i], "" + (i + 1)));
        }

        /** Set Year */
        for (int i = 1930; i <= DateTime.Now.Year; i++)
        {
            year.Items.Add(new ListItem("" + i, "" + i));
        }
    }

    public void setCategory(DropDownList category)
    {
        /** Set Relationship */
        for (int i = 0; i < UIHelper.CATEGORY.Length; i++)
        {
            category.Items.Add(new ListItem(UIHelper.CATEGORY[i], UIHelper.CATEGORY[i]));
        }
    }

    public void setcategoryClassification(DropDownList ddlCategoryClassification)
    {
        ddlCategoryClassification.Items.Clear();
         
        for (int i = 0; i < UIHelper.CATEGORYCLASSIFICATION.Length; i++)
        {
            string itemText = UIHelper.CATEGORYCLASSIFICATION[i];

            // ListItem(Text, Value)
            ddlCategoryClassification.Items.Add(new ListItem(itemText, itemText));
        }
    }

    public void setPassingYear(DropDownList year)
    {
        /** Set Relationship */
        for (int i = DateTime.Now.Year; i >=2000;  i--)
        {
            year.Items.Add(new ListItem("" + i, "" + i));
        }
    }

    public void setAge(DropDownList age)
    {
        /** Set Relationship */
        for (int i = 15; i <= 40; i++)
        {
            age.Items.Add(new ListItem("" + i, "" + i));
        }

        age.Items.Insert(0, new ListItem("Select", "0"));
    }

    public void setMonth(DropDownList months)
    {
        /** Set Relationship */
        for (int i = 1; i <= 11; i++)
        {
            months.Items.Add(new ListItem("" + i, "" + i));
        }

        months.Items.Insert(0, new ListItem("Select", "0"));
    }

    public void setDays(DropDownList dayss)
    {
        /** Set Relationship */
        for (int i = 1; i <= 30; i++)
        {
            dayss.Items.Add(new ListItem("" + i, "" + i));
        }

        dayss.Items.Insert(0, new ListItem("Select", "0"));
    }

    public void GetDistrict(DropDownList district)
    {
        DataTable dt_dist = new DataTable();

        string sql = "SELECT [DIST_ID], [DIST_NAME] FROM [dbo].[TBL_DISTRICT]";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.CommandType = CommandType.Text;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt_dist);
                }
            }
        }

        district.DataSource = dt_dist;
        district.DataTextField = "DIST_NAME";
        district.DataValueField = "DIST_ID";
        district.DataBind();
    }


    public void setReligion(DropDownList religion)
    {
        /** Set Relationship */
        for (int i = 0; i < UIHelper.RELIGION.Length; i++)
        {
            religion.Items.Add(new ListItem(UIHelper.RELIGION[i], UIHelper.RELIGION[i]));
        }
    }

    public void setBloodGroup(DropDownList bloodGroup)
    {
        /** Set Blood Group */
        for (int i = 0; i < UIHelper.BLOOD_GROUPS.Length; i++)
        {
            bloodGroup.Items.Add(new ListItem(UIHelper.BLOOD_GROUPS[i], UIHelper.BLOOD_GROUPS[i]));
        }
    }

    public void setMaritalStatus(DropDownList marital)
    {
        /** Set Blood Group */
        for (int i = 0; i < UIHelper.MARITALSTATUS.Length; i++)
        {
            marital.Items.Add(new ListItem(UIHelper.MARITALSTATUS[i], UIHelper.MARITALSTATUS[i]));
        }
    }

     

    public void setBankName(DropDownList bankname)
    {
        DataTable dt_bank = new DataTable();

        string sql = "SELECT BANK_ID,BANK_NAME FROM [dbo].TBL_BANK";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.CommandType = CommandType.Text;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt_bank);
                }
            }
        }

        bankname.DataSource = dt_bank;
        bankname.DataTextField = "BANK_NAME";
        bankname.DataValueField = "BANK_NAME";
        bankname.DataBind();
    }



    public void setRuralUrban(DropDownList ruralurban)
    {
        /** Set Blood Group */
        for (int i = 0; i < UIHelper.RURALURBAN.Length; i++)
        {
            ruralurban.Items.Add(new ListItem(UIHelper.RURALURBAN[i], UIHelper.RURALURBAN[i]));
        }
    }
    

    public void setAdmissionAllClass(DropDownList admissionclass)
    {
        DataTable dt_coursetype = new DataTable();

        string sql = "select CourseId,CourseName from tbl_Course order by CourseId";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.CommandType = CommandType.Text;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt_coursetype);
                }
            }
        }

        admissionclass.Items.Clear();
        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            admissionclass.Items.Add(new ListItem(dt_coursetype.Rows[i]["CourseName"].ToString(), dt_coursetype.Rows[i]["CourseId"].ToString()));
        }
        admissionclass.Items.Insert(0, new ListItem("Select", "0"));
    }

    public void setAdmissionClass(DropDownList admissionclass, string CourseType)
    {
        DataTable dt_coursetype = new DataTable();

        string sql = "select CourseId,CourseName from tbl_Course order by CourseId";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.CommandType = CommandType.Text;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt_coursetype);
                }
            }
        }

        admissionclass.Items.Clear();
        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            admissionclass.Items.Add(new ListItem(dt_coursetype.Rows[i]["CourseName"].ToString(), dt_coursetype.Rows[i]["CourseId"].ToString()));
        }
        admissionclass.Items.Insert(0, new ListItem("Select", "0"));
    }
    

    public void setAdmissionEnabledClass(DropDownList admissionclass, string CourseType)
    {
        DataTable dt_coursetype = new DataTable();

        string sql = @"SELECT DISTINCT dbo.TBL_COURSE_ENABLE.CourseId, dbo.tbl_Course.CourseName
                            FROM dbo.TBL_COURSE_ENABLE INNER JOIN
                            dbo.tbl_Course ON dbo.TBL_COURSE_ENABLE.CourseId = dbo.tbl_Course.CourseId
                            WHERE dbo.TBL_COURSE_ENABLE.CourseEnable = 'Yes' and dbo.tbl_Course.CourseType='" + CourseType + "'";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.CommandType = CommandType.Text;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt_coursetype);
                }
            }
        }

        admissionclass.Items.Clear();
        for (int i = 0; i < dt_coursetype.Rows.Count; i++)
        {
            admissionclass.Items.Add(new ListItem(dt_coursetype.Rows[i]["CourseName"].ToString(), dt_coursetype.Rows[i]["CourseId"].ToString()));
        }
        admissionclass.Items.Insert(0, new ListItem("Select", "0"));
    }
    

    public void setAdmissionClassType(DropDownList admissionclass)
    {
        DataTable dt_coursetypepgug = new DataTable();

        string sql = @"SELECT DISTINCT(dbo.tbl_Course.CourseType) FROM dbo.tbl_Course INNER JOIN dbo.TBL_COURSE_ENABLE ON 
                            dbo.tbl_Course.CourseId = dbo.TBL_COURSE_ENABLE.CourseId WHERE 
                            dbo.TBL_COURSE_ENABLE.CourseEnable='Yes' ORDER BY dbo.tbl_Course.CourseType";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.CommandType = CommandType.Text;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt_coursetypepgug);
                }
            }
        }

        for (int i = 0; i < dt_coursetypepgug.Rows.Count; i++)
        {
            admissionclass.Items.Add(new ListItem(dt_coursetypepgug.Rows[i]["CourseType"].ToString(), dt_coursetypepgug.Rows[i]["CourseType"].ToString()));
        }
    }


    public void setStates(DropDownList states)
    {
        /** Set States */
        for (int i = 0; i < UIHelper.STATES.Length; i++)
        {
            states.Items.Add(new ListItem(UIHelper.STATES[i], UIHelper.STATES[i]));
        }
    }

    public void setIndianStates(DropDownList ddlStates)
    { 
        ddlStates.Items.Clear();
         
        for (int i = 0; i < UIHelper.INDIANSTATES.Length; i++)
        {
            string stateName = UIHelper.INDIANSTATES[i];
             
            ListItem li = new ListItem(stateName, stateName);

            ddlStates.Items.Add(li);
        }
         
        if (ddlStates.Items.Count > 0 && ddlStates.Items[0].Text == "Select State")
        {
            ddlStates.Items[0].Value = "";
        }
    }


    public void setQualification(DropDownList qualifications)
    {
        /** Set Qualifications */
        for (int i = 0; i < UIHelper.QUALIFICATION.Length; i++)
        {
            qualifications.Items.Add(new ListItem(UIHelper.QUALIFICATION[i], UIHelper.QUALIFICATION[i]));
        }
    }

    public void setSessionYear(DropDownList year)
    {
        /** Set Relationship */
        for (int i = DateTime.Now.Year; i >= 2021; i--)
        {
            string yeartext = i.ToString() + "-" + (Convert.ToInt32(i.ToString().Substring(2, 2)) + 1).ToString();
            year.Items.Add(new ListItem(yeartext, "" + i));
        }
    }


    public void setGroup(DropDownList group)
    {
        DataTable dt_group = new DataTable();

        string sql = @"select [GROUP_ID],[GROUP_NAME] from TBL_LIB_GROUPS";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        {
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.CommandType = CommandType.Text;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt_group);
                }
            }
        }

        group.Items.Clear();
        for (int i = 0; i < dt_group.Rows.Count; i++)
        {
            group.Items.Add(new ListItem(
            dt_group.Rows[i]["GROUP_NAME"].ToString(), // Text
            dt_group.Rows[i]["GROUP_NAME"].ToString()  // Value (Now Name)
        ));
        }
        group.Items.Insert(0, new ListItem("Select", "0"));
    }


    //public void setGroup(DropDownList ddl)
    //{
    //    for (int i = 0; i < UIHelper.GROUP.Length; i++)
    //    {
    //        ddl.Items.Add(new ListItem(UIHelper.GROUP[i], UIHelper.GROUP[i]));
    //    }
    //}
    public void setGender(DropDownList gender)
    {
        /** Set Gender */
        for (int i = 0; i < UIHelper.GENDER.Length; i++)
        {
            gender.Items.Add(new ListItem(UIHelper.GENDER[i], UIHelper.GENDER[i]));
        }
    }
     

    public void setYesNo(DropDownList yesno)
    {
        /** Set Gender */
        for (int i = 0; i < UIHelper.YESNO.Length; i++)
        {
            yesno.Items.Add(new ListItem(UIHelper.YESNO[i], UIHelper.YESNO[i]));
        }
    }

    public void setOccupation(DropDownList occupation)
    {
        /** Set Occupation */
        for (int i = 0; i < UIHelper.OCCUPATION.Length; i++)
        {
            occupation.Items.Add(new ListItem(UIHelper.OCCUPATION[i], UIHelper.OCCUPATION[i]));
        }
    }

}