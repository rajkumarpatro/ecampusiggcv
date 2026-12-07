<%@ Page Title="Admission Category Report" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="AdmissionCategoryReport - Copy.aspx.cs" Inherits="AdmissionCategoryReport" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .text-normal {
            text-transform: none; /* or capitalize or lowercase as needed */
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">


    <div class="card">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />
        <div class="card-header">
            <h4>Admission Category Report</h4>
            <asp:Label runat="server" Font-Size="Large" ID="lbl_message" ForeColor="Red"></asp:Label>
        </div>
        <div class="card-block"> 
            <div class="form-material">
                <div class="row">
                    <div class="form-group form-default form-static-label col-sm-2">
                        <asp:DropDownList ID="ddl_session" class="form-control" runat="server" AutoPostBack="true" ClientIDMode="Static" OnSelectedIndexChanged="ddl_session_SelectedIndexChanged"></asp:DropDownList>
                        <label class="form-label">Select Year<span class="text-danger"></span></label>
                    </div>
                    <div class="col-sm-3">
                        <asp:Button ID="btn_submit" ValidationGroup="g1" runat="server" Text="Search" class="btn btn-sm waves-effect waves-light btn-success" OnClick="btn_submit_Click" />
                        <asp:Button ID="btn_download" runat="server" Text="Download Excel" class="btn btn-sm waves-effect waves-light btn-primary" OnClick="btn_download_Click" />
                    </div>
                </div>
                <div class="table-responsive" style="width: 100%; overflow-x: auto;">
    <asp:GridView runat="server" ID="gv_admission" CssClass="table-hover table-bordered table-striped gv-custom p-0 text-uppercase"
        AutoGenerateColumns="False" Width="100%">

        <HeaderStyle Font-Size="13px" />
        <RowStyle Font-Size="12px" />

        <Columns>
            <asp:TemplateField HeaderText="SN">
                <ItemTemplate>
                    <%# Container.DataItemIndex + 1 %>
                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Left" />
            </asp:TemplateField>

            <asp:BoundField DataField="Class" HeaderText="Class"></asp:BoundField>
            <asp:BoundField DataField="SEMESTER" HeaderText="Semester"></asp:BoundField>
             
            <asp:TemplateField>
                <HeaderTemplate>MALE<br />GEN</HeaderTemplate>
                <ItemTemplate><%# Eval("MALE GEN") %></ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField>
                <HeaderTemplate>FEMALE<br />GEN</HeaderTemplate>
                <ItemTemplate><%# Eval("FEMALE GEN") %></ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField>
                <HeaderTemplate>MALE<br />ST</HeaderTemplate>
                <ItemTemplate><%# Eval("MALE ST") %></ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField>
                <HeaderTemplate>FEMALE<br />ST</HeaderTemplate>
                <ItemTemplate><%# Eval("FEMALE ST") %></ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField>
                <HeaderTemplate>MALE<br />SC</HeaderTemplate>
                <ItemTemplate><%# Eval("MALE SC") %></ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField>
                <HeaderTemplate>FEMALE<br />SC</HeaderTemplate>
                <ItemTemplate><%# Eval("FEMALE SC") %></ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField>
                <HeaderTemplate>MALE<br />OBC</HeaderTemplate>
                <ItemTemplate><%# Eval("MALE OBC") %></ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField>
                <HeaderTemplate>FEMALE<br />OBC</HeaderTemplate>
                <ItemTemplate><%# Eval("FEMALE OBC") %></ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField>
                <HeaderTemplate>MALE<br />TOTAL</HeaderTemplate>
                <ItemTemplate><%# Eval("MALE TOTAL") %></ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField>
                <HeaderTemplate>FEMALE<br />TOTAL</HeaderTemplate>
                <ItemTemplate><%# Eval("FEMALE TOTAL") %></ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField>
                <HeaderTemplate>GRAND<br />TOTAL</HeaderTemplate>
                <ItemTemplate><%# Eval("GRAND TOTAL") %></ItemTemplate>
            </asp:TemplateField>

        </Columns>

    </asp:GridView>
</div>
            </div>
        </div>
    </div>
</asp:Content>

