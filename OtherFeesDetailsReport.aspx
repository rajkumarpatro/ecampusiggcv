<%@ Page Title="" Language="C#" MasterPageFile="~/home.master" AutoEventWireup="true" CodeFile="OtherFeesDetailsReport.aspx.cs" Inherits="OtherFeesDetailsReport" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="page-header d-print-none mb-4">
        <div class="container-xl">
            <div class="row g-2 align-items-center">
                <div class="col">
                    <h1 class="page-title">Other Fees Details Report
&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Label runat="server" Font-Size="Large" ID="lbl_message" ForeColor="Red"> </asp:Label>
                        &nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Label runat="server" Font-Size="Large" ID="lbl_TotalAmount" ForeColor="Red"> </asp:Label></h1>
                    <div class="text-secondary mt-1"></div>
                </div>
            </div>
        </div>
    </div>

    <div class="card mb-3 mx-2">
        <div class="card-body">
            <div class="row">

                <div class="col-md-2">
                    <label>Fees Type</label>
                    <asp:DropDownList ID="ddl_fees_type" runat="server" CssClass="form-select form-select-sm mb-3"></asp:DropDownList>
                </div>

                <div class="col-md-2">
                    <label>Fees Category</label>
                    <asp:DropDownList ID="ddl_fees_fund_name" runat="server" CssClass="form-select form-select-sm mb-3">
                        <asp:ListItem Text="All" Value=""></asp:ListItem>
                        <asp:ListItem Text="GOVT" Value="GOVT"></asp:ListItem>
                        <asp:ListItem Text="NON GOVT" Value="NON GOVT"></asp:ListItem>
                        <asp:ListItem Text="PD" Value="PD"></asp:ListItem>
                        <asp:ListItem Text="JBS" Value="JBS"></asp:ListItem>
                        <asp:ListItem Text="AUTONOMOUS" Value="AUTONOMOUS"></asp:ListItem>
                        <asp:ListItem Text="SELF FINANCE" Value="SELF FINANCE"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator7" ForeColor="Red" runat="server" ErrorMessage="Please Select Fees Fund Amount" ControlToValidate="ddl_fees_fund_name" ValidationGroup="g1" InitialValue="0" Display="Dynamic" Text="Select Fees Fund Amount"></asp:RequiredFieldValidator>
                </div>

                <div class="col-md-2">
                    <label>Is Settled</label>
                    <asp:DropDownList ID="dll_Adjusted" runat="server" CssClass="form-select form-select-sm mb-3">
                        <asp:ListItem Text="All" Value=""></asp:ListItem>
                        <asp:ListItem Text="Settled" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Unsettled" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="col-md-1">
                    <label>From Date</label>
                    <asp:TextBox ID="txt_from_date" Format="dd-MM-yyyy" runat="server" class="form-control form-select-sm mb-3" MaxLength="10"></asp:TextBox>
                    <asp:CalendarExtender ID="CalendarExtender1" runat="server" Enabled="True" TargetControlID="txt_from_date" Format="dd-MM-yyyy"></asp:CalendarExtender>
                </div>

                <div class="col-md-1">
                    <label>To Date</label>
                    <asp:TextBox ID="txt_to_date" Format="dd-MM-yyyy" runat="server" class="form-control form-select-sm mb-3" MaxLength="10"></asp:TextBox>
                    <asp:CalendarExtender ID="CalendarExtender" runat="server" Enabled="True" TargetControlID="txt_to_date" Format="dd-MM-yyyy"></asp:CalendarExtender>
                </div>

                <div class="col-md-4 my-4">
                    <asp:Button ID="btn_search" runat="server" Text="Search" ValidationGroup="g1" CssClass="btn btn-success btn-sm has-ripple" OnClick="btn_search_Click" />
                    <asp:Button ID="btn_reset" runat="server" Text="Reset" CssClass="btn btn-primary btn-sm has-ripple" OnClick="btn_reset_Click" />
                    <asp:Button ID="btn_download" runat="server" Text="Download Excel" class="btn btn-sm btn-primary has-ripple" OnClick="btn_download_Click" />
                </div>

            </div>
        </div>
    </div>

    <div class="card mb-3 mx-2">
        <div class="card-body p-0">
            <div class="row">
                <div class="col-md-12">
                    <div id="advanced-table">
                        <div class="table-responsive" style="width: 100%; font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                            <asp:GridView ID="gv_report" runat="server" AutoGenerateColumns="False" CssClass="table table-vcenter table-selectable" HeaderStyle-CssClass="bg-azure-lt text-white" DataKeyNames="FEES_DETAILS_ID" Width="100%">

                                <Columns>

                                    <asp:TemplateField HeaderText="SN">
                                        <HeaderStyle CssClass="bg-azure-lt text-white text-center" />
                                        <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="REGISTRATION_ID" HeaderText="Registration ID" />

                                    <asp:BoundField DataField="STUDENT_NAME" HeaderText="Student Name" />

                                    <asp:BoundField DataField="FATHERNAME" HeaderText="Father Name" />

                                    <asp:BoundField DataField="CourseName" HeaderText="Course Name" />

                                    <asp:BoundField DataField="FEES_TYPE_SHORT_NAME" HeaderText="Fees Type" />

                                    <asp:BoundField DataField="FEES_FUND_NAME" HeaderText="Fees Categor" />

                                    <asp:TemplateField HeaderText="Settled">
                                        <ItemTemplate>
                                            <asp:CheckBox
                                                ID="chkAdjusted"
                                                runat="server"
                                                Checked='<%# Convert.ToInt32(Eval("ADJUSTED")) == 1 %>'
                                                AutoPostBack="true"
                                                OnCheckedChanged="chkAdjusted_CheckedChanged" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="AMT" HeaderText="Amount" />

                                    <asp:BoundField DataField="TRANSACTION_DATE" HeaderText="Transaction Date" DataFormatString="{0:dd-MM-yyyy}" />

                                </Columns>

                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>



</asp:Content>

