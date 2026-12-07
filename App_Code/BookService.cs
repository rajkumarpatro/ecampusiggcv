using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;

/// <summary>
/// Summary description for BookService
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
[System.ComponentModel.ToolboxItem(false)]
[System.Web.Script.Services.ScriptService]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
// [System.Web.Script.Services.ScriptService]
public class BookService : System.Web.Services.WebService
{

    public BookService()
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public void GetBooks(string str_condition)
    {

        var cs = ConfigurationManager.AppSettings["connect"];
        var books = new List<Bookmaster>();
        using (var con = new SqlConnection(cs))
        {
            var cmd = new SqlCommand("BOOKS", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@CONDITION", SqlDbType.NVarChar, -1).Value =str_condition;
            con.Open();
            var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                var book = new Bookmaster
                {
                    BOOKID = Convert.ToInt32(dr["BOOKID"].ToString()),
                    CATEGORY_ID = Convert.ToInt32(dr["CATEGORY_ID"].ToString()),
                    ACCESSION_NUMBER = Convert.ToInt32(dr["ACCESSION_NUMBER"].ToString()),
                    ASSCODE = dr["ASSCODE"].ToString(),
                    TITLE = dr["TITLE"].ToString(),
                    SUBJECT_ID =Convert.ToInt32(dr["SUBJECT_ID"].ToString()),
                    LANGUAGE = dr["LANGUAGE"].ToString(),
                    AUTHOR = dr["AUTHOR"].ToString(),
                    PUBLISHER = dr["PUBLISHER"].ToString(),
                    EDITION = dr["EDITION"].ToString(),
                    YEAR = dr["YEAR"].ToString(),
                    PAGES = dr["PAGES"].ToString(),
                    PRIZE =Convert.ToDecimal(dr["PRIZE"].ToString()),
                    VOLUME = dr["VOLUME"].ToString(),
                    CD = dr["CD"].ToString(),
                    ISBN = dr["ISBN"].ToString(),
                    RACK_NUMBER = dr["RACK_NUMBER"].ToString(),
                    CLASS_NO = dr["CLASS_NO"].ToString(),
                    BOOK_NO = dr["BOOK_NO"].ToString(),
                    REMARKS = dr["REMARKS"].ToString(),
                    BOOK_STATUS = dr["BOOK_STATUS"].ToString(),
                    IS_LOST = Convert.ToInt32(dr["IS_LOST"].ToString()),
                    WRITE_UP = Convert.ToInt32(dr["WRITE_UP"].ToString()),
                    BOOK_INTYPE = dr["BOOK_INTYPE"].ToString(),
                    SEEN= Convert.ToInt32(dr["SEEN"].ToString()),
                    PG = Convert.ToInt32(dr["PG"].ToString()),
                    SUBJECT_NAME = dr["SUBJECT_NAME"].ToString(),
                };
                books.Add(book);
            }
        }
        var js = new JavaScriptSerializer();
        js.MaxJsonLength = Int32.MaxValue;
        Context.Response.Write(js.Serialize(books));
        //return js.Serialize(books);
    }

}

