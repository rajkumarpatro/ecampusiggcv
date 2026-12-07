<%@ Page Title="" Language="C#" MasterPageFile="~/Normal.master" AutoEventWireup="true" CodeFile="Testing.aspx.cs" Inherits="Testing" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor" TagPrefix="cc1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor" TagPrefix="cc1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="card">

        <div class="card-header">
            <h5>Admission Section</h5>
        </div>

        <div>
            <div class="card-block">
                <div class="form-material row">
                    <div class="form-group form-default form-static-label col-sm-2 " runat="server" style="display: none;">
                        <asp:DropDownList ID="ddl_admissionclasstype" runat="server" class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged"></asp:DropDownList>

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ForeColor="Red" runat="server" ErrorMessage="कृपया पाठ्यक्रम / कक्षा  चुनिये" ControlToValidate="ddl_admissionclass" ValidationGroup="g1" Display="Dynamic" Text="कृपया पाठ्यक्रम / कक्षा  चुनिये" InitialValue="0"></asp:RequiredFieldValidator>
                        <label class="float-label">पाठ्यक्रम/कक्षा<span class="text-danger">*</span></label>
                    </div>
                    <div class="form-group form-default form-static-label col-sm-2 " runat="server">
                        <asp:DropDownList ID="ddl_admissionclass" runat="server" class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged"></asp:DropDownList>

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ForeColor="Red" runat="server" ErrorMessage="कृपया पाठ्यक्रम / कक्षा  चुनिये" ControlToValidate="ddl_admissionclass" ValidationGroup="g1" Display="Dynamic" Text="कृपया पाठ्यक्रम / कक्षा  चुनिये" InitialValue="0"></asp:RequiredFieldValidator>
                        <label class="float-label">पाठ्यक्रम/कक्षा<span class="text-danger">*</span></label>
                    </div>
                    <div class="form-group form-default form-static-label col-sm-4">
                        <asp:DropDownList ID="ddl_combinationtest" class="form-control" runat="server"></asp:DropDownList>
                         

                    </div>

                </div>
            </div>
        </div>

    </div>
</asp:Content>

