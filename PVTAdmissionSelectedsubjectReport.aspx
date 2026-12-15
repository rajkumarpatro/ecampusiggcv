<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="PVTAdmissionSelectedsubjectReport.aspx.cs" Inherits="PVTAdmissionSelectedsubjectReport" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="page-header d-print-none mb-4">
        <div class="container-xl">
            <div class="row g-2 align-items-center">
                <div class="col">
                    <h1 class="page-title">PRIVATE ADMISSION SELECTED SUBJECTS REPORT</h1>
                    <div class="text-secondary mt-1"></div>
                </div>
            </div>
        </div>
    </div>

    <div class="card mb-3 mx-2">
        <div class="card-body">
            <div class="row">
                <div class="mb-3 col-sm-2">
                    <label class="form-label">Course Type<span class="text-danger">*</span></label>
                    <asp:DropDownList ID="ddl_admissionclasstype" runat="server" CssClass="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclasstype_SelectedIndexChanged"></asp:DropDownList>
                </div>

                <div class="mb-3 col-sm-2">
                    <label class="form-label">
                        Select Course<span class="text-danger"> *
                        <asp:Label runat="server" ID="lblRegistrationType"></asp:Label></span>
                    </label>
                    <asp:DropDownList ID="ddl_admissionclass" runat="server" CssClass="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged"></asp:DropDownList>
                </div>

                <div class="mb-3 col-sm-1">
                    <label for="ddl_part" class="form-label">Semester<span class="text-danger">*</span></label>
                    <asp:DropDownList ID="ddl_part" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddl_part_SelectedIndexChanged"></asp:DropDownList>
                </div>

                <div class="mb-3 col-sm-2">
                    <label class="form-label">Fees Status</label>
                    <asp:DropDownList ID="ddlFeesStatus" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlFeesStatus_SelectedIndexChanged">
                        <asp:ListItem Text="Paid Students" Value="YES"></asp:ListItem>
                        <asp:ListItem Text="Unpaid Students" Value="NO"></asp:ListItem>
                        <asp:ListItem Text="All Students" Value="ALL" Selected="True"></asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="mb-3 col-sm-3 d-flex align-items-center gap-2 my-4">
                    <asp:Button ID="btn_search" runat="server" Text="Search" CssClass="btn btn-sm btn-success mb-3" OnClick="btn_search_Click" ValidationGroup="g1" />
                    <asp:Button ID="btnExportExcel" runat="server" Text="Export Excel" CssClass="btn btn-sm btn-primary mb-3" OnClick="btnExportExcel_Click" />
                </div>
            </div>
        </div>

        <div class="card-body p-0">
            <div class="row">
                <div class="col-md-12">
                    <div id="advanced-table">
                        <div class="table-responsive" style="width: 100%; font-size: 11px; max-height: 500px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                            <asp:GridView ID="grid_product" runat="server"
                                AutoGenerateColumns="False"
                                Width="100%"
                                GridLines="None"
                                DataKeyNames="ABC_ID"
                                EmptyDataText="No Record Found"
                                OnRowCommand="grid_product_RowCommand"
                                CssClass="table table-bordered table-vcenter text-nowrap"
                                HeaderStyle-CssClass="bg-azure-lt text-white">
                                <Columns>
                                    <asp:TemplateField HeaderText="SN">
                                        <HeaderStyle CssClass="bg-azure-lt text-white text-center" />
                                        <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="REGISTRATION_ID" HeaderText="REGISTRATION_ID Id" />
                                    <asp:BoundField DataField="ABC_ID" HeaderText="ABC Id" />
                                    <asp:BoundField DataField="REGISTRATION_TYPE" HeaderText="Type" />
                                    <asp:BoundField DataField="ADMISSION_NUMBER" HeaderText="Admission No" />

                                    <asp:TemplateField HeaderText="Name">
                                        <ItemTemplate>
                                            <span class="fw-bold text-primary">
                                                <%# Eval("STUDENT_NAME") %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="FATHERNAME" HeaderText="Father Name" />
                                    <asp:BoundField DataField="MOTHERNAME" HeaderText="Mother Name" />

                                    <asp:TemplateField HeaderText="Gender">
                                        <ItemTemplate>
                                            <span class='badge <%# Convert.ToString(Eval("GENDER")) == "MALE" ? "bg-info" : "bg-danger" %> text-dark'>
                                                <%# Eval("GENDER") %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="E_MAIL" HeaderText="Email" />
                                    <asp:BoundField DataField="MOBILENO" HeaderText="Contact No" />
                                    <asp:BoundField DataField="CourseName" HeaderText="Course" />
                                    <asp:BoundField DataField="SEMESTER" HeaderText="Semester" />
                                    <asp:BoundField DataField="COMBINATION" HeaderText="Combination" />
                                    <asp:BoundField DataField="COMBINATION_SUBJECTS" HeaderText="Combination Subjects" />

                                    <asp:BoundField DataField="Current_VAC_Subject" HeaderText="Current VAC" />
                                    <asp:BoundField DataField="Current_GE_Subject" HeaderText="Current GE" />
                                    <asp:BoundField DataField="Current_DSE_I_Subject" HeaderText="Current DSE-I" />
                                    <asp:BoundField DataField="Current_SEC_Subject" HeaderText="Current SEC" />

                                    <asp:BoundField DataField="Sem1_VAC_Subject" HeaderText="Sem1 VAC" />
                                    <asp:BoundField DataField="Sem1_GE_Subject" HeaderText="Sem1 GE" />
                                    <asp:BoundField DataField="Sem2_SEC_Subject" HeaderText="Sem2 SEC" />
                                    <asp:BoundField DataField="Sem2_GE_Subject" HeaderText="Sem2 GE" />
                                    <asp:BoundField DataField="Sem3_VAC_Subject" HeaderText="Sem3 VAC" />
                                    <asp:BoundField DataField="Sem3_GE_Subject" HeaderText="Sem3 GE" />
                                    <asp:BoundField DataField="Sem3_DSE_Subject" HeaderText="Sem3 DSE" />
                                    <asp:BoundField DataField="Sem4_SEC_Subject" HeaderText="Sem4 SEC" />
                                    <asp:BoundField DataField="Sem4_GE_Subject" HeaderText="Sem4 GE" />
                                    <asp:BoundField DataField="Sem4_DSE_Subject" HeaderText="Sem4 DSE" />
                                </Columns>
                            </asp:GridView>

                            <asp:GridView ID="grid_product_PG" runat="server"
                                AutoGenerateColumns="False"
                                Width="100%"
                                GridLines="None"
                                DataKeyNames="ABC_ID"
                                EmptyDataText="No Record Found"
                                OnRowCommand="grid_product_PG_RowCommand"
                                CssClass="table table-bordered table-vcenter text-nowrap"
                                HeaderStyle-CssClass="bg-azure-lt text-white">
                                <Columns>
                                    <asp:TemplateField HeaderText="SN">
                                        <HeaderStyle CssClass="bg-azure-lt text-white text-center" />
                                        <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="ABC_ID" HeaderText="ABC Id" />
                                    <asp:BoundField DataField="REGISTRATION_TYPE" HeaderText="Type" />
                                    <asp:BoundField DataField="ADMISSION_NUMBER" HeaderText="Admission No" />

                                    <asp:TemplateField HeaderText="Name">
                                        <ItemTemplate>
                                            <span class="fw-bold text-primary">
                                                <%# Eval("STUDENT_NAME") %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="FATHERNAME" HeaderText="Father Name" />
                                    <asp:BoundField DataField="MOTHERNAME" HeaderText="Mother Name" />

                                    <asp:TemplateField HeaderText="Gender">
                                        <ItemTemplate>
                                            <span class='badge <%# Convert.ToString(Eval("GENDER")) == "MALE" ? "bg-info" : "bg-danger" %> text-dark'>
                                                <%# Eval("GENDER") %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="E_MAIL" HeaderText="Email" />
                                    <asp:BoundField DataField="MOBILENO" HeaderText="Contact No" />
                                    <asp:BoundField DataField="CourseName" HeaderText="Course" />
                                    <asp:BoundField DataField="SEMESTER" HeaderText="Semester" />
                                    <asp:BoundField DataField="COMBINATION" HeaderText="Combination" />
                                    <asp:BoundField DataField="COMBINATION_SUBJECTS" HeaderText="Combination Subjects" />

                                    <asp:BoundField DataField="Current_VAC_Subject" HeaderText="Current VAC" />
                                    <asp:BoundField DataField="Current_GE_Subject" HeaderText="Current GE" />
                                    <asp:BoundField DataField="Current_DSE_I_Subject" HeaderText="Current DSE-I" />
                                    <asp:BoundField DataField="Current_SEC_Subject" HeaderText="Current SEC" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>