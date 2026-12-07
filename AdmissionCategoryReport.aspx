<%@ Page Title="Admission Category Report" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="AdmissionCategoryReport.aspx.cs" Inherits="AdmissionCategoryReport" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
   <%-- <asp:UpdatePanel ID="upAdmission" runat="server" UpdateMode="Conditional">
        <ContentTemplate>--%>

            <div class="page-header d-print-none mb-4">
                <div class="container-xl">
                    <div class="row g-2 align-items-center">
                        <div class="col">
                            <h1 class="page-title">Admission Category Report</h1>
                            <div class="text-secondary mt-1">
                                <asp:Label runat="server" Font-Size="Large" ID="lbl_message" ForeColor="Red"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body">
                    <div class="row">
                        <div class="mb-2 col-sm-2">
                            <label class="form-label">Select Year<span class="text-danger"></span></label>
                            <asp:DropDownList ID="ddl_session" class="form-control" runat="server" AutoPostBack="true" ClientIDMode="Static" OnSelectedIndexChanged="ddl_session_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                        <div class="col-sm-3 my-4">
                            <asp:Button ID="btn_submit" ValidationGroup="g1" runat="server" Text="Search" class="btn btn-sm btn-success mb-2 " OnClick="btn_submit_Click" />
                            <asp:Button ID="btn_download" runat="server" Text="Download Excel" class="btn btn-sm btn-primary mb-2 " OnClick="btn_download_Click" />
                        </div>
                    </div>
                    <div class="row">
                        <div id="advanced-table">
                            <div class="table-responsive" style="width: 100%; font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                                <asp:GridView runat="server" ID="gv_admission"
                                    CssClass="table table-vcenter table-selectable table-bordered"
                                    HeaderStyle-CssClass="bg-azure-lt text-white"
                                    AutoGenerateColumns="False" Width="100%">
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <tr>
                                                    <th rowspan="2" class="align-middle text-start">SN</th>
                                                    <th rowspan="2" class="align-middle">CLASS</th>
                                                    <th rowspan="2" class="align-middle">SEMESTER</th>

                                                    <th colspan="3" class="text-center bg-primary-subtle text-primary-emphasis">GEN</th>
                                                    <th colspan="3" class="text-center bg-success-subtle text-success-emphasis">ST</th>
                                                    <th colspan="3" class="text-center bg-secondary-subtle text-secondary-emphasis">SC</th>
                                                    <th colspan="3" class="text-center bg-warning-subtle text-warning-emphasis">OBC</th>
                                                    <th colspan="3" class="text-center bg-info-subtle text-info-emphasis">TOTAL</th>
                                                    <th colspan="3" class="text-center bg-danger-subtle text-danger-emphasis">DISABILITY</th>
                                                </tr>
                                                <tr>
                                                    <th class="bg-primary-subtle text-primary-emphasis">MALE</th>
                                                    <th class="bg-primary-subtle text-primary-emphasis">FEMALE</th>
                                                    <th class="bg-primary-subtle text-primary-emphasis">TOTAL</th>

                                                    <th class="bg-success-subtle text-success-emphasis">MALE</th>
                                                    <th class="bg-success-subtle text-success-emphasis">FEMALE</th>
                                                    <th class="bg-success-subtle text-success-emphasis">TOTAL</th>

                                                    <th class="bg-secondary-subtle text-secondary-emphasis">MALE</th>
                                                    <th class="bg-secondary-subtle text-secondary-emphasis">FEMALE</th>
                                                    <th class="bg-secondary-subtle text-secondary-emphasis">TOTAL</th>

                                                    <th class="bg-warning-subtle text-warning-emphasis">MALE</th>
                                                    <th class="bg-warning-subtle text-warning-emphasis">FEMALE</th>
                                                    <th class="bg-warning-subtle text-warning-emphasis">TOTAL</th>

                                                    <th class="bg-info-subtle text-info-emphasis">MALE</th>
                                                    <th class="bg-info-subtle text-info-emphasis">FEMALE</th>
                                                    <th class="bg-info-subtle text-info-emphasis">GRAND TOTAL</th>

                                                    <th class="bg-danger-subtle text-danger-emphasis">MALE</th>
                                                    <th class="bg-danger-subtle text-danger-emphasis">FEMALE</th>
                                                    <th class="bg-danger-subtle text-danger-emphasis">TOTAL</th>
                                                </tr>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                        </asp:TemplateField>

                                        <asp:BoundField DataField="Class" HeaderText="Class" />
                                        <asp:BoundField DataField="SEMESTER" HeaderText="Semester" />

                                        <asp:BoundField DataField="MALE GEN" ItemStyle-CssClass="bg-primary-subtle text-primary-emphasis" />
                                        <asp:BoundField DataField="FEMALE GEN" ItemStyle-CssClass="bg-primary-subtle text-primary-emphasis" />
                                        <asp:BoundField DataField="TOTAL GEN" ItemStyle-CssClass="bg-primary-subtle text-primary-emphasis fw-bold" />

                                        <asp:BoundField DataField="MALE ST" ItemStyle-CssClass="bg-success-subtle text-success-emphasis" />
                                        <asp:BoundField DataField="FEMALE ST" ItemStyle-CssClass="bg-success-subtle text-success-emphasis" />
                                        <asp:BoundField DataField="TOTAL ST" ItemStyle-CssClass="bg-success-subtle text-success-emphasis fw-bold" />

                                        <asp:BoundField DataField="MALE SC" ItemStyle-CssClass="bg-secondary-subtle text-secondary-emphasis" />
                                        <asp:BoundField DataField="FEMALE SC" ItemStyle-CssClass="bg-secondary-subtle text-secondary-emphasis" />
                                        <asp:BoundField DataField="TOTAL SC" ItemStyle-CssClass="bg-secondary-subtle text-secondary-emphasis fw-bold" />

                                        <asp:BoundField DataField="MALE OBC" ItemStyle-CssClass="bg-warning-subtle text-warning-emphasis" />
                                        <asp:BoundField DataField="FEMALE OBC" ItemStyle-CssClass="bg-warning-subtle text-warning-emphasis" />
                                        <asp:BoundField DataField="TOTAL OBC" ItemStyle-CssClass="bg-warning-subtle text-warning-emphasis fw-bold" />

                                        <asp:BoundField DataField="MALE TOTAL" ItemStyle-CssClass="bg-info-subtle text-info-emphasis" />
                                        <asp:BoundField DataField="FEMALE TOTAL" ItemStyle-CssClass="bg-info-subtle text-info-emphasis" />
                                        <asp:BoundField DataField="GRAND TOTAL" ItemStyle-CssClass="bg-info-subtle text-info-emphasis fw-bold" />

                                        <asp:BoundField DataField="MALE PH" ItemStyle-CssClass="bg-danger-subtle text-danger-emphasis" />
                                        <asp:BoundField DataField="FEMALE PH" ItemStyle-CssClass="bg-danger-subtle text-danger-emphasis" />
                                        <asp:BoundField DataField="TOTAL PH" ItemStyle-CssClass="bg-danger-subtle text-danger-emphasis fw-bold" />

                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>

                </div>
            </div>
       <%-- </ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>

