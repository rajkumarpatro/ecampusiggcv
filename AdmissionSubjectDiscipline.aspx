<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="AdmissionSubjectDiscipline.aspx.cs" Inherits="AdmissionSubjectDiscipline" %>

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
                            <h1 class="page-title">Discipline Subject Mapping</h1>
                            <div class="text-secondary mt-1"></div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">

                <div class="card-body mb-3">
                    <div class="row">
                        <div class="mb-3 col-sm-2">
                            <label for="Mapped _Subject" class="form-label">Discipline</label>
                            <asp:DropDownList ID="ddl_discipline" runat="server" CssClass="form-select" AutoPostBack="True" OnSelectedIndexChanged="ddl_discipline_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>
                </div>

                <div class="card-body mb-3" id="advanced-table">
                    <div class="row">
                        <div class="col-sm-6">
                            <h5>Subjects</h5>
                            <div class="table-responsive" style="width: 100%; font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                                <asp:GridView runat="server" EnableModelValidation="True" AutoGenerateColumns="False" CssClass="table table-vcenter table-selectable p-5"
                                    HeaderStyle-CssClass="bg-azure-lt text-white" ID="gv_allsubjects" DataKeyNames="SUBJECT_ID">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SN">
                                            <HeaderStyle CssClass="bg-azure-lt text-white text-center" HorizontalAlign="Left" />
                                            <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="SUBJECT_ID" HeaderText="SUBJECT_ID" Visible="False"></asp:BoundField>
                                        <asp:BoundField DataField="SUBJECT_NAME" HeaderText="SUBJECT_NAME"></asp:BoundField>

                                        <asp:TemplateField HeaderText="SEMESTER">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtSemester"
                                                    runat="server"
                                                    CssClass="form-control"
                                                    Width="80px"
                                                    Text='<%# Bind("SEMESTER") %>'>
                                                    </asp:TextBox>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Add">
                                            <ItemTemplate>
                                                <asp:ImageButton runat="server" ID="img_add" Height="16px" ImageUrl="~/images/add.png" OnClick="img_add_Click"></asp:ImageButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-sm-6">
                            <h5>Subjects in Selected Type</h5>
                            <div class="table-responsive" style="width: 100%; font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                                <asp:GridView runat="server" EnableModelValidation="True" AutoGenerateColumns="False" CssClass="table table-vcenter table-selectable p-5"
                                    HeaderStyle-CssClass="bg-azure-lt text-white" ID="gv_coursesubject" DataKeyNames="SUBJECT_ID">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SN">
                                            <HeaderStyle CssClass="bg-azure-lt text-white text-center" HorizontalAlign="Left" />
                                            <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="SUBJECT_ID" HeaderText="SUBJECT_ID" Visible="False"></asp:BoundField>
                                        <asp:BoundField DataField="SUBJECT_NAME" HeaderText="SUBJECT_NAME"></asp:BoundField>
                                        <asp:BoundField DataField="SEMESTER" HeaderText="SEMESTER"></asp:BoundField>
                                        <asp:TemplateField HeaderText="Remove">
                                            <ItemTemplate>
                                                <asp:ImageButton runat="server" ID="img_remove" Height="16px" ImageUrl="~/images/remove.png" OnClick="img_remove_Click"></asp:ImageButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

