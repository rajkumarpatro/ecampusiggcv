<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="PVTDocumentVerifiaction.aspx.cs" Inherits="PVTDocumentVerifiaction" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%--<asp:UpdatePanel ID="upAdmission" runat="server" UpdateMode="Conditional">
        <ContentTemplate>--%>

            <div class="page-header d-print-none mb-4">
                <div class="container-xl">
                    <div class="row g-2 align-items-center">
                        <div class="col">
                            <h1 class="page-title">Private Admission Document Verification</h1>
                            <div class="text-secondary mt-1"></div>

                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body mb-3">
                    <div class="row mb-3">

                        <div class="mb-3 form-static-label col-sm-2">
                            <label class="form-label">
                                Course Type<span class="text-danger">*</span>
                            </label>
                            <asp:DropDownList ID="ddl_admissionclasstype"
                                runat="server"
                                CssClass="form-select"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="ddl_admissionclasstype_SelectedIndexChanged">
                            </asp:DropDownList>

                        </div>

                        <div class="mb-3 col-sm-2">
                            <label class="form-label">
                                Select Course<span class="text-danger">*</span>
                            </label>
                            <asp:DropDownList ID="ddl_admissionclass" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged">
                            </asp:DropDownList>

                        </div>

                        <div class="mb-3 form-static-label col-sm-2">
                            <label class="form-label">
                                Semester<span class="text-danger">*</span>
                            </label>
                            <asp:DropDownList ID="ddl_part"
                                runat="server"
                                CssClass="form-select form-select-sm">
                            </asp:DropDownList>

                        </div>

                        <div class="mb-3 col-sm-2">
                            <label class="form-label"> Select Combination </label>
                            <asp:DropDownList ID="ddl_combination" runat="server" CssClass="form-select form-select-sm">
                            </asp:DropDownList>
                        </div>

                        <div class="mb-3 col-sm-2">
                            <label class="form-label">ABC ID </label>

                            <asp:TextBox ID="txt_ABCIDSearch" runat="server" CssClass="form-control form-control-sm" placeholder="Enter ABC ID">
                            </asp:TextBox>
                        </div>
                        <div class="mb-3 col-sm-1">
                            <label class="form-label">
                                Status
                            </label>
                            <asp:DropDownList ID="ddlVerifyStatus" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlVerifyStatus_SelectedIndexChanged">
                                <asp:ListItem Text="All" Value="-1" Selected="True"></asp:ListItem>
                                <asp:ListItem Text="Verified" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Pending" Value="0"></asp:ListItem>
                            </asp:DropDownList>

                        </div>

                        <div class="mb-3 col-sm-1 my-4">
                            <asp:Button ID="btn_search" runat="server" Text="Search" CssClass="btn btn-sm btn-success" OnClick="btn_search_Click" />
                        </div>

                    </div> 
                </div>

                <div class="card-body mb-3 p-0">
                    <div class="row">
                        <div class="col-md-12 mb-2">
                            <asp:Button ID="btnSaveAll" runat="server" Text="Save All" CssClass="btn btn-sm btn-primary btn-sm" OnClick="btnSaveAll_Click" />
                        </div>
                        <div class="col-md-12">
                            <div id="advanced-table">
                                <div class="table-responsive" style="width: 100%; font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                                    <asp:GridView ID="grid_product" runat="server" AutoGenerateColumns="False" DataKeyNames="REGISTRATION_ID,STUDENT_NAME,MOBILENO" OnRowCommand="grid_product_RowCommand" OnRowDataBound="grid_product_RowDataBound"
                                        CssClass="table table-bordered table-vcenter text-nowrap align-middle" HeaderStyle-CssClass="bg-azure-lt text-white">
                                        <Columns>
                                            <asp:TemplateField HeaderText="SN">
                                                <HeaderStyle CssClass="bg-azure-lt text-white text-center" />
                                                <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Save">
                                                <ItemTemplate>
                                                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-sm btn-success btn-sm" CommandName="SaveRow" CommandArgument="<%# Container.DataItemIndex %>" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Accept">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlAccept" runat="server"  CssClass="form-select form-select-sm" Width="40px">
                                                        <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                                        <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                                    </asp:DropDownList>

                                                    <asp:HiddenField ID="hfAccept" runat="server" Value='<%# Eval("DOCUMENT_ACCEPT") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Reason">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtReason" runat="server" CssClass="form-control form-control-sm"  Width="100px" Text='<%# Eval("DOCUMENT_REASON") %>'>
                                                    </asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fees Due Date">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtFeesDueDate"  CssClass="form-control form-control-sm" Width="100px" runat="server" TextMode="Date" Text='<%# Eval("FEES_DUE_DATE") == DBNull.Value ? "" : Convert.ToDateTime(Eval("FEES_DUE_DATE")).ToString("yyyy-MM-dd") %>'>
                                                    </asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:BoundField DataField="REGISTRATION_ID" HeaderText="Reg ID" />
                                            <asp:BoundField DataField="ABC_ID" HeaderText="ABC ID" />
                                            <asp:BoundField DataField="STUDENT_NAME" HeaderText="Student Name" />
                                            <asp:TemplateField HeaderText="Gender">
                                                <ItemTemplate>
                                                    <span class='badge <%# Eval("GENDER").ToString() == "MALE" ? "bg-info" : "bg-danger" %> text-dark'>
                                                        <%# Eval("GENDER") %>
                                                    </span>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="DOB" Visible="false" HeaderText="DOB" DataFormatString="{0:dd-MM-yyyy}" HtmlEncode="false" />
                                            <asp:BoundField DataField="FATHERNAME" HeaderText="Father Name" />
                                            <asp:BoundField DataField="CATEGORY" HeaderText="Category" />
                                            <asp:BoundField DataField="FEES_PAID" Visible="false" HeaderText="Fees Paid" />
                                            <asp:BoundField DataField="MOBILENO" HeaderText="Mobile No" />
                                            <asp:BoundField DataField="MERIT_BY" HeaderText="MERIT_BY" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </div>
        <%--</ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>

