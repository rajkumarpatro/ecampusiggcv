<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="AdmissionInstructions.aspx.cs" Inherits="AdmissionInstructions" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="upAdmission" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <div class="page-header d-print-none mb-4">
                <div class="container-xl">
                    <div class="row g-2 align-items-center">
                        <div class="col">
                            <h1 class="page-title">Instructions</h1>
                            <div class="text-secondary mt-1"></div>

                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body">
                    <div class="row mb-3">
                        <div class="mb-3  col-sm-4">
                            <label for="Mapped _Subject" class="form-label">Instructions for <span class="text-danger">*</span> </label>
                            <asp:DropDownList ID="ddl_category" runat="server" CssClass="form-control" AutoPostBack="True"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ForeColor="Red" runat="server" ErrorMessage="कृपया वर्ग चुनिये" ControlToValidate="ddl_category" ValidationGroup="g1" Display="Dynamic" Text="कृपया वर्ग चुनिये" InitialValue="Select (चुनिये)"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-sm-4">
                            <asp:Button ID="btn_update" ValidationGroup="g1" runat="server" Text="Update" class="mb-3 btn btn-sm btn-success" OnClick="btn_update_Click" />
                            <asp:Button ID="btn_done" runat="server" Text="Done" class="mb-3 btn btn-sm btn-success" OnClick="btn_done_Click" />
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-12">
                            <span runat="server" id="span_ins"></span>
                            <cc1:Editor runat="server" ID="txt_ins" Height="400px" Width="100%"></cc1:Editor>
                        </div>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

