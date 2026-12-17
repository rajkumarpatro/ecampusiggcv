<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="SubjectCountReport.aspx.cs" Inherits="SubjectCountReport" %>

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
                            <h1 class="page-title">Subject Count Report</h1>
                            <div class="text-secondary mt-1">
                                <asp:Label runat="server" ID="lbl_error" Font-Size="Large" ForeColor="Red"></asp:Label>
                            </div>

                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body">
                    <div class="row">
                        <div class="mb-3 col-sm-2">
                            <label for="Mapped _Subject" class="form-label">Year </label>
                            <asp:DropDownList ID="ddl_session" runat="server" CssClass="form-select form-select-sm" AutoPostBack="True"></asp:DropDownList>
                        </div>

                        <div class="mb-3 col-sm-2">
                            <label for="Mapped _Subject" class="form-label">Type <span class="text-danger">*</span> </label>
                            <asp:DropDownList ID="ddl_type" runat="server" CssClass="form-select form-select-sm" AutoPostBack="True"></asp:DropDownList>
                        </div>

                        <div class="mb-3 col-sm-2">
                            <label for="Mapped _Subject" class="form-label">Semester<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_semester" runat="server" CssClass="form-select form-select-sm" AutoPostBack="True"></asp:DropDownList>
                        </div>

                        <div class="col-md-6 d-flex align-items-center gap-2 my-4">
                            <asp:Button ID="btn_submit" runat="server" Text="Submit" CssClass="mb-3 btn btn-sm btn-success" OnClick="btn_submit_Click" ValidationGroup="g1" />
                            <asp:Button ID="btn_download" runat="server" Text="Download" class="mb-3 btn btn-sm btn-danger" OnClick="btn_download_Click" />
                        </div>

                    </div>

                    <div class="row">
                        <div class="col-md-12">
                            <div id="advanced-table">
                                <div class="table-responsive" style="width: 100%; font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                                    <asp:GridView ID="gv_report" runat="server" Width="100%" AutoGenerateColumns="False" CssClass="table table-vcenter table-selectable p-5" HeaderStyle-CssClass="bg-azure-lt text-white">
                                        <Columns>
                                            <asp:TemplateField HeaderText="SN">
                                                <HeaderStyle CssClass="bg-azure-lt text-white text-center" />
                                                <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="SUBJECT_NAME" HeaderText="SUBJECT_NAME" />
                                            <asp:BoundField DataField="CourseName" HeaderText="COURSE" />
                                            <asp:BoundField DataField="SEMESTER" HeaderText="SEMESTER" />
                                            <asp:BoundField DataField="SubjectCount" HeaderText="COUNT" />

                                            <asp:TemplateField HeaderText="ACTION">
                                                <ItemTemplate>
                                                    <a href='<%# "SubjectCountReportDetails.aspx?courseId=" + Eval("COURSE_ID") + 
                           "&courseName=" + Eval("CourseName") + 
                           "&semester=" + Eval("SEMESTER") + 
                           "&regyear=" + Eval("REGISTRATION_YEAR") + 
                           "&typeId=" + Eval("TYPE_ID") + 
                           "&typeName=" + Eval("TYPE") +  
                           "&subjectId=" + Eval("SUBJECT_ID") + 
                           "&subjectName=" + Eval("SUBJECT_NAME") %>'
                                                        target="_blank" class="text-normal text-primary">View Details
                                                    </a>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>

                </div>
            </div>
   <%--     </ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>

