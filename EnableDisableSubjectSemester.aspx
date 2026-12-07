<%@ Page Title="Enable Disable Admission" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="EnableDisableSubjectSemester.aspx.cs" Inherits="EnableDisableSubjectSemester" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .badge-yes {
            color: #28a745;
            font-weight: bold;
            text-decoration: none;
        }

        .badge-no {
            color: #dc3545;
            font-weight: bold;
            text-decoration: none;
        }

        .p-0-10 {
            padding: 0 10px;
        }

        select, option {
            font-size: 12px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="upAdmission" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <div class="page-header d-print-none mb-4">

                <div class="container-xl">
                    <div class="row g-2 align-items-center">
                        <div class="col">
                            <h1 class="page-title">Admission Enable / Disable Master</h1>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body">
                    <div class="row">
                        <div class="col-sm-3 mb-3">
                            <label>Filter Student Type:</label>
                            <asp:DropDownList ID="ddl_filterStudentType" runat="server" CssClass="form-select mb-3" AutoPostBack="true" OnSelectedIndexChanged="Filter_SelectedIndexChanged">
                                <asp:ListItem Text="REGULAR" Value="REGULAR"></asp:ListItem>
                                <asp:ListItem Text="PRIVATE" Value="PRIVATE"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row">
                        <div class="col-md-12">
                            <div id="advanced-table">
                                <div class="table-responsive" style="width: 100%; font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">

                                    <asp:GridView runat="server" ID="gv_enbale"
                                        DataKeyNames="R_TYPE,COURSE_ID,SEMESTER,STUDENT_TYPE,ENABLE_DISABLE"
                                        CssClass="table table-vcenter table-selectable p-5"
                                        HeaderStyle-CssClass="bg-azure-lt text-white"
                                        AutoGenerateColumns="False" Width="100%">

                                        <Columns>
                                            <asp:TemplateField HeaderText="SN">
                                                <HeaderStyle CssClass="bg-azure-lt text-white text-center" />
                                                <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:BoundField DataField="R_TYPE" HeaderText="Type" ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField DataField="STUDENT_TYPE" HeaderText="Student Type" ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField DataField="CourseName" HeaderText="Course Name" />
                                            <asp:BoundField DataField="COURSE_ID" Visible="false" HeaderText="Course ID" ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField DataField="SEMESTER" HeaderText="Semester" ItemStyle-HorizontalAlign="Center" />

                                            <asp:TemplateField HeaderText="Status" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton runat="server" ID="lnk_enabledisable"
                                                        Text='<%# Eval("ENABLE_DISABLE") %>'
                                                        CssClass='<%# Eval("ENABLE_DISABLE").ToString() == "YES" ? "badge-Open  badge bg-green text-green-fg" : "badge-Close  badge bg-red text-red-fg" %>'
                                                        OnClick="lnk_enabledisable_Click">
                                                    </asp:LinkButton>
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
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
