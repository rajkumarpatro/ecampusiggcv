<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="PVTSubjectCountReportDetails.aspx.cs" Inherits="PVTSubjectCountReportDetails" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
  <%--  <asp:UpdatePanel ID="upAdmission" runat="server" UpdateMode="Conditional">
        <ContentTemplate>--%>

            <div class="page-header d-print-none mb-4">
                <div class="container-xl">
                    <div class="row g-2 align-items-center">
                        <div class="col">
                            <h1 class="page-title">Private Student Subject Count Report Details</h1>
                            <div class="text-danger mt-1">
                                <asp:Label runat="server" Font-Size="Large" ID="lbl_message"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body">
                    <div class="row">
                        <div class="col-md-8">
                            <h4 class="text-primary">
                                <asp:Label runat="server" ID="lblMsg"></asp:Label></h4>
                        </div>

                        <div class="col-sm-auto ms-auto text-end ">
                            <asp:Button ID="btn_download" runat="server" Text="Download Excel" class="btn btn-sm btn-primary" OnClick="btn_download_Click" />
                            <a href="PVTSubjectCountReport.aspx" class="btn btn-sm btn-warning">Private Subject Count Report</a>

                        </div>
                    </div>

                </div>
            </div>
            <div class="card mb-3 mx-2">
                <div class="card-body p-0">
                    <div class="row">
                        <div class="col-md-12">
                            <div id="advanced-table">
                                <div class="table-responsive" style="width: 100%; font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                                    <asp:GridView ID="gv_admission" runat="server" Width="100%" AutoGenerateColumns="False" CssClass="table table-vcenter table-selectable p-5" HeaderStyle-CssClass="bg-azure-lt text-white">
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
                                            <asp:BoundField DataField="GENDER" HeaderText="GENDER"></asp:BoundField>
                                            <asp:BoundField DataField="FATHERNAME" HeaderText="FATHERNAME"></asp:BoundField>
                                            <asp:BoundField DataField="CATEGORY" HeaderText="CATE"></asp:BoundField>
                                            <asp:BoundField DataField="MOBILENO" HeaderText="MOBILENO"></asp:BoundField>
                                            <asp:BoundField DataField="ROLL_NUMBER" HeaderText="ROLL_NUMBER" Visible="false"></asp:BoundField>
                                            <asp:BoundField DataField="CourseName" HeaderText="COURSE"></asp:BoundField>
                                            <asp:BoundField DataField="SEMESTER" HeaderText="SEM"></asp:BoundField>
                                            <asp:BoundField DataField="COMBINATION" HeaderText="COMBINATION" ItemStyle-CssClass="text-normal"></asp:BoundField>
                                            <asp:BoundField DataField="SUBJECT_NAME" HeaderText="SUBJECT_NAME"></asp:BoundField>
                                            <asp:BoundField DataField="SECTION" HeaderText="SECTION"></asp:BoundField>
                                            <asp:BoundField DataField="BATCH" HeaderText="BATCH"></asp:BoundField>
                                        </Columns>

                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
  <%--      </ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>

