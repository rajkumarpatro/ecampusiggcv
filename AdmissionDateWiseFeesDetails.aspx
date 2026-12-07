<%@ Page Title="Admission Date Wise Fees Details" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="AdmissionDateWiseFeesDetails.aspx.cs" Inherits="AdmissionDateWiseFeesDetails" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="page-header d-print-none mb-4">
        <div class="container-xl">
            <div class="row g-2 align-items-center">
                <div class="col">
                    <h1 class="page-title">Fees Details of Date - <%= Request.QueryString["dt"] != null ? Server.HtmlEncode(Request.QueryString["dt"].ToString()) : "" %> </h1>
                    <div class="text-secondary mt-1">
                        <asp:Label runat="server" ID="lbl_message" ForeColor="Red"></asp:Label>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="card mb-3 mx-2"> 
        <div class="card-body">
            <div class="row">
                <div class="col-sm-12">
                    <div class="main-header pull-right">
                        <asp:Button ID="btn_all" runat="server" Text="All" class="btn btn-primary btn-sm" OnClick="btn_all_Click" />
                        <asp:Button ID="btn_govt" runat="server" Text="Govt" class="btn btn-success btn-sm" OnClick="btn_govt_Click" />
                        <asp:Button ID="btn_ngovt" runat="server" Text="Non Govt" class="btn btn-info btn-sm" OnClick="btn_ngovt_Click" />
                        <asp:Button ID="btn_jbs" runat="server" Text="JBS / Self" class="btn btn-warning btn-sm" OnClick="btn_jbs_Click" />
                        <asp:Button ID="btn_download" runat="server" Text="Download Excel" class="btn btn-danger btn-sm" OnClick="btn_download_Click" />
                    </div>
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

                            <asp:GridView ID="grid_product" runat="server" DataKeyNames="REGISTRATION_ID" Width="100%" AutoGenerateColumns="False" CssClass="table table-vcenter table-selectable" HeaderStyle-CssClass="bg-azure-lt text-white"
                                EnableModelValidation="True" ShowFooter="True">
                                <Columns>
                                    <%-- 0: SN --%>
                                    <asp:TemplateField HeaderText="SN">
                                        <HeaderStyle CssClass="bg-azure-lt text-white text-center" />
                                        <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <%-- Student & Course Info (1 - 6) --%>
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

                                    <%-- Govt Fees (7 - 11) --%>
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
                                    <asp:BoundField DataField="GOVT" HeaderText="GOVT TOTAL">
                                        <ItemStyle BackColor="#80D4FF" Font-Bold="True" />
                                    </asp:BoundField>

                                    <%-- Non-Govt / All Heads (12 - 31) --%>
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
                                    <asp:BoundField DataField="OTHER" HeaderText="OTHER">
                                        <ItemStyle BackColor="#FFC6C6" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="PHD" HeaderText="PHD">
                                        <ItemStyle BackColor="#FFC6C6" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="NONGOVT" HeaderText="NONGOVT TOTAL">
                                        <ItemStyle BackColor="#FF9999" Font-Bold="True" />
                                    </asp:BoundField>

                                    <%-- JBS / Self Fees (32 - 35) --%>
                                    <asp:BoundField DataField="JBS" HeaderText="JBS">
                                        <ItemStyle BackColor="#FFD595" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="MIGRATION" HeaderText="MIGRATION">
                                        <ItemStyle BackColor="#CDCDCD" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="SELF" HeaderText="SELF">
                                        <ItemStyle BackColor="#CDCDCD" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="JBS_SELF_AUTO" HeaderText="JBS / SELF TOTAL">
                                        <ItemStyle BackColor="#FFB366" Font-Bold="True" />
                                    </asp:BoundField>

                                    <%-- Grand Total (36) --%>
                                    <asp:BoundField DataField="TOTAL" HeaderText="TOTAL">
                                        <ItemStyle Font-Bold="True" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="FEES_DATE" HeaderText="FEES_DATE" DataFormatString="{0:dd MM yyyy}" HtmlEncode="False">
                                        <ItemStyle Font-Bold="True" />
                                    </asp:BoundField>
                                </Columns>
                                <FooterStyle BackColor="Maroon" Font-Bold="True" ForeColor="White" />
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
