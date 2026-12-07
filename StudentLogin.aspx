<%@ Page Title="Ecampus - Indira Gandhi Govt Arts and commerce College, Vaishali" Language="C#" MasterPageFile="~/Login.master" AutoEventWireup="true" CodeFile="StudentLogin.aspx.cs" Inherits="StudentLogin" %>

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
                    <h1 class="h3 text-center mb-2"> <asp:Label ID="lbl_StudentType" runat="server" /> Student Sign In</h1>
                </div>
                

                <div action="https://preview.tabler.io/" method="get" >
                    <div class="mb-3">
                        <label class="form-label" for="signin-email">ABC ID</label>
                        <asp:TextBox ID="txt_abcid" runat="server" CssClass="form-control" placeholder="Please enter your 12 Digit ABC_ID" MaxLength="12" onkeypress="return event.charCode >= 48 && event.charCode <= 57"></asp:TextBox>
                     </div>
                    <div class="mb-2">
                        <asp:Label ID="lbl_msg" runat="server" CssClass="text-danger d-block mb-1 small font-weight-bold"></asp:Label>
                        <asp:Label runat="server" ID="lblpwd" Visible="false" />
                        <asp:Label runat="server" ID="lblemail" Visible="false" />
                        <asp:Label runat="server" ID="Label1" Visible="false" />
                        <asp:Label runat="server" ID="lbl_mobile" Visible="false" />
                    </div> 
                    <div class="mb-2">
                        <div class="d-flex">
                            <label class="form-label" for="signin-password">Password</label>
                            <a href="forgot-password.html" class="form-label-description ms-auto">I forgot password</a>
                        </div>
                        <div class="input-group input-group-flat"> 
                            <asp:TextBox ID="txt_password" runat="server" CssClass="form-control" TextMode="Password" placeholder="••••••••"></asp:TextBox>
               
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
                    </div>
                    <asp:Panel ID="pnlStudentType" runat="server" Visible="false" CssClass="mb-3">
                        <label class="form-label">Student Type</label>
                        <asp:RadioButtonList ID="rblStudentType" runat="server" RepeatDirection="Horizontal" CssClass="d-flex gap-3">
                            <asp:ListItem Text="Regular" Value="Regular"></asp:ListItem>
                            <asp:ListItem Text="Private" Value="Private"></asp:ListItem>
                        </asp:RadioButtonList>
                    </asp:Panel>
                    <div class="form-footer">
                        <asp:Button ID="btn_login" runat="server" Text="Sign In" OnClick="btn_login_Click" CssClass="btn btn-primary w-100" /> 
                    </div>
                </div>
            </div>

            <div class="hr-text">or</div>

            <div class="card-body">
                <div class="row">
                    <div class="col">
                        <button type="button" class="btn w-100">
                            <!-- Download SVG icon from http://tabler.io/icons/icon/brand-github -->
                            <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" focusable="false" class="icon">
                                <path stroke="none" d="M0 0h24v24H0z" fill="none" />
                                <path d="M14 3v4a1 1 0 0 0 1 1h4" />
                                <path d="M17 21h-10a2 2 0 0 1 -2 -2v-14a2 2 0 0 1 2 -2h7l5 5v11a2 2 0 0 1 -2 2" />
                                <path d="M12 11l0 6" />
                                <path d="M9 14l6 0" />
                            </svg>New Registration
       
                        </button>
                    </div>
                    <div class="col">
                        <button type="button" class="btn w-100">
                            <!-- Download SVG icon from http://tabler.io/icons/icon/brand-x -->
                            <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" focusable="false" class="icon">
                               <path stroke="none" d="M0 0h24v24H0z" fill="none" />
	<path d="M15 21h-8a2 2 0 0 1 -2 -2v-6a2 2 0 0 1 2 -2h10a2 2 0 0 1 1.734 1.002" />
	<path d="M11 16a1 1 0 1 0 2 0a1 1 0 0 0 -2 0" />
	<path d="M8 11v-4a4 4 0 1 1 8 0v4" />
	<path d="M19 16v3" />
	<path d="M19 22v.01" />
                            </svg>Forgot Password
       
                        </button>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
