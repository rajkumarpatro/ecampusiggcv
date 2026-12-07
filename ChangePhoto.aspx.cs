using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;

public partial class ChangePhoto : System.Web.UI.Page
{
    public string StudentType
    {
        get { return ViewState["StudentType"] != null ? ViewState["StudentType"].ToString() : ""; }
        set { ViewState["StudentType"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["student"] == null)
            {
                Response.Redirect("StudentLogin.aspx");
                return;
            }

            DataTable dtStudent = Session["student"] as DataTable;
            if (dtStudent == null || dtStudent.Rows.Count == 0)
            {
                Response.Redirect("StudentLogin.aspx");
                return;
            }

            DataRow row = dtStudent.Rows[0];

            if (dtStudent.Columns.Contains("REGISTRATION_ID") && row["REGISTRATION_ID"] != DBNull.Value)
                lbl_id.Text = row["REGISTRATION_ID"].ToString();

            if (dtStudent.Columns.Contains("SEMESTER") && row["SEMESTER"] != DBNull.Value)
                hf_semester.Text = row["SEMESTER"].ToString();

            if (dtStudent.Columns.Contains("COURSE_ID") && row["COURSE_ID"] != DBNull.Value)
                lblCourseId.Text = row["COURSE_ID"].ToString();

            if (Request.QueryString["StudentType"] != null)
            {
                StudentType = Request.QueryString["StudentType"].ToString();
            }
            else if (dtStudent.Columns.Contains("STUDENT_TYPE") && row["STUDENT_TYPE"] != DBNull.Value)
            {
                StudentType = row["STUDENT_TYPE"].ToString();
            }
            else if (dtStudent.Columns.Contains("REGISTRATION_TYPE") && row["REGISTRATION_TYPE"] != DBNull.Value)
            {
                StudentType = row["REGISTRATION_TYPE"].ToString();
            }
            else if (Session["StudentType"] != null)
            {
                StudentType = Session["StudentType"].ToString();
            }

            if (dtStudent.Columns.Contains("PHOTOPATH") && row["PHOTOPATH"] != DBNull.Value)
                lblPhotoPath.Text = row["PHOTOPATH"].ToString();

            int regId = 0;
            if (string.IsNullOrWhiteSpace(lbl_id.Text) || !int.TryParse(lbl_id.Text, out regId))
            {
                Response.Redirect("StudentLogin.aspx");
                return;
            }

            if (!CheckPersonalDetailsCompleted(regId, hf_semester.Text, StudentType))
            {
                string script = @"
                    Swal.fire({
                        icon: 'warning',
                        title: 'Incomplete Details',
                        text: 'You have not completed your Personal Details. Complete that first then upload photo.',
                        confirmButtonText: 'Go to Personal Details',
                        allowOutsideClick: false
                    }).then((result) => {
                        if (result.isConfirmed) {
                            window.location.href = 'personaldetails.aspx';
                        }
                    });";

                ScriptManager.RegisterStartupScript(this, this.GetType(), "swalRedirect", script, true);
                return;
            }

            CheckExist(lblPhotoPath.Text);
        }
    }

