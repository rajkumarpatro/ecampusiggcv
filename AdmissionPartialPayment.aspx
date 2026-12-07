<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="AdmissionPartialPayment.aspx.cs" Inherits="AdmissionPartialPayment" %>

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
                            <h1 class="page-title">Partial Payment</h1>
                            <div class="text-secondary mt-1">
                                <asp:Label runat="server" ID="lbl_message" ForeColor="Red"></asp:Label>
                            </div>
                            <div class="text-secondary mt-1">
                                <h6 class="text-danger">Note: Be careful while verifying any student record. Once verified, the record cannot be changed.<br />
                                    नोट: किसी भी छात्र के रिकॉर्ड को सत्यापित करने से पहले सावधानी बरतें। एक बार सत्यापन हो जाने के बाद, रिकॉर्ड में कोई बदलाव नहीं किया जा सकेगा।
                                </h6>
                                <asp:Label runat="server" ID="lbl_id" Visible="false"></asp:Label>
                                <asp:Label runat="server" ID="REGISTRATION_ID" Visible="false"></asp:Label>
                                <asp:Label runat="server" ID="COURSE_ID" Visible="false"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body">
                    <div class="row">
                        <div class="col-sm-3 mb-3 justify-content">
                            <label class="form-label">Registration Number</label>
                            <asp:TextBox ID="txt_registration_number" runat="server" CssClass="form-control" placeholder="Please Enter Registration Number" ValidationGroup="g1"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ForeColor="Red" runat="server" ErrorMessage="Please Enter Registration Number" ControlToValidate="txt_registration_number" ValidationGroup="g1" Display="Dynamic" Text="Please Enter Registration Number"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-sm-2 d-flex align-items-center gap-2">
                            <br />
                            <asp:Button ID="btn_check" runat="server" Text="Check" CssClass="btn btn-sm btn-danger mb-3" OnClick="btn_check_Click" />
                        </div>
                        <div class="col-md-8">
                            <h6>
                                <asp:Label runat="server" ForeColor="Red" ID="lbl_verificationstatus"></asp:Label></h6>
                        </div>
                    </div>
                    <div class="row" style="font-size: 12px;">
                        <div runat="server" id="dv_details">
                            <div class="row  mb-2">
                                <div class="col-md-2">
                                    Name:<br />
                                    <strong>
                                        <asp:Label runat="server" ID="studentName"></asp:Label></strong>
                                </div>
                                <div class="col-md-2">
                                    Father Name:<br />
                                    <strong>
                                        <asp:Label runat="server" ID="fathername"></asp:Label></strong>
                                </div>
                                <div class="col-md-2">
                                    DOB:<br />
                                    <strong>
                                        <asp:Label runat="server" ID="dob"></asp:Label></strong>
                                </div>
                                <div class="col-md-2">
                                    Gender:<br />
                                    <strong>
                                        <asp:Label runat="server" ID="lblgender"></asp:Label></strong>
                                </div>
                                <div class="col-md-2">
                                    Category:<br />
                                    <strong>
                                        <asp:Label runat="server" ID="lblCategory"></asp:Label></strong>
                                </div>
                                <div class="col-md-2">
                                    Course Name:<br />
                                    <strong>
                                        <asp:Label runat="server" ID="coursename"></asp:Label>
                                        Sem-
                                <asp:Label runat="server" ID="lblSem"></asp:Label></strong>
                                </div>
                                <div class="col-md-2" id="Combination" runat="server" visible="false">
                                    Combination:<br />
                                    <strong>
                                        <asp:Label runat="server" ID="lblCombination"></asp:Label></strong>
                                </div>
                            </div>
                            <div class="row mb-3">
                                <div class="col-sm-12  font-weight-bold" style="font-size: 12px; color: red;">

                                    <!-- ROW 1: GOVT FEES -->
                                    <div class="text-danger mb-2">
                                        TF-
                                <asp:Label ID="TF" runat="server" Text="0"></asp:Label>
                                        + 
                                LAB-
                                <asp:Label ID="LAB" runat="server" Text="0"></asp:Label>
                                        + 
                                AD-
                                <asp:Label ID="AD" runat="server" Text="0"></asp:Label>
                                        + 
                                ST-
                                <asp:Label ID="ST" runat="server" Text="0"></asp:Label>
                                        &nbsp;&nbsp;
                                <span class="text-success">= [ GOVT:
                                    <asp:Label ID="GOVT" runat="server" Text="0"></asp:Label>
                                    ]</span>
                                    </div>

                                    <!-- ROW 2 & 3: NON GOVT FEES -->
                                    <div class="text-danger mb-2">
                                        UNI-
                                <asp:Label ID="UNI" runat="server" Text="0"></asp:Label>
                                        + 
                                AF-
                                <asp:Label ID="PF" runat="server" Text="0"></asp:Label>
                                        + 
                                SG-
                                <asp:Label ID="AF" runat="server" Text="0"></asp:Label>
                                        + 
                                PBF-
                                <asp:Label ID="PBF" runat="server" Text="0"></asp:Label>
                                        + 
                                Sports-
                                <asp:Label ID="Sports" runat="server" Text="0"></asp:Label>
                                        + 
                                CDF-
                                <asp:Label ID="DEV" runat="server" Text="0"></asp:Label>
                                        + 
                                CR-
                                <asp:Label ID="CR" runat="server" Text="0"></asp:Label>
                                        + 
                                PGLIB-
                                <asp:Label ID="LIB" runat="server" Text="0"></asp:Label>
                                        + 
                                REF-
                                <asp:Label ID="PWF" runat="server" Text="0"></asp:Label>
                                        + 
                                ID-
                                <asp:Label ID="ID" runat="server" Text="0"></asp:Label>
                                        + 
                                CYC-
                                <asp:Label ID="CYC" runat="server" Text="0"></asp:Label>
                                        + 
                                IEF-
                                <asp:Label ID="IEF" runat="server" Text="0"></asp:Label>
                                        + 
                                CM-
                                <asp:Label ID="CM" runat="server" Text="0"></asp:Label>
                                        + 
                                PWF-
                                <asp:Label ID="PW" runat="server" Text="0"></asp:Label>
                                        + 
                                RED-
                                <asp:Label ID="REDCROSS" runat="server" Text="0"></asp:Label>
                                        + 
                                PROS-
                                <asp:Label ID="PROS" runat="server" Text="0"></asp:Label>
                                        + 
                                MED-
                                <asp:Label ID="MED" runat="server" Text="0"></asp:Label>
                                        &nbsp;&nbsp;
                                <span class="text-success">= [ NON GOVT:
                                    <asp:Label ID="NON_GOVT" runat="server" Text="0"></asp:Label>
                                    ]</span>
                                    </div>

                                    <!-- ROW 4: OTHER FEES -->
                                    <div class="text-danger mb-2">
                                        JBS-
                                <asp:Label ID="JBS" runat="server" Text="0"></asp:Label>
                                        + 
                                MIGRATION-
                                <asp:Label ID="MIGRATION" runat="server" Text="0"></asp:Label>
                                        + 
                                SELF-
                                <asp:Label ID="SELF" runat="server" Text="0"></asp:Label>
                                        + 
                                OTHER-
                                <asp:Label ID="OTHER" runat="server" Text="0"></asp:Label>
                                        + 
                                PHD-
                                <asp:Label ID="PHD" runat="server" Text="0"></asp:Label>
                                        &nbsp;&nbsp;
                               <span class="text-success">= [ TOTAL- ₹<asp:Label ID="TOTAL" runat="server" Text="0"></asp:Label>]</span>
                                    </div>


                                </div>

                                <div id="dv_Pfees" runat="server" visible="false" class="col-sm-12 font-weight-bold my-2" style="font-size: 12px; color: red;">
                                    <span class="text-info">Partial Payment </span>
                                    <!-- ROW 1: GOVT FEES -->
                                    <div class="text-danger mb-2">
                                        TF-
                                <asp:Label ID="P_TF" runat="server" Text="0"></asp:Label>
                                        +
