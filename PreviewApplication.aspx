<%@ Page Title="" Language="C#" MasterPageFile="~/Student.master" AutoEventWireup="true" CodeFile="PreviewApplication.aspx.cs" Inherits="PreviewApplication" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <style type="text/css">

    /* EXISTING DESIGN - SAME */
    td {
        padding: 2px;
        font-size: 14px;
        font-family: calibri;
        font-weight: bold;
        text-transform: capitalize;
        color: #000;
    }

    .blink {
        font-weight: bold;
        color: red;
        animation: blink 1s linear infinite;
    }

    @keyframes blink {
        50% {
            opacity: 0;
        }
    }

    .blinking {
        font-size: 16px;
        animation: blinkingText 0.8s infinite;
    }

    @keyframes blinkingText {
        0%, 25%, 50%, 75%, 100% {
            color: #f00;
        }

        49%, 99% {
            color: transparent;
        }
    }


    /* MOBILE RESPONSIVE */
    @media screen and (max-width: 768px) {

        /* Main table */
        #dvContents {
            width: 100%;
            overflow-x: hidden;
        }

        #dvContents table {
            max-width: 100%;
        }

        /* Table cells */
        #dvContents td {
            font-size: 13px;
            padding: 5px 4px;
            word-break: break-word;
            overflow-wrap: anywhere;
        }

        /* College heading */
        #dvContents h3 {
            font-size: 17px;
            line-height: 1.4;
            text-align: center;
        }

        #dvContents h6 {
            font-size: 14px;
        }

        /* Student photo */
        #dvContents img {
            max-width: 100%;
            height: auto;
        }

        /* GridView responsive */
        #dvContents .table {
            width: 100%;
            font-size: 12px;
        }

        #dvContents .table th,
        #dvContents .table td {
            font-size: 12px;
            padding: 4px;
            white-space: normal;
        }

        /* Long Hindi / English content */
        #dvContents p,
        #dvContents span,
        #dvContents div {
            overflow-wrap: anywhere;
        }

        /* Buttons */
        #dvContents .btn {
            margin-bottom: 8px;
            max-width: 100%;
            white-space: normal;
        }

        /* Signature alignment */
        #dvContents [style*="float: right"],
        #dvContents [style*="float: left"] {
            max-width: 100%;
        }

    }

    /* SMALL MOBILE */
    @media screen and (max-width: 480px) {

        #dvContents td {
            font-size: 12px;
            padding: 4px 3px;
        }

        #dvContents h3 {
            font-size: 15px;
        }

        #dvContents h6 {
            font-size: 13px;
        }

    }

