<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="FacultyChangePassword.aspx.cs" Inherits="FacultyChangePassword" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="page-header d-print-none mb-4">
        <div class="container-xl">
            <div class="row g-2 align-items-center">
                <div class="col">
                    <h1 class="page-title">Faculty Change Password </h1>
                    <div class="text-secondary mt-1"></div>
                </div>
            </div>
        </div>
    </div>

    <div class="card mb-3 mx-2">
        <div class="card-body">
            <div class="row">

                <div class="col-sm-4">
                    <label class="form-label">Old Password <span class="text-danger">*</span> </label>
                    <asp:TextBox ID="txt_oldpass" runat="server" TextMode="Password" CssClass="form-control mb-3"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfv_oldpass" runat="server" ErrorMessage="Enter Old Password" ControlToValidate="txt_oldpass" ValidationGroup="g1" ForeColor="Red" Display="Dynamic"> </asp:RequiredFieldValidator>
                </div>

                <div class="col-sm-4">
                    <label class="form-label">New Password <span class="text-danger">*</span> </label>
                    <asp:TextBox ID="txt_newpass" runat="server" TextMode="Password" CssClass="form-control mb-3"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfv_newpass" runat="server" ErrorMessage="Enter New Password" ControlToValidate="txt_newpass" ValidationGroup="g1" ForeColor="Red" Display="Dynamic"> </asp:RequiredFieldValidator>
                </div>

                <div class="col-sm-4">
                    <label class="form-label">Confirm Password <span class="text-danger">*</span> </label>
                    <asp:TextBox ID="txt_confirmpass" runat="server" TextMode="Password" CssClass="form-control mb-3"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfv_confirmpass" runat="server" ErrorMessage="Enter Confirm Password" ControlToValidate="txt_confirmpass" ValidationGroup="g1" ForeColor="Red" Display="Dynamic"> </asp:RequiredFieldValidator>
                    <asp:CompareValidator ID="cv_password" runat="server" ErrorMessage="Password Not Matched" ControlToCompare="txt_newpass" ControlToValidate="txt_confirmpass" ValidationGroup="g1" ForeColor="Red" Display="Dynamic"> </asp:CompareValidator>
                </div>

                <div class="col-sm-12 mt-3">
                    <asp:Label ID="lbl_msg" runat="server" Font-Bold="true"></asp:Label>
                </div>
            </div>

            <div class="row justify-content-end align-content-end">
                <div class="col-sm-2">
                    <asp:Button ID="btn_change_password" runat="server" Text="Change Password" CssClass="btn btn-sm btn-primary mb-3" ValidationGroup="g1" OnClick="btn_change_password_Click" />
                </div>

            </div>
        </div>
    </div>

</asp:Content>

