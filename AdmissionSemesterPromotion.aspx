<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="AdmissionSemesterPromotion.aspx.cs" Inherits="AdmissionSemesterPromotion" %>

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
                            <h1 class="page-title">Admission Semester Promotion</h1>
                            <div class="text-danger mt-1">Please be careful while clicking on Promote button</div>

                            <div class="text-danger mt-1">
                                <asp:Label runat="server" Font-Size="Large" ID="lbl_message" ForeColor="Red"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body">
                    <div class=" row">
                        <div class="mb-3 col-sm-2">
                            <label class="form-label">
                                Type<span class="text-danger">*</span><asp:Label runat="server" ID="Label1"></asp:Label>
                            </label>
                            <asp:DropDownList ID="ddl_admissionclasstype" runat="server" class="form-select" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclasstype_SelectedIndexChanged"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="कृपया पाठ्यक्रम / कक्षा  चुनिये" ControlToValidate="ddl_admissionclasstype" ValidationGroup="g1" Display="Dynamic" Text="कृपया पाठ्यक्रम / कक्षा  चुनिये" InitialValue="0"></asp:RequiredFieldValidator>
                        </div>

                        <div class="mb-3 col-sm-2">
                            <label class="form-label">Course <span class="text-danger">*</span><asp:Label runat="server" ID="lblRegistrationType"></asp:Label></label>
                            <asp:DropDownList ID="ddl_admissionclass" runat="server" CssClass="form-select" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ForeColor="Red" runat="server" ErrorMessage="कृपया पाठ्यक्रम / कक्षा  चुनिये" ControlToValidate="ddl_admissionclass" ValidationGroup="g1" Display="Dynamic" Text="कृपया पाठ्यक्रम / कक्षा  चुनिये" InitialValue="0"></asp:RequiredFieldValidator>
                        </div>

                        <div class="mb-3 col-sm-3">
                            <label class="form-label">Subject Combination <span class="text-danger"></span></label>
                            <asp:DropDownList ID="ddl_combination" runat="server" CssClass="form-select" AutoPostBack="True"></asp:DropDownList>
                        </div>

                        <div class="mb-3 col-sm-2">
                            <label class="form-label">Semester<span class="text-danger">*</span> </label>
                            <asp:DropDownList ID="ddl_part" runat="server" CssClass="form-select" AutoPostBack="True"></asp:DropDownList>
                        </div>

                        <div class="mb-3 col-sm-2">

                            <asp:Label ID="lbl_id" runat="server" Visible="false"></asp:Label>
                            <label class="form-label">Due Date<span class="text-danger">*</span> (DD-MM-YYYY)</label>
                            <asp:TextBox ID="txt_duedate" runat="server" class="form-control" placeholder="Please Enter Section " ValidationGroup="g1"></asp:TextBox>
                            <asp:CalendarExtender ID="txt_dob_CalendarExtender" runat="server" Enabled="True" TargetControlID="txt_duedate" Format="dd-MM-yyyy">
                            </asp:CalendarExtender>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True" TargetControlID="txt_duedate" ValidChars="0123456789-">
                            </asp:FilteredTextBoxExtender>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" ForeColor="Red" runat="server" ErrorMessage="Enter Fees Due Date" ControlToValidate="txt_duedate" ValidationGroup="g1add" Display="Dynamic" Text="Enter Fees Due Date"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="row justify-content-end">
                        <div class="mb-3 col-sm-4 ">

                            <asp:Button ID="btn_Search" runat="server" Text="Search" CssClass="btn btn-sm btn-success mb-3" OnClick="btn_Search_Click" ValidationGroup="g1" />&nbsp; &nbsp; &nbsp;
        <asp:Button ID="btn_promote" runat="server" Text="Promote to Next Semester" CssClass="btn btn-sm btn-info mb-3" OnClick="btn_promote_Click" />
                        </div>
                    </div>
                    <div class="row">
                        <div class="mb-3 col-md-12">
                            <span class="text-muted text-danger">Note: Those student who have pending balance or have duplicate admission number they are not eligible to promote</span>
                            <asp:Label ID="lblTotal" runat="server" CssClass="badge bg-primary"></asp:Label>
                            <asp:Label ID="lblEligible" runat="server" CssClass="badge bg-success"></asp:Label>
                            <asp:Label ID="lblNotEligible" runat="server" CssClass="badge bg-danger"></asp:Label>
                        </div>
                    </div>
                    <div class="row justify-content-end">
                        <div class="mb-3 col-sm-2 ">
                            <asp:Button ID="btnExportExcel" runat="server" Text="Export to Excel" CssClass="btn btn-sm btn-warning mb-3" OnClick="btnExportExcel_Click" />
                        </div>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row">
                        <div class="col-12">
                            <div class="col-12">
                                <div id="advanced-table">
                                    <div class="table-responsive" style="width: 100%; font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                                        <asp:GridView runat="server" ID="gv_admission" DataKeyNames="REGISTRATION_ID"
                                            OnRowDataBound="gv_admission_RowDataBound"
                                            CssClass="table table-vcenter table-selectable p-5"
                                            HeaderStyle-CssClass="bg-azure-lt text-white"
                                            AutoGenerateColumns="False" Width="100%">

                                            <Columns>
                                                <asp:TemplateField HeaderText="SN">
                                                    <HeaderStyle CssClass="bg-azure-lt text-white text-center" />
                                                    <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="CHOOSE">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chk_promote" class="checkbox-inline" runat="server" Text="Choose"></asp:CheckBox>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Left" />
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="ADMISSION_NUMBER" HeaderText="ADM_NO"></asp:BoundField>
                                                <asp:BoundField DataField="REGISTRATION_ID" HeaderText="REG_ID"></asp:BoundField>
                                                <asp:BoundField DataField="STUDENT_NAME" HeaderText="STUDENT_NAME"></asp:BoundField>
                                                <asp:BoundField DataField="GENDER" HeaderText="GENDER"></asp:BoundField>
                                                <asp:BoundField DataField="FATHERNAME" HeaderText="FATHERNAME"></asp:BoundField>
                                                <asp:BoundField DataField="CATEGORY" HeaderText="CAT"></asp:BoundField>
                                                <asp:BoundField DataField="CourseName" HeaderText="COURSE"></asp:BoundField>
                                                <asp:BoundField DataField="COMBINATION" HeaderText="COMBINATION" ItemStyle-CssClass="text-normal"></asp:BoundField>
                                                <asp:BoundField DataField="BALANCE_AMT" HeaderText="BALANCE_AMT"></asp:BoundField>
                                                <asp:TemplateField Visible="false">
                                                    <ItemTemplate>
                                                        <asp:HiddenField ID="hdnGender" runat="server" Value='<%# Eval("GENDER") %>' />
                                                        <asp:HiddenField ID="hdnCategory" runat="server" Value='<%# Eval("CATEGORY") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>

                                        </asp:GridView>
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

