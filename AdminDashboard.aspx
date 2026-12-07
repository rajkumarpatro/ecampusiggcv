<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="AdminDashboard.aspx.cs" Inherits="AdminDashboard" %>
 
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="upAdmission" runat="server" UpdateMode="Conditional">
        <ContentTemplate> 
            <div class="page-header d-print-none mb-4" id="divFees" runat="server">
                <div class="container-xl">
                    <div class="row g-2 align-items-center">
                        <div class="col">
                            <h1 class="page-title">Dashboard</h1>
                            <div class="text-secondary mt-1">Class Wise Admission Form, Verified, Paid & Not Paid</div>

                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body">
                    <div class="row">
                        <div class="col-sm-2">
                            <label class="form-label">Type<span class="text-danger"></span></label>
                            <asp:DropDownList ID="ddl_registrationType" class="form-select  mb-3" runat="server" AutoPostBack="true" ClientIDMode="Static" OnSelectedIndexChanged="ddl_registrationType_SelectedIndexChanged">
                                <asp:ListItem Text="UG" Value="UG"></asp:ListItem>
                                <asp:ListItem Text="PG" Value="PG"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-sm-2">
                            <label class="form-label">Semester<span class="text-danger"></span></label>
                            <asp:DropDownList ID="ddl_semester" class="form-select mb-3" runat="server" AutoPostBack="true" ClientIDMode="Static" OnSelectedIndexChanged="ddl_semester_SelectedIndexChanged">
                                <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                <asp:ListItem Text="2" Value="2"></asp:ListItem>
                                <asp:ListItem Text="3" Value="3"></asp:ListItem>
                                <asp:ListItem Text="4" Value="4"></asp:ListItem>
                                <asp:ListItem Text="5" Value="5"></asp:ListItem>
                                <asp:ListItem Text="6" Value="6"></asp:ListItem>
                                <asp:ListItem Text="7" Value="7"></asp:ListItem>
                                <asp:ListItem Text="8" Value="8"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-sm-2">
                            <label class="form-label">Select Year<span class="text-danger"></span></label>
                            <asp:DropDownList ID="ddl_session" class="form-select  mb-3" runat="server" AutoPostBack="true" ClientIDMode="Static" OnSelectedIndexChanged="ddl_session_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body p-0">
                    <div class="row">
                        <div class="col-sm-12">
                            <div id="advanced-table">
                                <div class="table-responsive"
                                    style="width: 100%; font-size: 12px; height: auto; overflow-x: auto; border-radius: 10px;">

                                    <asp:GridView ID="gv_classwiseadmited" runat="server"
                                        CssClass="table table-vcenter table-selectable table-bordered mb-0"
                                        HeaderStyle-CssClass="bg-azure text-azure-fg"
                                        Width="100%"
                                        EnableModelValidation="True"
                                        EmptyDataText="No Records Found"
                                        AutoGenerateColumns="False"
                                        ShowFooter="true">

                                        <Columns>
                                            <asp:TemplateField HeaderText="SN">
                                                <HeaderStyle CssClass="bg-azure-lt text-white text-center" />
                                                <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:BoundField DataField="CourseName" HeaderText="COURSE" />

                                            <asp:BoundField DataField="SEMESTER" HeaderText="SEM" />

                                            <asp:TemplateField HeaderText="MERIT">
                                                <ItemTemplate>
                                                    <h5>
                                                        <a href="ApplicationStatus.aspx?st=Merit&c=<%# Eval("CourseId") %>&p=<%# Eval("SEMESTER") %>&y=<%# Eval("REGISTRATION_YEAR") %>" class="badge bg-blue-lt">
                                                            <%# Eval("Merit") %>
                                                        </a>
                                                    </h5>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Left" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="DOCUMENT VERIFICATION">
                                                <ItemTemplate>
                                                    <h5>
                                                        <a href="ApplicationStatus.aspx?st=Verified&c=<%# Eval("CourseId") %>&p=<%# Eval("SEMESTER") %>&y=<%# Eval("REGISTRATION_YEAR") %>" class="badge bg-yellow-lt">
                                                            <%# Eval("VERIFIED") %>
                                                        </a>
                                                    </h5>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Left" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="REGISTRATIONS">
                                                <ItemTemplate>
                                                    <h5>
                                                        <a href="ApplicationStatus.aspx?st=Registered&c=<%# Eval("CourseId") %>&p=<%# Eval("SEMESTER") %>&y=<%# Eval("REGISTRATION_YEAR") %>" class="badge bg-purple-lt">
                                                            <%# Eval("REG") %>
                                                        </a>
                                                    </h5>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Left" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="ADMITTED">
                                                <ItemTemplate>
                                                    <h5>
                                                        <a href="ApplicationStatus.aspx?st=Paid&c=<%# Eval("CourseId") %>&p=<%# Eval("SEMESTER") %>&y=<%# Eval("REGISTRATION_YEAR") %>" class="badge bg-green-lt">
                                                            <%# Eval("ADMITTED") %>
                                                        </a>
                                                    </h5>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Left" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="NOTPAID">
                                                <ItemTemplate>
                                                    <h5>
                                                        <a href="ApplicationStatus.aspx?st=Unpaid&c=<%# Eval("CourseId") %>&p=<%# Eval("SEMESTER") %>&y=<%# Eval("REGISTRATION_YEAR") %>" class="badge bg-red-lt">
                                                            <%# Eval("NOTPAID") %>
                                                        </a>
                                                    </h5>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Left" />
                                            </asp:TemplateField>

                                        </Columns>
                                        <FooterStyle CssClass="bg-indigo-lt text-white fw-bold" Font-Bold="true" />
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