</style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="page-header d-print-none mb-4">
        <div class="container-xl">
            <div class="row g-2 align-items-center">
                <div class="col">
                    <h1 class="page-title">Preview Application</h1>
                    <div class="text-secondary mt-1">Review your application details before submission.</div>
                    <div class="text-secondary mt-1">जमा करने से पहले अपने आवेदन का विवरण देखें।</div>
                    <asp:Label runat="server" Visible="false" ID="lblCourseId"></asp:Label>
                    <asp:Label runat="server" Visible="false" ID="lblSemester"></asp:Label>
                    <asp:Label runat="server" Visible="false" ID="lblPhotoPath"></asp:Label>
                    <asp:Label runat="server" Visible="false" ID="lblAmt"></asp:Label>
                    <asp:Label runat="server" Visible="false" ID="lblStudent"></asp:Label>
                    <asp:Label runat="server" Visible="false" ID="lblCourseName"></asp:Label>
                    <asp:Label runat="server" Visible="false" ID="lblTid"></asp:Label>
                    <asp:Label runat="server" Visible="false" ID="lblFather"></asp:Label>
                    <asp:Label runat="server" Visible="false" ID="lblRegistrationType"></asp:Label>
                    <asp:Label runat="server" Visible="false" ID="lblCombination"></asp:Label>
                </div>
            </div>
        </div>
    </div>

    <div class="card mb-3 mx-2"> 
        <div class="card-body">
            <div class="table-responsive" id="dvContents">
                <table>
                    <tbody>
                        <tr>
                            <td width="100%" colspan="3" align="center">
                                <table cellpadding="0" cellspacing="0">
                                    <tbody>
                                        <tr>
                                            <td valign="top" align="center">
                                                <h3 class="text-success-emphasis">INDIRA GANDHI GOVT. P.G. COLLEGE, VAISHALI NAGAR</h3>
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

                                                       //string workmode = Connection.workMode();
                                                %>
                                                <h3>APPLICATION FORM FOR ADMISSION SESSION – <%= str_yeartext %></h3>
                                            </td>
                                            <tb></tb>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <%--<%
                                if (semester == "1")
                                {
                            %>
                            <tr>
                                <td align="left">PERCENTAGE: 
                                    <asp:Label ID="lbl_percentage" runat="server"></asp:Label>
                                </td>
                                <td align="left">EXTRA WEIGHT: 
                                    <asp:Label ID="lbl_extra_percentage" runat="server"></asp:Label>
                                </td>
                                <td>MERIT PERCENTAGE: 
                                    <asp:Label ID="lbl_merit_percentage" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <%
                                }
                            %>--%>
                        <tr>
                            <td width="20%">REGISTRATION NO.</td>
                            <td width="30%">
                                <asp:Label runat="server" ID="lbl_id"></asp:Label></td>
                            <td valign="top" align="center" rowspan="16" width="20%">Photo<br />
                                <asp:Image ID="img_photo" runat="server" Width="120" CssClass="img-fluid" /><br />
                                <asp:GridView ID="gv_course" Visible="false" runat="server" Width="100%" AutoGenerateColumns="False" class="table-hover table-bordered table-striped gv-custom p-0 ">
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
                        <tr>
                            <td>CLASS</td>
                            <td><%= admissionclass %>  | Sem-<%= semester %></td>
                        </tr>
                        <tr>
                            <td>ABC ID</td>
                            <td>
                                <asp:Label ID="lbl_abcid" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>NAME OF STUDENT:</td>
                            <td><%= studentName %></td>
                        </tr>
                        <tr>
                            <td>FATHER’S NAME</td>
                            <td><%= father %></td>

                        </tr>
                        <tr>
                            <td>MOTHER’S NAME </td>
                            <td>
                                <asp:Label ID="lbl_mother" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>GENDER</td>
                            <td colspan="2">
                                <asp:Label ID="lbl_gender" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>DOB</td>
                            <td colspan="2">
                                <asp:Label ID="lbl_dob" runat="server"></asp:Label></td>
                        </tr>

                        <tr>
                            <td>BLOOD GROUP:</td>
                            <td colspan="2">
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
                                PIN :<asp:Label ID="lbl_pin" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>LOCAL ADDRESS</td>
                            <td colspan="2">
                                <asp:Label ID="lbl_localaddress" runat="server"></asp:Label>
                                DISTRICT :<asp:Label ID="lbl_localdistrict" runat="server"></asp:Label>
                                PIN :<asp:Label ID="lbl_localpin" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>E-MAIL</td>
                            <td colspan="2">
                                <asp:Label ID="lbl_emailid" runat="server" CssClass="text-lowercase"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>MOBILE NO.</td>
                            <td colspan="2">
                                <asp:Label ID="lbl_mobile" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>REGISTRATION DATE</td>
                            <td colspan="2">
                                <asp:Label ID="lblRegistrationDate" runat="server"></asp:Label></td>
                        </tr>
                        <%
                                if (registrationType != "PG")
                                {
                        %>
                        <tr class="table-hover table-bordered table-striped gv-custom p-0 ">
                            <td>DSC Subject</td>
                            <td><%= subjects %></td>
                        </tr>
                        <tr class="table-hover table-bordered table-striped gv-custom p-0 ">
                            <td>AEC Subject</td>
                            <td><%= subjects %></td>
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

                        <tr runat="server" id="tr_choice">
                            <td colspan="3">क्या आपने इस महाविद्यालय या अन्य किसी महाविद्यालय में किसी भी अन्य कोर्स हेतु प्रवेश लिया है? -
                                    <asp:Label runat="server" ID="lblAdmittedInOther"></asp:Label>
                                <br />
                                <b>Note: चौथे वर्ष हेतु अपना Core Discipline प्राथिमकता अनुसार चुनें। (ध्यान रखें: उपलब्ध सीट के आधार पर आपके चुने गए प्राथिमकता अनुसार आपको Discipline आबंटित किया जावेगा)</b><br />
                                Choice 1:
                                    <asp:Label runat="server" ID="lblChoice1SubjectName1" Font-Bold="true"></asp:Label><br />
                                Choice 2:
                                    <asp:Label runat="server" ID="lblChoice1SubjectName2" Font-Bold="true"></asp:Label><br />
                                Choice 3:
                                    <asp:Label runat="server" ID="lblChoice1SubjectName3" Font-Bold="true"></asp:Label><br />
                                <asp:Label runat="server" ID="lblDisciplineVerified" Font-Bold="true"></asp:Label>
                            </td>
                        </tr>
                        <tr id="trPassingExam" runat="server">
                            <td colspan="3" align="left">अंतिम परीक्षा जिसके आधार पर प्रवेश लेना चाहते है 
                                    <asp:GridView ID="gv_passing_exam" runat="server" Width="100%" AutoGenerateColumns="False" class="table-hover table-bordered table-striped gv-custom p-0 ">
                                        <Columns>
                                            <asp:BoundField HeaderText="परीक्षा का नाम" DataField="PASSING_EXAM" />
                                            <asp:BoundField HeaderText="उतीर्ण होने का वर्ष" DataField="PASSING_YEAR" />
                                            <asp:BoundField HeaderText="बोर्ड / विश्वविद्यालय" DataField="BOARD_UNIVERSITY" />
                                            <asp:BoundField HeaderText="विद्यालय/ महाविद्यालय" DataField="SCHOOL_COLLEGE" />
                                            <asp:BoundField HeaderText="प्राप्तांक." DataField="MARKS" />
                                            <asp:BoundField HeaderText="पूर्णांक" DataField="TOTALMARKS" />
                                            <asp:BoundField HeaderText="प्रतिशत" DataField="PERCENTAGE" />
                                        </Columns>
                                    </asp:GridView>
                            </td>

                        </tr>
                        <div runat="server" id="dv_notes">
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
        <asp:Label ID="Label2" runat="server" Font-Bold="True"></asp:Label>
                                    &nbsp;छात्र (संस्था का नाम) Govt.V.Y.T. PG. Autonomous College, Durg में हो चुका है या हो गया है को उच्च शिक्षण संस्थानों में रैगिंग के अपराध को समाप्त करने के लिए यू.जी.सी. नियमावली 2009 प्राप्त की उसको सावधानी पूर्वक पढ़ा और पूर्णतः समझा।<br />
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
_____________ ________(संस्था का नाम- Govt. V.Y.T. PG. Autonomous College,Durg में प्रवेश हो चुका है, पुष्टि करता हूँ कि मुझे रैगिंग अपराध को समाप्त करने हेतु यू.जी.सी. की नियमावली 2009 प्राप्त हुई जिसे मैने सावधानीपूर्वक पढ़ा और पूर्णतः समझा।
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
                        </div>
                    </tbody>
                </table>
                <hr />
                <div id="divVerifiedmsg" visible="false" runat="server">
                    <div class="row mb-2">
                        <div class="col-md-12 bg-light border border-danger rounded">
                            <h3 class="text-danger">Notice </h3>
                            <span class="text-danger">Registration completed successfully. Your application is under approval. Once approved, you will receive an SMS on your registered mobile number. After approval, you can pay the fees from this page by clicking the "Click to Pay Fees" button.</span><br />
                            <br />
                            <span class="text-danger">आपका रजिस्ट्रेशन सफलतापूर्वक पूर्ण हो गया है। आपका आवेदन अनुमोदन (Approval) के लिए भेज दिया गया है। स्वीकृति मिलने के बाद आपके पंजीकृत मोबाइल नंबर पर SMS भेजा जाएगा। इसके बाद आप इसी पेज पर "Click to Pay Fees" बटन पर क्लिक करके शुल्क का भुगतान कर सकते हैं।</span>
                        </div>
                    </div>
                </div>
                <div>
                    <div class="row mb-2">
                        <div class="col-md-3">
                            <asp:Button ID="btn_print" runat="server" Text="Print" OnClick="btn_print_Form" CssClass="btn btn-sm btn-info" />
                        </div>
                    </div>
                </div>
                <div id="divVerified" visible="false" runat="server">
                    <div runat="server" id="dvVerified" visible="false">
                        <div class="row mb-2">
                            <div class="col-md-3">
                                Fees Paid -
                                <asp:Label runat="server" ID="lblFeesPaid"></asp:Label>
                            </div>
                            <div class="col-md-3">
                                <asp:Button ID="btn_reciept" runat="server"  Text="Check Your Fee Reciept" OnClick="btn_reciept_Click" CssClass="btn btn-sm btn-success" />
                            </div>
                            <div class="col-md-3" id="feespay" runat="server">
                                <%--<span class="blink text-danger fw-bold"> The payment option will be available soon.</span>--%>
                                <asp:Button ID="btn_payfees" runat="server" Visible="false" Enabled="false" Text="Click to Pay Fees" OnClick="btn_payfees_Click" CssClass="btn btn-sm btn-danger" />
                                <asp:Button ID="btn_payfeesprivate" runat="server" Visible="false" Enabled="false" Text="Click to Private Pay Fees" OnClick="btn_payfeesprivate_Click" CssClass="btn btn-sm btn-danger" />
                                <br />
                                <asp:Label ID="lblFeesMessage" runat="server" CssClass="blink text-danger fw-bold"></asp:Label>
                            </div>
                            <div class="col-md-3">
                                <a href="StudentDashboard.aspx" class="btn btn-sm btn-primary">Go Back to Dashboard</a>
                            </div>
                        </div>


                        <div id="div_notes" class="my-3">
                            <div class="alert alert-warning border-start border-4 border-warning shadow-sm rounded-3 p-3" role="alert">

                                <h5 class="fw-bold text-danger mb-3">
                                    <i class="fa fa-exclamation-triangle me-2"></i>
                                    महत्वपूर्ण सूचना / IMPORTANT NOTICE
        </h5>

                                <p class="mb-2 text-danger ">
                                    सभी विद्यार्थियों को सूचित किया जाता है कि शुल्क (Fees) जमा करने से पहले अपने आवेदन फॉर्म में भरी गई समस्त जानकारी को ध्यानपूर्वक जाँच लें। साथ ही, अपने द्वारा चयनित सभी विषयों (Selected Subjects) की भी अच्छी तरह पुष्टि कर लें। फॉर्म एवं विषयों की जाँच करने के बाद ही शुल्क का भुगतान करें। भुगतान के बाद किसी भी प्रकार के सुधार या बदलाव की अनुमति नहीं दी जाएगी।
       
                                </p>

                                <hr />

                                <p class="mb-0 text-danger ">
                                    All students are advised to carefully review their complete application form and verify all the entered details. Please also ensure that all the selected subjects are correct. Make sure everything is accurate before proceeding with the fee payment. No corrections or changes will be permitted after successful payment.
       
                                </p>

                            </div>
                        </div>


                    </div>
                    <div>
                        <div class="row mb-3" runat="server" id="dv_ins">
                            <div class="col-md-12">
                                <div class="text-danger">
                                    भुगतान के बाद यदि आपको अपनी जनरेट की गई ट्रांज़ैक्शन रसीद दिखाई नहीं देती है, तो कृपया 30 मिनट प्रतीक्षा करें और फिर से लॉगिन करें।<br />
                                    कृपया किसी भी CAFE वाले के द्वारा भुगतान ना करे, अपने या अपने घर वालों के खाते से ही भुगतान करे|
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div>
                    <div class="row mb-2" runat="server" id="dvUnverified">
                        <div class="col-md-12 mb-3">
                            <a href="StudentDashboard.aspx" class="btn btn-primary">Go Back to Dashboard</a>
                            <div onclick="printDiv()" class="btn btn-success">Print Application</div>
                        </div>
                        <div class="col-md-12 mb-3">
                            <h6 class="text-danger">Your application is not verified, please take printout of your application and contact to your admission incharge, get your application verified, then again login on this portal to pay your fees.<br />
                                आपका आवेदन सत्यापित नहीं है, कृपया अपने आवेदन का प्रिंटआउट लें और अपने प्रवेश प्रभारी से संपर्क करें, अपना आवेदन सत्यापित करवाएं, तत्पश्चात पुनः इस पोर्टल पर लॉगइन करके अपनी फीस का भुगतान करें।
                            </h6>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>





    <script>
        function printDiv() {
            var divContents = document.getElementById("dvContents").innerHTML;
            var myWindow = window.open('', '', 'height=600,width=800');

            myWindow.document.write('<html><head><title>Print</title>');

            // Add internal CSS here for Calibri font and table formatting
            myWindow.document.write('<style>');
            myWindow.document.write(`
     body {
         font-size: 12px;
         font-family: Calibri, sans-serif;
         margin: 10px;
     }
     table {
         border-collapse: collapse;
         width: 100%;
         margin-top: 10px;
     }
     table, th, td {
         border: 1px solid #000;
     }
     th, td {
         padding: 4px 6px;
         text-align: left;
     }
 `);
            myWindow.document.write('</style>');

            myWindow.document.write('</head><body>');
            myWindow.document.write(divContents);
            myWindow.document.write('</body></html>');
            myWindow.document.close();
            myWindow.focus();
            myWindow.print();
            myWindow.close();
        }
    </script>

    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
</asp:Content>

