<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="AdmissionCourse.aspx.cs" Inherits="AdmissionCourse" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="upAdmission" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <div class="page-header d-print-none mb-4">
                <div class="container-xl">
                    <div class="row g-2 align-items-center">
                        <div class="col">
                            <h1 class="page-title">Course Master</h1>
                            <div class="text-secondary mt-1"></div>

                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body mb-3">
                    <div class="row">
                        <div class="mb-3 col-sm-2">
                            <label for="Type" class="form-label">Select Course<span class="text-danger">*</span> </label>
                            <asp:DropDownList ID="ddl_admissionclasstype" runat="server" class="form-select">
                                <asp:ListItem Text="UG" Value="UG"></asp:ListItem>
                                <asp:ListItem Text="PG" Value="PG"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="mb-3 col-sm-2">
                            <label class="form-label">Course </label>
                            <asp:Label ID="lbl_oldCode" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lbl_id" runat="server" Visible="false"></asp:Label>
                            <asp:TextBox type="text" name="invityname" ID="txt_course" runat="server" class="form-control" placeholder="Enter Combination Code" minlength="3"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please enter course" ControlToValidate="txt_course" ValidationGroup="g1"></asp:RequiredFieldValidator>
                        </div>
                        <div class="mb-3 col-sm-3">
                            <label class="form-label">Predefine value</label>
                            <asp:TextBox type="text" name="invityname" ID="txt_codenumber" runat="server" class="form-control" placeholder="Enter Code Number" minlength="2"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Please enter code number" ControlToValidate="txt_codenumber" ValidationGroup="g1"></asp:RequiredFieldValidator>
                        </div>
                        <div class="mb-3 col-sm-2">
                            <label class="form-label">Enabled<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_enable" runat="server" class="form-select"></asp:DropDownList>
                        </div>
                        <div class="mb-3 col-sm-3">
                            <asp:Button ID="btn_submit" runat="server" Text="Submit" CssClass="btn btn-sm btn-success" OnClick="btn_submit_Click" ValidationGroup="g1" />
                        </div>

                    </div>
                    <div class="row">
                        <div class=" col-md-12">
                            <div id="advanced-table">
                                <div class="table-responsive" style="width: 100%; font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                                    <asp:GridView runat="server" ID="gv_enbale" DataKeyNames="CourseId,CourseEnable" CssClass="table table-vcenter table-selectable p-5"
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
                                            <asp:BoundField DataField="CourseType" HeaderText="Type"></asp:BoundField>
                                            <asp:BoundField DataField="CourseName" HeaderText="Course"></asp:BoundField>
                                            <asp:BoundField DataField="CourseCode" HeaderText="Code"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Enable Disable">
                                                <ItemTemplate>
                                                    <asp:LinkButton runat="server" ID="lnk_enabledisable" Text='<%# Eval("CourseEnable") %>' OnClick="lnk_enabledisable_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Edit" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:ImageButton ID="imgbtn_edit" runat="server" ImageUrl="~/Images/edit.png" Style="height: 16px" OnClick="imgbtn_edit_Click" />
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" />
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

