<%@ Page Title="" Language="C#" MasterPageFile="~/home.master" AutoEventWireup="true" CodeFile="PVTAdmissionDateWiseFeesSummary.aspx.cs" Inherits="PVTAdmissionDateWiseFeesSummary" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
  <%--  <asp:UpdatePanel ID="upAdmission" runat="server" UpdateMode="Conditional">
        <ContentTemplat--%>e>

            <div class="page-header d-print-none mb-4">
                <div class="container-xl">
                    <div class="row g-2 align-items-center">
                        <div class="col">
                            <h1 class="page-title">Private Date Wise Fees Summary</h1>
                            <div class="text-secondary mt-1">
                                <asp:Label runat="server" ID="lbl_message" ForeColor="Red"></asp:Label>
                            </div>

                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body">
                    <div class="row justify-content-end align-items-end">
                        <div class="mb-3 col-sm-3">
                            <label class="form-label">Year<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_year" runat="server" class="form-select"></asp:DropDownList>
                        </div>
                        <div class="col-sm-5  d-flex align-items-center gap-2">
                            <asp:Button ID="btnsearch" runat="server" Text="SEARCH" CssClass="mb-3 btn btn-sm btn-primary" OnClick="btnsearch_Click" />
                            <a href="PVTAdmissionAllDatesFeesReport.aspx" class="btn btn-sm btn-info mb-3 "><i class="icofont icofont-eye-alt"></i>See All Dates Fees</a>
                            <asp:Button ID="btn_download" runat="server" Text="Download Excel" class="btn btn-sm btn-success mb-3 " OnClick="btn_download_Click" />
                        </div>
                    </div>
                </div>

                <div class="card-body p-0">
                    <div class="row">
                        <div id="advanced-table">
                            <div class="table-responsive" style="width: 100%; font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                                <asp:GridView ID="grid_product" runat="server" Width="100" AutoGenerateColumns="False" ShowFooter="True"
                                    CssClass="table table-vcenter table-selectable"
                                    HeaderStyle-CssClass="bg-azure-lt text-white">

                                    <Columns>
                                        <%-- Index 0: SN --%>
                                        <asp:TemplateField HeaderText="SN">
                                            <HeaderStyle CssClass="bg-azure-lt text-white text-center" />
                                            <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <%-- Index 1: DATE --%>
                                        <asp:TemplateField HeaderText="DATE">
                                            <ItemTemplate>
                                                <a href='PVTAdmissionDateWiseFeesDetails.aspx?dt=<%# Eval("FEES_DATE","{0:dd-MM-yyyy}") %>' style="color: blue;">
                                                    <%# Eval("FEES_DATE","{0:dd-MM-yyyy}") %>
                                                </a>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <%-- Index 2: STUDENT --%>
                                        <asp:BoundField DataField="STUDENT" HeaderText="STUDENT" />

                                        <%-- Index 3-6: Govt Fees --%>

                                        <asp:BoundField DataField="PR_FEES" HeaderText="PR_FEES">
                                            <ItemStyle BackColor="#FFD595" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="NPR_FEES" HeaderText="NPR_FEES">
                                            <ItemStyle BackColor="#FFD595" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="JBS" HeaderText="JBS">
                                            <ItemStyle BackColor="#FFD595" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="FORWARDING" HeaderText="FORWARDING">
                                            <ItemStyle BackColor="#FFD595" />
                                        </asp:BoundField>

                                        <%-- Index 27: TOTAL --%>
                                        <asp:BoundField DataField="TOTAL" HeaderText="TOTAL" />
                                    </Columns>

                                    <FooterStyle BackColor="Maroon" ForeColor="White" Font-Bold="true" />
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>

            </div>

        <%--</ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>

