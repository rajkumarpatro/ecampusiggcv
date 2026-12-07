using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Bookmaster
/// </summary>
public class Bookmaster
{
    public int BOOKID {get;set;}
	public int CATEGORY_ID {get;set;}
	public int ACCESSION_NUMBER {get;set;}
	public string ASSCODE {get;set;}
	public string TITLE {get;set;}
	public int SUBJECT_ID {get;set;}
	public string LANGUAGE {get;set;}
	public string AUTHOR {get;set;}
	public string PUBLISHER {get;set;}
	public string EDITION {get;set;}
	public string YEAR {get;set;}
	public string PAGES {get;set;}
	public decimal PRIZE {get;set;}
	public string VOLUME {get;set;}
	public string CD {get;set;}
	public string ISBN {get;set;}
	public string RACK_NUMBER {get;set;}
	public string CLASS_NO {get;set;}
	public string BOOK_NO {get;set;}
	public string REMARKS {get;set;}
	public string BOOK_STATUS {get;set;}
	public int IS_LOST {get;set;}
	public int WRITE_UP {get;set;}
	public DateTime DATETIMESTAMP {get;set;}
	public DateTime LOST_TIMESTAMP {get;set;}
	public string BOOK_INTYPE {get;set;}
	public int SEEN { get; set; }
	public int PG { get; set; }
	public string SUBJECT_NAME { get; set; }
}