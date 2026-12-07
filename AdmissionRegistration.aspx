<%@ Page Title="Student Registration" Language="C#" MasterPageFile="~/Registration.master" AutoEventWireup="true" CodeFile="AdmissionRegistration.aspx.cs" Inherits="AdmissionRegistration" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
   
            
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
            <div id="dv_app" runat="server">
                <div class="card">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-2 mb-3">
                                <label class="form-label">प्रवेश कक्षा का स्तर (Select Class Type)<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_admissionclasstype" runat="server" class="form-select" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclasstype_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                            <div class="col-sm-2 mb-3">
                                <label class="form-label">पाठ्यक्रम (Course)<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_admissionclass" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged">
                                    <asp:ListItem Text="-- Select Course --" Value=""></asp:ListItem>
                                </asp:DropDownList> 
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ForeColor="Red" ErrorMessage="कृपया पाठ्यक्रम / कक्षा चुनिये" ControlToValidate="ddl_admissionclass" ValidationGroup="g1" Display="Dynamic" InitialValue=""></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-sm-4 mb-3" id="combination" runat="server">
                                <label class="form-label">Select Subject Combination<span class="text-danger">*</span> </label>
                                <asp:DropDownList ID="ddl_combination" class="form-select" runat="server" OnSelectedIndexChanged="ddl_combination_SelectedIndexChanged"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" ForeColor="Red" runat="server" ErrorMessage="Select subject Combination" ControlToValidate="ddl_combination" ValidationGroup="g1" Display="Dynamic" Text="Select subject Combination" InitialValue="0"> </asp:RequiredFieldValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator15" ForeColor="Red" runat="server" ErrorMessage="कृपया A Select Subject Combination चुनिये" ControlToValidate="ddl_combination" ValidationGroup="g1" Display="Dynamic" Text="कृपया  Select Subject Combination चुनिये"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-sm-2 mb-3">
                                <label class="form-label">र्सेमेस्टर (Semester)<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_semester" runat="server" class="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_semester_SelectedIndexChanged">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator19" ForeColor="Red" runat="server" ErrorMessage="कृपया र्सेमेस्टर (semester) प्रविष्ट करें" ControlToValidate="ddl_semester" ValidationGroup="g1" Display="Dynamic" Text="कृपया र्सेमेस्टर (semester) प्रविष्ट करें"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-sm-2 mb-3">
                                <label class="form-label">Student type <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_StudentType" runat="server" Enabled="false" class="form-select" AutoPostBack="True" OnSelectedIndexChanged="ddl_StudentType_SelectedIndexChanged">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator10" ForeColor="Red" runat="server" ErrorMessage="Select Student type" ControlToValidate="ddl_StudentType" ValidationGroup="g1" Display="Dynamic" Text="Select Student type"></asp:RequiredFieldValidator>
                            </div>

                            <div class="col-sm-2 mb-3">
                                <label class="form-label">एबीसी आईडी (ABC ID/APAR ID)<span class="text-danger">*</span></label>
                                <asp:TextBox ID="txt_abcid" runat="server" placeholder="Enter ABC ID/APAR ID" class="form-control" MaxLength="12" AutoPostBack="true" OnTextChanged="txt_abcid_TextChanged"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txt_abcid_FilteredTextBoxExtender" runat="server" Enabled="True" TargetControlID="txt_abcid" ValidChars="0123456789-"></asp:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="कृपया 12 अंकों की ABC ID/APAR ID दर्ज करें" ControlToValidate="txt_abcid" ValidationGroup="g1" Display="Dynamic" Text="कृपया 12 अंकों की ABC ID/APAR ID दर्ज करें"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-sm-2 mb-3">
                                <label class="form-label">छात्र का पूरा नाम (Student Full Name)<span class="text-danger">*</span></label>
                                <asp:TextBox ID="txt_name" runat="server" class="form-control" placeholder="Enter Your Full Name"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txt_name_FilteredTextBoxExtender" runat="server" Enabled="True" TargetControlID="txt_name" ValidChars="abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ">
                                </asp:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator17" ForeColor="Red" runat="server" ErrorMessage="कृपया आवेदक का नाम प्रविष्ट करें" ControlToValidate="txt_name" ValidationGroup="g1" Display="Dynamic" Text="कृपया आवेदक का नाम प्रविष्ट करें"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-sm-2 mb-3">
                                <label class="form-label">पिता का नाम (Father's Name) <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txt_father" runat="server" class="form-select" placeholder="Enter Your Father's Name"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" Enabled="True" TargetControlID="txt_father" ValidChars="abcdefghijklmnopqrstuvwxyz . ABCDEFGHIJKLMNOPQRSTUVWXYZ">
                                </asp:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator8" ForeColor="Red" runat="server" ErrorMessage="कृपया पिता का नाम प्रविष्ट करें" ControlToValidate="txt_father" ValidationGroup="g1" Display="Dynamic" Text="कृपया पिता का नाम प्रविष्ट करें"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-sm-2 mb-3">
                                <label class="form-label">माता का नाम (Mother's Name) <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txt_mother" runat="server" class="form-control" placeholder="Enter Mother's Name"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" Enabled="True" TargetControlID="txt_mother" ValidChars="abcdefghijklmnopqrstuvwxyz . ABCDEFGHIJKLMNOPQRSTUVWXYZ">
                                </asp:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator9" ForeColor="Red" runat="server" ErrorMessage="कृपया माता का नाम प्रविष्ट करें" ControlToValidate="txt_mother" ValidationGroup="g1" Display="Dynamic" Text="कृपया माता का नाम  प्रविष्ट करें"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-sm-2 mb-3">
                                <label class="form-label">लिंग (Gender)<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_gender" runat="server" class="form-select" placeholder="(DD-MM-YYYY)" AutoPostBack="true" OnSelectedIndexChanged="ddl_gender_SelectedIndexChanged"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator32" ForeColor="Red" runat="server" ErrorMessage="कृपया लिंग चुनिये" ControlToValidate="ddl_gender" ValidationGroup="g1" Display="Dynamic" Text="कृपया लिंग चुनिये"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-sm-2 mb-3">
                                <label class="form-label">जन्मतिथि (Date of Birth) <span class="text-danger">*</span> </label>
                                <asp:TextBox ID="txt_dob" runat="server" class="form-control" placeholder=" (DD-MM-YYYY)" MaxLength="10"></asp:TextBox>
                                <asp:CalendarExtender ID="txt_dob_CalendarExtender" runat="server" Enabled="True" TargetControlID="txt_dob" Format="dd-MM-yyyy">
                                </asp:CalendarExtender>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True" TargetControlID="txt_dob" ValidChars="0123456789-">
                                </asp:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" ForeColor="Red" runat="server" ErrorMessage="कृपया जन्मतिथि प्रविष्ट करें" ControlToValidate="txt_dob" ValidationGroup="g1" Display="Dynamic" Text="कृपया जन्मतिथि प्रविष्ट करें"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-sm-2 mb-3">
                                <label class="form-label">ब्लड ग्रुप (Blood Group) <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_bloodgroup" runat="server" class="form-select"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator11" ForeColor="Red" runat="server" ErrorMessage="कृपया ब्लड ग्रुप चुनिये" ControlToValidate="ddl_bloodgroup" ValidationGroup="g1" Display="Dynamic" Text="कृपया ब्लड ग्रुप चुनिये" InitialValue="--Select--"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-sm-2 mb-3">
                                <label class="form-label">वर्ग (Caste)<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_category" runat="server" class="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_category_SelectedIndexChanged"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator12" ForeColor="Red" runat="server" ErrorMessage="कृपया वर्ग चुनिये" ControlToValidate="ddl_category" ValidationGroup="g1" Display="Dynamic" Text="कृपया वर्ग चुनिये" InitialValue="--Select--"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-sm-2 mb-3">
                                <label class="form-label">Caste Certificate<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_categoryClassification" runat="server" class="form-select"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator13" ForeColor="Red" runat="server" ErrorMessage="कृपया वर्ग वर्गीकरण" ControlToValidate="ddl_categoryClassification" ValidationGroup="g1" Display="Dynamic" Text="कृपया वर्ग वर्गीकरण चुनिये" InitialValue="--Select--"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-sm-2 mb-3">
                                <label class="form-label">धर्म (Religion) <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_religion" runat="server" class="form-select"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator16" ForeColor="Red" runat="server" ErrorMessage="कृपया धर्म चुनिये" ControlToValidate="ddl_religion" ValidationGroup="g1" Display="Dynamic" Text="कृपया धर्म चुनिये" InitialValue="--Select--"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-sm-2 mb-3">
                                <label class="form-label">अल्पसंख्यक (Minority) <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_minority" runat="server" class="form-select"></asp:DropDownList>
                            </div>
                            <div class="col-sm-2 mb-3">
                                <label class="form-label">विकलांगता (Handicapped)<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_ph" runat="server" class="form-select"></asp:DropDownList>
                            </div>

                            <div class="col-sm-2 mb-3">
                                <label class="form-label">बी.पी.एल. कार्ड है? (BPL card?)<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_bpl" runat="server" class="form-select"></asp:DropDownList>
                            </div>
                            <div class="col-sm-2 mb-3">
                                <label class="form-label">छ.ग. के निवासी है? (Domicile of CG?) <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_domicile" runat="server" class="form-select"></asp:DropDownList>
                            </div>
                            <div class="col-sm-2 mb-3">
                                <label class="form-label">वैवाहिक स्तिथि (Marital Status) <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_marital" runat="server" class="form-select"></asp:DropDownList>
                            </div>
                            <div class="col-sm-2 mb-3" runat="server" id="dv_password">
                                <label class="form-label">पासवर्ड बनाएं (Create Password)<span class="text-danger">*</span></label>
                                <asp:TextBox ID="txt_password" runat="server" TextMode="Password" placeholder="Create Your Password " class="form-control"></asp:TextBox>
                                <asp:Label ID="lbl_password" Visible="false" runat="server" Font-Bold="true" ForeColor="Green"></asp:Label>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator18" ForeColor="Red" runat="server" ErrorMessage="कृपया पासवर्ड प्रविष्ट करें" ControlToValidate="txt_password" ValidationGroup="g1" Display="Dynamic" Text="कृपया पासवर्ड प्रविष्ट करें"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-sm-2 mb-3" runat="server" id="dv_repassword">
                                <label class="form-label">पासवर्ड की पुष्टि (Confirm Password)<span class="text-danger">*</span></label>
                                <asp:TextBox ID="txt_repassword" runat="server" TextMode="Password" placeholder="Re-enter Password" class="form-control"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator20" ForeColor="Red" runat="server" ErrorMessage="कृपया पासवर्ड दोबारा प्रविष्ट करें" ControlToValidate="txt_repassword" ValidationGroup="g1" Display="Dynamic" Text="कृपया पासवर्ड दोबारा प्रविष्ट करें"></asp:RequiredFieldValidator>
                                <asp:CompareValidator ID="CompareValidator1" runat="server" ForeColor="Red" ErrorMessage="Both Password are not Same" ControlToValidate="txt_repassword" ControlToCompare="txt_password" ValidationGroup="g1" Display="Dynamic" Text="Both Password are not Same"></asp:CompareValidator>
                            </div>
                        </div>
                        <div class="row mb-2 mb-3" runat="server" id="dv_feesdetails">
                            <div class="col-sm-12 text-danger">
                                <asp:Label runat="server" ID="lbl_id"></asp:Label>, Form Done-<asp:Label runat="server" ID="lbl_form_done"></asp:Label>, Fees Done-<asp:Label runat="server" ID="lbl_fees_done"></asp:Label><br />
                            </div>
                        </div>
                        <div class="row justify-content-end align-content-center">
                            <div class="col-sm-2">
                                <asp:Button ID="btnAlreadyLogin" runat="server" Text="Already Registered? Login Here" CssClass="btn btn-sm btn-info" Visible="false" OnClick="btnAlreadyLogin_Click" />
                                <asp:Label ID="notallowed" runat="server" ForeColor="Red" Font-Size="Large" Visible="false"></asp:Label>
                                <asp:Button ID="btn_print" runat="server" Text="Print Your Application Form" Visible="false" class="btn btn-sm btn-primary" OnClick="btn_print_Click" />
                            </div>

                            <div class=" col-sm-2 text-center">
                                <asp:Button ID="btn_submit" runat="server" Text="Sing up" class="btn btn-sm btn-success" ValidationGroup="g1" OnClick="btn_submit_Click" />

                                 
                            </div>
                            <div class="col-sm-3 text-center">
                                Already Registered? <b>
                                    <asp:LinkButton ID="btnBackToLogin" runat="server" OnClick="btnBackToLogin_Click">Back to Login</asp:LinkButton></b>
                            </div>
                        </div>
                    </div>
                </div>
            </div> 
</asp:Content>
