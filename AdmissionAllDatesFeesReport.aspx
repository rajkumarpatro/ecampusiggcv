<%@ Page Title="" Language="C#" MasterPageFile="~/home.master" AutoEventWireup="true" CodeFile="AdmissionAllDatesFeesReport.aspx.cs" Inherits="AdmissionAllDatesFeesReport" %>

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
                            <h1 class="page-title">Regular Student All Dates Fees Details </h1>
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
                        <div class="mb-3 col-sm-10">
                            <div class="main-header pull-right">
                                <asp:Button ID="btn_all" runat="server" Text="All" class="btn btn-primary btn-sm" OnClick="btn_all_Click" />
                                <asp:Button ID="btn_govt" runat="server" Text="Govt" class="btn btn-succes btn-sm" OnClick="btn_govt_Click" />
                                <asp:Button ID="btn_ngovt" runat="server" Text="Non Govt" class="btn btn-info btn-sm" OnClick="btn_ngovt_Click" />
                                <asp:Button ID="btn_jbs" runat="server" Text="JBS / Self" class="btn btn-warning btn-sm" OnClick="btn_jbs_Click" />
                                <asp:Button ID="btn_download" runat="server" Text="Download Excel" class="btn btn-danger btn-sm" OnClick="btn_download_Click" />
                            </div>
                        </div>
                        <div class="mb-3 col-sm-2">
                            <label class="float-label">Year<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_year" runat="server" class="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_year_SelectedIndexChanged"></asp:DropDownList>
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

                                            <asp:BoundField DataField="ROLL_NUMBER" HeaderText="Roll No" Visible="false" />

                                            <asp:BoundField DataField="STUDENT_NAME" HeaderText="Student Name" />
                                            <asp:BoundField DataField="FATHERNAME" HeaderText="Father Name" />
                                            <asp:TemplateField HeaderText="Gender">
                                                <ItemTemplate>
                                                    <span class='badge <%# Eval("GENDER").ToString() == "MALE" ? "bg-info" : "bg-danger" %> text-dark'>
                                                        <%# Eval("GENDER") %>
                                                    </span>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="CourseName" HeaderText="Course" />
                                            <asp:BoundField DataField="SEMESTER" HeaderText="Sem" />
                                            <asp:BoundField DataField="TRANSACTIONID" HeaderText="Transaction ID" />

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
                                            <asp:BoundField DataField="GOVT" HeaderText="Govt Total">
                                                <ItemStyle BackColor="#96DCFF" Font-Bold="true" />
                                            </asp:BoundField>

                                            <asp:BoundField DataField="UNI" HeaderText="UNI">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="PF" HeaderText="PF">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="AF" HeaderText="AF">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="SPORTS" HeaderText="SPORTS">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="DEV" HeaderText="DEV">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="PBF" HeaderText="PBF">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="CR" HeaderText="CR">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="LIB" HeaderText="LIB">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="PWF" HeaderText="PWF">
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
                                            <asp:BoundField DataField="PW" HeaderText="PW">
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
                                            <asp:BoundField DataField="NONGOVT" HeaderText="Non-Govt Total">
                                                <ItemStyle BackColor="#FFA8A8" Font-Bold="true" />
                                            </asp:BoundField>

                                            <asp:BoundField DataField="JBS" HeaderText="JBS">
                                                <ItemStyle BackColor="#FFD595" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="MIGRATION" HeaderText="MIGRATION">
                                                <ItemStyle BackColor="#FFD595" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="SELF" HeaderText="SELF">
                                                <ItemStyle BackColor="#CDCDCD" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="JBS_SELF_AUTO" HeaderText="JBS/Self Total">
                                                <ItemStyle BackColor="#FFC266" Font-Bold="true" />
                                            </asp:BoundField>

                                            <asp:BoundField DataField="OTHER" HeaderText="OTHER">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="PHD" HeaderText="PHD" Visible="">
                                                <ItemStyle BackColor="#FFC6C6" />
                                            </asp:BoundField>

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

<%--        </ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>
