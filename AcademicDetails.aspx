<%@ Page Title="" Language="C#" MasterPageFile="~/Student.master" AutoEventWireup="true" CodeFile="AcademicDetails.aspx.cs" Inherits="AcademicDetails" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="upAdmission" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
            <div class="page-header d-print-none mb-4">
                <div class="container-xl">
                    <div class="row g-2 align-items-center">
                        <div class="col">
                            <h1 class="page-title">Academic Details</h1>
                            <div class="text-secondary mt-1">View and manage your academic information.</div>
                            <div class="text-secondary mt-1">अपनी शैक्षणिक जानकारी देखें और अपडेट करें।</div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="card mb-3 mx-2" runat="server" id="dvContact">
                <div class="card-header">
                    <div>
                        <!-- Hidden Labels -->
                        <asp:Label runat="server" ID="lbl_id" CssClass="text-c-green" Visible="false"></asp:Label>
                        <asp:Label runat="server" ID="lbl_RegistrationType" CssClass="text-c-green" Visible="false"></asp:Label>
                        <asp:Label runat="server" ID="lbl_name" CssClass="text-c-green" Visible="false"></asp:Label>
                        <asp:Label runat="server" ID="lbl_Combinationid" CssClass="text-c-green" Visible="false"></asp:Label>
                        <asp:Label runat="server" ID="lbl_StudentType" CssClass="text-c-green" Visible="false"></asp:Label>
                        <asp:Label runat="server" ID="lbl_IsPvt" CssClass="text-c-green" Visible="false"></asp:Label>
                        <asp:Label runat="server" ID="lbl_Courseid" CssClass="text-c-green" Visible="false"></asp:Label>
                        <h2 class="card-title">
                            <asp:Label ID="lblStudentType" CssClass="font-weight-bold text-danger" runat="server"></asp:Label>
                            <asp:Label runat="server" ID="lbl_RegistrationSemesterId" CssClass="font-weight-bold text-danger"></asp:Label>
                        </h2>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row mb-4">

                        <div class="col-md-4">

                            <div class="card border-danger shadow-sm mb-3">

                                <div class="card-header bg-danger text-white">
                                    10th Details
                                </div>

                                <div class="card-body">

                                    <asp:TextBox ID="txt_exam_10th" runat="server" CssClass="form-control mb-2" Text="(HSC) 10th" ReadOnly="true"> </asp:TextBox>

                                    <asp:DropDownList ID="ddl_year_10th" runat="server" CssClass="form-select mb-2"></asp:DropDownList>

                                    <asp:DropDownList ID="ddl_board_10th" runat="server" CssClass="form-select mb-2">
                                        <asp:ListItem>CG Board</asp:ListItem>
                                        <asp:ListItem>CBSE Board</asp:ListItem>
                                        <asp:ListItem>Other</asp:ListItem>
                                    </asp:DropDownList>

                                    <asp:TextBox ID="txt_school_10th" runat="server" CssClass="form-control mb-2" placeholder="School Name"> </asp:TextBox>

                                    <asp:TextBox ID="txt_obt_10th" runat="server" CssClass="form-control mb-2" placeholder="Obtained Marks" AutoPostBack="true" OnTextChanged="txt_obt_10th_TextChanged"> </asp:TextBox>

                                    <asp:TextBox ID="txt_total_10th" runat="server" CssClass="form-control mb-2" placeholder="Total Marks" AutoPostBack="true" OnTextChanged="txt_total_10th_TextChanged"> </asp:TextBox>

                                    <asp:TextBox ID="txt_percent_10th" runat="server" CssClass="form-control" Enabled="false" placeholder="Percentage"> </asp:TextBox>

                                </div>

                            </div>

                        </div>

                        <!-- 12TH -->

                        <div class="col-md-4">

                            <div class="card border-primary shadow-sm mb-3">

                                <div class="card-header bg-primary text-white">
                                    12th Details
                                </div>

                                <div class="card-body">

                                    <asp:TextBox ID="txt_exam_12th" runat="server" CssClass="form-control mb-2" Text="(SSC) 12th" ReadOnly="true"> </asp:TextBox>

                                    <asp:DropDownList ID="ddl_year_12th" runat="server" CssClass="form-select mb-2"></asp:DropDownList>

                                    <asp:DropDownList ID="ddl_board_12th" runat="server" CssClass="form-select mb-2">
                                        <asp:ListItem>CG Board</asp:ListItem>
                                        <asp:ListItem>CBSE Board</asp:ListItem>
                                        <asp:ListItem>Other</asp:ListItem>
                                    </asp:DropDownList>

                                    <asp:TextBox ID="txt_school_12th" runat="server" CssClass="form-control mb-2" placeholder="School Name"> </asp:TextBox>

                                    <asp:TextBox ID="txt_obt_12th" runat="server" CssClass="form-control mb-2" placeholder="Obtained Marks" AutoPostBack="true" OnTextChanged="txt_obt_12th_TextChanged"> </asp:TextBox>

                                    <asp:TextBox ID="txt_total_12th" runat="server" CssClass="form-control mb-2" placeholder="Total Marks" AutoPostBack="true" OnTextChanged="txt_total_12th_TextChanged"> </asp:TextBox>

                                    <asp:TextBox ID="txt_percent_12th" runat="server" CssClass="form-control" Enabled="false" placeholder="Percentage"> </asp:TextBox>

                                </div>

                            </div>

                        </div>

                        <!-- LAST SEM -->

                        <div class="col-md-4" id="divLastSemester" runat="server">

                            <div class="card border-success shadow-sm mb-3">

                                <div class="card-header bg-success text-white" id="UGS" runat="server" visible="false">Last Semester </div>
                                <div class="card-header bg-success text-white" id="PGS" runat="server" visible="false">Graduation Details</div>

                                <div class="card-body">

                                    <asp:TextBox ID="txt_exam_lastsem" runat="server" Visible="false" CssClass="form-control mb-2" Text="Last Sem" ReadOnly="true"> </asp:TextBox>
                                    <asp:TextBox ID="txt_exam_lastsemPG" runat="server" Visible="false" CssClass="form-control mb-2" Text="Graduation Aggregate Marks" ReadOnly="true"> </asp:TextBox>

                                    <asp:DropDownList ID="ddl_year_lastsem" runat="server" CssClass="form-select mb-2"></asp:DropDownList>

                                    <asp:DropDownList ID="ddl_university_lastsem" runat="server" CssClass="form-select mb-2" AutoPostBack="true" OnSelectedIndexChanged="ddl_university_SelectedIndexChanged">
                                        <asp:ListItem> Hemchand Yadav Vishwavidyalaya Durg </asp:ListItem>
                                        <asp:ListItem> OTHER </asp:ListItem>
                                    </asp:DropDownList>

                                    <asp:DropDownList ID="ddl_college_lastsem" runat="server" CssClass="form-select mb-2">
                                        <asp:ListItem> Indira Gandhi Government P.G. College </asp:ListItem>
                                        <asp:ListItem> Other College </asp:ListItem>
                                    </asp:DropDownList>

                                    <asp:TextBox ID="txt_obtained_lastsem" runat="server" CssClass="form-control mb-2" placeholder="Obtained Marks" AutoPostBack="true" OnTextChanged="CalculatePercentageLastSem"> </asp:TextBox>

                                    <asp:TextBox ID="txt_total_lastsem" runat="server" CssClass="form-control mb-2" placeholder="Total Marks" AutoPostBack="true" OnTextChanged="CalculatePercentageLastSem"> </asp:TextBox>

                                    <asp:TextBox ID="txt_percent_lastsem" runat="server" CssClass="form-control" Enabled="false" placeholder="Percentage"> </asp:TextBox>

                                </div>

                            </div>

                        </div>


                    </div>
                    <div id="selectsujectVisible" runat="server" visible="false">
                        <div class="row my-2" id="Sub">
                            <div class="mb-3 col-sm-2">
                                <div>
                                    <span>CLASS :-</span>
                                    <asp:Label ID="lblCourseName" runat="server"></asp:Label>
                                    <asp:Label ID="hf_admissionclass" runat="server" CssClass="text-danger"></asp:Label>
                                </div>
                            </div>
                            <div class="mb-3 col-sm-2">
                                <div>
                                    <span>SEM :-</span>
                                    <asp:Label ID="hf_semester" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="mb-3 col-sm-6">
                                <div>
                                    <span>COMBINATION :-</span>

                                    <asp:Label ID="lblCOMBINATION" runat="server"></asp:Label>(<asp:Label ID="lblCOMBINATION_SUBJECTS" runat="server"></asp:Label>
                                    ) 
                                </div>
                            </div>
                            <div class="mb-3 col-sm-2">
                                <div>
                                    <span>GROUP:-</span>
                                    <asp:Label ID="lbl_Combinationgroup" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="mb-3 col-sm-6" id="div_mssC" visible="false" runat="server">
                                <asp:Label ID="lblmsg" runat="server" CssClass="text-danger" Font-Bold="true"></asp:Label>
                            </div>
                        </div>




                        <div class="container my-4">
                            <div class="row g-4">
                                <!-- 1st Semester Subject Selection -->
                                <div class="col-md-6" id="Sub_select_1st_sem" runat="server" visible="false">
                                    <div class="border border-2 border-warning rounded-4 p-4 h-100">
                                        <h6 class="text-danger border-bottom pb-3 mb-4">
                                            <asp:Label ID="lbl_Current1" Text="Current " runat="server" Visible="false"></asp:Label>Select 1st Semester Subject Selection</h6>
                                        <div class="mb-4">
                                            <label class="form-label">Select VAC Subject<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_VAC_1" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_VAC_1_SelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                        <div class="">
                                            <label class="form-label">Select GE Subject<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_GE_1" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_GE_1_SelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                                <!-- 2nd Semester Subject Selection -->
                                <div class="col-md-6" id="Sub_select_2nd_sem" runat="server" visible="false">
                                    <div class="border border-2 border-warning rounded-4 p-4 h-100">
                                        <h6 class="text-danger border-bottom pb-3 mb-4">
                                            <asp:Label ID="lbl_Current2" Text="Current " runat="server" Visible="false"></asp:Label>Select 2nd Semester Subject Selection</h6>
                                        <div class="mb-4">
                                            <label class="form-label">Select SEC Subject<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_SEC_2" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_SEC_2_SelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                        <div class=" ">
                                            <label class="form-label">Select GE Subject<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_GE_2" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_GE_2_SelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <asp:Panel CssClass="container my-4" ID="div_if3rd" runat="server">
                            <div class="row align-items-center">
                                <div class="col-md-2">
                                    <label class="form-label">Select GE / DSE <span class="text-danger">*</span></label>
                                    <asp:DropDownList ID="ddl_GEorDSE" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_GEorDSE_SelectedIndexChanged">
                                        <asp:ListItem CssClass="f-10" Value="" Text="--- Select ---"></asp:ListItem>
                                        <asp:ListItem Value="GE" Text="GE"></asp:ListItem>
                                        <asp:ListItem Value="DSE" Text="DSE"></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="Select GE / DSE" ControlToValidate="ddl_GEorDSE" ValidationGroup="g1" Display="Dynamic"></asp:RequiredFieldValidator>
                                </div>
                                <div class="col-md-10">
                                    <asp:Label runat="server" ID="lbl_SSmsgenglish" CssClass="text-danger"></asp:Label>
                                    <asp:Label runat="server" ID="lbl_SSmsgHindi" CssClass="text-danger"></asp:Label>
                                </div>
                            </div>
                        </asp:Panel>

                        <div class="container my-4" id="div_4and5" runat="server" visible="false">
                            <div class="row g-4">
                                <!-- 3rd Semester Subject Selection -->
                                <div class="col-md-6" id="Sub_select_3rd_sem" runat="server" visible="false">
                                    <div class="border border-2 border-warning rounded-4 p-4 h-100">
                                        <h6 class="text-danger border-bottom pb-3 mb-4">
                                            <asp:Label ID="lbl_Current3" Text="Current " runat="server" Visible="false"></asp:Label>Select 3rd Semester Subject Selection</h6>
                                        <div class="mb-4">
                                            <label class="form-label">Select VAC Subject<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_VAC_3" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_VAC_3_SelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                        <div class="mb-4" id="div_GE_3" runat="server">
                                            <label class="form-label">Select GE Subject<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_GE_3" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_GE_3_SelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                        <div class="" id="div_DSE_3" runat="server">
                                            <label class="form-label">Select DSE Subject<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_DSE_3" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_DSE_3_SelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                                <!-- 4th Semester Subject Selection -->
                                <div class="col-md-6" id="Sub_select_4th_sem" runat="server" visible="false">
                                    <div class="border border-2 border-warning rounded-4 p-4 h-100">
                                        <h6 class="text-danger border-bottom pb-3 mb-4">
                                            <asp:Label ID="lbl_Current4" Text="Current " runat="server" Visible="false"></asp:Label>Select 4th Semester Subject Selection</h6>
                                        <div class="mb-4">
                                            <label class="form-label">Select SEC Subject<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_SEC_4" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_SEC_4_SelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                        <div class="mb-4" id="div_GE_4" runat="server">
                                            <label class="form-label">Select GE Subject<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_GE_4" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_GE_4_SelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                        <div class="" id="div_DSE_4" runat="server">
                                            <label class="form-label">Select DSE Subject<span class="text-danger">*</span></label>
                                            <asp:DropDownList ID="ddl_DSE_4" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_DSE_4_SelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div id="divPVTFEES" runat="server" visible="false">
                            <div class="row my-2">
                                <div class="col-sm-4 mb-2">
                                    <span>CombinationPrFees :-</span>
                                    <asp:Label runat="server" ID="lbl_CombinationPrFees" CssClass="text-c-green fw-bold"></asp:Label>
                                </div>
                                <div class="col-sm-4 mb-2">
                                    <span>GE_PrFees :-</span>
                                    <asp:Label runat="server" ID="lbl_GePrFees" CssClass="text-c-green fw-bold"></asp:Label>
                                </div>
                                <div class="col-sm-4 mb-2">
                                    <span>DSE_PrFees :-</span>
                                    <asp:Label runat="server" ID="lbl_DsePrFees" CssClass="text-c-green fw-bold"></asp:Label>
                                </div>
                            </div>

                            <div class="row my-2">
                                <div class="col-sm-2 mb-2">
                                    <span>CombinationNprFees :-</span>
                                    <asp:Label runat="server" ID="lbl_CombinationNprFees" CssClass="text-c-green fw-bold"></asp:Label>
                                </div>
                                <div class="col-sm-2 mb-2">
                                    <span>GE_NprFees :-</span>
                                    <asp:Label runat="server" ID="lbl_GeNprFees" CssClass="text-c-green fw-bold"></asp:Label>
                                </div>
                                <div class="col-sm-2 mb-2">
                                    <span>DSE_NprFees :-</span>
                                    <asp:Label runat="server" ID="lbl_DseNprFees" CssClass="text-c-green fw-bold"></asp:Label>
                                </div>
                                <div class="col-sm-2 mb-2">
                                    <span>VAC_NprFees :-</span>
                                    <asp:Label runat="server" ID="lbl_VacNprFees" CssClass="text-c-green fw-bold"></asp:Label>
                                </div>
                                <div class="col-sm-2 mb-2">
                                    <span>SEC_NprFees :-</span>
                                    <asp:Label runat="server" ID="lbl_SecNprFees" CssClass="text-c-green fw-bold"></asp:Label>
                                </div>
                                <div class="col-sm-2 mb-2">
                                    <span>AecNprFees :-</span>
                                    <asp:Label runat="server" ID="lbl_AecNprFees" CssClass="text-c-green fw-bold"></asp:Label>
                                </div>
                            </div>

                            <div class="row my-2">
                                <div class="col-sm-12 mb-2">
                                    <strong class="text-danger">PRIVATE STUDENT FEES :-</strong>
                                </div>
                                <div class="col-sm-2 mb-2">
                                    <span>PR_FEES :-</span>
                                    <asp:Label ID="lbl_PR_FEES" runat="server" Visible="false"></asp:Label>
                                </div>
                                <div class="col-sm-2 mb-2">
                                    <span>NPR_FEES :-</span>
                                    <asp:Label ID="lbl_NPR_FEES" runat="server" Visible="false"></asp:Label>
                                </div>
                                <div class="col-sm-2 mb-2">
                                    <span>JBS :-</span>
                                    <asp:Label ID="lbl_JBS" runat="server" Visible="false"></asp:Label>
                                </div>
                                <div class="col-sm-2 mb-2">
                                    <span>FORWADING :-</span>
                                    <asp:Label ID="lbl_FORWADING" runat="server" Visible="false"></asp:Label>
                                </div>
                                <div class="col-sm-2 mb-2">
                                    <span>TOTAL :-</span>
                                    <asp:Label ID="lbl_TOTAL" runat="server" Visible="false"></asp:Label>
                                </div>
                            </div>
                        </div>


                        <div class="row my-4" id="Sub_select" runat="server">
                            <div class="form-group col-sm-12" runat="server">
                                <h6 class="text-danger">Select Subjects for Your Current Semester</h6>
                            </div>
                            <div class="col-sm-3 mb-4" id="div_VAC" runat="server">
                                <label class="form-label">Slecet VAC Subject<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_VAC" runat="server" class="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_VAC_SelectedIndexChangedCS"></asp:DropDownList>
                            </div>
                            <div class="col-sm-3 mb-4" id="div_SEC" runat="server">
                                <label class="form-label">Slecet SEC Subject<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_SEC" runat="server" class="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_SEC_SelectedIndexChangedCS">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3 mb-4" id="div_GE" runat="server">
                                <label class="form-label">Slecet GE Subject<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_GE" runat="server" class="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_GE_SelectedIndexChangedCS">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3 mb-4" id="div_DSE" runat="server">
                                <label class="form-label">Slecet DSE Subject<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_DSE" runat="server" class="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_DSE_SelectedIndexChangedCS">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-2 text-center mb-2">
                                <asp:Button ID="btn_Subjectreset" runat="server" Text="Subject Reset" CssClass="btn btn-sm btn-sm btn-danger" CausesValidation="false" OnClick="btn_Subjectreset_Click" />
                            </div>
                        </div>
                    </div>

                    <div class="row mt-4">
                        <div class="col-sm-4 text-center mb-2">
                            <asp:Button ID="btn_submit" runat="server" Text="Submit" CssClass="btn btn-sm btn-sm btn-success my-2" ValidationGroup="g1" OnClick="btn_submit_Click" />
                         
                            <asp:Button ID="btn_reset" runat="server" Text="Refresher" CssClass="btn btn-sm btn-sm btn-warning my-2" CausesValidation="false" OnClick="btn_reset_Click" />
                        </div>
                    </div>
                </div>
            </div>


        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
