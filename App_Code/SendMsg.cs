using System;
using System.IO;
using System.Net;
using System.Web;

public class SendMsg
{
    private const string USERNAME = "iggcv";
    private const string APIKEY = "Zfehy6vuGlNM";
    private const string SENDERID = "IGGCVC";
    private const string ROUTE = "trans";
    private const string PEID = "1701178273151504115";

    public void Send(string message, string mobile, string templateid)
    {
        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            string url =
                "https://vapio.in/api.php" +
                "?username=" + USERNAME +
                "&apikey=" + APIKEY +
                "&senderid=" + SENDERID +
                "&route=" + ROUTE +
                "&mobile=" + mobile +
                "&text=" + HttpUtility.UrlEncode(message) +
                "&TID=" + templateid +
                "&PEID=" + PEID;

            HttpWebRequest request =
                (HttpWebRequest)WebRequest.Create(url);

            request.Method = "GET";

            string responseText = "";

            using (HttpWebResponse response =
                (HttpWebResponse)request.GetResponse())
            {
                using (StreamReader reader =
                    new StreamReader(response.GetResponseStream()))
                {
                    responseText = reader.ReadToEnd();
                }
            }

            // Optional logging
            System.Diagnostics.Debug.WriteLine(responseText);
        }
        catch (Exception ex)
        {

        }
    }
}