LAB-
                                <asp:Label ID="P_LAB" runat="server" Text="0"></asp:Label>
                                        +
AD-
                                <asp:Label ID="P_AD" runat="server" Text="0"></asp:Label>
                                        +
ST-
                                <asp:Label ID="P_ST" runat="server" Text="0"></asp:Label>
                                        &nbsp;&nbsp;
                                <span class="text-success">= [ GOVT:
    <asp:Label ID="P_GOVT" runat="server" Text="0"></asp:Label>
                                    ]
                                </span>
                                    </div>

                                    <!-- ROW 2: NON GOVT FEES -->
                                    <div class="text-danger mb-2">
                                        UNI-
                                <asp:Label ID="P_UNI" runat="server" Text="0"></asp:Label>
                                        +
AF-
                                <asp:Label ID="P_PF" runat="server" Text="0"></asp:Label>
                                        +
SG-
                                <asp:Label ID="P_AF" runat="server" Text="0"></asp:Label>
                                        +
PBF-
                                <asp:Label ID="P_PBF" runat="server" Text="0"></asp:Label>
                                        +
Sports-
                                <asp:Label ID="P_Sports" runat="server" Text="0"></asp:Label>
                                        +
CDF-
                                <asp:Label ID="P_DEV" runat="server" Text="0"></asp:Label>
                                        +
