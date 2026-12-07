using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI;

public partial class admissionphoto : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["rid"] != null)
            {
                string rid = uiHelper.Decrypt(Request.QueryString["rid"]);
                CheckExist(rid);
            }
            else
            {
                Response.Redirect("index.aspx");
            }
        }
    }
    protected void CheckExist(string rid)
    {
        try
        {
            sp = new SqlParameter[1];
            sp[0] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
            sp[0].Value = Convert.ToInt32(rid);

            string str_query = "select REGISTRATION_ID,PHOTOPATH,SIGNPATH,TENTH_PATH,TWELFTH_PATH,MIGRATION_PATH,GAP_PATH from ADMISSION where REGISTRATION_ID=@REGISTRATION_ID";

            DataTable dt_exist = new DataTable();

            using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
            {
                using (SqlCommand cmd = new SqlCommand(str_query, con))
                {
                    cmd.CommandType = CommandType.Text;

                    if (sp != null)
                    {
                        cmd.Parameters.AddRange(sp);
                    }

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt_exist);
                    }
                }
            }

            if (dt_exist.Rows.Count > 0)
            {
                if (dt_exist.Rows[0]["PHOTOPATH"].ToString() != "")
                {
                    btn_next.Visible = true;
                }
                else
                {
                    btn_next.Visible = false;
                }

                if (dt_exist.Rows[0]["PHOTOPATH"].ToString() != "")
                {
                    fileuploadphoto.Visible = false;
                    img_photo.ImageUrl = dt_exist.Rows[0]["PHOTOPATH"].ToString();
                    btn_submitphoto.Visible = false;
                    img_photo.Visible = true;
                    btn_changephoto.Visible = true;
                }
                else
                {
                    fileuploadphoto.Visible = true;
                    img_photo.Visible = false;
                    btn_submitphoto.Visible = true;
                    btn_changephoto.Visible = false;
                }
            }
            else
            {
                Response.Redirect("admissionindex.aspx");
            }
        }
        catch (Exception ee)
        {
            Response.Redirect("admissionindex.aspx");
        }
    }

    protected int ValidatePhotoSubmit()
    {
        if (!fileuploadphoto.HasFile)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('First Choose Passport Photo then Click on Upload Photo')", true);
            return (0);
        }
        else
        {
            return (1);
        }
    }

    //protected void btn_submitphoto_Click(object sender, EventArgs e)
    //{
    //    if (ValidatePhotoSubmit() == 1)
    //    {
    //        try
    //        {
    //            string rid = uiHelper.Decrypt(Request.QueryString["rid"]);

    //            string picname = System.IO.Path.GetFileName(fileuploadphoto.PostedFile.FileName);
    //            string picext = System.IO.Path.GetExtension(fileuploadphoto.PostedFile.FileName).ToLower();
    //            int filesize = fileuploadphoto.PostedFile.ContentLength;

    //            if ((filesize / 1024) > 50)
    //            {
    //                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('File size exceeds 50KB')", true);
    //            }
    //            else
    //            {
    //                string saveLocation = "Admission/P" + rid + picext;
    //                fileuploadphoto.PostedFile.SaveAs(MapPath(saveLocation));

    //                string str_photo = "UPDATE [dbo].[ADMISSION] SET [PHOTOPATH] = @PHOTOPATH WHERE [REGISTRATION_ID] = @REGISTRATION_ID";

    //                sp = new SqlParameter[2];
    //                sp[0] = new SqlParameter("@PHOTOPATH", SqlDbType.VarChar, 50);
    //                sp[0].Value = Server.HtmlEncode(saveLocation);

    //                sp[1] = new SqlParameter("@REGISTRATION_ID", SqlDbType.Int);
    //                sp[1].Value = Convert.ToInt32(rid);

    //                using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
    //                using (SqlCommand cmd = new SqlCommand(str_photo, con))
    //                {
    //                    cmd.CommandType = CommandType.Text;

    //                    if (sp != null)
    //                        cmd.Parameters.AddRange(sp);

    //                    con.Open();
    //                    int rows = cmd.ExecuteNonQuery();
    //                }
    //                CheckExist(rid);
    //            }
    //        }
    //        catch (Exception ee)
    //        {
    //            Console.Write("Error on Uploading Photo " + ee.Message + "");
    //            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('Error on Uploading Photo " + ee.Message + "')", true);
    //        }
    //    }
    //}

    protected void btn_submitphoto_Click(object sender, EventArgs e)
    {
        try
        {
            string rid = uiHelper.Decrypt(Request.QueryString["rid"]);
            if (string.IsNullOrEmpty(rid)) return;

            // 1. Check if a file was actually selected
            if (fileuploadphoto.HasFile && fileuploadphoto.PostedFile != null)
            {
                // 2. Check Size (using 50KB limit)
                if ((fileuploadphoto.PostedFile.ContentLength / 1024) <= 50)
                {
                    string ext = System.IO.Path.GetExtension(fileuploadphoto.FileName).ToLower();
                    string path = "Admission/P" + rid + ext;

                    // Ensure directory exists
                    string physicalPath = MapPath("~/" + path);
                    string folder = System.IO.Path.GetDirectoryName(physicalPath);
                    if (!System.IO.Directory.Exists(folder)) System.IO.Directory.CreateDirectory(folder);

                    fileuploadphoto.SaveAs(physicalPath);

                    // 3. Database Update
                    StringBuilder queryBuilder = new StringBuilder();
                    queryBuilder.Append("UPDATE [dbo].[ADMISSION] SET [PHOTOPATH] = @P1 ");
                    queryBuilder.Append("WHERE [REGISTRATION_ID] = @RID");

                    using (SqlConnection con = new SqlConnection(Connection.My_Connection()))
                    using (SqlCommand cmd = new SqlCommand(queryBuilder.ToString(), con))
                    {
                        cmd.Parameters.AddWithValue("@P1", path);
                        cmd.Parameters.AddWithValue("@RID", Convert.ToInt32(rid));

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }

                    CheckExist(rid);
                    ScriptManager.RegisterClientScriptBlock(this, GetType(), "s", "alert('Photo uploaded successfully!');", true);
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, GetType(), "a1", "alert('Photo size must be 50KB or less');", true);
                }
            }
            else
            {
                // This prevents the NullReferenceException you saw
                ScriptManager.RegisterClientScriptBlock(this, GetType(), "w", "alert('Please select a file first!');", true);
            }
        }
        catch (Exception ex)
        {
            string cleanError = ex.Message.Replace("'", "");
            ScriptManager.RegisterClientScriptBlock(this, GetType(), "e", "alert('Error: " + cleanError + "');", true);
        }
    }

    protected void btn_next_Click(object sender, EventArgs e)
    {
        Response.Redirect("admissionform_print.aspx?rid=" + (uiHelper.encrypt(uiHelper.Decrypt(Request.QueryString["rid"]))));
    }

    protected void btn_changephoto_Click(object sender, EventArgs e)
    {
        fileuploadphoto.Visible = true;
        img_photo.Visible = false;
        btn_submitphoto.Visible = true;
        btn_changephoto.Visible = false;
    }

}