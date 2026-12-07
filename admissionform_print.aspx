<%@ Page Language="C#" AutoEventWireup="true" CodeFile="admissionform_print.aspx.cs" Inherits="admissionform_print" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor" TagPrefix="cc1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Import Namespace="System.Data" %>
<%@ Import Namespace="System.Data.SqlClient" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head id="Head1" runat="server">
    <title>Indira Gandhi Govt. Arts, Science and Commerce College Vaishali</title>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1.0, user-scalable=no" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="description" content="Phoenixcoded" />
    <meta name="keywords" content=", Responsive, Landing, Bootstrap, App, Template, Mobile, iOS, Android, apple, creative app" />
    <meta name="author" content="Phoenixcoded" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="shortcut icon" href="favicon.ico" type="image/x-icon" />
    <!-- END META -->

    <!-- BEGIN GLOBAL MANDATORY STYLES -->
    <link href="dist/css/tabler.min.css" rel="stylesheet" />
    <!-- END GLOBAL MANDATORY STYLES -->

    <!-- BEGIN PLUGINS STYLES -->
    <link href="dist/css/tabler-flags.min.css" rel="stylesheet" />
    <link href="dist/css/tabler-socials.min.css" rel="stylesheet" />
    <link href="dist/css/tabler-payments.min.css" rel="stylesheet" />
    <link href="dist/css/tabler-vendors.min.css" rel="stylesheet" />
    <link href="dist/css/tabler-marketing.min.css" rel="stylesheet" />
    <link href="dist/css/tabler-themes.min.css" rel="stylesheet" />
    <!-- END PLUGINS STYLES -->

    <!-- BEGIN DEMO STYLES -->
    <link href="preview/css/demo.min.css" rel="stylesheet" />
    <!-- END DEMO STYLES -->


    <style>
        
/* =========================================
   MOBILE RESPONSIVE - ACTUAL PAGE STRUCTURE
========================================= */

@media screen and (max-width: 768px) {

    html, body {
        width: 100%;
        max-width: 100%;
        overflow-x: hidden;
    }

    body {
        font-size: 13px;
    }

    /* Main Tabler Card */
    #form1 {
        width: 100%;
        max-width: 100%;
        overflow-x: hidden;
    }

    #form1 > .card {
        width: 100%;
        margin: 0;
        border: none;
        border-radius: 0;
    }

    #form1 .card-block,
    #form1 .md-card-block {
        width: 100%;
        max-width: 100%;
        padding: 8px !important;
        box-sizing: border-box;
    }

    /* Buttons Row */
    #form1 .row {
        margin-left: 0;
        margin-right: 0;
    }

    #form1 .btn {
        margin: 3px 3px 8px 0;
        white-space: normal;
        font-size: 12px;
    }

    /* Main Application Table */
    #dvContents {
        width: 100%;
        max-width: 100%;
        padding: 0;
        overflow-x: hidden;
        box-sizing: border-box;
    }

    #dvContents > table {
        width: 100% !important;
        max-width: 100%;
        table-layout: fixed;
        border-collapse: collapse;
        border-spacing: 0;
    }

    /* All Main Table Cells */
    #dvContents > table > tbody > tr > td {
        padding: 6px 5px !important;
        font-size: 12px;
        line-height: 1.5;
        vertical-align: middle;
        word-wrap: break-word;
        overflow-wrap: anywhere;
        white-space: normal;
        box-sizing: border-box;
    }

    /* Three Column Details */
    #dvContents > table > tbody > tr > td:nth-child(1) {
        width: 32%;
    }

    #dvContents > table > tbody > tr > td:nth-child(2) {
        width: 43%;
    }

    #dvContents > table > tbody > tr > td:nth-child(3) {
        width: 25%;
    }

    /* College Header Table */
    #dvContents > table > tbody > tr:first-child > td > table {
        width: 100% !important;
        max-width: 100%;
        table-layout: fixed;
    }

    #dvContents > table > tbody > tr:first-child > td > table td {
        padding: 4px 2px !important;
        text-align: center;
        vertical-align: middle;
    }

    /* College Logo and NAAC Logo */
    #dvContents > table > tbody > tr:first-child img {
        width: 45px !important;
        max-width: 100%;
        height: auto;
    }

    /* College Name */
    #dvContents h3 {
        font-size: 15px;
        line-height: 1.4;
        margin: 3px !important;
        word-break: break-word;
    }

    #dvContents h4 {
        font-size: 12px;
        line-height: 1.5;
        margin: 3px !important;
    }

    /* Student Photo */
    #dvContents img[id*="img_photo"] {
        width: 75px !important;
        max-width: 100%;
        height: auto;
    }

    /* Course GridView */
    #dvContents table[id*="gv_course"] {
        width: 100% !important;
        max-width: 100%;
        table-layout: fixed;
    }

    /* All GridViews */
    #dvContents table[id*="grid_subjects"],
    #dvContents table[id*="gv_passing_exam"] {
        width: 100% !important;
        max-width: 100%;
        table-layout: fixed;
        margin: 5px 0;
    }

    #dvContents table[id*="grid_subjects"] td,
    #dvContents table[id*="grid_subjects"] th,
    #dvContents table[id*="gv_passing_exam"] td,
    #dvContents table[id*="gv_passing_exam"] th,
    #dvContents table[id*="gv_course"] td,
    #dvContents table[id*="gv_course"] th {
        padding: 5px 3px !important;
        font-size: 10px;
        white-space: normal !important;
        word-break: break-word;
        overflow-wrap: anywhere;
    }

    /* Inner Tables */
    #dvContents table table {
        max-width: 100%;
    }

    /* Declaration / Hindi Text */
    #dvContents ol {
        padding-left: 20px;
    }

    #dvContents li {
        margin-bottom: 5px;
        word-break: break-word;
    }

    /* Signature Alignment */
    #dvContents [style*="float: right"],
    #dvContents [style*="float: left"] {
        max-width: 100%;
        word-break: break-word;
        overflow-wrap: anywhere;
    }

    /* Receipt */
    #dv_reciept {
        width: 100%;
        max-width: 100%;
        overflow-x: hidden;
        box-sizing: border-box;
    }

    #dv_reciept > table {
        width: 100% !important;
        max-width: 100%;
        table-layout: fixed;
        border-collapse: collapse;
    }

    #dv_reciept td {
        padding: 6px 5px !important;
        font-size: 12px;
        word-break: break-word;
        overflow-wrap: anywhere;
    }

}