CR-
                                <asp:Label ID="P_CR" runat="server" Text="0"></asp:Label>
                                        +
PGLIB-
                                <asp:Label ID="P_LIB" runat="server" Text="0"></asp:Label>
                                        +
REF-
                                <asp:Label ID="P_PWF" runat="server" Text="0"></asp:Label>
                                        +
ID-
                                <asp:Label ID="P_ID" runat="server" Text="0"></asp:Label>
                                        +
CYC-
                                <asp:Label ID="P_CYC" runat="server" Text="0"></asp:Label>
                                        +
IEF-
                                <asp:Label ID="P_IEF" runat="server" Text="0"></asp:Label>
                                        +
CM-
                                <asp:Label ID="P_CM" runat="server" Text="0"></asp:Label>
                                        +
PWF-
                                <asp:Label ID="P_PW" runat="server" Text="0"></asp:Label>
                                        +
RED-
                                <asp:Label ID="P_REDCROSS" runat="server" Text="0"></asp:Label>
                                        +
PROS-
                                <asp:Label ID="P_PROS" runat="server" Text="0"></asp:Label>
                                        +
MED-
                                <asp:Label ID="P_MED" runat="server" Text="0"></asp:Label>
                                        &nbsp;&nbsp;
                                <span class="text-success">= [ NON GOVT:
    <asp:Label ID="P_NON_GOVT" runat="server" Text="0"></asp:Label>
                                    ]
                                </span>
                                    </div>

                                    <!-- ROW 3: OTHER FEES -->
                                    <div class="text-danger mb-2">
                                        JBS-
                                <asp:Label ID="P_JBS" runat="server" Text="0"></asp:Label>
                                        +
MIGRATION-
                                <asp:Label ID="P_MIGRATION" runat="server" Text="0"></asp:Label>
                                        +
SELF-
                                <asp:Label ID="P_SELF" runat="server" Text="0"></asp:Label>
                                        +
OTHER-
                                <asp:Label ID="P_OTHER" runat="server" Text="0"></asp:Label>
                                        +
PHD-
                                <asp:Label ID="P_PHD" runat="server" Text="0"></asp:Label>
                                        &nbsp;&nbsp;
                                <span class="text-success">= [ TOTAL- ₹<asp:Label ID="P_TOTAL" runat="server" Text="0"></asp:Label>
                                    ]
                                </span>
                                    </div>

                                    <div>
                                        <span class="text-danger">= [ Balance Amount- ₹<asp:Label ID="lbl_Balance" runat="server" Text="0"></asp:Label>]</span>
                                    </div>

                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-3">
                                    <asp:Image ID="imgStudentPhoto" runat="server" Width="200px" CssClass="img-fluid" onerror="this.src='assets/images/no-image.png';" />
                                </div>
                                <div class="col-md-9">

                                    <div class="row">
                                        <div class="col-sm-2">
                                            <label for="Type" class="form-label">To Be Paid<span class="text-danger">*</span></label>
                                            <asp:TextBox ID="txt_tobepaid" AutoPostBack="true" runat="server" class="form-control" MaxLength="10"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="Enter fees to be paid" ControlToValidate="txt_tobepaid" ValidationGroup="g1" Display="Dynamic" Text="Enter fees to be paid"></asp:RequiredFieldValidator>
                                        </div>
                                        <div class="col-sm-2">
                                            <label for="Type" class="form-label">Balance<span class="text-danger">*</span></label>
                                            <asp:TextBox ID="txt_balance" AutoPostBack="true" runat="server" class="form-control" MaxLength="10"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ForeColor="Red" runat="server" ErrorMessage="Enter fees to be paid" ControlToValidate="txt_balance" ValidationGroup="g1" Display="Dynamic" Text="Enter fees to be paid"></asp:RequiredFieldValidator>
                                        </div>
                                        <div class=" col-md-2">
                                            <label for="Type" class="form-label">Permit By</label>
                                            <asp:DropDownList ID="ddl_verifiedby" runat="server" CssClass="form-control" ValidationGroup="g1">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-md-4">
                                            <asp:Button ID="btn_CalculateFees" runat="server" Text="Calculate Fees" CssClass="btn btn-sm btn-info" OnClick="btn_CalculateFees_Click" />
                                            <asp:Button ID="btn_verify" runat="server" ValidationGroup="g1" Text="Submit" CssClass="btn btn-sm btn-success" OnClick="btn_verify_Click" />
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <asp:Label ID="lbl_error" Font-Size="Large" runat="server" ForeColor="Red"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

