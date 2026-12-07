<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="CourseFees.aspx.cs" Inherits="CourseFees" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .gv-custom th, .gv-custom td {
            border: 1px solid #7d7d7d !important;
            padding: 3px 6px !important;
            font-size: 12px;
            white-space: nowrap;
            text-align: center;
        }

        .gv-custom th {
            color: #000;
            font-weight: 600;
        }

        .blue-col {
            background: #bfe7f5 !important;
        }

        .be-col {
            background: #efa15e !important;
        }

        .pink-col {
            background: #e8b6b6 !important;
        }

        .yellow-col {
            background: #ffe599 !important;
        }

        .gray-col {
            background: #d9d9d9 !important;
        }

        .green-col {
            background: #c6efce !important;
            font-weight: bold;
        }

        .preview-header {
            background: #fff3cd;
            color: #856404;
            font-weight: bold;
            padding: 8px 15px;
            border-radius: 4px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%--<asp:UpdatePanel ID="upAdmission" runat="server" UpdateMode="Conditional">
        <ContentTemplate>--%>

            <div class="page-header d-print-none mb-4">
                <div class="container-xl">
                    <div class="row g-2 align-items-center">
                        <div class="col">
                            <h1 class="page-title">Admission Fees Details</h1>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body">
                    <div class="row mb-2">
                        <div class="col-sm-4">
                            <asp:FileUpload ID="fuExcel" runat="server" CssClass="form-control-file mb-3" />
                        </div>
                        <div class="col-sm-2">
                            <asp:Button ID="btnImport" runat="server" Text="Preview Import" CssClass="btn btn-sm btn-info mb-3" OnClick="btnImport_Click" />
                        </div>
                        <div class="col-sm-2">
                            <asp:Button ID="btnSubmit" runat="server" Text="Submit Preview Data" CssClass="btn btn-sm btn-success mb-3" OnClick="btnSubmit_Click" Enabled="false" />
                        </div>
                        <div class="col-sm-2">
                            <asp:Button ID="btnDownload" runat="server" Text="Download Existing" CssClass="btn btn-sm btn-danger mb-3" OnClick="btnDownload_Click" />
                        </div>
                    </div>
                </div>

                <!-- EXCEL PREVIEW SECTION -->
                <asp:Panel ID="pnlPreview" runat="server" Visible="false" CssClass="card-body mt-2">
                    <div class="preview-header mb-2">
                        📋 Excel File Preview Data (Review before submitting to Database)
                    </div>
                    <div class="table-responsive">
                        <asp:GridView ID="gvPreview" runat="server" CssClass="table table-hover table-bordered gv-custom p-0">
                        </asp:GridView>
                    </div>
                </asp:Panel>

                <div class="card-body">
                    <div class="row">
                        <h6 class="text-primary">Database Records</h6>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="body table-responsive">
                                <asp:GridView ID="gvFees" runat="server" AutoGenerateColumns="False" CssClass="table-hover table-bordered table-striped gv-custom p-0">
                                    <Columns>
                                        <asp:BoundField DataField="FEES_ID" HeaderText="ID" />
                                        <asp:BoundField DataField="COURSE_ID" Visible="false" HeaderText="COURSE ID" />
                                        <asp:BoundField DataField="CourseName" HeaderText="COURSE NAME" />
                                        <asp:BoundField DataField="TF" HeaderText="TF">
                                            <ItemStyle CssClass="blue-col" />
                                            <HeaderStyle CssClass="blue-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="LAB" HeaderText="LAB">
                                            <ItemStyle CssClass="blue-col" />
                                            <HeaderStyle CssClass="blue-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="AD" HeaderText="AD">
                                            <ItemStyle CssClass="blue-col" />
                                            <HeaderStyle CssClass="blue-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="ST" HeaderText="ST">
                                            <ItemStyle CssClass="blue-col" />
                                            <HeaderStyle CssClass="blue-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="UNI" HeaderText="UNI">
                                            <ItemStyle CssClass="be-col" />
                                            <HeaderStyle CssClass="be-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="PF" HeaderText="AF">
                                            <ItemStyle CssClass="be-col" />
                                            <HeaderStyle CssClass="be-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="AF" HeaderText="SG">
                                            <ItemStyle CssClass="be-col" />
                                            <HeaderStyle CssClass="be-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="PBF" HeaderText="PBF">
                                            <ItemStyle CssClass="be-col" />
                                            <HeaderStyle CssClass="be-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Sports" HeaderText="SPORTS">
                                            <ItemStyle CssClass="be-col" />
                                            <HeaderStyle CssClass="be-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="DEV" HeaderText="CDF">
                                            <ItemStyle CssClass="be-col" />
                                            <HeaderStyle CssClass="be-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="CR" HeaderText="CR">
                                            <ItemStyle CssClass="pink-col" />
                                            <HeaderStyle CssClass="pink-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="LIB" HeaderText="PGLIB">
                                            <ItemStyle CssClass="pink-col" />
                                            <HeaderStyle CssClass="pink-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="PWF" HeaderText="REF">
                                            <ItemStyle CssClass="pink-col" />
                                            <HeaderStyle CssClass="pink-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="ID" HeaderText="ID CARD">
                                            <ItemStyle CssClass="pink-col" />
                                            <HeaderStyle CssClass="pink-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="CYC" HeaderText="CYC">
                                            <ItemStyle CssClass="pink-col" />
                                            <HeaderStyle CssClass="pink-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="IEF" HeaderText="IEF">
                                            <ItemStyle CssClass="pink-col" />
                                            <HeaderStyle CssClass="pink-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="CM" HeaderText="CM">
                                            <ItemStyle CssClass="pink-col" />
                                            <HeaderStyle CssClass="pink-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="PW" HeaderText="PWF">
                                            <ItemStyle CssClass="pink-col" />
                                            <HeaderStyle CssClass="pink-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="RED" HeaderText="RED">
                                            <ItemStyle CssClass="pink-col" />
                                            <HeaderStyle CssClass="pink-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="PROS" HeaderText="PROS">
                                            <ItemStyle CssClass="pink-col" />
                                            <HeaderStyle CssClass="pink-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="MED" HeaderText="MED">
                                            <ItemStyle CssClass="pink-col" />
                                            <HeaderStyle CssClass="pink-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="JBS" HeaderText="JBS">
                                            <ItemStyle CssClass="yellow-col" />
                                            <HeaderStyle CssClass="yellow-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="SELF" HeaderText="SELF">
                                            <ItemStyle CssClass="gray-col" />
                                            <HeaderStyle CssClass="gray-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="MIGRATION" HeaderText="MIGRATION">
                                            <ItemStyle CssClass="gray-col" />
                                            <HeaderStyle CssClass="gray-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="OTHER" HeaderText="OTHER">
                                            <ItemStyle CssClass="gray-col" />
                                            <HeaderStyle CssClass="gray-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="PHD" HeaderText="PHD">
                                            <ItemStyle CssClass="gray-col" />
                                            <HeaderStyle CssClass="gray-col" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Total" HeaderText="TOTAL">
                                            <ItemStyle CssClass="green-col" />
                                            <HeaderStyle CssClass="green-col" />
                                        </asp:BoundField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

        <%--</ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>
