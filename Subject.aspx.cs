using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
public partial class Subject : System.Web.UI.Page
{
    AdmissionHelper admissionHelper = new AdmissionHelper();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            if (Session["student"] != null)
            {
                DataTable dtStudent = Session["student"] as DataTable;
                lbl_id.Text = dtStudent.Rows[0]["REGISTRATION_ID"].ToString();
                lblSemester.Text = dtStudent.Rows[0]["SEMESTER"].ToString();
                lblCourseId.Text = dtStudent.Rows[0]["COURSE_ID"].ToString();
                lblRegistrationType.Text = dtStudent.Rows[0]["REGISTRATION_TYPE"].ToString();
                lblAdmissionClass.Text = dtStudent.Rows[0]["CourseName"].ToString();
                lblCombination.Text = dtStudent.Rows[0]["COMBINATION"].ToString();

                //lblRegSemId.Text = dtStudent.Rows[0]["REGISTRATION_SEMESTER_ID"].ToString();
                //lblFeesDueDate.Text = dtStudent.Rows[0]["FEES_DUE_DATE"].ToString();
                //lblNextSemesterRegistrationStatus.Text = dtStudent.Rows[0]["ApprovalStatus"].ToString();
                //lblComment.Text = dtStudent.Rows[0]["COMMENT"].ToString();

                DataRow dr = admissionHelper.getCombinationDetail(lblCombination.Text);

                if (dr != null)
                {
                    lblGroup.Text = dr["COMBINATION_GROUP"].ToString();
                }
                else
                {
                    lblGroup.Text = "";
                    // ya error handle karo
                }

                dvSubjectSelected.Visible = false;
                dvSubjectNotSelected.Visible = false;

                //for 8th sem only

                if (lblSemester.Text == "8" &&
                (lblCourseId.Text == "19" || lblCourseId.Text == "20"))
                {
                    GetDiscipline(Convert.ToInt32(lbl_id.Text));
                }
                else
                {
                    dvDiscipline.Visible = false;
                }

                CheckForSubjectRegistration(Convert.ToInt32(lblSemester.Text));
                CheckNextSemesterRegistrationStatus();
                
                

            }
            else
            {
                Response.Redirect("StudentLogin.aspx");
            }
        }
    }

    private void GetDiscipline(int registrationId)
    {
        string discipline;
        string subjectName;

        admissionHelper.GetDisciplineAndSubject(
            registrationId: registrationId,
            discipline: out discipline,
            subjectName: out subjectName
        );

        // Now you can use the values
        lblDisciplineId.Text = discipline;
        lblDiscipline.Text = subjectName;
    }
    private void CheckNextSemesterRegistrationStatus()
    {
        if (lblNextSemesterRegistrationStatus.Text == "Unchecked")
        {
            lblNextSemRegistrationStatusMessage.Text = "Your registration status is still unchecked by incharge, please connect with your incharge to get it approved"; ;
            lblNextSemRegistrationStatusMessage.ForeColor = Color.Orange;
        }

        if (lblNextSemesterRegistrationStatus.Text == "Unapproved")
        {
            lblNextSemRegistrationStatusMessage.Text = "Your registration unapproved by incharge, please click on registration button and reapply for subject registration and connect with your incharge to get it approved"; ;
            lblNextSemRegistrationStatusMessage.ForeColor = Color.Red;
        }

        if (lblNextSemesterRegistrationStatus.Text == "Approved")
        {
            lblNextSemRegistrationStatusMessage.Text = "Congratulations! Your registration approved by incharge, now you can't change your subject"; ;
            lblNextSemRegistrationStatusMessage.ForeColor = Color.Green;
        }
    }

    private void CheckForSubjectRegistration(int semester)
    {
        bool isEven = semester % 2 == 0;
        if (isEven)
        {
            dvNextSemRegistration.Visible = true;
            string notice = semester.ToString() + @" सेमेस्टर के पाठ्यक्रमों के लिए पंजीयन प्रारम्भ  है। पंजीकरण करने के लिए यहां क्लिक करें और ड्रॉपडाउन सूची से विषय चुनें। छात्रों को सलाह दी जाती है कि वे किसी भी विषय का चयन करने से पहले  उसके  पाठ्यक्रम को ध्यानपूर्वक अध्ययन  कर लेवें । यह लिंक " + lblFeesDueDate.Text + " तक सक्रिय रहेगा, अंतिम तिथि के बाद कोई परिवर्तन नहीं किया जा सकेगा।";
            lblNextSemRegistrationNotice.Text = notice;
            BindSubjects(Convert.ToInt32(lblCourseId.Text), Convert.ToInt32(lblSemester.Text), lblGroup.Text, lblCombination.Text);
            CheckIfAlreadySubmitted(Convert.ToInt32(lbl_id.Text), Convert.ToInt32(lblSemester.Text));
        }
    }

    private void CheckIfAlreadySubmitted(int registrationId, int sem)
    {
        bool isWithinDueDate = IsWithinDueDate();

        DataTable dtSubjects = admissionHelper.GetSubjectListByRegistrationIdAndSemester(registrationId, sem);
        if (dtSubjects.Rows.Count > 0)
        {
            // ----------------------------
            // SUBJECTS ALREADY SUBMITTED
            // ----------------------------
            grid_subjects.DataSource = dtSubjects;
            grid_subjects.DataBind();
            dvSubjectNotSelected.Visible = false;
            dvSubjectSelected.Visible = true;

            //Set dropdown selected values
            SetDropdownSelectedValues(dtSubjects);

            btnEdit.Visible = isWithinDueDate && lblNextSemesterRegistrationStatus.Text != "Approved";

        }
        else
        {
            // ----------------------------
            // SUBJECTS NOT SUBMITTED
            // ----------------------------
            grid_subjects.DataSource = null;
            grid_subjects.DataBind();

            btnEdit.Visible = false;

            if (isWithinDueDate)
            {
                dvSubjectNotSelected.Visible = true;
                dvSubjectSelected.Visible = false;
            }
            else
            {
                // ❌ Due date expired → nothing visible
                dvSubjectNotSelected.Visible = false;
                dvSubjectSelected.Visible = false;
            }
        }
    }

    private bool IsWithinDueDate()
    {
        DateTime dueDate;

        if (!DateTime.TryParseExact(
                lblFeesDueDate.Text,
                "dd-MM-yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out dueDate))
        {
            return false; // invalid date format
        }

        // Allowed till end of due date
        return DateTime.Today.Date <= dueDate.Date;
    }

    private void SetDropdownSelectedValues(DataTable dtSubjects)
    {
        // TYPE_ID → Dropdown mapping
        var dropdownMap = new Dictionary<int, DropDownList>
    {
        { 1, ddl_gec },
        { 2, ddl_dse_i },
        { 3, ddl_dse_ii },
        { 4, ddl_sec },
        { 5, ddl_aec },
        { 6, ddl_vac },
        { 8, ddl_vac },
        { 9, ddl_vac },
    };

        foreach (DataRow row in dtSubjects.Rows)
        {
            int typeId = Convert.ToInt32(row["TYPE_ID"]);
            int subjectId = Convert.ToInt32(row["SUBJECT_ID"]);

            if (dropdownMap.ContainsKey(typeId))
            {
                DropDownList ddl = dropdownMap[typeId];

                if (ddl.Items.FindByValue(subjectId.ToString()) != null)
                {
                    ddl.SelectedValue = subjectId.ToString();
                }
            }
        }
    }


    private void BindSubjects(int courseId, int semester, string combinationGroup, string combination)
    {
        bool useDiscipline =
            semester == 8 &&
            (courseId == 19 || courseId == 20);

        if (useDiscipline)
        {
            int disciplineId = Convert.ToInt32(lblDisciplineId.Text);
            BindSubjectsByDiscipline(courseId, semester, combinationGroup, disciplineId);
        }
        else
        {
            BindAllSubjectDropdowns(courseId, semester, combinationGroup, combination);
        }
    }

    private void BindAllSubjectDropdowns( int courseId, int semester, string combinationGroup, string combination)
    {
        var typeMap = GetTypeMap();

        var withoutCombination = new[] { 1, 5, 6 };
        var withCombination = new[] { 2, 3, 4, 8, 9 };

        var dtWithoutCombination =
            admissionHelper.GetSubjectsByCourseAndPart(courseId, semester, combinationGroup);

        var dtWithCombination =
            admissionHelper.GetSubjectsByCourseAndPart(courseId, semester, combinationGroup, combination);

        var typeData = new Dictionary<int, DataTable>();

        AddTypeData(dtWithoutCombination, withoutCombination, typeData);
        AddTypeData(dtWithCombination, withCombination, typeData);

        BindGridType7(dtWithCombination);
        BindDropdowns(typeMap, typeData);
    }

    private void BindSubjectsByDiscipline( int courseId, int semester, string combinationGroup,  int disciplineId)
    {
        var dt =
            admissionHelper.GetSubjectsByCourseAndPartByDiscipline(
                courseId, semester, combinationGroup, disciplineId);

        if (dt == null || dt.Rows.Count == 0)
        {
            ClearAllDropdownsAndGrid();
            return;
        }

        BindDropdownsFromSingleTable(dt);
        BindGridType7(dt);
    }

    private void ClearAllDropdownsAndGrid()
    {
        var dropdowns = new[]
        {
        ddl_gec,
        ddl_dse_i,
        ddl_dse_ii,
        ddl_sec,
        ddl_aec,
        ddl_vac,
        ddl_dse_iii,
        ddl_dse_iv
    };

        var divs = new[]
        {
        dv_GEC,
        dv_DSE_I,
        dv_DSE_II,
        db_SEC,
        dv_AEC,
        dv_VAC,
        dv_DSE_III,
        dv_DSE_IV
    };

        // Clear dropdowns and hide divs
        for (int i = 0; i < dropdowns.Length; i++)
        {
            dropdowns[i].Items.Clear();
            divs[i].Visible = false;
        }

        // Clear grid
        gv_subjects.DataSource = null;
        gv_subjects.DataBind();
    }
     
    private void BindDropdownsFromSingleTable(DataTable dt)
    {
        var typeMap = new Dictionary<int, SubjectControlMap>
    {
        { 1, new SubjectControlMap { Dropdown = ddl_gec, Div = dv_GEC } },
        { 2, new SubjectControlMap { Dropdown = ddl_dse_i, Div = dv_DSE_I } },
        { 3, new SubjectControlMap { Dropdown = ddl_dse_ii, Div = dv_DSE_II } },
        { 4, new SubjectControlMap { Dropdown = ddl_sec, Div = db_SEC } },
        { 5, new SubjectControlMap { Dropdown = ddl_aec, Div = dv_AEC } },
        { 6, new SubjectControlMap { Dropdown = ddl_vac, Div = dv_VAC } },
        { 8, new SubjectControlMap { Dropdown = ddl_dse_iii, Div = dv_DSE_III } },
        { 9, new SubjectControlMap { Dropdown = ddl_dse_iv, Div = dv_DSE_IV } }
    };

        foreach (var kvp in typeMap)
        {
            var dropdown = kvp.Value.Dropdown;
            var div = kvp.Value.Div;

            var rows = dt.AsEnumerable()
                .Where(r => Convert.ToInt32(r["TYPE_ID"]) == kvp.Key);

            if (rows.Any())
            {
                dropdown.DataSource = rows.CopyToDataTable();
                dropdown.DataValueField = "SUBJECT_ID";
                dropdown.DataTextField = "SUBJECT_NAME";
                dropdown.DataBind();

                // ✅ Add "Select" only when more than one option exists
                if (dropdown.Items.Count > 1)
                {
                    dropdown.Items.Insert(0, new ListItem("Select", "0"));
                }

                div.Visible = true;
            }
            else
            {
                dropdown.Items.Clear();
                div.Visible = false;
            }
        }
    }
     
    private void BindGridType7(DataTable dt)
    {
        if (dt == null || dt.Rows.Count == 0)
        {
            gv_subjects.DataSource = null;
            gv_subjects.DataBind();
            return;
        }

        var rows = dt.AsEnumerable()
                     .Where(r => r["TYPE_ID"] != DBNull.Value
                              && Convert.ToInt32(r["TYPE_ID"]) == 7);

        if (rows.Any())
        {
            gv_subjects.DataSource = rows.CopyToDataTable();
        }
        else
        {
            gv_subjects.DataSource = null;
        }

        gv_subjects.DataBind();
    }

    private void BindDropdowns( Dictionary<int, SubjectControlMap> typeMap, Dictionary<int, DataTable> typeData)
    {
        foreach (var kvp in typeMap)
        {
            var dropdown = kvp.Value.Dropdown;
            var div = kvp.Value.Div;

            if (typeData.ContainsKey(kvp.Key))
            {
                dropdown.DataSource = typeData[kvp.Key];
                dropdown.DataValueField = "SUBJECT_ID";
                dropdown.DataTextField = "SUBJECT_NAME";
                dropdown.DataBind();
                 
                if (dropdown.Items.Count > 1)
                {
                    dropdown.Items.Insert(0, new ListItem("Select", "0"));
                }
                div.Visible = true;
            }
            else
            {
                dropdown.Items.Clear();
                div.Visible = false;
            }
        }
    }
     
    private void AddTypeData( DataTable source, int[] typeIds, Dictionary<int, DataTable> target)
    {
        if (source == null) return;

        foreach (int typeId in typeIds)
        {
            var rows = source.AsEnumerable()
                .Where(r => Convert.ToInt32(r["TYPE_ID"]) == typeId);

            if (rows.Any())
                target[typeId] = rows.CopyToDataTable();
        }
    }
     
    private Dictionary<int, SubjectControlMap> GetTypeMap()
    {
        return new Dictionary<int, SubjectControlMap>
    {
        { 1, new SubjectControlMap { Dropdown = ddl_gec, Div = dv_GEC } },
        { 2, new SubjectControlMap { Dropdown = ddl_dse_i, Div = dv_DSE_I } },
        { 3, new SubjectControlMap { Dropdown = ddl_dse_ii, Div = dv_DSE_II } },
        { 4, new SubjectControlMap { Dropdown = ddl_sec, Div = db_SEC } },
        { 5, new SubjectControlMap { Dropdown = ddl_aec, Div = dv_AEC } },
        { 6, new SubjectControlMap { Dropdown = ddl_vac, Div = dv_VAC } },
        { 8, new SubjectControlMap { Dropdown = ddl_dse_iii, Div = dv_DSE_III } },
        { 9, new SubjectControlMap { Dropdown = ddl_dse_iv, Div = dv_DSE_IV } }
    };
    }
     
    private class SubjectControlMap
    {
        public DropDownList Dropdown { get; set; }
        public HtmlGenericControl Div { get; set; }
    }

    private bool ValidatePage()
    { 

        if (dv_AEC.Visible && ddl_aec.SelectedValue == "0")
            return SetError("Please select AEC subject");

        if (dv_VAC.Visible && ddl_vac.SelectedValue == "0")
            return SetError("Please select VAC subject");

        if (db_SEC.Visible && ddl_sec.SelectedValue == "0")
            return SetError("Please select SEC subject");

        /* ================= VISIBILITY FLAGS ================= */

        bool isDseIVisible = dv_DSE_I.Visible;
        bool isDseIIVisible = dv_DSE_II.Visible;
        bool isDseIIIVisible = dv_DSE_III.Visible;
        bool isDseIVVisible = dv_DSE_IV.Visible;
        bool isGecVisible = dv_GEC.Visible;

        /* ================= VISIBILITY-AWARE SELECTION FLAGS ================= */

        bool dseISelected = isDseIVisible && ddl_dse_i.SelectedValue != "0";
        bool dseIISelected = isDseIIVisible && ddl_dse_ii.SelectedValue != "0";
        bool dseIIISelected = isDseIIIVisible && ddl_dse_iii.SelectedValue != "0";
        bool dseIVSelected = isDseIVVisible && ddl_dse_iv.SelectedValue != "0";
        bool gecSelected = isGecVisible && ddl_gec.SelectedValue != "0";

        /* ================= CONTEXT FLAGS ================= */

        bool isCourse21Sem6 = lblCourseId.Text == "21" && lblSemester.Text == "6";
        bool isCourse21Sem8 = lblCourseId.Text == "21" && lblSemester.Text == "8";
        bool isSem8OtherCourse = lblCourseId.Text != "21" && lblSemester.Text == "8";

        /* ================= SEMESTER 8 RULES (TOP PRIORITY) ================= */

        // Rule A: Course 21 + Semester 8 → ALL compulsory
        if (isCourse21Sem8)
        {
            if (!dseISelected)
                return SetError("Please select DSE-I subject");

            if (!dseIISelected)
                return SetError("Please select DSE-II subject");

            if (!dseIIISelected)
                return SetError("Please select DSE-III subject");

            if (!gecSelected)
                return SetError("Please select GEC subject");

            return true;
        }

        // Rule B: Semester 8 + Other Courses
        if (isSem8OtherCourse)
        {
            if (!dseISelected)
                return SetError("Please select DSE-I subject");

            if (!dseIISelected)
                return SetError("Please select DSE-II subject");

            if (!dseIIISelected)
                return SetError("Please select DSE-III subject");

            if (!dseIVSelected && !gecSelected)
                return SetError("Please select either DSE-IV or GEC");

            if (dseIVSelected && gecSelected)
                return SetError("You can select either DSE-IV or GEC, not both");

            return true;
        }

        /* ================= EXISTING GENERIC RULES ================= */

        // Case 1: DSE-I + DSE-II + GEC visible
        if (isDseIVisible && isDseIIVisible && isGecVisible)
        {
            if (!dseISelected)
                return SetError("Please select DSE-I subject");

            if (!dseIISelected && !gecSelected)
                return SetError("Please select either GEC subject or DSE-II subject");

            if (dseIISelected && gecSelected)
                return SetError("You can select either GEC subject or DSE-II subject, not both");
        }
        // Case 2: Only DSE-I + GEC visible
        else if (isDseIVisible && isGecVisible)
        {
            if (!dseISelected && !gecSelected)
                return SetError("Please select either GEC subject or DSE-I subject");

            if (dseISelected && gecSelected && !isCourse21Sem6)
                return SetError("You can select either GEC subject or DSE-I subject, not both");
        }
        // Case 3: Only DSE-I visible
        else if (isDseIVisible && !dseISelected)
        {
            return SetError("Please select DSE-I subject");
        }

        return true;
    }

    private bool SetError(string message)
    {
        lbl_error.Text = message;
        return false;
    }
     
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (ValidatePage())
        {
            int insertedCount = 0;
            int regSemId = Convert.ToInt32(lblRegSemId.Text);

            using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // ---------------------------------
                    // 1️⃣ DELETE existing subjects
                    // ---------------------------------
                    SqlCommand cmdDelete = new SqlCommand(
                        @"DELETE FROM ADMISSION_SEMESTER_SUBJECT
                  WHERE REGISTRATION_SEMESTER_ID = @REGISTRATION_SEMESTER_ID",
                        conn, transaction);

                    cmdDelete.Parameters.Add("@REGISTRATION_SEMESTER_ID", SqlDbType.Int)
                             .Value = regSemId;

                    cmdDelete.ExecuteNonQuery();

                    // ---------------------------------
                    // 2️⃣ INSERT subjects
                    // ---------------------------------
                    SqlCommand cmdSubjects = new SqlCommand(
                        @"INSERT INTO ADMISSION_SEMESTER_SUBJECT
                  (REGISTRATION_SEMESTER_ID, SUBJECT_ID, TYPE_ID)
                  VALUES (@REGISTRATION_SEMESTER_ID, @SUBJECT_ID, @TYPE_ID)",
                        conn, transaction);

                    cmdSubjects.Parameters.Add("@REGISTRATION_SEMESTER_ID", SqlDbType.Int)
                                          .Value = regSemId;
                    cmdSubjects.Parameters.Add("@SUBJECT_ID", SqlDbType.Int);
                    cmdSubjects.Parameters.Add("@TYPE_ID", SqlDbType.Int);

                    // Grid subjects (TYPE_ID = 7)
                    foreach (GridViewRow row in gv_subjects.Rows)
                    {
                        if (row.RowType != DataControlRowType.DataRow)
                            continue;

                        int subjectId = Convert.ToInt32(
                            gv_subjects.DataKeys[row.RowIndex].Value);

                        cmdSubjects.Parameters["@SUBJECT_ID"].Value = subjectId;
                        cmdSubjects.Parameters["@TYPE_ID"].Value = 7;

                        insertedCount += cmdSubjects.ExecuteNonQuery();
                    }

                    // Dropdown subjects
                    var subjectDropdowns = new List<Tuple<DropDownList, Control, int>>
            {
                new Tuple<DropDownList, Control, int>(ddl_gec, dv_GEC, 1),
                new Tuple<DropDownList, Control, int>(ddl_dse_i, dv_DSE_I, 2),
                new Tuple<DropDownList, Control, int>(ddl_dse_ii, dv_DSE_II, 3),
                new Tuple<DropDownList, Control, int>(ddl_sec, db_SEC, 4),
                new Tuple<DropDownList, Control, int>(ddl_aec, dv_AEC, 5),
                new Tuple<DropDownList, Control, int>(ddl_vac, dv_VAC, 6),
                new Tuple<DropDownList, Control, int>(ddl_dse_iii, dv_DSE_III, 8),
                new Tuple<DropDownList, Control, int>(ddl_dse_iv, dv_DSE_IV, 9)
            };

                    foreach (var item in subjectDropdowns)
                    {
                        DropDownList ddl = item.Item1;
                        Control div = item.Item2;
                        int typeId = item.Item3;

                        if (div.Visible && ddl.SelectedValue != "0")
                        {
                            cmdSubjects.Parameters["@SUBJECT_ID"].Value =
                                Convert.ToInt32(ddl.SelectedValue);
                            cmdSubjects.Parameters["@TYPE_ID"].Value = typeId;

                            insertedCount += cmdSubjects.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();

                    ScriptManager.RegisterClientScriptBlock(
                        this, this.GetType(), "",
                        "alert('Subjects saved successfully. Total inserted: " + insertedCount + "');",
                        true
                    );
                    CheckForSubjectRegistration(Convert.ToInt32(lblSemester.Text));
                    CheckNextSemesterRegistrationStatus();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    // log ex
                    throw;
                }
            }
        }
    }
     
    protected void btnEdit_Click(object sender, EventArgs e)
    {
        dvSubjectSelected.Visible = false;
        dvSubjectNotSelected.Visible = true;
    }


}