/* =========================================
   SMALL MOBILE - 480px
========================================= */

@media screen and (max-width: 480px) {

    #form1 .card-block,
    #form1 .md-card-block {
        padding: 5px !important;
    }

    #dvContents > table > tbody > tr > td {
        padding: 5px 3px !important;
        font-size: 11px;
    }

    #dvContents > table > tbody > tr > td:nth-child(1) {
        width: 32%;
    }

    #dvContents > table > tbody > tr > td:nth-child(2) {
        width: 43%;
    }

    #dvContents > table > tbody > tr > td:nth-child(3) {
        width: 25%;
    }

    #dvContents h3 {
        font-size: 12px;
    }

    #dvContents h4 {
        font-size: 10px;
    }

    #dvContents > table > tbody > tr:first-child img {
        width: 32px !important;
    }

    #dvContents img[id*="img_photo"] {
        width: 65px !important;
    }

    #dvContents table[id*="gv_course"] td,
    #dvContents table[id*="gv_course"] th {
        font-size: 9px;
        padding: 3px 2px !important;
    }

    #dvContents table[id*="grid_subjects"] td,
    #dvContents table[id*="grid_subjects"] th,
    #dvContents table[id*="gv_passing_exam"] td,
    #dvContents table[id*="gv_passing_exam"] th {
        font-size: 10px;
        padding: 4px 2px !important;
    }

    #dv_reciept td {
        font-size: 11px;
        padding: 5px 3px !important;
    }

}

    </style>

