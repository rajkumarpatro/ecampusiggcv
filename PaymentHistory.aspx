<%@ Page Title="" Language="C#" MasterPageFile="~/Student.master" AutoEventWireup="true" CodeFile="PaymentHistory.aspx.cs" Inherits="PaymentHistory" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="page-header d-print-none mb-4">
        <div class="container-xl">
            <div class="row g-2 align-items-center">
                <div class="col">
                    <h1 class="page-title">Payment History</h1>
                    <div class="text-secondary mt-1">
                        <asp:Label runat="server" ID="lbl_id" Visible="false"></asp:Label>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="card mb-3 mx-2">
        <div class="card-body">
            <div class="row">
                <div class="col-md-12">
                    <h4 class="card-title">Fees Other Than Admission</h4>
                </div>
                <div class="col-md-12">
                    <div id="advanced-table">
                        <div class="table-responsive" style="width: 100%; font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                            <asp:GridView ID="grid_subjects" runat="server" Width="100%" EmptyDataText="No records found" DataKeyNames="FEES_DETAILS_ID"
                                AutoGenerateColumns="False" CssClass="table table-vcenter table-selectable" HeaderStyle-CssClass="bg-teal text-teal-fg">
                                <Columns>
                                    <asp:TemplateField HeaderText="SN">
                                        <HeaderStyle CssClass="bg-teal text-teal-fg" />
                                        <ItemStyle CssClass="bg-teal-lt " />
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="FEES_TYPE_SHORT_NAME" HeaderText="FEES_TYPE" />
                                    <asp:BoundField DataField="AMT" HeaderText="AMT" />
                                    <asp:BoundField DataField="TRANSACTION_DATE" HeaderText="TRANSACTION_DATE" />
                                    <asp:TemplateField HeaderText="RECIEPT">
                                        <ItemTemplate>
                                            <a href='OtherFeesReceipt.aspx?fdid=<%# Eval("FEES_DETAILS_ID") %>'
                                                class="btn btn-sm btn-primary">Click for Receipt
                                            </a>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>

