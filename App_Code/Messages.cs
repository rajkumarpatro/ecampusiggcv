using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Messages
/// </summary>
public class Messages
{
	public string level { get; set; }
	public string message { get; set; }
	public const string ERROR_LEVEL = "danger";
	public const string SUCCESS_LEVEL = "success";
	public bool show = false;
	public Messages()
	{
		//
		// TODO: Add constructor logic here
		//
	}

	public void showError(string level, string message)
	{
		this.show = true;
		this.level = level;
		this.message = message;
	}

	public void hideError()
	{
		this.show = false;
	}
}
