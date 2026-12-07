<%@ Page Title="Admission Edit Personal Details" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="AdmissionEditPersonalDetailsByAdmin.aspx.cs" Inherits="AdmissionEditPersonalDetailsByAdmin" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor" TagPrefix="cc1" %>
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
                            <h1 class="page-title">Edit Regular Student's Personal Details By Super Admin</h1>
                            <div class="text-secondary mt-1">
                                <asp:Label ID="lbl_msg" runat="server" Font-Size="Large" ForeColor="#339933"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body">
                    <div class="row mb-2">

                        <div class="mb-3 col-sm-2">
                            <label for="Type" class="form-label">Type<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_admissionclasstypeadmin" runat="server" class="form-select  mb-3 fs-10" AutoPostBack="true" OnSelectedIndexChanged="ddl_admissionclasstypeadmin_SelectedIndexChanged"></asp:DropDownList>
                        </div>

                        <div class="mb-3 col-sm-2">
                            <label for="Type" class="form-label">Select Course<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_admissionclassadmin" runat="server" class="form-select mb-3 " AutoPostBack="true"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please Select Any Course" ControlToValidate="ddl_admissionclassadmin" InitialValue="0" ValidationGroup="g1" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>

                        <div class="mb-3 col-sm-1">
                            <label for="Type" class="form-label">Semester<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_part" runat="server" class="form-select mb-3 " AutoPostBack="true">
                                <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                <asp:ListItem Text="3" Value="3"></asp:ListItem>
                                <asp:ListItem Text="5" Value="5"></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="mb-3 col-sm-2">
                            <label for="Type" class="form-label">Admitted<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_admitted" runat="server" class="form-select mb-3 " AutoPostBack="true">
                                <asp:ListItem Text="YES" Value="YES"></asp:ListItem>
                                <asp:ListItem Text="NO" Value="NO"></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="mb-3 col-sm-2">
                            <label class="form-label">ABC ID <span class="text-danger">(Optional)</span></label>
                            <asp:TextBox type="text" name="invityname" ID="txt_searchAbcId" runat="server" class="form-control mb-3 " minlength="2"></asp:TextBox>
                        </div>

                        <div class="mb-3 col-sm-3">
                            <label class="form-label">Registration Number <span class="text-danger">(Optional)</span></label>
                            <asp:TextBox type="text" name="invityname" ID="txt_searchRegistrationId" runat="server" class="form-control mb-3 " placeholder="Enter Student Name" minlength="2"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row justify-content-end">
                        <div class="col-sm-1">
                            <asp:Button ID="btnsearch" runat="server" Text="SEARCH" CssClass="btn btn-sm btn-primary mb-3" OnClick="btnsearch_Click" />
                        </div>
                    </div>
                </div>

                <div class="row p-1" id="div_studentlist" runat="server">
                    <div class="col-md-12">
                        <div id="advanced-table">
                            <div class="table-responsive" style="width: 100%; font-size: 11px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                                <asp:GridView ID="grid_record" runat="server" CssClass="table table-vcenter table-bordered table-selectable p-0" HeaderStyle-CssClass="bg-azure-lt text-white" DataKeyNames="REGISTRATION_TYPE, COURSE_ID, REGISTRATION_ID" Width="100%" AutoGenerateColumns="False" EnableModelValidation="True">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SN">
                                            <HeaderStyle CssClass="bg-azure-lt text-white text-center" />
                                            <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="REGISTRATION_ID" HeaderText="REG_ID"></asp:BoundField>
                                        <asp:BoundField DataField="STUDENT_NAME" HeaderText="STUDENT NAME"></asp:BoundField>
                                        <asp:BoundField DataField="FATHERNAME" HeaderText="FATHER NAME"></asp:BoundField>
                                        <asp:BoundField DataField="ADMISSION_NUMBER" HeaderText="ADMISSION_NUMBER"></asp:BoundField>
                                        <asp:BoundField DataField="ABC_ID" HeaderText="ABC ID"></asp:BoundField>
                                        <asp:BoundField DataField="PASSWORD" HeaderText="PASSWORD"></asp:BoundField>
                                        <asp:BoundField DataField="GENDER" HeaderText="GENDER"></asp:BoundField>
                                        <asp:BoundField DataField="CATEGORY" HeaderText="CATEGORY"></asp:BoundField>
                                        <asp:BoundField DataField="MOTHERNAME" HeaderText="MOTHER NAME" Visible="false"></asp:BoundField>
                                        <asp:BoundField DataField="ROLL_NUMBER" HeaderText="ROLL_NUMBER" Visible="false"></asp:BoundField>
                                        <asp:TemplateField HeaderText="Edit" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgbtn_edit" runat="server" ImageUrl="~/Images/edit.png" Style="height: 16px" OnClick="imgbtn_edit_Click" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>

            </div>

            <div id="dv_edit" class="p-o" runat="server" visible="false">
                <div class="card mb-3 mx-2">
                    <div class="card-header">
                        <div class="col-8">
                            <h2 class="card-title">Student All Details</h2>
                        </div>
                        <div class="col-4 text-end align-content-center g-3">
                            <a href='<%= "AdmissionEditAcademicDetaisByAdmin.aspx?rid=" + lbl_id.Text %>' class="btn btn-sm btn-primary mb-2">Academic Details</a>

                            <a href="AdmissionEditPersonalDetailsByAdmin.aspx" class="btn btn-sm btn-warning mb-2">Reset</a>

                        </div>
                    </div>
                </div>

                <div class="card mb-3 mx-2">
                    <div class="card-header">
                        <div>
                            <h2 class="card-title">Course Details</h2>
                        </div>
                    </div>
                    <div class="card-body">
                        <div class=" row">
                            <div class="col-sm-3">
                                <label class="form-label">प्रवेश कक्षा का स्तर (Select Class Type)<span class="text-danger">*</span></label>
                                <asp:Label runat="server" ID="lblRegistrationType" Visible="false">Registration Type -</asp:Label>
                                <asp:DropDownList ID="ddl_admissionclasstype" runat="server" Enabled="false" class="form-select" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclasstype_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                            <div class="col-sm-2">
                                <label class="form-label">पाठ्यक्रम (Course)<span class="text-danger">*</span></label>
                                <asp:Label ID="lblAdmissionClass" runat="server" Visible="false">Course - </asp:Label>
                                <asp:DropDownList ID="ddl_admissionclass" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator20" ForeColor="Red" runat="server" ErrorMessage="कृपया पाठ्यक्रम / कक्षा  चुनिये" ControlToValidate="ddl_admissionclass" ValidationGroup="g1" Display="Dynamic" Text="कृपया पाठ्यक्रम / कक्षा  चुनिये" InitialValue="0"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-sm-2">
                                <label class="form-label">र्सेमेस्टर (Semester)<span class="text-danger">*</span></label>
                                <asp:Label ID="lblSemester" runat="server" Visible="false">Semester - </asp:Label>
                                <asp:DropDownList ID="ddl_semester" runat="server" CssClass="form-select">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator21" ForeColor="Red" runat="server" ErrorMessage="कृपया र्सेमेस्टर (semester) प्रविष्ट करें" ControlToValidate="ddl_semester" ValidationGroup="g1" Display="Dynamic" Text="कृपया र्सेमेस्टर (semester) प्रविष्ट करें"></asp:RequiredFieldValidator>
                            </div>

                            <div class="col-sm-3" runat="server" id="dvCombination">
                                <label class="form-label ">Subject Combination<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_combinationSubject" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_combinationSubject_SelectedIndexChanged"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator19" ForeColor="Red" runat="server" ErrorMessage="Select subject Combination" ControlToValidate="ddl_combinationSubject" ValidationGroup="g1" Display="Dynamic" Text="Select subject Combination" InitialValue="0"></asp:RequiredFieldValidator>
                                <span class="form-bar"></span>
                            </div>
                            <div class="col-sm-2" runat="server" id="PastUGCollege">
                                <label class="form-label ">Past College<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_Pastcollege" runat="server" CssClass="form-select mb-2">
                                    <asp:ListItem> -- select --</asp:ListItem>
                                    <asp:ListItem>Indira Gandhi Government P.G. College</asp:ListItem>
                                    <asp:ListItem> Other College </asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator23" ForeColor="Red" runat="server" ErrorMessage="Select subject Combination" ControlToValidate="ddl_Pastcollege" ValidationGroup="g1" Display="Dynamic" Text="Select subject Combination" InitialValue="0"></asp:RequiredFieldValidator>
                            </div>

                        </div>
                    </div>
                </div>

                <div class="card mb-2 mx-2" id="divFees" runat="server">
                    <div class="card-body py-2 px-2">
                        <div class="d-flex flex-wrap gap-1 small">

                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">TF</span>
                                <asp:Label ID="lblTF" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">LAB</span>
                                <asp:Label ID="lblLAB" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">AD</span>
                                <asp:Label ID="lblAD" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">ST</span>
                                <asp:Label ID="lblST" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">UNI</span>
                                <asp:Label ID="lblUNI" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">AF</span>
                                <asp:Label ID="lblPF" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">SG</span>
                                <asp:Label ID="lblAF" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">PBF</span>
                                <asp:Label ID="lblPBF" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">Sports</span>
                                <asp:Label ID="lblSports" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">CDF</span>
                                <asp:Label ID="lblDEV" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">CR</span>
                                <asp:Label ID="lblCR" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">PGLIB</span>
                                <asp:Label ID="lblLIB" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">REF</span>
                                <asp:Label ID="lblPWF" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">ID</span>
                                <asp:Label ID="lblID" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">CYC</span>
                                <asp:Label ID="lblCYC" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">IEF</span>
                                <asp:Label ID="lblIEF" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">CM</span>
                                <asp:Label ID="lblCM" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">PWF</span>
                                <asp:Label ID="lblPW" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">RED</span>
                                <asp:Label ID="lblRED" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">PROS</span>
                                <asp:Label ID="lblPROS" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">MED</span>
                                <asp:Label ID="lblMED" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">JBS</span>
                                <asp:Label ID="lblJBS" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">SELF</span>
                                <asp:Label ID="lblSELF" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 72px;">
                                <span class="text-muted d-block" style="font-size: 11px;">MIGRATION</span>
                                <asp:Label ID="lblMIGRATION" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">OTHER</span>
                                <asp:Label ID="lblOTHER" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>
                            <div class="border rounded px-2 py-1 text-center" style="min-width: 52px;">
                                <span class="text-muted d-block" style="font-size: 11px;">PHD</span>
                                <asp:Label ID="lblPHD" runat="server" CssClass="fw-semibold"></asp:Label>
                            </div>

                        </div>

                        <hr class="my-1" />

                        <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 small">
                            <asp:Label ID="lbl_feesdetails" runat="server" CssClass="text-muted"></asp:Label>
                            <span class="fw-bold">Total: ₹
                        <asp:Label ID="lblTotal" runat="server"></asp:Label></span>
                        </div>
                    </div>
                </div>

                <div class="card mb-3  mx-2" runat="server" id="dvPersonalDetails">
                    <div class="card-header">
                        <div>
                            <h2 class="card-title">Personal Details</h2>
                            <div class="text-secondary mt-1">
                                <strong>Registration Id - </strong>
                                <asp:Label runat="server" ID="lbl_id" CssClass="text-c-green"></asp:Label>
                                <asp:Label runat="server" ID="lblCourseId" Visible="false"></asp:Label>
                                <asp:Label runat="server" ID="lblCombination"></asp:Label>
                            </div>

                        </div>
                    </div>
                    <div class="card-body">
                        <div class="row mb-3">
                            <div class="col-sm-3">
                                <label class="form-label ">Student Name<span class="text-danger">*</span></label>
                                <asp:Label ID="Label2" runat="server" Visible="false"></asp:Label>
                                <asp:Label ID="Label3" runat="server" Visible="false"></asp:Label>
                                <asp:TextBox ID="txt_name" runat="server" CssClass="form-control" minlength="3" required="required"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="txt_name_FilteredTextBoxExtender" runat="server" Enabled="True" TargetControlID="txt_name" ValidChars="abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ">
                                </asp:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator17" ForeColor="Red" runat="server" ErrorMessage="कृपया आवेदक का नाम प्रविष्ट करें" ControlToValidate="txt_name" ValidationGroup="g1" Display="Dynamic" Text="कृपया आवेदक का नाम प्रविष्ट करें"></asp:RequiredFieldValidator>

                            </div>

                            <div class="col-sm-3">
                                <label class="form-label ">Father's Name<span class="text-danger">*</span></label>
                                <asp:Label ID="Label12" runat="server" Visible="false"></asp:Label>
                                <asp:Label ID="Label13" runat="server" Visible="false"></asp:Label>
                                <asp:TextBox ID="txt_father" runat="server" CssClass="form-control" minlength="3" required="required"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" Enabled="True" TargetControlID="txt_father" ValidChars="abcdefghijklmnopqrstuvwxyz . ABCDEFGHIJKLMNOPQRSTUVWXYZ">
                                </asp:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator8" ForeColor="Red" runat="server" ErrorMessage="कृपया पिता का नाम प्रविष्ट करें" ControlToValidate="txt_father" ValidationGroup="g1" Display="Dynamic" Text="कृपया पिता का नाम प्रविष्ट करें"></asp:RequiredFieldValidator>
                            </div>

                            <div class="col-sm-3">
                                <label class="form-label ">Mother's Name<span class="text-danger">*</span></label>
                                <asp:Label ID="Label14" runat="server" Visible="false"></asp:Label>
                                <asp:Label ID="Label15" runat="server" Visible="false"></asp:Label>
                                <asp:TextBox ID="txt_mother" runat="server" CssClass="form-control" minlength="3" required="required"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" Enabled="True" TargetControlID="txt_mother" ValidChars="abcdefghijklmnopqrstuvwxyz . ABCDEFGHIJKLMNOPQRSTUVWXYZ">
                                </asp:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator9" ForeColor="Red" runat="server" ErrorMessage="कृपया माता का नाम प्रविष्ट करें" ControlToValidate="txt_mother" ValidationGroup="g1" Display="Dynamic" Text="कृपया माता का नाम  प्रविष्ट करें"></asp:RequiredFieldValidator>
                            </div>

                            <div class="col-sm-3">
                                <label class="form-label">Gender<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_gender" runat="server" CssClass="form-select">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator32" ForeColor="Red" runat="server" ErrorMessage="कृपया लिंग चुनिये" ControlToValidate="ddl_gender" ValidationGroup="g1" Display="Dynamic" Text="कृपया लिंग चुनिये" InitialValue="0"></asp:RequiredFieldValidator>
                                <span class="form-bar"></span>
                            </div>
                        </div>

                        <div class="row mb-3">
                            <div class="col-sm-3">
                                <label class="form-label ">DOB<span class="text-danger">*</span> (DD-MM-YYYY)</label>
                                <asp:TextBox ID="txt_dob" runat="server" CssClass="form-control" minlength="3" required="required"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True" TargetControlID="txt_dob" ValidChars="0123456789-">
                                </asp:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ForeColor="Red" runat="server" ErrorMessage="कृपया जन्मतिथि प्रविष्ट करें" ControlToValidate="txt_dob" ValidationGroup="g1" Display="Dynamic" Text="कृपया जन्मतिथि प्रविष्ट करें"></asp:RequiredFieldValidator>
                            </div>

                            <div class="col-sm-3">
                                <label class="form-label ">Category<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_category" runat="server" CssClass="form-select">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ForeColor="Red" runat="server" ErrorMessage="कृपया वर्ग चुनिये" ControlToValidate="ddl_category" ValidationGroup="g1" Display="Dynamic" Text="कृपया वर्ग चुनिये" InitialValue="Select (चुनिये)"></asp:RequiredFieldValidator>
                                <span class="form-bar"></span>
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label ">Caste Certificate<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_categoryClassification" runat="server" class="form-select">
                                    <asp:ListItem Text="Select (चुनिये)" Value="" />
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator15" ForeColor="Red" runat="server" ErrorMessage="कृपया वर्ग वर्गीकरण" ControlToValidate="ddl_categoryClassification" ValidationGroup="g1" Display="Dynamic" Text="कृपया वर्ग वर्गीकरण चुनिये" InitialValue=""> </asp:RequiredFieldValidator>
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label ">अल्पसंख्यक (Minority)<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_minority" runat="server" AutoPostBack="True" CssClass="form-select">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ForeColor="Red" runat="server" ErrorMessage="कृपया अल्पसंख्यक चुनिये" ControlToValidate="ddl_minority" ValidationGroup="g1" Display="Dynamic" Text="कृपया अल्पसंख्यक चुनिये" InitialValue="Select"></asp:RequiredFieldValidator>
                                <span class="form-bar"></span>
                            </div>
                        </div>

                        <div class="row mb-3">
                            <div class="col-sm-3">
                                <label class="form-label ">धर्म (Religion)<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_religion" runat="server" AutoPostBack="True" CssClass="form-select">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator10" ForeColor="Red" runat="server" ErrorMessage="कृपया धर्म चुनिये" ControlToValidate="ddl_religion" ValidationGroup="g1" Display="Dynamic" Text="कृपया धर्म चुनिये" InitialValue="Select"></asp:RequiredFieldValidator>
                                <span class="form-bar"></span>
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label ">ब्लड ग्रुप (Blood Group)<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_bloodgroup" runat="server" AutoPostBack="True" CssClass="form-select">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" ForeColor="Red" runat="server" ErrorMessage="कृपया ब्लड ग्रुप चुनिये" ControlToValidate="ddl_bloodgroup" ValidationGroup="g1" Display="Dynamic" Text="कृपया ब्लड ग्रुप चुनिये" InitialValue="Select (चुनिये"></asp:RequiredFieldValidator>
                                <span class="form-bar"></span>
                            </div>

                            <div class="col-sm-3">
                                <label class="form-label ">Handicapped (विकलांगता) <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_ph" runat="server" AutoPostBack="True" CssClass="form-select">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator11" ForeColor="Red" runat="server" ErrorMessage="कृपया विकलांगता चुनिये" ControlToValidate="ddl_ph" ValidationGroup="g1" Display="Dynamic" Text="कृपया विकलांगता चुनिये" InitialValue="Select"></asp:RequiredFieldValidator>
                                <span class="form-bar"></span>
                            </div>

                            <div class="col-sm-3">
                                <label class="form-label ">बी.पी.एल. कार्ड है? <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_bpl" runat="server" AutoPostBack="True" CssClass="form-select">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator12" ForeColor="Red" runat="server" ErrorMessage="कृपया बी.पी.एल. कार्ड चुनिये" ControlToValidate="ddl_bpl" ValidationGroup="g1" Display="Dynamic" Text="कृपया बी.पी.एल. कार्ड चुनिये" InitialValue="Select"></asp:RequiredFieldValidator>
                                <span class="form-bar"></span>
                            </div>

                        </div>

                        <div class="row mb-3">
                            <div class="col-sm-3">
                                <label class="form-label ">वैवाहिक स्तिथि (Marital Status)<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_marital" runat="server" AutoPostBack="True" CssClass="form-select">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator14" ForeColor="Red" runat="server" ErrorMessage="कृपया वैवाहिक स्तिथि चुनिये" ControlToValidate="ddl_marital" ValidationGroup="g1" Display="Dynamic" Text="कृपया वैवाहिक स्तिथि चुनिये" InitialValue="Select"></asp:RequiredFieldValidator>
                                <span class="form-bar"></span>
                            </div>

                            <div class="col-sm-6">
                                <label class="form-label ">छ.ग. के स्थायी निवासी है? (Domicile of CG?)<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_domicile" runat="server" AutoPostBack="True" CssClass="form-select"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator16" ForeColor="Red" runat="server" ErrorMessage="कृपया छ.ग. के स्थायी निवासी स्तिथि चुनिये" ControlToValidate="ddl_domicile" ValidationGroup="g1" Display="Dynamic" Text="कृपया छ.ग. के स्थायी निवासी स्तिथि चुनिये" InitialValue="Select"></asp:RequiredFieldValidator>
                                <span class="form-bar"></span>
                            </div>

                            <div class="col-sm-3">
                                <label class="form-label ">पिछली परीक्षा का माध्यम (Medium)<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_medium" runat="server" AutoPostBack="True" CssClass="form-select">
                                    <asp:ListItem Value="Hindi">Hindi</asp:ListItem>
                                    <asp:ListItem Value="English">English</asp:ListItem>
                                </asp:DropDownList>
                                <span class="form-bar"></span>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="card mb-3 mx-2" runat="server" id="dvContact">
                    <div class="card-header">
                        <div>
                            <h2 class="card-title">Contact Details </h2>
                            <div class="text-secondary mt-1">
                            </div>

                        </div>
                    </div>
                    <div class="card-body">
                        <div class="row mb-3">
                            <div class="  col-sm-4">
                                <label class="form-label ">12 अंको का आधार नंबर <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txt_aadharnumber" runat="server" class="form-control" MaxLength="12" required="required"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" Enabled="True" TargetControlID="txt_aadharnumber" ValidChars="0123456789">
                                </asp:FilteredTextBoxExtender>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ErrorMessage="कृपया 12 अंको का आधार नं. प्रविष्ट करें" ControlToValidate="txt_aadharnumber" ValidationExpression="\d{12}" ValidationGroup="g1" Display="Dynamic"></asp:RegularExpressionValidator>
                            </div>

                            <div class="  col-sm-4">
                                <label class="form-label ">ई-मेल (E-mail)<span class="text-danger">*</span></label>
                                <asp:TextBox ID="txt_emailid" runat="server" class="form-control" TextMode="Email" required="required"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="कृपया सही ईमेल आईडी प्रविष्ट करें" ValidationGroup="g1" ControlToValidate="txt_emailid" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ForeColor="Red" runat="server" ErrorMessage="कृपया अपना ई-मेल प्रविष्ट करें" ControlToValidate="txt_emailid" ValidationGroup="g1" Display="Dynamic" Text="कृपया अपना ई-मेल प्रविष्ट करें"></asp:RequiredFieldValidator>
                            </div>

                            <div class="  col-sm-4">
                                <label class="form-label ">मोबाइल नं. (Whatsapp Mobile No.)<span class="text-danger">*</span></label>
                                <asp:TextBox ID="txt_mobile" runat="server" class="form-control" MaxLength="10" required="required"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" Enabled="True" TargetControlID="txt_mobile" ValidChars="0123456789">
                                </asp:FilteredTextBoxExtender>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ErrorMessage="कृपया 10 अंको का मोबाइल नं. प्रविष्ट करें" ControlToValidate="txt_mobile" ValidationExpression="\d{10}" ValidationGroup="g1" Display="Dynamic"></asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator13" ForeColor="Red" runat="server" ErrorMessage="कृपया मोबाईल नंबर प्रविष्ट करें" ControlToValidate="txt_mobile" ValidationGroup="g1" Display="Dynamic" Text="कृपया मोबाईल नंबर प्रविष्ट करें"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <%--स्थायी पता Permanent Address--%>
                        <div class="row mb-3">
                            <div class="  col-sm-12">
                                <label><span class="text-danger">स्थायी पता Permanent Address</span></label>
                            </div>
                            <div class="  col-sm-8">
                                <label class="form-label ">पत्र व्यव्हार का पूर्ण पता (Address) <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txt_address" runat="server" class="form-control" required="required"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" Enabled="True" TargetControlID="txt_address" ValidChars="abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ -/.,()[] 0123456789">
                                </asp:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" ForeColor="Red" runat="server" ErrorMessage="कृपया पत्र व्यव्हार का पूर्ण पता प्रविष्ट करें" ControlToValidate="txt_address" ValidationGroup="g1" Display="Dynamic" Text="कृपया पत्र व्यव्हार का पूर्ण पता प्रविष्ट करें"></asp:RequiredFieldValidator>
                            </div>

                            <div class="  col-sm-2">
                                <label class="form-label ">जिला (District)<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_district" runat="server" AutoPostBack="True" CssClass="form-select">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator34" ForeColor="Red" runat="server" ErrorMessage="Select District" ControlToValidate="ddl_district" ValidationGroup="g1" Display="Dynamic" Text="Select District" InitialValue="0"></asp:RequiredFieldValidator>
                                <span class="form-bar"></span>
                            </div>

                            <div class="  col-sm-2">
                                <label class="form-label ">पिन कोड (Pin Code)<span class="text-danger">*</span></label>
                                <asp:TextBox ID="txt_pincode" runat="server" class="form-control" TextMode="Number" MaxLength="6" required="required"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator29" ForeColor="Red" runat="server" ErrorMessage="Enter Pin Code" ControlToValidate="txt_pincode" ValidationGroup="g1" Display="Dynamic" Text="Enter Pin Code"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="rev_pincode" runat="server" ControlToValidate="txt_pincode" ValidationExpression="^\d{6}$" ForeColor="Red" ErrorMessage="Pin Code must be 6 digits" Display="Dynamic" Text="Pin Code must be exactly 6 digits" ValidationGroup="g1"></asp:RegularExpressionValidator>
                                <span class="form-bar"></span>
                            </div>

                        </div>


                        <%--स्थानीय पता Local Address--%>
                        <div class="row mb-2">
                            <div class="col-sm-12">
                                <label for="exampleFormControlInput1" class="form-label mb-2 fs-13 text-danger font-w500">स्थानीय पता Local Address</label>
                                <asp:CheckBox runat="server" Text=" Same as Permanent Address" Font-Bold="true" AutoPostBack="true" OnCheckedChanged="chk_same_as_permanent_CheckedChanged" ID="chk_same_as_permanent" CssClass="checkbox checkbox-primary checkbox-inline text-primary" /><br />
                            </div>
                        </div>

                        <div class="row mb-3">
                            <div class="col-sm-8">
                                <label class="form-label ">पत्र व्यव्हार का पूर्ण पता (Address)<span class="text-danger">*</span></label>
                                <asp:TextBox ID="txt_localaddress" runat="server" class="form-control" required="required"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" Enabled="True" TargetControlID="txt_localaddress" ValidChars="abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ -/.,()[] 0123456789">
                                </asp:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator18" ForeColor="Red" runat="server" ErrorMessage="कृपया पत्र व्यव्हार का पूर्ण पता प्रविष्ट करें" ControlToValidate="txt_localaddress" ValidationGroup="g1" Display="Dynamic" Text="कृपया पत्र व्यव्हार का पूर्ण पता प्रविष्ट करें"></asp:RequiredFieldValidator>
                                <span class="form-bar"></span>
                            </div>

                            <div class="col-sm-2">
                                <label class="form-label ">जिला (District) <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_localdistrict" runat="server" AutoPostBack="True" CssClass="form-select">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator22" ForeColor="Red" runat="server" ErrorMessage="Select District" ControlToValidate="ddl_localdistrict" ValidationGroup="g1" Display="Dynamic" Text="Select District" InitialValue="0"></asp:RequiredFieldValidator>
                                <span class="form-bar"></span>
                            </div>


                            <div class="  col-sm-2">
                                <label class="form-label ">पिन कोड (Pin Code)<span class="text-danger">*</span></label>
                                <asp:TextBox ID="txt_localpincode" runat="server" class="form-control" TextMode="Number" MaxLength="6" required="required"></asp:TextBox>
                                <span class="form-bar"></span>
                            </div>

                        </div>
                        <div class="row mb-3 alert alert-info alert-dismissible" role="alert">
                            <div class="alert-icon"> 
                                <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" focusable="false" class="icon alert-icon">
                                    <path d="M3 12a9 9 0 1 0 18 0a9 9 0 0 0 -18 0" />
                                    <path d="M12 9h.01" />
                                    <path d="M11 12h1v4h1" />
                                </svg>
                            </div>
                            <div>
                                <h3 class="alert-heading">Just a quick note!</h3>
                                <div class="alert-description">Admins can edit a student's personal  details on this page. Before submitting, please carefully review all information and ensure that the details are correct and accurate.</div>
                            </div>
                            <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="close"></button>
                        </div>
                        <div class="row mb-3">
                            <div class="col-md-4">
                                <asp:Label runat="server" ID="lblMsg" ForeColor="Red"></asp:Label>
                            </div>
                            <div class="col-sm-2">
                                <asp:Button ID="btn_submit" runat="server" Text="Update" class="btn btn-sm btn-success" ValidationGroup="g1" OnClick="btn_submit_Click" />
                            </div>
                            <div class="  col-sm-2">
                                <asp:Label ID="notallowed" runat="server" ForeColor="Red" Font-Size="Large" Visible="false"></asp:Label>
                            </div>
                            <div class="col-sm-2">
                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ShowSummary="False" ValidationGroup="g1" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
