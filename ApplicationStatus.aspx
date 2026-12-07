<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="ApplicationStatus.aspx.cs" Inherits="ApplicationStatus" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .text-normal {
            text-transform: none; /* or capitalize or lowercase as needed */
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="page-header d-print-none mb-4" id="divFees" runat="server">
        <div class="container-xl">
            <div class="row g-2 align-items-center">
                <div class="col">
                    <h1 class="page-title">Application form Status</h1>
                    <div class="text-secondary mt-1">
                        <asp:Label runat="server" Font-Size="Large" ID="lbl_message" ForeColor="Red"></asp:Label>
                    </div>
                    
                </div>
            </div>
        </div>
    </div>

    <div class="card mb-3 mx-2">
        <div class="card-body"> 
            <div class="row">
                <div class="row mb-4">
                    <div class="col-sm-2">
                        <div class="md-input-wrapper">
                            <asp:DropDownList ID="ddl_admissionclass" runat="server" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ForeColor="Red" runat="server" ErrorMessage="कृपया पाठ्यक्रम / कक्षा  चुनिये" ControlToValidate="ddl_admissionclass" ValidationGroup="g1" Display="Dynamic" Text="कृपया पाठ्यक्रम / कक्षा  चुनिये" InitialValue="0"></asp:RequiredFieldValidator>
                            <label class="form-label">Course<span class="text-danger">*</span><asp:Label runat="server" ID="lblRegistrationType"></asp:Label></label>
                        </div>
                    </div>
                    <div class="col-sm-2">
                        <div class="md-input-wrapper">
                            <asp:DropDownList ID="ddl_combination" runat="server" class="form-control"></asp:DropDownList>
                            <label class="form-label">Subject Combination<span class="text-danger"></span></label>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="md-input-wrapper">
                            <asp:DropDownList ID="ddl_part" runat="server" class="form-control">
                            </asp:DropDownList>
                            <label class="form-label">Semester<span class="text-danger">*</span></label>
                        </div>
                    </div>

                    <div class="col-sm-2">
                        <div class="md-input-wrapper">
                            <asp:DropDownList ID="ddl_searchverify" runat="server" class="form-control">
                                <asp:ListItem Value="Registered">Registered</asp:ListItem>
                                <asp:ListItem Value="Paid">Paid</asp:ListItem>
                                <asp:ListItem Value="Unpaid">Unpaid</asp:ListItem>
                            </asp:DropDownList>
                            <label class="form-label">Select Filter<span class="text-danger">*</span></label>
                        </div>
                    </div>
                    <div class="col-sm-2">
                        <div class="md-input-wrapper">
                            <asp:DropDownList ID="ddl_orderby" runat="server" class="form-control">
                                <asp:ListItem Value="A.STUDENT_NAME">Name</asp:ListItem>
                                <asp:ListItem Value="A.ADMISSION_NUMBER">Admission Number</asp:ListItem>
                                <asp:ListItem Value="A.COMBINATION, A.STUDENT_NAME">Combination & Name</asp:ListItem>
                                <asp:ListItem Value="A.COMBINATION, A.ADMISSION_NUMBER">Combination & Admission Number</asp:ListItem>
                            </asp:DropDownList>
                            <label class="form-label">Order By<span class="text-danger">*</span></label>
                        </div>
                    </div>

                    <div class="col-sm-2">
                        <asp:DropDownList Visible="false" ID="ddl_verifiedby" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                    </div>

                </div>
                <div class="row mb-4">
                    <div class="col-sm-3">
                    </div>
                    <div class="col-md-3">
                        <div class="md-input-wrapper">
                            <asp:TextBox ID="txt_from" runat="server" placeholder="DD-MM-YYYY" class="form-control" MaxLength="10"></asp:TextBox>
                            <asp:CalendarExtender ID="txt_from_CalendarExtender" runat="server" Enabled="True" TargetControlID="txt_from" Format="dd-MM-yyyy">
                            </asp:CalendarExtender>

                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True" TargetControlID="txt_from" ValidChars="0123456789-">
                            </asp:FilteredTextBoxExtender>
                            <label class="form-label">Admission From<span class="text-danger">*</span>(Excluding)</label>

                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="md-input-wrapper">
                            <asp:TextBox ID="txt_to" runat="server" placeholder="DD-MM-YYYY" class="form-control" MaxLength="10"></asp:TextBox>
                            <asp:CalendarExtender ID="CalendarExtender1" runat="server" Enabled="True" TargetControlID="txt_to" Format="dd-MM-yyyy">
                            </asp:CalendarExtender>

                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True" TargetControlID="txt_to" ValidChars="0123456789-">
                            </asp:FilteredTextBoxExtender>
                            <label class="form-label">To<span class="text-danger">*</span> (Excluding)</label>

                        </div>
                    </div>
                    <div class="col-sm-3">
                        <asp:Button ID="btn_submit" ValidationGroup="g1" runat="server" Text="Search" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btn_submit_Click" />
                        <asp:Button ID="btn_download" runat="server" Text="Download Excel" class="btn btn-primary btn-sm mt-3 has-ripple" OnClick="btn_download_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="card mb-3 mx-2">
        <div class="card-body p-1">
            <div id="advanced-table">
                <div class="table-responsive" style="width: 100%; font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                    <asp:GridView runat="server" ID="gv_admission" CssClass="table table-vcenter table-selectable p-5"
                        AutoGenerateColumns="False" HeaderStyle-CssClass="bg-azure-lt text-white">

                        <Columns>
                            <asp:TemplateField HeaderText="SN">

                                <HeaderStyle CssClass="bg-azure-lt text-white text-center" />
                                <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />

                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate> 
                            </asp:TemplateField>

                            <asp:BoundField DataField="REGISTRATION_ID" HeaderText="REG_ID"></asp:BoundField>
                            <asp:BoundField DataField="ADMISSION_NUMBER" HeaderText="ADM_NO"></asp:BoundField>
                            <asp:BoundField DataField="STUDENT_NAME" HeaderText="STUDENT_NAME"></asp:BoundField>
                            <asp:TemplateField HeaderText="GENDER">
                                <ItemTemplate>
                                    <span class='badge <%# Eval("GENDER").ToString() == "MALE" ? "badge bg-blue text-blue-fg" : "badge bg-pink text-pink-fg" %> text-dark'>
                                        <%# Eval("GENDER") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="FATHERNAME" HeaderText="FATHERNAME"></asp:BoundField>
                            <asp:BoundField DataField="CATEGORY" HeaderText="CATE"></asp:BoundField>
                            <asp:BoundField DataField="MOBILENO" HeaderText="MOBILENO"></asp:BoundField>
                            <asp:BoundField DataField="MERIT_PERCENTAGE" HeaderText="PERCENTAGE" Visible="false"></asp:BoundField>
                            <asp:BoundField DataField="CourseName" HeaderText="COURSE"></asp:BoundField>
                            <asp:BoundField DataField="COMBINATION" HeaderText="COMBINATION" ItemStyle-CssClass="text-normal"></asp:BoundField>
                            <asp:BoundField DataField="DOCUMENT_VERIFY_DATE" HeaderText="VERIFY_DATE"></asp:BoundField>
                            <asp:BoundField DataField="FEES_DATE" HeaderText="FEES_DATE"></asp:BoundField>
                            <asp:BoundField DataField="PAID_AMT" HeaderText="PAID_AMT"></asp:BoundField>
                            <asp:BoundField DataField="SCHOOL_COLLEGE" HeaderText="SCHOOL_COLLEGE" Visible="false"></asp:BoundField>
                        </Columns>

                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>



</asp:Content>

