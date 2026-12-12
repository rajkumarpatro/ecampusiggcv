<%@ Page Title="" Language="C#" MasterPageFile="~/home.master" AutoEventWireup="true" CodeFile="PVTAdmissionAllDatesFeesReport.aspx.cs" Inherits="PVTAdmissionAllDatesFeesReport" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
 <%--   <asp:UpdatePanel ID="upAdmission" runat="server" UpdateMode="Conditional">
        <ContentTemplate>--%>

            <div class="page-header d-print-none mb-4">
                <div class="container-xl">
                    <div class="row g-2 align-items-center">
                        <div class="col">
                            <h1 class="page-title">Private Student All Dates Fees Details </h1>
                            <div class="text-secondary mt-1">
                                <asp:Label runat="server" ID="lbl_message" ForeColor="Red"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body">
                    <div class="row justify-content-end">
                        <div class="form-group form-default col-sm-10">
                            <asp:Button ID="btn_download" runat="server" Text="Download Excel" class="btn btn-danger btn-sm" OnClick="btn_download_Click" />
                        </div>
                        <div class="col-sm-2">
                            <label class="float-label">Year<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_year" runat="server" class="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_year_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body p-0">
                    <div class="row">
                        <div class="col-sm-12">
                            <div id="advanced-table">
                                <div class="table-responsive" style="width: 100%; font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">

                                    <asp:GridView ID="grid_product" runat="server" AutoGenerateColumns="False"
                                        CssClass="table table-vcenter table-selectable" HeaderStyle-CssClass="bg-azure-lt text-white"
                                        Width="100%" ShowFooter="True">

                                        <Columns>
                                            <%-- Index 0: SN --%>
                                            <asp:TemplateField HeaderText="SN">
                                                <HeaderStyle CssClass="bg-azure-lt text-white text-center" />
                                                <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:BoundField DataField="CourseName" HeaderText="COURSE" />
                                            <asp:BoundField DataField="SEMESTER" HeaderText="SEMESTER" />
                                            <asp:BoundField DataField="STUDENT_NAME" HeaderText="NAME" />
                                            <asp:TemplateField HeaderText="Gender">
                                                <ItemTemplate>
                                                    <span class='badge <%# Eval("GENDER").ToString() == "MALE" ? "bg-info" : "bg-danger" %> text-dark'>
                                                        <%# Eval("GENDER") %>
                                                    </span>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="CATEGORY" HeaderText="CATEGORY" />
                                            <asp:BoundField DataField="TRANSACTIONID" HeaderText="TRANSACTION ID" />

                                            <%-- Govt Fees (7 - 10) --%>
                                            <asp:BoundField DataField="PR_FEES" HeaderText="PR_FEES">
                                                <ItemStyle BackColor="#B7E8FF" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="NPR_FEES" HeaderText="NPR_FEES">
                                                <ItemStyle BackColor="#B7E8FF" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="JBS" HeaderText="JBS">
                                                <ItemStyle BackColor="#B7E8FF" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="FORWARDING" HeaderText="FORWARDING">
                                                <ItemStyle BackColor="#B7E8FF" />
                                            </asp:BoundField>


                                            <%-- Grand Total (11) --%>
                                            <asp:BoundField DataField="TOTAL" HeaderText="TOTAL">
                                                <ItemStyle Font-Bold="True" />
                                            </asp:BoundField>
                                        </Columns>

                                        <FooterStyle BackColor="Maroon" ForeColor="White" Font-Bold="true" />
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

    <%--    </ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>
