using System;
using System.Data;
using System.Data.SqlClient;
public partial class PaymentHistory : System.Web.UI.Page
{
    public int registrationId = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["student"] != null)
            {
                DataTable dtStudent = Session["student"] as DataTable;
                registrationId = Convert.ToInt32(dtStudent.Rows[0]["REGISTRATION_ID"]);

                lbl_id.Text = dtStudent.Rows[0]["REGISTRATION_ID"].ToString();
                LoadPaymentHistory(registrationId); 
            }
            else
            {
                Response.Redirect("StudentLogin.aspx");
            }
        }
    }

    private void LoadPaymentHistory(int registrationId)
    {
        string query = @"
        SELECT 
            OFD.FEES_DETAILS_ID,
            OFT.FEES_TYPE_ID,
            OFT.FEES_TYPE_SHORT_NAME,
            OFD.AMT,
            CONVERT(VARCHAR(10), OFD.TRANSACTION_DATE, 105) AS TRANSACTION_DATE
        FROM OTHER_FEES_DETAILS OFD 
        INNER JOIN OTHER_FEES_TYPE OFT 
            ON OFD.FEES_TYPE_ID = OFT.FEES_TYPE_ID
        WHERE OFD.REGISTRATION_ID = @REGISTRATION_ID
          AND OFD.TRANSACTION_DATE IS NOT NULL
        ORDER BY OFD.TRANSACTION_DATE DESC";

        using (SqlConnection conn = new SqlConnection(Connection.My_Connection()))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@REGISTRATION_ID", registrationId);

            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                grid_subjects.DataSource = dt;
                grid_subjects.DataBind();
            }
        }
    }
      

}
