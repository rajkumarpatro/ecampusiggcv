<%@ Page Title="" Language="C#" MasterPageFile="~/login.master" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
     
    <style>
        .wh-50 {
            width: 70px;
            height: 70px;
        }

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
  
        <section class="login-block">
    <!-- Container-fluid starts -->
    <div class="container">
        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
        <div class="row">
            <div class="col-sm-12">
                <!-- Authentication card start -->
                
                    <div class="md-float-material form-material">
                        <div class="text-center">
                            <img class="wh-50" src="images/favicon.png" alt="logo.png">
                        </div>
                        <div class="auth-box card">
                            <div class="card-block">
                                <div class="row m-b-20">
                                    <div class="col-md-12">
                                        <h3 class="text-center">Sign In</h3>
                                    </div>
                                </div>
                                <div class="form-group form-primary mt-2"> 
                                    <asp:TextBox ID="txt_abcid" runat="server" CssClass="form-control" MaxLength="12"></asp:TextBox>
                                    <span class="form-bar"></span>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True" TargetControlID="txt_abcid" ValidChars="0123456789" />
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server"
                                        ErrorMessage="Please enter your 12 digit ABC ID" ControlToValidate="txt_abcid"
                                        ValidationExpression="\d{12}" ValidationGroup="g1" Display="Dynamic" CssClass="text-danger" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                                        ErrorMessage="Please enter your 12 digit ABC ID" ControlToValidate="txt_abcid"
                                        ValidationGroup="g1" Display="Dynamic" CssClass="text-danger" /> 
                                    <label class="float-label">Enter your ABC ID<span class="text-danger">*</span></label>
                                </div>
                                
                                <div class="form-group form-primary mt-2"> 
                                     <asp:DropDownList runat="server" ID="ddlSemester" class="default-select  form-control"></asp:DropDownList>
                                    <span class="form-bar"></span>
                                    <label class="float-label">Select Semester<span class="text-danger">*</span></label> 
                                </div>

                                <div class="form-group form-primary mt-2"> 
                                    <asp:TextBox ID="txt_password" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"  ErrorMessage="Please enter your password" ControlToValidate="txt_password"  ValidationGroup="g1" Display="Dynamic" CssClass="text-danger" /> 
                                    <span class="form-bar"></span>
                                    <label class="float-label">Enter Your Password</label>
                                </div>

                                <div class="row m-t-25 text-left">
                                    <div class="col-12">
                                        <div class="checkbox-fade fade-in-primary d-">
                                            <label>
                                                <input type="checkbox" value="">
                                                <span class="cr"><i class="cr-icon icofont icofont-ui-check txt-primary"></i></span>
                                                <span class="text-inverse">Remember me</span>
                                            </label>
                                        </div>
                                        <div class="forgot-phone text-right f-right">
                                            <a href="#" class="text-right f-w-600"> Forgot Password?</a>
                                        </div>
                                    </div>
                                </div>
                                <div class="row m-t-30">
                                    <div class="col-md-12">
                                        <asp:Button ID="btn_login" ValidationGroup="g1" runat="server" Text="Login"   OnClick="btn_login_Click" CssClass="btn btn-primary btn-md btn-block waves-effect waves-light text-center m-b-20" /> 
                                    </div>
                                </div>
                                <hr/> 
                            </div>
                        </div>
                    </div>
                    <!-- end of form -->
            </div>
            <!-- end of col-sm-12 -->
        </div>
        <!-- end of row -->
    </div>
    <!-- end of container-fluid -->
</section>









</asp:Content>
