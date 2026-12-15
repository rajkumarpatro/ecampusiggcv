using System;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Net;
using System.Web.UI.WebControls;
using System.Globalization;

/// <summary>
/// Summary description for UIHelper
/// </summary>
public class SemestersubjectsHelper
{
    public SemestersubjectsHelper()
    {
        //
        // TODO: Add constructor logic here
        //


    }

    private string conStr = Connection.My_Connection();



    public void GetSemesterTypeSubjects(DropDownList ddl, int courseId, int semester, int typeId, string selectedSubjects, string combinationGroup)
    {
        var excludedIds = new System.Collections.Generic.List<int>();
        if (!string.IsNullOrWhiteSpace(selectedSubjects))
        {
            foreach (string token in selectedSubjects.Split(','))
            {
                int parsedId;
                if (int.TryParse(token.Trim(), out parsedId) && parsedId > 0 && !excludedIds.Contains(parsedId))
                {
                    excludedIds.Add(parsedId);
                }
            }
        }

        string query = @"
        SELECT TS.SUBJECT_ID, TS.SUBJECT_NAME
        FROM ADMISSION_TYPE_SUBJECT STD
        INNER JOIN ADMISSION_SUBJECT TS ON STD.SUBJECT_ID = TS.SUBJECT_ID
        WHERE STD.COURSE_ID = @COURSE_ID
          AND STD.PART = @PART
          AND STD.TYPE_ID = @TYPE_ID
          AND (STD.COMBINATION_GROUP = @COMBINATION_GROUP OR STD.COMBINATION_GROUP = 'COMMON')";

        if (excludedIds.Count > 0)
        {
            var paramNames = new System.Collections.Generic.List<string>();
            for (int i = 0; i < excludedIds.Count; i++)
            {
                paramNames.Add("@EXCL_" + i);
            }
            query += " AND TS.SUBJECT_ID NOT IN (" + string.Join(",", paramNames) + ")";
        }

        query += " ORDER BY TS.SUBJECT_NAME";

        using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, con))
        {
            cmd.Parameters.Add("@COURSE_ID", SqlDbType.Int).Value = courseId;
            cmd.Parameters.Add("@PART", SqlDbType.Int).Value = semester;
            cmd.Parameters.Add("@TYPE_ID", SqlDbType.Int).Value = typeId;
            cmd.Parameters.Add("@COMBINATION_GROUP", SqlDbType.VarChar, 50).Value = combinationGroup ?? "";

            for (int i = 0; i < excludedIds.Count; i++)
            {
                cmd.Parameters.Add("@EXCL_" + i, SqlDbType.Int).Value = excludedIds[i];
            }

            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddl.DataSource = dt;
                ddl.DataTextField = "SUBJECT_NAME";
                ddl.DataValueField = "SUBJECT_ID";
                ddl.DataBind();
            }
        }

        ddl.Items.Insert(0, new ListItem(" Select ", ""));
    }

    //public void GetSelectedSemesterSubjects(DropDownList ddl, int courseId, int semester, int typeId, object existingValue, string combinationGroup)
    //{
    //    string existingSubjectId = "";

    //    if (existingValue != null && existingValue != DBNull.Value)
    //        existingSubjectId = existingValue.ToString().Trim();

    //    string query = @"SELECT DISTINCT TS.SUBJECT_ID, TS.SUBJECT_NAME
    //                    FROM ADMISSION_TYPE_SUBJECT STD
    //                    INNER JOIN ADMISSION_SUBJECT TS ON STD.SUBJECT_ID = TS.SUBJECT_ID
    //                    WHERE STD.COURSE_ID = @COURSE_ID
    //                      AND STD.PART = @PART AND STD.TYPE_ID = @TYPE_ID
    //                      AND (STD.COMBINATION_GROUP = @COMBINATION_GROUP OR STD.COMBINATION_GROUP = 'COMMON')";

    //    if (!string.IsNullOrEmpty(existingSubjectId)) query += " OR TS.SUBJECT_ID = @EXISTING_SUBJECT_ID";

    //    query += " ORDER BY TS.SUBJECT_NAME";

    //    using (SqlConnection connection = new SqlConnection(Connection.My_Connection()))
    //    using (SqlCommand cmd = new SqlCommand(query, connection))
    //    {
    //        cmd.Parameters.AddWithValue("@COURSE_ID", courseId);
    //        cmd.Parameters.AddWithValue("@PART", semester);
    //        cmd.Parameters.AddWithValue("@TYPE_ID", typeId);
    //        cmd.Parameters.AddWithValue("@COMBINATION_GROUP", combinationGroup);

    //        if (!string.IsNullOrEmpty(existingSubjectId)) cmd.Parameters.AddWithValue("@EXISTING_SUBJECT_ID", Convert.ToInt32(existingSubjectId));

    //        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
    //        {
    //            DataTable dt = new DataTable();
    //            da.Fill(dt);

    //            ddl.Items.Clear();
    //            ddl.DataSource = dt;
    //            ddl.DataTextField = "SUBJECT_NAME";
    //            ddl.DataValueField = "SUBJECT_ID";
    //            ddl.DataBind();
    //        }
    //    }

    //    if (!string.IsNullOrEmpty(existingSubjectId))
    //    {
    //        ListItem item = ddl.Items.FindByValue(existingSubjectId);

    //        if (item != null)
    //        {
    //            ddl.ClearSelection();
    //            item.Selected = true;
    //        }
    //    }
    //}

    public void GetSelectedSemesterSubjects(DropDownList ddl, int courseId, int semester, int typeId, object existingValue, string combinationGroup)
    {
        string existingSubjectId = "";
        if (existingValue != null && existingValue != DBNull.Value)
            existingSubjectId = existingValue.ToString().Trim();

        int parsedExistingId = 0;
        bool hasExistingId = int.TryParse(existingSubjectId, out parsedExistingId) && parsedExistingId > 0;

        string query = @"
    SELECT DISTINCT TS.SUBJECT_ID, TS.SUBJECT_NAME
    FROM ADMISSION_TYPE_SUBJECT STD
    INNER JOIN ADMISSION_SUBJECT TS ON STD.SUBJECT_ID = TS.SUBJECT_ID
    WHERE STD.COURSE_ID = @COURSE_ID
      AND STD.PART = @PART
      AND STD.TYPE_ID = @TYPE_ID
      AND (STD.COMBINATION_GROUP = @COMBINATION_GROUP OR STD.COMBINATION_GROUP = 'COMMON')";

        if (hasExistingId)
        {
            query += @"
    UNION
    SELECT TS.SUBJECT_ID, TS.SUBJECT_NAME
    FROM ADMISSION_SUBJECT TS
    WHERE TS.SUBJECT_ID = @EXISTING_SUBJECT_ID";
        }

        query += " ORDER BY SUBJECT_NAME";

        using (SqlConnection connection = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, connection))
        {
            cmd.Parameters.Add("@COURSE_ID", SqlDbType.Int).Value = courseId;
            cmd.Parameters.Add("@PART", SqlDbType.Int).Value = semester;
            cmd.Parameters.Add("@TYPE_ID", SqlDbType.Int).Value = typeId;
            cmd.Parameters.Add("@COMBINATION_GROUP", SqlDbType.VarChar, 50).Value = combinationGroup ?? "";

            if (hasExistingId)
            {
                cmd.Parameters.Add("@EXISTING_SUBJECT_ID", SqlDbType.Int).Value = parsedExistingId;
            }

            DataTable dt = new DataTable();
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }

            ddl.Items.Clear();
            ddl.DataSource = dt;
            ddl.DataTextField = "SUBJECT_NAME";
            ddl.DataValueField = "SUBJECT_ID";
            ddl.DataBind();
        }

        ddl.Items.Insert(0, new ListItem(" Select ", ""));

        if (hasExistingId)
        {
            ListItem item = ddl.Items.FindByValue(parsedExistingId.ToString());
            if (item != null)
            {
                ddl.ClearSelection();
                item.Selected = true;
            }
            else
            {
                ddl.SelectedIndex = 0;
            }
        }
        else
        {
            ddl.SelectedIndex = 0;
        }
    }

    public void BindPart(DropDownList ddlPart, string defaultValue = "1")
    {
        ddlPart.Items.Clear();
        ddlPart.Items.Insert(0, new ListItem("Select", ""));
        ddlPart.Items.Add(new ListItem("1", "1"));
        ddlPart.Items.Add(new ListItem("3", "3"));
        ddlPart.Items.Add(new ListItem("5", "5"));

        if (!string.IsNullOrEmpty(defaultValue) && ddlPart.Items.FindByValue(defaultValue) != null)
        {
            ddlPart.SelectedValue = defaultValue;
        }
    }

}
