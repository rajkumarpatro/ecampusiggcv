<%@ Page Language="C#" MasterPageFile="~/login.master" AutoEventWireup="true" CodeFile="AdminLogin.aspx.cs" Inherits="AdminLogin" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="container container-tight py-4">
        
        <div class="card card-md">
            <div class="card-body">
                <div class="text-center mb-4">
                    <!-- BEGIN NAVBAR LOGO -->
                    <a href="Index.aspx" aria-label="Tabler" class="navbar-brand navbar-brand-autodark">
                        <img src="images/favicon.png" alt="Logo" class="mb-1"
                            style="width: 75px; height: auto; filter: drop-shadow(0px 8px 12px rgba(111, 66, 193, 0.2));" />
                    </a>
                    <!-- END NAVBAR LOGO -->
                    <h1 class="h2 text-center mb-2">E-CAMPUS</h1>
                    <h1 class="h3 text-center mb-2">Admin Sign In</h1>
                </div>


                <div action="https://preview.tabler.io/" method="get" novalidate>
                    <div class="mb-3">
                        <label class="form-label">USER ID<span class="text-danger">*</span></label>
                        <asp:TextBox ID="txt_user" runat="server" CssClass="form-control" placeholder="Please enter your 12 Digit ABC_ID" MaxLength="12" onkeypress="return event.charCode >= 48 && event.charCode <= 57"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator13" ForeColor="Red" runat="server" ErrorMessage="Please Enter User ID" ControlToValidate="txt_user" ValidationGroup="g1" CssClass="text-danger "></asp:RequiredFieldValidator>

                    </div>
                    <div class="mb-2">
                        <div class="d-flex">
                            <label class="form-label" for="signin-password">Password <span class="text-danger">*</span></label>
                            <asp:LinkButton ID="lnk_forgot" runat="server" OnClick="lnk_forgot_Click" class="form-label-description ms-auto">I forgot password</asp:LinkButton>
                        </div>
                        <div class="input-group input-group-flat">
                            <asp:TextBox ID="txt_password" runat="server" CssClass="form-control" TextMode="Password" placeholder="•••••••••••"></asp:TextBox>

                            <span class="input-group-text">
                                <button type="button" class="link-secondary input-group-link border-0 bg-transparent p-0" title="Show password" aria-label="Show password" aria-pressed="false" data-bs-toggle="tooltip" data-password-toggle="signin-password">
                                    <!-- Download SVG icon from http://tabler.io/icons/icon/eye -->
                                    <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" focusable="false" class="icon icon-toggle-show">
                                        <path d="M10 12a2 2 0 1 0 4 0a2 2 0 0 0 -4 0" />
                                        <path d="M21 12c-2.4 4 -5.4 6 -9 6c-3.6 0 -6.6 -2 -9 -6c2.4 -4 5.4 -6 9 -6c3.6 0 6.6 2 9 6" />
                                    </svg>
                                    <!-- Download SVG icon from http://tabler.io/icons/icon/eye-off -->
                                    <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" focusable="false" class="icon icon-toggle-hide d-none">
                                        <path d="M10.585 10.587a2 2 0 0 0 2.829 2.828" />
                                        <path d="M16.681 16.673a8.717 8.717 0 0 1 -4.681 1.327c-3.6 0 -6.6 -2 -9 -6c1.272 -2.12 2.712 -3.678 4.32 -4.674m2.86 -1.146a9.055 9.055 0 0 1 1.82 -.18c3.6 0 6.6 2 9 6c-.666 1.11 -1.379 2.067 -2.138 2.87" />
                                        <path d="M3 3l18 18" />
                                    </svg>
                                </button>
                            </span>
                        </div>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="Please Enter Your Password" ControlToValidate="txt_password" ValidationGroup="g1" CssClass="text-danger "></asp:RequiredFieldValidator>
                    </div>
                    <div id="dv_forgot" runat="server" class="card p-3 mb-3 bg-light border-0" style="border-radius: 10px;">
                        <div class="form-group mb-2">
                            <label class="font-weight-bold text-muted small mb-1">Registered Mobile No.</label>
                            <asp:TextBox ID="txt_forgot" runat="server" CssClass="form-control" Style="border-radius: 8px;" PlaceHolder="Enter 10 Digit Mobile No." MaxLength="10"></asp:TextBox>

                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True" TargetControlID="txt_forgot" ValidChars="0987654321"></asp:FilteredTextBoxExtender>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ForeColor="Red" runat="server" ErrorMessage="Please Enter Your Registered Mobile No." ControlToValidate="txt_forgot" ValidationGroup="g2" Display="Dynamic" CssClass="text-danger small mt-1 d-block"></asp:RequiredFieldValidator>
                        </div>
                        <asp:Button ID="btn_send" ValidationGroup="g2" runat="server" Text="Send Password" class="btn btn-warning w-100" Style="border-radius: 8px;" OnClick="btn_send_Click" />
                    </div>
                    <div class="text-center mt-2">
                        <asp:Label ID="lbl_msg" runat="server" CssClass="small font-weight-bold text-danger"></asp:Label>
                    </div>

                    <div class="form-footer">
                        <asp:Button ID="btn_login" runat="server" Text="Sign In" OnClick="btn_login_Click" CssClass="btn btn-sm btn-primary w-100" />
                    </div>
                </div>
            </div>

        </div>
        </div>
</asp:Content>