    private bool CheckPersonalDetailsCompleted(int registrationId, string semester, string studentType)
    {
        bool isPrivate = IsPrivateStudent(studentType);
        string targetTable = isPrivate ? "PVT_ADMISSION" : "ADMISSION";

        string query = string.Format("SELECT E_MAIL FROM dbo.[{0}] WHERE REGISTRATION_ID = @RegistrationId", targetTable);

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@RegistrationId", registrationId);
            conn.Open();
            object result = cmd.ExecuteScalar();

            if (result != null && result != DBNull.Value && !string.IsNullOrWhiteSpace(result.ToString()))
            {
                return true;
            }

            string alternateTable = isPrivate ? "ADMISSION" : "PVT_ADMISSION";
            string altQuery = string.Format("SELECT E_MAIL FROM dbo.[{0}] WHERE REGISTRATION_ID = @RegistrationId", alternateTable);
            cmd.CommandText = altQuery;
            object altResult = cmd.ExecuteScalar();

            return altResult != null && altResult != DBNull.Value && !string.IsNullOrWhiteSpace(altResult.ToString());
        }
    }

    private bool IsPrivateStudent(string regType)
    {
        if (string.IsNullOrWhiteSpace(regType)) return false;
        string cleanType = regType.Trim().ToUpper();
        return cleanType == "PVT" || cleanType == "PRIVATE";
    }

    protected void CheckExist(string photoPath)
    {
        if (!string.IsNullOrWhiteSpace(photoPath))
        {
            btn_next.Visible = true;
            fileuploadphoto.Visible = false;
            img_photo.ImageUrl = checkPhoto(photoPath);
            btn_submitphoto.Visible = false;
            img_photo.Visible = true;
            btn_changephoto.Visible = true;
        }
        else
        {
            btn_next.Visible = false;
            fileuploadphoto.Visible = true;
            img_photo.Visible = false;
            btn_submitphoto.Visible = true;
            btn_changephoto.Visible = false;
        }
    }

    protected int ValidatePhotoSubmit()
    {
        if (!fileuploadphoto.HasFile)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('First Choose Passport Photo then Click on Upload Photo');", true);
            return 0;
        }
        return 1;
    }

    private string checkPhoto(string basePhotoPath)
    {
        if (string.IsNullOrWhiteSpace(basePhotoPath))
        {
            return "images/no-img-avatar.png";
        }

        string cleanPath = basePhotoPath.TrimStart('~', '/');
        string physicalPath = Server.MapPath("~/" + cleanPath);

        if (File.Exists(physicalPath))
        {
            return ResolveUrl("~/" + cleanPath) + "?v=" + DateTime.Now.Ticks;
        }

        return "https://ecampus.iggcv.com/" + cleanPath;
    }

    protected void btn_submitphoto_Click(object sender, EventArgs e)
    {
        if (ValidatePhotoSubmit() == 0) return;

        try
        {
            int registrationId = 0;
            if (!int.TryParse(lbl_id.Text.Trim(), out registrationId))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Invalid Registration ID.');", true);
                return;
            }

            string picext = Path.GetExtension(fileuploadphoto.PostedFile.FileName).ToLower();
            int filesize = fileuploadphoto.PostedFile.ContentLength;

            if ((filesize / 1024.0) > 50)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "sqlErrorSize", "alert('File size exceeds 50KB');", true);
                return;
            }

            if (picext != ".jpg" && picext != ".jpeg" && picext != ".png")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "sqlErrorFormat", "alert('Only JPG, JPEG, and PNG formats are allowed.');", true);
                return;
            }

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                con.Open();

                bool isPrivate = IsPrivateStudent(StudentType);
                string targetTable = isPrivate ? "PVT_ADMISSION" : "ADMISSION";

                SqlCommand checkCmd = new SqlCommand(string.Format("SELECT COUNT(1) FROM dbo.[{0}] WHERE REGISTRATION_ID = @REG_ID", targetTable), con);
                checkCmd.Parameters.AddWithValue("@REG_ID", registrationId);
                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count == 0)
                {
                    string altTable = isPrivate ? "ADMISSION" : "PVT_ADMISSION";
                    checkCmd.CommandText = string.Format("SELECT COUNT(1) FROM dbo.[{0}] WHERE REGISTRATION_ID = @REG_ID", altTable);
                    int altCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (altCount == 0)
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Registration ID not found in database.');", true);
                        return;
                    }

                    isPrivate = !isPrivate;
                    targetTable = altTable;
                }

                string folderName = "Admission";
                string prefix = isPrivate ? "PVT" : "P";

                string folderPath = Server.MapPath("~/" + folderName + "/");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string[] extensionsToCheck = { ".jpg", ".jpeg", ".png" };
                foreach (string ext in extensionsToCheck)
                {
                    string oldFilePath = Path.Combine(folderPath, prefix + registrationId + ext);
                    if (File.Exists(oldFilePath))
                    {
                        File.Delete(oldFilePath);
                    }
                }

                string fileName = prefix + registrationId + picext;
                string fullPhysicalPath = Path.Combine(folderPath, fileName);
                string dbSavePath = folderName + "/" + fileName;

                fileuploadphoto.PostedFile.SaveAs(fullPhysicalPath);

                string query = string.Format("UPDATE dbo.[{0}] SET [PHOTOPATH] = @PHOTOPATH WHERE [REGISTRATION_ID] = @REGISTRATION_ID", targetTable);

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PHOTOPATH", dbSavePath);
                    cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);
                    cmd.ExecuteNonQuery();
                }

                lblPhotoPath.Text = dbSavePath;
                DataTable dtStudent = Session["student"] as DataTable;
                if (dtStudent != null && dtStudent.Rows.Count > 0)
                {
                    dtStudent.Rows[0]["PHOTOPATH"] = dbSavePath;
                    dtStudent.AcceptChanges();
                }

                CheckExist(dbSavePath);

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Photo Uploaded Successfully');", true);
            }
        }
        catch (Exception ex)
        {
            string errorMsg = ex.Message.Replace("'", "\\'").Replace("\r\n", " ").Replace("\n", " ");
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Error on Uploading Photo : " + errorMsg + "');", true);
        }
    }

    protected void btn_next_Click(object sender, EventArgs e)
    {
        Response.Redirect("PreviewApplication.aspx");
    }

    protected void btn_changephoto_Click(object sender, EventArgs e)
    {
        fileuploadphoto.Visible = true;
        img_photo.Visible = false;
        btn_submitphoto.Visible = true;
        btn_changephoto.Visible = false;
    }
}