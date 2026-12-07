<%@ Page Title="Admission Date Wise Fees Details" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="PVTAdmissionDateWiseFeesDetails.aspx.cs" Inherits="PVTAdmissionDateWiseFeesDetails" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server"> 
    <div class="page-header d-print-none mb-4">
    <div class="container-xl">
        <div class="row g-2 align-items-center">
            <div class="col">
                <h1 class="page-title"> Fees Details of Date - <%= Request.QueryString["dt"] != null ? Server.HtmlEncode(Request.QueryString["dt"].ToString()) : "" %></h1>
                <div class="text-secondary mt-1"><asp:Label runat="server" ID="lbl_message" ForeColor="Red"></asp:Label> </div>  
            </div>
        </div>
    </div>
</div>

<div class="card mb-3 mx-2"> 
    <div class="card-body">
        <div class="row">
            <div class="col-sm-12">
    <div class="main-header pull-right"> 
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
                        <asp:GridView ID="grid_product" runat="server" DataKeyNames="REGISTRATION_ID" Width="100%" AutoGenerateColumns="False"
                                CssClass="table table-vcenter table-selectable" HeaderStyle-CssClass="bg-azure-lt text-white"
         EnableModelValidation="True" ShowFooter="True">
    <Columns>
        <%-- 0: SN --%>
                <asp:TemplateField HeaderText="SN">
            <headerstyle cssclass="bg-azure-lt text-white text-center" />
            <itemstyle cssclass="bg-indigo-lt text-dark text-center fw-bold" />
            <itemtemplate>
                <%# Container.DataItemIndex + 1 %>
            </itemtemplate>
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

        <%-- Govt Fees (7 - 10) --%>
        <asp:BoundField DataField="PR_FEES" HeaderText="PR_FEES"><ItemStyle BackColor="#B7E8FF" /></asp:BoundField>
        <asp:BoundField DataField="NPR_FEES" HeaderText="NPR_FEES"><ItemStyle BackColor="#B7E8FF" /></asp:BoundField>
        <asp:BoundField DataField="JBS" HeaderText="JBS"><ItemStyle BackColor="#B7E8FF" /></asp:BoundField>
        <asp:BoundField DataField="FORWARDING" HeaderText="FORWARDING"><ItemStyle BackColor="#B7E8FF" /></asp:BoundField>
        
         
        <%-- Grand Total (11) --%>
        <asp:BoundField DataField="TOTAL" HeaderText="TOTAL"><ItemStyle Font-Bold="True" /></asp:BoundField>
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