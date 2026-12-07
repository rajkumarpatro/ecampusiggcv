<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="AdmissionSectionBatchReport.aspx.cs" Inherits="AdmissionSectionBatchReport" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
   <%-- <asp:UpdatePanel ID="upAdmission" runat="server" UpdateMode="Conditional">
        <ContentTemplate>--%>

            <div class="page-header d-print-none mb-4">
                <div class="container-xl">
                    <div class="row g-2 align-items-center">
                        <div class="col">
                            <h1 class="page-title">Section Batch Report</h1>
                            <div class="text-secondary mt-1"></div>

                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-header">
                    <div>
                        <h2 class="card-title"></h2>
                    </div>
                </div>
                <div class="card-body">
                    <div class="form-material row" id="htmlForm">
                        <div class="mb-3 col-sm-2">
                            <label class="form-label">Year <span class="text-danger">*</span> </label>
                            <asp:DropDownList ID="ddl_year" runat="server" CssClass="form-select" AutoPostBack="True"></asp:DropDownList>
                        </div>

                        <div class="mb-3 col-sm-2">
                            <label class="form-label">Section</label>
                            <asp:DropDownList ID="ddl_section" runat="server" CssClass="form-select" AutoPostBack="True"></asp:DropDownList>
                        </div>

                        <div class="mb-3 col-sm-2">
                            <label class="form-label">Batch</label>
                            <asp:DropDownList ID="ddl_batch" runat="server" CssClass="form-select" AutoPostBack="True"></asp:DropDownList>
                        </div>

                        <div class="mb-3 col-sm-2">
                            <label class="form-label">Order By <span class="text-danger">*</span> </label>
                            <asp:DropDownList ID="ddl_orderby" runat="server" CssClass="form-select" AutoPostBack="True">
                                <asp:ListItem Value="A.STUDENT_NAME">Name</asp:ListItem>
                                <asp:ListItem Value="A.ADMISSION_NUMBER">Admission Number</asp:ListItem>
                                <asp:ListItem Value="A.COMBINATION, A.STUDENT_NAME">Combination & Name</asp:ListItem>
                                <asp:ListItem Value="A.COMBINATION, A.ADMISSION_NUMBER">Combination & Admission Number</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-md-4 my-4">
                            <asp:Button ID="btn_submit" runat="server" Text="Submit" CssClass="btn btn-sm btn-success mb-3" OnClick="btn_submit_Click" ValidationGroup="g1" />
                            <asp:Button ID="btn_download" runat="server" Text="Download" class="btn btn-sm btn-danger mb-3" OnClick="btn_download_Click" />
                        </div>
                    </div>
                    <div class="row">
                        <div id="advanced-table">
                            <div class="table-responsive" style="width: 100%; font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">

                                <asp:GridView runat="server" ID="gv_admission" CssClass="table table-vcenter table-selectable" HeaderStyle-CssClass="bg-azure-lt text-white"
                                    AutoGenerateColumns="False" Width="100%">

                                    <Columns>
                                        <asp:TemplateField HeaderText="SN">
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="REGISTRATION_ID" HeaderText="REG_ID"></asp:BoundField>
                                        <asp:BoundField DataField="ADMISSION_NUMBER" HeaderText="ADM_NO"></asp:BoundField>
                                        <asp:BoundField DataField="SECTION" HeaderText="SECTION"></asp:BoundField>
                                        <asp:BoundField DataField="BATCH" HeaderText="BATCH"></asp:BoundField>
                                        <asp:BoundField DataField="STUDENT_NAME" HeaderText="STUDENT_NAME"></asp:BoundField>
                                        <asp:BoundField DataField="GENDER" HeaderText="GENDER"></asp:BoundField>
                                        <asp:BoundField DataField="FATHERNAME" HeaderText="FATHERNAME"></asp:BoundField>
                                        <asp:BoundField DataField="CATEGORY" HeaderText="CATE"></asp:BoundField>
                                        <asp:BoundField DataField="MOBILENO" HeaderText="MOBILENO"></asp:BoundField>
                                        <asp:BoundField DataField="CourseName" HeaderText="COURSE"></asp:BoundField>
                                        <asp:BoundField DataField="COMBINATION" HeaderText="COMBINATION" ItemStyle-CssClass="text-normal"></asp:BoundField>
                                    </Columns>

                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

<%--        </ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>