</head>
<body>
    <form id="form1" runat="server">
        <div class="card">
            <div class="card-block">
                <div class="md-card-block">
                    <div class="row">
                        <div class="col-sm-12">
                            <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
                            <asp:Button ID="btn_print" runat="server" Text="Print or Save Your Application" OnClientClick="javascript:window.print();" class="btn btn-sm btn-indigo m-r-30" />

                            <a href="PreviewApplication.aspx"  class="btn btn-sm btn-lime m-r-30" >Back</a>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-sm-12" id="dvContents">
                            <table width="100%" border="1" cellpadding="0" cellspacing="0" bordercolor="#000000" class="table-hover table-bordered table-striped gv-custom p-0 col-12">
                                <tr>
                                    <td width="100%" colspan="3" align="center">
                                        <table cellpadding="0" cellspacing="0">
                                            <tr>
                                                <td valign="top" align="center">
                                                    <img src="images/favicon.png" class="img-fluid" width="80" />
                                                </td>
                                                <td valign="top" align="center">
                                                    <h3 style="margin: 5px;">Indira Gandhi Govt. Arts, Science and Commerce College Vaishali</h3>
                                                    <%
                                                        AdmissionHelper admissionHelper = new AdmissionHelper();
                                                        object str_year = "";
                                                        string str_yeartext = "";
                                                        str_year = admissionHelper.enabledSession();

                                                        if (str_year != null)
                                                        {
                                                            str_yeartext = str_year + "-" + (Convert.ToInt32(str_year) + 1).ToString();
                                                        }
                                                        else
                                                        {
                                                            Response.Redirect("admissionclosed.aspx");
                                                        }

                                                    %>
                                                    <h4 style="margin: 5px;">APPLICATION FORM FOR ADMISSION SESSION – <%= str_yeartext %></h4>
                                                </td>
                                                <td valign="top" align="center">
                                                    <img src="images/naac.png" class="img-fluid" width="80" />
                                                </td>
                                            </tr>
                                        </table>

                                    </td>
                                </tr>
                                <tr>
                                    <td align="left">REGISTRATION NO:
                                        <asp:Label ID="lbl_id" runat="server"></asp:Label>
                                    </td>
                                    <td align="left">ABC ID:
                                        <asp:Label ID="lbl_abcid" runat="server"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="lbl_studenttype" runat="server"> </asp:Label>
                                    </td>

                                </tr>
                                <tr>
                                    <td>NAME OF STUDENT:</td>
                                    <td>
                                        <asp:Label ID="lbl_studentName" runat="server" CssClass="text-lowercase"></asp:Label></td>
                                    <td valign="top" align="center" rowspan="9" width="20%">Photo<br />
                                        <asp:Image ID="img_photo" runat="server" Width="100" CssClass="img-fluid" /><br />
                                        <asp:GridView ID="gv_course" runat="server" Width="100%" AutoGenerateColumns="False" class="table table-hover text-uppercase">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SN">
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="CourseName" HeaderText="Course" />
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>

                                <%
                                    if (registrationType != "PG")
                                    {
                                %>
                                <tr>
                                    <td>CLASS</td>
                                    <td>
                                        <asp:Label ID="lbl_admissionclass" runat="server"></asp:Label>

                                        Semester-
                <asp:Label ID="lbl_part" runat="server"></asp:Label></td>
                                </tr>

                                <tr>
                                    <td>FATHER’S NAME</td>
                                    <td>
                                        <asp:Label ID="lbl_father" runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>MOTHER’S NAME</td>
                                    <td>
                                        <asp:Label ID="lbl_mother" runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>E-MAIL</td>
                                    <td>
                                        <asp:Label ID="lbl_emailid" runat="server" CssClass="text-lowercase"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>MOBILE NO.</td>
                                    <td>
                                        <asp:Label ID="lbl_mobile" runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>GENDER</td>
                                    <td>
                                        <asp:Label ID="lbl_gender" runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>DOB</td>
                                    <td>
                                        <asp:Label ID="lbl_dob" runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>BLOOD GROUP:</td>
                                    <td>
                                        <asp:Label ID="lbl_bloodgroup" runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>CATEGORY</td>
                                    <td colspan="2">
                                        <asp:Label ID="lbl_category" runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>MINORITY</td>
                                    <td colspan="2">
                                        <asp:Label ID="lbl_minority" runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>RELIGION</td>
                                    <td colspan="2">
                                        <asp:Label ID="lbl_religion" runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>HANDICAPPED</td>
                                    <td colspan="2">
                                        <asp:Label ID="lbl_dob_words" runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>BPL CARD?</td>
                                    <td colspan="2">
                                        <asp:Label ID="lbl_bpl" runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>MARITAL STATUS</td>
                                    <td colspan="2">
                                        <asp:Label ID="lbl_marital" runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>DOMICILE OF CHHATTISGARH</td>
                                    <td colspan="2">
                                        <asp:Label ID="lbl_domicile" runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>AADHAR NO.</td>
                                    <td colspan="2">
                                        <asp:Label ID="lbl_aadharnumber" runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>STUDY MEDIUM</td>
                                    <td colspan="2">
                                        <asp:Label ID="lbl_study_medium" runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>PERMANENT ADDRESS</td>
                                    <td colspan="2">
                                        <asp:Label ID="lbl_address" runat="server"></asp:Label>
                                        DISTRICT :<asp:Label ID="lbl_district" runat="server"></asp:Label>

                                    </td>
                                </tr>
                                <tr>
                                    <td>LOCAL ADDRESS</td>
                                    <td colspan="2">
                                        <asp:Label ID="lbl_localaddress" runat="server"></asp:Label>
                                        DISTRICT :<asp:Label ID="lbl_localdistrict" runat="server"></asp:Label>

                                    </td>
                                </tr>
                                <tr>

                                    <td>DSC SUBJECTS:</td>
                                    <td colspan="2">
                                        <asp:Label ID="lbl_subjects" runat="server"></asp:Label>

                                    </td>
                                </tr>


                                <%
                                    }
                                %>
                                <tr>
                                    <td colspan="3">
                                        <asp:Label runat="server" ID="lblSubjects">Selected Subjects</asp:Label>
                                        <asp:GridView ID="grid_subjects" Visible="false" runat="server" Width="100%" AutoGenerateColumns="False" class="table-hover table-bordered table-striped gv-custom p-0 ">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SN">
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="TYPE" HeaderText="TYPE" />
                                                <asp:BoundField DataField="SUBJECT_NAME" HeaderText="SUBJECT_NAME" />
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" align="left">अंतिम परीक्षा जिसके आधार पर प्रवेश लेना चाहते है

        <asp:GridView
            ID="gv_passing_exam"
            runat="server"
            Width="100%"
            AutoGenerateColumns="False"
            CssClass="table table-hover table-bordered"
            EmptyDataText="No Data Found">

            <Columns>

                <asp:BoundField
                    HeaderText="परीक्षा का नाम"
                    DataField="PASSING_EXAM" />

                <asp:BoundField
                    HeaderText="उतीर्ण होने का वर्ष"
                    DataField="PASSING_YEAR" />

                <asp:BoundField
                    HeaderText="बोर्ड / विश्वविद्यालय"
                    DataField="BOARD_UNIVERSITY" />

                <asp:BoundField
                    HeaderText="विद्यालय / महाविद्यालय"
                    DataField="SCHOOL_COLLEGE" />

                <asp:BoundField
                    HeaderText="प्राप्तांक"
                    DataField="MARKS" />

                <asp:BoundField
                    HeaderText="पूर्णांक"
                    DataField="TOTALMARKS" />

                <asp:BoundField
                    HeaderText="प्रतिशत"
                    DataField="PERCENTAGE" />

            </Columns>

        </asp:GridView>

                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" align="left">संलग्न पत्रों की सूची(स्वप्रमाणित / राजपत्रित अधिकारी द्वारा सत्यापित) एवं मूल प्रमाण पत्रों सहित सत्यापन के समय प्रस्तुत करना अनिवार्य होगा |<br />
                                        (All enclosures are to be self attested / attested by the gazzeted officer.)
            <ol>
                <li>पिछली परीक्षाओं की अंकसूची (Marksheet of last exams)</li>
                <li>जन्म तारीख का प्रमाण पत्र/ दसवीं की अंकसूची (Date of birth certificate / Marksheet of class 10th)</li>
                <li>जाति / वर्ग प्रमाण-पत्र (Caste / Category certificate)</li>
                <li>स्थानांतरण प्रमाण-पत्र व चरित्र प्रमाण पत्र की मूल प्रति (Original T.C. & Character Certificate)</li>
                <li>छत्तीसगढ़ निवासी का मूल प्रमाण पत्र (Original Certificate of Chhattisgarh Domicile)</li>
                <li>प्रवजन प्रमाण-पत्र (Migration Certificate)</li>
                <li>निवास प्रमाण पत्र (Domicile)</li>
                <li>पासपोर्ट साइज़ फोटो(Passport Size Photo)</li>
            </ol>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" align="left">
                                        <br />
                                        मै यह घोषणा करता /करती हूँ कि मेरे द्वारा उपरोक्त दी गई समस्त जानकारी सत्य है, महाविद्यालय विवरणिका के नियमों एवं व्यवस्थाओं का मैंने भली भांति अध्ययन कर लिया है| किसी भी प्रकार की जानकारी गलत पाए जाने पर मेरा आवेदन स्वतः निरस्त माना जायेगा
                                        <br />
                                        <br />
                                        <span style="text-align: right; float: left; padding-right: 20px;">दिनांक: <%= registrationDate %>
                                            <br />
                                            स्थान:</span>

                                        <span style="text-align: right; float: right; padding-right: 20px;">आवेदक का पूर्ण हस्ताक्षर</span>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" align="left">
                                        <br />
                                        <h6 style="text-align: center;">प्रमाण पत्र</h6>
                                        मैं प्रमाणित करता /करती हूँ कि यह आवेदन-पत्र मैंने स्वयं भरा है तथा इसमें दी गयी सारी जानकारीयां सत्य है। मैं वचन देता/देती हूँ  कि उच्च शिक्षा, छत्तीसगढ़ शासन, हेमचंद यादव विश्वविद्यालय दुर्ग तथा महाविद्यालय द्वारा निर्धारित उपनियमों एवं आचरण संहिता का पालन करूँगा/करूंगी। मुझे ज्ञात है कि किसी भी स्तर पर जानकारी असत्य पाई जाने पर यह प्रवेश निरस्त किया जा सकता है।<br />
                                        <br />
                                        <span style="text-align: right; float: left; padding-right: 20px;">दिनांक:<%= registrationDate %>
                                            <br />
                                            स्थान:</span>
                                        <span style="text-align: right; float: right; padding-right: 20px;">आवेदक का पूर्ण हस्ताक्षर</span>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" align="left">
                                        <br />
                                        <h6 style="text-align: center;">पिता/अभिभावक का घोषणा पत्र </h6>
                                        मैं यह घोषणा करता हूँ कि मेरे पुत्री/पाल्य द्वारा इस आवेदन में दी गई समस्त जानकारी सत्य हैं। महाविद्यालय विवरणिका के नियम एवं व्यवस्थाओं का मैंने भलीभांति अध्ययन कर लिया हैं। मैं महाविद्यालय में पाल्य के अध्ययनकाल में उसके आचरण,कार्यो, उपस्थिति तथा उत्तरोत्तर प्रगति और व्यवहार के सम्बन्ध में विशेष ध्यान दूंगा/दूंगी एवं वर्ष में दो बार प्राचार्य से मुलाकात करूंगा तथा इनके लिए मैं पूर्णत: उत्तरदायी रहते हुए महाविद्यालय को पूर्ण सहयोग देता/देती रहूंगा/रहूंगी तथा नियमों का अनुशासित रहकर मेरे पाल्य द्वारा शासन द्वारा निर्धारित नियमों का पालन किया जावेगा अन्यथा उनके विरुद्ध अनुशासन की कार्यवाही की जा सकेगी।<br />
                                        <br />
                                        <span style="text-align: right; float: left; padding-right: 20px;">दिनांक: <%= registrationDate %>
                                            <br />
                                            स्थान:</span>
                                        <span style="text-align: right; float: right; padding-right: 20px;">पिता/ अभिभावक के पूर्ण हस्ताक्षर</span>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" align="left">
                                        <br />
                                        <h6 style="text-align: center;">प्रपत्र-1<br />
                                            छात्र/छात्रा का शपथ पत्र </h6>
                                        <br />
                                        मैं
        <%= studentName %>
        &nbsp;(छात्र  का पूरा नाम , प्रवेश/पंजीयन /नामाकंन सहित) पुत्र/पुत्री/श्री/श्रीमती
        <asp:Label ID="Label1" runat="server" Font-Bold="True"></asp:Label>
                                        &nbsp;छात्र (संस्था का नाम) Indira Gandhi Government P.G. College, Vaishali Nagar, Bhilai में हो चुका है या हो गया है को उच्च शिक्षण संस्थानों में रैगिंग के अपराध को समाप्त करने के लिए यू.जी.सी. नियमावली 2009 प्राप्त की उसको सावधानी पूर्वक पढ़ा और पूर्णतः समझा।<br />
                                        मैने विशेषत: नियमों की कंडिका-3 का अध्ययन किया और रैगिंग किस प्रकार की होती है के प्रति सजग हुआ।<br />
                                        मैने कंडिका 7 और 9.1 के नियमों का भी विशेष अध्ययन किया और मैं प्रशासकीय कार्यवाही से अवगत हैं जिसके अंतर्गत यदि मैं रैगिंग को बढ़ावा देता हूँ / देती हूँ अथवा प्रत्यक्ष / अप्रत्यक्ष रूप से सहयोग करता / करती हैं या षड्यंत्र करता / करती हूँ तो मेरे विरुद्ध कार्यवाही हो सकती है।<br />
                                        मैं सत्य निष्ठा से संकल्प लेता / लेती हूँ कि -
        <br />
                                        (अ) । मैं ऐसा कोई भी कार्य नहीं करूंगा / करूंगी जो कि कंडिका - 3 के नियम के अंतर्गत रैगिंग की श्रेणी में आता हो।
        <br />
                                        (ब) मैं ऐसे किसी भी कार्य में प्रतिभागी नहीं बनूंगा/ बनूंगी जो कंडिका -3 रैगिंग के अंतर्गत अपराध को बढ़ावा देता हो
        <br />
                                        या (लोकप्रिय) फैलाता हो।<br />
                                        <br />
                                        मैं सत्यनिष्ठा से वचन देता / देती हैं कि यदि मैं रैगिंग में लिप्त पाया जाता / जाती हूँ तो मेरे विरुद्ध उक्त नियमों । की कंडिका 9.1 के अंतर्गत बिना किसी पूर्व न्यायिक कार्यवाही के अपराधिक कार्यवाही की जा सकती है।<br />
                                        मैं घोषणा करता / करती हूँ कि देश की किसी भी संस्था से ना तो निकाला गया और न ही प्रवेश के लिये वर्जित किया गया न ही रैगिंग जैसे अपराध को बढ़ावा देने सहायता करने या षड़यंत्र में अपराधी पाया गया / गई हूँ। मैं अच्छी तरह जानता/जानती हूँ कि यदि मेरी ये घोषणा असत्य पाई जाती है तो मेरा प्रवेश निरस्त किया जा सकता है।  
