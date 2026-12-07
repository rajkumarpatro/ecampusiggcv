<%@ Page Title="" Language="C#" MasterPageFile="~/home.master" AutoEventWireup="true" CodeFile="AdmissionDateWiseFeesSummary.aspx.cs" Inherits="AdmissionDateWiseFeesSummary" %>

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
                            <h1 class="page-title">Regular Student Date Wise Fees Summary</h1>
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
                        <div class="mb-3 col-sm-5 d-flex align-items-center gap-2">
                            <asp:Button ID="btnsearch" runat="server" Text="SEARCH" CssClass="btn btn-sm btn-primary" OnClick="btnsearch_Click" />
                            <a href="AdmissionAllDatesFeesReport.aspx" class="btn btn-sm btn-info text-nowrap"><i class="icofont icofont-eye-alt me-1"></i>See All Dates Fees</a>
                            <asp:Button ID="btn_download" runat="server" Text="Download Excel" CssClass="btn btn-sm btn-success text-nowrap" OnClick="btn_download_Click" />
                        </div>
                    </div>

                </div>
                <div class="card-body p-1">
                    <div class="row">
                        <div class="col-md-12">
                            <div id="advanced-table">
                                <div class="table-responsive" style="font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                                    <asp:GridView ID="grid_product" runat="server" Width="100%" AutoGenerateColumns="False" CssClass="table table-bordered table-vcenter text-nowrap" HeaderStyle-CssClass="bg-azure-lt text-white" ShowFooter="True">
                                        <Columns>
                                            <asp:TemplateField HeaderText="SN">
                                                <HeaderStyle Width="50px" CssClass="bg-azure-lt text-white text-center" />
                                                <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <%-- Index 1: DATE --%>
                                            <asp:TemplateField HeaderText="DATE">
                                                <HeaderStyle Width="110px" CssClass="bg-azure-lt text-white text-center" />
                                                <ItemStyle Width="110px" CssClass="text-center" />
                                                <ItemTemplate>
                                                    <a href='AdmissionDateWiseFeesDetails.aspx?dt=<%# Eval("FEES_DATE","{0:dd-MM-yyyy}") %>' style="color: blue; display: inline-block;">
                                                        <%# Eval("FEES_DATE","{0:dd-MM-yyyy}") %>
                                                    </a>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <%-- Index 2: STUDENT --%>
                                            <asp:BoundField DataField="STUDENT" HeaderText="STUDENT">
                                                <HeaderStyle Width="150px" />
                                            </asp:BoundField>

                                            <%-- Index 3-6: Govt Fees --%>
                                            <asp:BoundField DataField="TF" HeaderText="TF">
                                                <ItemStyle BackColor="#B7E8FF" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="LAB" HeaderText="LAB">
                                                <ItemStyle BackColor="#B7E8FF" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="AD" HeaderText="AD">
                                                <ItemStyle BackColor="#B7E8FF" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="ST" HeaderText="ST">
                                                <ItemStyle BackColor="#B7E8FF" />
                                            </asp:BoundField>

                                            <%-- Index 7-26: All Other Heads --%>
                                            <asp:BoundField DataField="UNI" HeaderText="UNI">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="PF" HeaderText="AF">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="AF" HeaderText="SG">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="SPORTS" HeaderText="SPORTS">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="DEV" HeaderText="CDF">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="PBF" HeaderText="PBF">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="CR" HeaderText="CR">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="LIB" HeaderText="PGLIB">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="PWF" HeaderText="REF">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="ID" HeaderText="ID">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="CYC" HeaderText="CYC">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="IEF" HeaderText="IEF">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="CM" HeaderText="CM">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="PW" HeaderText="PWF">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="REDCROSS" HeaderText="REDCROSS">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="PROS" HeaderText="PROS">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="MED" HeaderText="MED">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="JBS" HeaderText="JBS">
                                                <ItemStyle BackColor="#FFD595" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="MIGRATION" HeaderText="MIGRATION">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="SELF" HeaderText="SELF">
                                                <ItemStyle BackColor="#CDCDCD" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="OTHER" HeaderText="OTHER">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="PHD" HeaderText="PHD">
                                                <ItemStyle BackColor="#FFC6C6" />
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
            </div>
     <%--   </ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>

