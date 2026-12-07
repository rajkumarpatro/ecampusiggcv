<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="AdmissionNumberEdit.aspx.cs" Inherits="AdmissionNumberEdit" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .text-normal {
            text-transform: none; /* or capitalize or lowercase as needed */
        }
    </style>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="upAdmission" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <div class="page-header d-print-none mb-4">

                <div class="container-xl">
                    <div class="row g-2 align-items-center">
                        <div class="col">
                            <h1 class="page-title">Edit Admission Number</h1>
                            <div class="text-secondary mt-1">
                                <asp:Label runat="server" Font-Size="Large" ID="lbl_message" ForeColor="Red"></asp:Label>
                            </div>

                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body">
                    <div class="row my-2">

                        <div class="col-sm-2">
                            <label class="form-label">Type<span class="text-danger">*</span><asp:Label runat="server" ID="Label1"></asp:Label></label>
                            <asp:DropDownList ID="ddl_admissionclasstype" runat="server" class="form-select mb-3" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclasstype_SelectedIndexChanged">
                                <asp:ListItem Value="UG" Text="UG"></asp:ListItem>
                                <asp:ListItem Value="PG" Text="PG"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="कृपया पाठ्यक्रम / कक्षा  चुनिये" ControlToValidate="ddl_admissionclasstype" ValidationGroup="g1" Display="Dynamic" Text="कृपया पाठ्यक्रम / कक्षा  चुनिये" InitialValue="0"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-sm-2">
                            <label class="form-label">Course<span class="text-danger">*</span><asp:Label runat="server" ID="lblRegistrationType"></asp:Label></label>
                            <asp:DropDownList ID="ddl_admissionclass" runat="server" class="form-select mb-3" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ForeColor="Red" runat="server" ErrorMessage="कृपया पाठ्यक्रम / कक्षा  चुनिये" ControlToValidate="ddl_admissionclass" ValidationGroup="g1" Display="Dynamic" Text="कृपया पाठ्यक्रम / कक्षा  चुनिये" InitialValue="0"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-sm-2">
                            <label class="form-label">Subject Combination<span class="text-danger"></span></label>
                            <asp:DropDownList ID="ddl_combination" runat="server" class="form-select mb-3"></asp:DropDownList>
                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator6" ForeColor="Red" runat="server" ErrorMessage="Select subject Combination" ControlToValidate="ddl_combination" ValidationGroup="g1" Display="Dynamic" Text="Select subject Combination" InitialValue="0"></asp:RequiredFieldValidator>--%>
                        </div>
                        <div class="col-md-2">
                            <label class="form-label">Semester<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_part" runat="server" class="form-select mb-3">
                            </asp:DropDownList>
                        </div>

                        <div class="col-sm-2 d-flex align-items-center gap-2">
                            <asp:Button ID="btn_submit" ValidationGroup="g1" runat="server" Text="Search" class="btn btn-success btn-sm mt-3 has-ripple" OnClick="btn_submit_Click" />
                        </div>
                    </div>

                    <div class="row my-2">
                        <div id="advanced-table">
                            <div class="table-responsive" style="width: 100%; font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                                <asp:GridView runat="server" ID="gv_admission" DataKeyNames="REGISTRATION_ID"
                                    OnRowDataBound="gv_admission_RowDataBound"
                                    CssClass="table table-vcenter table-selectable p-5" HeaderStyle-CssClass="bg-azure-lt text-white"
                                    AutoGenerateColumns="False" Width="100%">

                                    <Columns>
                                        <asp:TemplateField HeaderText="SN">
                                            <HeaderStyle CssClass="bg-azure-lt text-white text-center" />
                                            <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Adm" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgbtn_save" runat="server" ImageUrl="images/btn_adm.jpg" OnClick="imgbtn_save_Click" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <%-- <asp:TemplateField HeaderText="Roll_NO" ItemStyle-HorizontalAlign="Center" Visible="false">
                                 <ItemTemplate>
                                     <asp:ImageButton ID="imgbtn_roll" runat="server" ImageUrl="images/roll_no.png" OnClick="imgbtn_roll_no_Click" />
                                 </ItemTemplate>
                                 <ItemStyle HorizontalAlign="Center" />
                             </asp:TemplateField>--%>
                                        <asp:TemplateField HeaderText="Personal" Visible="false">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgbtn_edit" runat="server" ImageUrl="images/btn_prs.jpg" OnClick="imgbtn_edit_Click" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="center"></ItemStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Subject" Visible="false">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgbtn_subject" runat="server" ImageUrl="images/btn_subject.jpg" OnClick="imgbtn_subject_Click" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="center"></ItemStyle>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="ADM_NO">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtEditAdmissionNumber" runat="server" Text='<%# Eval("ADMISSION_NUMBER") %>' Width="80"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%--<asp:TemplateField HeaderText="ROLL_NO" Visible="false">
                                 <ItemTemplate>
                                     <asp:TextBox ID="txtEditRollNumber" runat="server" Text='<%# Eval("ROLL_NUMBER") %>' Width="80"></asp:TextBox>
                                 </ItemTemplate>
                             </asp:TemplateField>--%>
                                        <asp:BoundField DataField="REGISTRATION_ID" HeaderText="REG_ID"></asp:BoundField>
                                        <asp:BoundField DataField="REGISTRATION_YEAR" HeaderText="REG_YEAR"></asp:BoundField>
                                        <asp:BoundField DataField="STUDENT_NAME" HeaderText="STUDENT_NAME"></asp:BoundField>
                                        <asp:BoundField DataField="GENDER" HeaderText="GENDER"></asp:BoundField>
                                        <asp:BoundField DataField="FATHERNAME" HeaderText="FATHERNAME"></asp:BoundField>
                                        <asp:BoundField DataField="CATEGORY" HeaderText="CAT"></asp:BoundField>
                                        <asp:BoundField DataField="CourseName" HeaderText="COURSE"></asp:BoundField>
                                        <asp:BoundField DataField="COMBINATION" HeaderText="COMBINATION" ItemStyle-CssClass="text-normal"></asp:BoundField>

                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