घोषणा की दिनांक - <%= registrationDate %>

                                        <br />
                                        <br />
                                        <br />
                                        <div style="float: right">
                                            शपथकर्ता के हस्ताक्षर
                                            <br />
                                            नाम
            <%= studentName %>&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; 
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" align="left">
                                        <br />
                                        <h6 style="text-align: center;">सत्यापन</h6>
                                        मैं सत्यापित करता / करती हैं कि उक्त शपथ पत्र में उल्लिखित सभी तथ्य मेरी जानकारी में सत्य है तथा कुछ भी छिपाया नहीं गया है।<br />
                                        <br />
                                        <br />
                                        <div style="float: right">शपथकर्ता के हस्ताक्षर</div>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" align="left">
                                        <h6 style="text-align: center;">प्रपत्र-2<br />
                                            माता-पिता/अभिभावक का शपथ पत्र</h6>
                                        <br />
                                        1.मैं श्री/श्रीमती/कु.
        <%= father %>
        (माता-पिता/अभिभावक का पूरा नाम)
        <%= studentName %>
        (छात्र का पूरा नाम, प्रवेश, पंजीयन/नामांकन संख्या सहित)
_____________ ________(संस्था का नाम- Indira Gandhi Government P.G. College, Vaishali Nagar, Bhilai में प्रवेश हो चुका है, पुष्टि करता हूँ कि मुझे रैगिंग अपराध को समाप्त करने हेतु यू.जी.सी. की नियमावली 2009 प्राप्त हुई जिसे मैने सावधानीपूर्वक पढ़ा और पूर्णतः समझा।
        <br />
                                        2. मैंने विशेषत: नियमों की कंडिका-3 का अध्ययन किया और रैगिंग क्या है से अवगत हुआ।
        <br />
                                        3. मैंने उक्त नियमों की कंडिका 7 और 9.1 का विशेष अध्ययन किया और पूर्ण रूप से अवगत हैं कि यदि मेरा पुत्र/ पुत्री रैगिंग को बढ़ावा देने में प्रत्यक्ष या अप्रत्यक्ष रूप से सहयोग करने में अपराधी पाया जाता है तो उसके विरुद्ध प्रशासनिक कार्यवाही की जा सकती है।
        <br />
                                        4. मैं सत्य निष्ठा से संकल्प लेता हूँ कि -
        <br />
                                        (अ) मेरा पुत्र / पुत्री किसी भी प्रकार के रैगिंग अपराध से सम्मिलित नहीं होगा जो कि कंडिका-3 के अंतर्गत
आता है।
        <br />
                                        (ब) मेरा पुत्र / पुत्री किसी भी ऐसे कार्य में प्रतिभागी नहीं बनेगा तो कंडिका-3 के अंतर्गत रैगिंग अपराध की श्रेणी में आता हो।
        <br />
                                        5. मैं सत्यनिष्ठा से वचन देता हूँ कि यदि मेरा पुत्र / पुत्री रैगिंग अपराध में लिप्त पाया जाता है तो उसके विरुद्ध उक्त नियमों की कंडिका 9.1 के अंतर्गत बिना किसी पूर्व न्यायिक कार्यवाही के सजा हो सकती है।
        <br />
                                        6. मैं घोषणा करता हूँ कि मेरा पुत्र / पुत्री रैगिंग के अपराध के कारण देश की किसी भी संस्था से न तो निष्कासित किया गया न ही प्रवेश से वंचित किया गया।
        <br />
                                        घोषणा की दिनांक: 
       <%= registrationDate %>
                                        <br />
                                        <br />
                                        <div style="float: right; margin-right: 20px;">
                                            शपथकर्ता के हस्ताक्षर<br />
                                            नाम :
            <%= father %><br />
                                            पता :
            <asp:Label ID="lbl_address1" runat="server" Font-Bold="true"></asp:Label><br />
                                            फोन/मोबाईल नं.
            <asp:Label ID="lbl_contact2" runat="server" Font-Bold="true"></asp:Label><br />
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" align="left">
                                        <br />
                                        <h6 style="text-align: center;">सत्यापन</h6>
                                        मैं सत्यापित करता / करती हैं कि उक्त शपथ पत्र में उल्लिखित सभी तथ्य मेरी जानकारी में सत्य है तथा कुछ भी छिपाया नहीं गया है।<br />
                                        सत्यापन का (स्थान) _________________(दिन) _________________(माह) _________________(वर्ष)_________________<br />
                                        <br />
                                        <div style="float: right; margin-right: 20px;">शपथकर्ता के हस्ताक्षर</div>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" align="right">
                                        <br />
                                        <h6 style="text-align: center;">कार्यालयीन उपयोग हेतु</h6>
                                        <table border="0" width="100%">
                                            <tr>
                                                <td>कक्षा : <%= admissionclass %>, वर्ग</td>
                                                <td>प्रवेश क्रमांक <%= rid %></td>
                                            </tr>
                                            <tr>
                                                <td>विषय : <%= subjects %></td>
                                                <td>प्रवेश शुल्क का रसीद क्रमांक:</td>
                                            </tr>
                                            <%
                                                if (registrationType != "PG")
                                                {
                                            %>
                                            <tr>
                                                <td>AEC</td>
                                                <td>SEC</td>
                                            </tr>
                                            <tr>
                                                <td>GEC</td>
                                                <td>VAC</td>
                                            </tr>
                                            <% } %>

                                            <tr>
                                                <td>आवेदक का पूर्ण हस्ताक्षर</td>
                                                <td align="right">प्रवेश प्रभारी के हस्ताक्षर</td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>


                        </div>
                    </div>
                    <hr />
                    <div runat="server" id="dv_reciept">
                        <table width="100%" border="1" cellpadding="0" cellspacing="0" bordercolor="#000000">

                            <tr>
                                <td>
                                    <h6 style="text-align: center;">RECIEPT</h6>
                                    <table border="0" width="100%">
                                        <tr>
                                            <td>कक्षा : <%= admissionclass %>, वर्ग</td>
                                            <td>प्रवेश क्रमांक <%= rid %></td>
                                        </tr>
                                        <tr>
                                            <td>विषय : <%= subjects %></td>
                                            <td>प्रवेश शुल्क का रसीद क्रमांक:</td>
                                        </tr>
                                        <%
                                            if (registrationType != "PG")
                                            {
                                        %>
                                        <tr>
                                            <td>AEC</td>
                                            <td>SEC</td>
                                        </tr>
                                        <tr>
                                            <td>GEC</td>
                                            <td>VAC</td>
                                        </tr>
                                        <% } %>

                                        <tr>
                                            <td>दिनांक:</td>
                                            <td align="right">प्रवेश प्रभारी के हस्ताक्षर</td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>

                        </table>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
