<%@ Page Title="Student Registration" Language="C#" MasterPageFile="~/AdmissionMaster.master" AutoEventWireup="true" CodeFile="AdmissionRegistrationPart2.aspx.cs" Inherits="AdmissionRegistrationPart2" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor" TagPrefix="cc1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor" TagPrefix="cc1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .blinking {
            font-size: 16px;
            animation: blinkingText 0.8s infinite;
        }

        @keyframes blinkingText {
            0% {
                color: #f00;
            }

            25% {
                color: #f00;
            }

            49% {
                color: transparent;
            }

            50% {
                color: #f00;
            }

            99% {
                color: transparent;
            }

            75% {
                color: #f00;
            }

            100% {
                color: #f00;
            }
        }

        .academic-card {
            background: #efa9a921;
            border-radius: 18px;
            padding: 18px;
            box-shadow: 0 2px 12px rgba(0,0,0,0.08);
            border-left: 5px solid #dc3545;
            overflow-x: auto;
        }

        .academic-title {
            font-size: 20px;
            font-weight: 600;
            color: #dc3545;
            margin-bottom: 15px;
        }

        .academic-table {
            width: 100%;
            min-width: 1100px;
            border-collapse: collapse;
        }

            .academic-table th {
                background: #f8f9fa;
                text-align: center;
                vertical-align: middle;
                font-size: 13px;
                padding: 12px 8px;
                white-space: nowrap;
            }

            .academic-table td {
                padding: 8px;
                vertical-align: top;
            }

            .academic-table .md-form-control md-static text-capitalize {
                min-width: 130px;
                height: 38px;
                border-radius: 8px;
                font-size: 13px;
            }

            .academic-table .md-form-control md-static text-capitalize-sm {
                padding: 6px 10px;
            }

        .table-responsive {
            overflow-x: auto;
        }

        @media(max-width:768px) {

            .academic-card {
                padding: 10px;
            }

            .academic-title {
                font-size: 17px;
            }

            .academic-table {
                min-width: 950px;
            }

                .academic-table th {
                    font-size: 11px;
                    padding: 8px 5px;
                }

                .academic-table td {
                    padding: 5px;
                }

                .academic-table .md-form-control md-static text-capitalize {
                    min-width: 110px;
                    height: 34px;
                    font-size: 12px;
                }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div id="dv_app" runat="server">

                <div class="row">

                    <div class="col-sm-12">
                        <asp:Label runat="server" ID="lbl_rollno" Visible="false"></asp:Label>
                        <asp:Label runat="server" ID="lbl_id" Visible="false"></asp:Label>
                    </div>
                    <div class="col-sm-12">
                        <h4 class="text-success">Hi
                            <asp:Label runat="server" ID="lbl_name" CssClass="text-capitalize"></asp:Label></h4><br>
                    </div>
                </div>

                <div class="row">

                    <div class="col-sm-3">
                        <div class="md-input-wrapper">
                            <asp:TextBox ID="txt_aadharnumber" runat="server" class="md-form-control md-static text-capitalize" MaxLength="12"></asp:TextBox>
                            <label class="float-label">12 अंको का आधार नंबर<span class="text-danger"></span></label>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" Enabled="True" TargetControlID="txt_aadharnumber" ValidChars="0123456789">
                            </asp:FilteredTextBoxExtender>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ErrorMessage="कृपया 12 अंको का आधार नं. प्रविष्ट करें" ControlToValidate="txt_aadharnumber" ValidationExpression="\d{12}" ValidationGroup="g1" Display="Dynamic"></asp:RegularExpressionValidator>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="कृपया 12 अंको का आधार नं. प्रविष्ट करें" ControlToValidate="txt_aadharnumber" ValidationGroup="g1" Display="Dynamic" Text="कृपया 12 अंको का आधार नं. प्रविष्ट करें"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="col-sm-3">
                        <div class="md-input-wrapper">
                            <asp:TextBox ID="txt_emailid" runat="server" class="md-form-control md-static text-capitalize"></asp:TextBox>
                            <label>ई-मेल (E-mail) <span class="text-danger">*</span></label>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="कृपया सही ईमेल आईडी प्रविष्ट करें" ValidationGroup="g1" ControlToValidate="txt_emailid" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator12" ForeColor="Red" runat="server" ErrorMessage="कृपया अपना ई-मेल प्रविष्ट करें" ControlToValidate="txt_emailid" ValidationGroup="g1" Display="Dynamic" Text="कृपया अपना ई-मेल प्रविष्ट करें"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="col-sm-3">
                        <div class="md-input-wrapper">
                            <asp:TextBox ID="txt_mobile" runat="server" class="md-form-control md-static text-capitalize" MaxLength="10"></asp:TextBox>
                            <label>10 अंको का मोबाइल नं. (Whatsapp Mobile No.)  <span class="text-danger">*</span></label>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" Enabled="True" TargetControlID="txt_mobile" ValidChars="0123456789">
                            </asp:FilteredTextBoxExtender>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ErrorMessage="कृपया 10 अंको का मोबाइल नं. प्रविष्ट करें" ControlToValidate="txt_mobile" ValidationExpression="\d{10}" ValidationGroup="g1" Display="Dynamic"></asp:RegularExpressionValidator>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator13" ForeColor="Red" runat="server" ErrorMessage="कृपया मोबाईल नंबर प्रविष्ट करें" ControlToValidate="txt_mobile" ValidationGroup="g1" Display="Dynamic" Text="कृपया मोबाईल नंबर प्रविष्ट करें"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="md-input-wrapper">
                            <asp:DropDownList ID="ddl_medium" runat="server" class="md-form-control md-static text-capitalize">
                                <asp:ListItem Value="Hindi">Hindi</asp:ListItem>
                                <asp:ListItem Value="English">English</asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ForeColor="Red" runat="server" ErrorMessage="कृपया पिछली परीक्षा का माध्यम चुनिये" ControlToValidate="txt_mobile" ValidationGroup="g1" Display="Dynamic" Text="कृपया पिछली परीक्षा का माध्यम चुनिये"></asp:RequiredFieldValidator>

                            <label>पिछली परीक्षा का माध्यम (Medium)</label>
                        </div>
                    </div>

                </div>

               
                <div class="row mb-3">
                    <%-- Permanent Address (Left) --%>
                    <div class="col-sm-6"> <br /> <br />
                        <div class="col-sm-12"><span class="text-danger">स्थायी पता Permanent Address</span></div>
                        <br />
                        <br />

                        <div class="row">
                            <div class="col-sm-8">
                                <div class="md-input-wrapper">
                                    <asp:TextBox ID="txt_address" runat="server" CssClass="md-form-control md-static text-capitalize"></asp:TextBox>
                                    <label>पत्र व्यव्हार का पूर्ण पता (Address) <span class="text-danger">*</span></label>

                                    <ajaxtoolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server"
                                        TargetControlID="txt_address"
                                        ValidChars="abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ -/.,()[] 0123456789" />

                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator11" ForeColor="Red" runat="server"
                                        ErrorMessage="कृपया पत्र व्यव्हार का पूर्ण पता प्रविष्ट करें"
                                        ControlToValidate="txt_address" ValidationGroup="g1" Display="Dynamic"
                                        Text="कृपया पत्र व्यव्हार का पूर्ण पता प्रविष्ट करें" />
                                </div>
                            </div>
                            <div class=" col-sm-3">
                                <div class="md-input-wrapper">
                                    <asp:DropDownList ID="ddl_district" runat="server" CssClass="md-form-control md-static text-capitalize"></asp:DropDownList>
                                    <label>जिला (District) <span class="text-danger">*</span></label>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ForeColor="Red" runat="server" ErrorMessage="कृपया जिला चुनिये" ControlToValidate="txt_aadharnumber" ValidationGroup="g1" Display="Dynamic" Text="कृपया जिला चुनिये"></asp:RequiredFieldValidator>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator34" ForeColor="Red" runat="server"
                                        ErrorMessage="Select District" ControlToValidate="ddl_district"
                                        ValidationGroup="g1" Display="Dynamic" Text="Select District" InitialValue="0" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <%-- Local Address (Right) --%>
                    <div class="col-sm-6"> 
                        <h5><asp:CheckBox runat="server"   AutoPostBack="true" OnCheckedChanged="chk_same_as_permanent_CheckedChanged" ID="chk_same_as_permanent" CssClass="checkbox checkbox-primary checkbox-inline text-info f-14" /> <span style="color:blueviolet; font-weight:700; font-size:14px;"> Same as Permanent Address</span></h5>
                          
                        <div class="col-sm-12"><span class="text-danger">स्थायीय पता Local Address</span></div>
                        <br /><br /> 

                        <div class="row">
                            <div class="col-sm-8">
                                <div class="md-input-wrapper">
                                    <asp:TextBox ID="txt_localaddress" runat="server" CssClass="md-form-control md-static text-capitalize"></asp:TextBox>
                                    <label class="float-label">पत्र व्यव्हार का पूर्ण पता (Address) <span class="text-danger">*</span></label>

                                    <ajaxtoolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server"
                                        TargetControlID="txt_localaddress"
                                        ValidChars="abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ -/.,()[] 0123456789" />

                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator6" ForeColor="Red" runat="server"
                                        ErrorMessage="कृपया पत्र व्यव्हार का पूर्ण पता प्रविष्ट करें"
                                        ControlToValidate="txt_localaddress" ValidationGroup="g1" Display="Dynamic"
                                        Text="कृपया पत्र व्यव्हार का पूर्ण पता प्रविष्ट करें" />
                                </div>
                            </div>
                            <div class="col-sm-3">
                                <div class="md-input-wrapper">
                                    <asp:DropDownList ID="ddl_localdistrict" runat="server" CssClass="md-form-control md-static text-capitalize"></asp:DropDownList>
                                    <label class="float-label">जिला (District) <span class="text-danger">*</span></label>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ForeColor="Red" runat="server" ErrorMessage="कृपया जिला चुनिये" ControlToValidate="txt_aadharnumber" ValidationGroup="g1" Display="Dynamic" Text="कृपया जिला चुनिये"></asp:RequiredFieldValidator>
                                    <%-- FIXED: ControlToValidate changed from ddl_district to ddl_localdistrict --%>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator15" ForeColor="Red" runat="server"
                                        ErrorMessage="Select District" ControlToValidate="ddl_localdistrict"
                                        ValidationGroup="g1" Display="Dynamic" Text="Select District" InitialValue="0" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="row  mb-3">

                    <div class="col-sm-12 ">
                        <h6 class="text-danger">अंतिम परीक्षा जिसके आधार पर प्रवेश लेना है: <span class="text-danger">*</span></h6>
                    </div>

                    <div class="form-group col-sm-12">

                        <div class="academic-card">

                            <div class="academic-title">
                                Academic Details
       
                            </div>

                            <div class="col-sm-12 table-responsive">

                                <table class="table table-bordered academic-table">

                                    <thead>

                                        <tr>

                                            <th>परीक्षा का नाम
                           
                                                        <br />
                                                Exam Name
                                            </th>

                                            <th>वर्ष
                           
                                                        <br />
                                                Passing Year
                                            </th>

                                            <th>बोर्ड / विश्वविद्यालय
                           
                                                        <br />
                                                Board / University
                                            </th>

                                            <th>विद्यालय / महाविद्यालय
                           
                                                        <br />
                                                School / College
                                            </th>

                                            <th>प्राप्त अंक
                           
                                                        <br />
                                                Obtained
                                            </th>

                                            <th>कुल अंक
                           
                                                        <br />
                                                Total
                                            </th>

                                            <th>प्रतिशत
                           
                                                        <br />
                                                Percent
                                            </th>

                                        </tr>

                                    </thead>

                                    <tbody class="justify-content-center">

                                        <!-- 10th -->

                                        <tr>

                                            <td>
                                                <asp:TextBox ID="txt_exam_10th"
                                                    runat="server"
                                                    Text="(HSC) 10th"
                                                    ReadOnly="true"
                                                    Width="80" />
                                            </td>

                                            <td>
                                                <asp:DropDownList ID="ddl_year_10th"
                                                    runat="server"
                                                    Width="80">
                                                </asp:DropDownList>
                                            </td>

                                            <td>
                                                <asp:DropDownList ID="ddl_board_10th"
                                                    runat="server"
                                                    Width="200">

                                                    <asp:ListItem>CG Board</asp:ListItem>
                                                    <asp:ListItem>CBSE Board</asp:ListItem>
                                                    <asp:ListItem>Other</asp:ListItem>

                                                </asp:DropDownList>
                                            </td>

                                            <td>
                                                <asp:TextBox ID="txt_school_10th" runat="server" Width="250" />
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ForeColor="Red" runat="server" ErrorMessage="कृपया विद्यालय डेल" ControlToValidate="txt_school_10th" ValidationGroup="g1" Display="Dynamic" Text="कृपया विद्यालय डेल"></asp:RequiredFieldValidator>

                                            </td>

                                            <td>
                                                <asp:TextBox ID="txt_obt_10th" runat="server" Width="60" AutoPostBack="true" OnTextChanged="txt_obt_10th_TextChanged" />
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" ForeColor="Red" runat="server" ErrorMessage="कृपया प्राप्त अंक डेल " ControlToValidate="txt_obt_10th" ValidationGroup="g1" Display="Dynamic" Text="कृपया प्राप्त अंक डेल"></asp:RequiredFieldValidator>

                                            </td>

                                            <td>
                                                <asp:TextBox ID="txt_total_10th" runat="server" Width="60" AutoPostBack="true" OnTextChanged="txt_total_10th_TextChanged" />
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator8" ForeColor="Red" runat="server" ErrorMessage="कृपया कुल प्राप्त अंक डेल " ControlToValidate="txt_total_10th" ValidationGroup="g1" Display="Dynamic" Text="कृपया कुल प्राप्त अंक डेल"></asp:RequiredFieldValidator>
                                                <asp:CompareValidator
                                                    ID="cv_10th"
                                                    runat="server"
                                                    ControlToValidate="txt_obt_10th"
                                                    ControlToCompare="txt_total_10th"
                                                    Operator="LessThanEqual"
                                                    Type="Double"
                                                    ForeColor="Red"
                                                    ValidationGroup="g1"
                                                    Display="Dynamic"
                                                    ErrorMessage="10वीं के प्राप्त अंक कुल अंक से अधिक नहीं हो सकते।"
                                                    Text="अंक सही नहीं हैं!">
    </asp:CompareValidator>
                                            </td>

                                            <td>
                                                <asp:TextBox ID="txt_percent_10th" runat="server" Enabled="false" Width="60" /> 
                                            </td>

                                        </tr>

                                        <!-- 12th -->

                                        <tr>

                                            <td>
                                                <asp:TextBox ID="txt_exam_12th"
                                                    runat="server"
                                                    Text="(SSC) 12th"
                                                    ReadOnly="true"
                                                    Width="80" />
                                            </td>

                                            <td>
                                                <asp:DropDownList ID="ddl_year_12th"
                                                    runat="server"
                                                    Width="80">
                                                </asp:DropDownList>
                                            </td>

                                            <td>
                                                <asp:DropDownList ID="ddl_board_12th"
                                                    runat="server"
                                                    Width="200">

                                                    <asp:ListItem>CG Board</asp:ListItem>
                                                    <asp:ListItem>CBSE Board</asp:ListItem>
                                                    <asp:ListItem>Other</asp:ListItem>

                                                </asp:DropDownList>
                                            </td>

                                            <td>
                                                <asp:TextBox ID="txt_school_12th"
                                                    runat="server"
                                                    Width="250" />
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator10" ForeColor="Red" runat="server" ErrorMessage="कृपया विद्यालय डेल" ControlToValidate="txt_school_12th" ValidationGroup="g1" Display="Dynamic" Text="कृपया विद्यालय डेल"></asp:RequiredFieldValidator>

                                            </td>

                                            <td>
                                                <asp:TextBox ID="txt_obt_12th"
                                                    runat="server"
                                                    Width="60"
                                                    AutoPostBack="true"
                                                    OnTextChanged="txt_obt_12th_TextChanged" />
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator14" ForeColor="Red" runat="server" ErrorMessage="कृपया प्राप्त अंक डेल " ControlToValidate="txt_obt_12th" ValidationGroup="g1" Display="Dynamic" Text="कृपया प्राप्त अंक डेल"></asp:RequiredFieldValidator>

                                            </td>

                                            <td>
                                                <asp:TextBox ID="txt_total_12th"
                                                    runat="server"
                                                    Width="60"
                                                    AutoPostBack="true"
                                                    OnTextChanged="txt_total_12th_TextChanged" />
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator16" ForeColor="Red" runat="server" ErrorMessage="कृपया कुल अंक डेल " ControlToValidate="txt_total_12th" ValidationGroup="g1" Display="Dynamic" Text="कृपया कुल अंक डेल"></asp:RequiredFieldValidator>
                                                <asp:CompareValidator
                                                    ID="cv_12th"
                                                    runat="server"
                                                    ControlToValidate="txt_obt_12th"
                                                    ControlToCompare="txt_total_12th"
                                                    Operator="LessThanEqual"
                                                    Type="Double"
                                                    ForeColor="Red"
                                                    ValidationGroup="g1"
                                                    Display="Dynamic"
                                                    ErrorMessage="प्राप्त अंक कुल अंक से अधिक नहीं हो सकते।"
                                                    Text="अंक सही नहीं हैं!"> </asp:CompareValidator>
                                            </td>

                                            <td>
                                                <asp:TextBox ID="txt_percent_12th" runat="server" Enabled="false" Width="60" />

                                            </td>

                                        </tr>


                                        <!-- Last Sem -->
                                        <tr id="tr_lastsem" runat="server">
                                            <td>
                                                <asp:TextBox ID="txt_exam_lastsem" runat="server" Text="Last Sem" ReadOnly="true" Width="80" /></td>
                                            <td>
                                                <asp:DropDownList ID="ddl_year_lastsem" runat="server" Width="80" /></td>
                                            <td>
                                                <asp:DropDownList ID="ddl_university_lastsem" runat="server" Width="250" AutoPostBack="true" OnSelectedIndexChanged="ddl_university_SelectedIndexChanged">
                                                    <asp:ListItem Value="Hemchand Yadav Vishwavidyalaya Durg">Hemchand Yadav Vishwavidyalaya Durg</asp:ListItem>
                                                    <asp:ListItem Value="Pt. Ravishankar Shukla University, Raipur">Pt. Ravishankar Shukla University, Raipur</asp:ListItem>
                                                    <asp:ListItem Value="Shaheed Nandakumar Patel Vishwavidhyalaya">Shaheed Nandakumar Patel Vishwavidhyalaya</asp:ListItem>
                                                    <asp:ListItem Value="Shaheed Mahendra Karma Vishwavidyalaya, Bastar">Shaheed Mahendra Karma Vishwavidyalaya, Bastar</asp:ListItem>
                                                    <asp:ListItem Value="Sant Gahira Guru Vishwavidyalaya">Sant Gahira Guru Vishwavidyalaya</asp:ListItem>
                                                    <asp:ListItem Value="Other College">Other College</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>

                                            <td>
                                                <asp:DropDownList ID="ddl_college_lastsem" runat="server" Width="250">
                                                    <asp:ListItem Value="Indira Gandhi Government P.G. College">Indira Gandhi Government P.G. College</asp:ListItem>
                                                    <asp:ListItem Value="Other College">Other College</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator18" ForeColor="Red" runat="server" ErrorMessage="कृपया महाविद्यालय चुनिये" ControlToValidate="ddl_college_lastsem" ValidationGroup="g1" Display="Dynamic" Text="कृपया महाविद्यालय चुनिये"></asp:RequiredFieldValidator>
                                            </td>

                                            <td>
                                                <asp:TextBox ID="txt_obtained_lastsem" runat="server" Width="60" AutoPostBack="true" OnTextChanged="CalculatePercentageLastSem" />
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator19" runat="server" ControlToValidate="txt_obtained_lastsem" ValidationGroup="g1" Display="Dynamic" ForeColor="Red" Text="कृपया प्राप्त अंक डालें" ErrorMessage="कृपया प्राप्त अंक डालें" />
                                            </td>
                                            <td>
                                                <asp:TextBox
                                                    ID="txt_total_lastsem"
                                                    runat="server"
                                                    Width="60"
                                                    AutoPostBack="true"
                                                    OnTextChanged="CalculatePercentageLastSem" />

                                                <asp:RequiredFieldValidator
                                                    ID="RequiredFieldValidator20"
                                                    runat="server"
                                                    ControlToValidate="txt_total_lastsem"
                                                    ValidationGroup="g1"
                                                    Display="Dynamic"
                                                    ForeColor="Red"
                                                    Text="कृपया कुल अंक डालें"
                                                    ErrorMessage="कृपया कुल अंक डालें" />
                                                <asp:CompareValidator
                                                    ID="cv_lastsem"
                                                    runat="server"
                                                    ControlToValidate="txt_obtained_lastsem"
                                                    ControlToCompare="txt_total_lastsem"
                                                    Operator="LessThanEqual"
                                                    Type="Double"
                                                    ForeColor="Red"
                                                    ValidationGroup="g1"
                                                    Display="Dynamic"
                                                    ErrorMessage="अंतिम सेमेस्टर के प्राप्त अंक कुल अंक से अधिक नहीं हो सकते।"
                                                    Text="अंक सही नहीं हैं!">
                                                </asp:CompareValidator>
                                            </td>

                                            <td>
                                                <asp:TextBox
                                                    ID="txt_percent_lastsem"
                                                    Enabled="false"
                                                    runat="server"
                                                    Width="60" />
                                            </td>

                                        </tr>


                                    </tbody>

                                </table>

                            </div>

                        </div>

                    </div>


                </div>

                <div class="row" id="Sub">
                     <div class="col-sm-3">
                        <div class="md-input-wrapper">
                            <span>Class :-</span>
                            <%--<asp:HiddenField ID="hf_admissionclass" runat="server" />--%>
                             <asp:Label ID="hf_admissionclass" runat="server" Visible="false"></asp:Label>
                             <asp:Label ID="lblCourseName" runat="server"></asp:Label>
                        </div>
                    </div>
                    <div class="col-sm-3">
                        <div class="md-input-wrapper">
                            <span>SEM :-</span>
                            <%--<asp:HiddenField ID="hf_semester" runat="server" />--%>
                             <asp:Label ID="hf_semester" runat="server"></asp:Label>
                        </div>
                    </div>
                    
                    <div class="col-sm-6" id="div_mssC" Visible="false" runat="server">
                         <asp:Label ID="lblmsg" runat="server" CssClass="text-danger" Font-Bold="true"></asp:Label>
                    </div>
                </div>
                <div class="row" id="Sub_select">
                   
                    <div class="col-sm-3" id="div_DSC" runat="server">
                        <div class="md-input-wrapper">
                            <asp:DropDownList ID="ddl_DSC" runat="server" class="md-form-control md-static text-capitalize">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator24" ForeColor="Red" runat="server" ErrorMessage="Select Student type" ControlToValidate="ddl_DSC" ValidationGroup="g1" Display="Dynamic" Text="Select Student type"></asp:RequiredFieldValidator>
                            <label>Slecet DSC Subject<span class="text-danger">*</span></label>
                        </div> 
                    </div>
                    <div class="col-sm-3" id="div_GE" runat="server">
                        <div class="md-input-wrapper">
                            <asp:DropDownList ID="ddl_GE" runat="server" class="md-form-control md-static text-capitalize" AutoPostBack="true" OnSelectedIndexChanged="ddl_GE_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" ForeColor="Red" runat="server" ErrorMessage="Select Student type" ControlToValidate="ddl_GE" ValidationGroup="g1" Display="Dynamic" Text="Select Student type"></asp:RequiredFieldValidator>
                            <label>Slecet GE Subject<span class="text-danger">*</span></label>
                        </div> 
                    </div>
                   <div class="col-sm-3" id="div_DSE" runat="server">
                        <div class="md-input-wrapper">
                            <asp:DropDownList ID="ddl_DSE" runat="server" class="md-form-control md-static text-capitalize" AutoPostBack="true" OnSelectedIndexChanged="ddl_DSE_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator17" ForeColor="Red" runat="server" ErrorMessage="Select Student type" ControlToValidate="ddl_DSE" ValidationGroup="g1" Display="Dynamic" Text="Select Student type"></asp:RequiredFieldValidator>
                            <label>Slecet DSE Subject<span class="text-danger">*</span></label>
                        </div> 
                    </div>
                    <div class="col-sm-3" id="div_VAC" runat="server">
                        <div class="md-input-wrapper">
                            <asp:DropDownList ID="ddl_VAC" runat="server" class="md-form-control md-static text-capitalize">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator21" ForeColor="Red" runat="server" ErrorMessage="Select Student type" ControlToValidate="ddl_VAC" ValidationGroup="g1" Display="Dynamic" Text="Select Student type"></asp:RequiredFieldValidator>
                            <label>Slecet VAC Subject<span class="text-danger">*</span></label>
                        </div> 
                    </div>
                    <div class="col-sm-3" id="div_SEC" runat="server">
                        <div class="md-input-wrapper">
                            <asp:DropDownList ID="ddl_SEC" runat="server" class="md-form-control md-static text-capitalize">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator22" ForeColor="Red" runat="server" ErrorMessage="Select Student type" ControlToValidate="ddl_SEC" ValidationGroup="g1" Display="Dynamic" Text="Select Student type"></asp:RequiredFieldValidator>
                            <label>Slecet SEC Subject<span class="text-danger">*</span></label>
                        </div> 
                    </div>
                    <div class="col-sm-3" id="div_AEC" runat="server">
                        <div class="md-input-wrapper">
                            <asp:DropDownList ID="ddl_AEC" runat="server" class="md-form-control md-static text-capitalize">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator23" ForeColor="Red" runat="server" ErrorMessage="Select Student type" ControlToValidate="ddl_AEC" ValidationGroup="g1" Display="Dynamic" Text="Select Student type"></asp:RequiredFieldValidator>
                            <label>Slecet AEC Subject<span class="text-danger">*</span></label>
                        </div> 
                    </div>
                    
                     
                </div>

                <div class="row">
                    <div class="col-sm-12">
                        <h6 class="text-danger">संलग्न पत्रों की सूची(स्वप्रमाणित / राजपत्रित अधिकारी द्वारा सत्यापित) एवं मूल प्रमाण पत्रों सहित सत्यापन के समय प्रस्तुत करना अनिवार्य होगा |<br />
                            (All enclosures are to be self attested / attested by the gazzeted officer.)</h6>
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
                    </div>
                </div>
                <h6 class="text-danger">कृपया आवेदन सबमिट करने से पहले पुन: पढ़ ले, किसी भी प्रकार की जानकारी गलत पाए जाने पर आवेदन स्वतः निरस्त माना जायेगा<br />
                    मै यह घोषणा करता/करती हूँ कि मेरे द्वारा उपरोक्त दी गई समस्त जानकारी सत्य है, महाविद्यालय विवरणिका के नियमों एवं व्यवस्थाओं का मैंने भली भांति अध्ययन कर लिया है| किसी भी प्रकार की जानकारी गलत पाए जाने पर मेरा आवेदन स्वतः निरस्त माना जायेगा
                </h6>

                <div class="row">
                    <div class="col-sm-4">&nbsp;</div>
                    <div class="col-sm-2">

                        <asp:Button ID="btn_submit" runat="server" Text="Submit & Next" class="btn btn-success waves-effect waves-light m-r-30" ValidationGroup="g1" OnClick="btn_submit_Click" />
                        <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                            <ProgressTemplate>
                                <img src="assets/images/loading.gif" style="left: 50%; top: 50%; position: absolute;" alt="Loading..." />
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                    </div>
                    <div class="col-sm-2">
                        <asp:Button ID="btn_reset" runat="server" Text="Back" class="btn btn-warning waves-effect waves-light m-r-30" OnClick="btn_reset_Click" />
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ShowSummary="False" ValidationGroup="g1" />
                    </div>
                    <div class="col-sm-4">&nbsp;</div>
                </div>
            </div>
            <asp:Label ID="notallowed" runat="server" ForeColor="Red" Font-Size="Large" Visible="false"></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
