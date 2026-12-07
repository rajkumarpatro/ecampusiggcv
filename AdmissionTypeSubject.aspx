<%@ Page Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="AdmissionTypeSubject.aspx.cs" Inherits="AdmissionTypeSubject" %>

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
                            <h1 class="page-title">Subject Type Mapping</h1>
                            <div class="text-secondary mt-1"></div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body">
                    <div class="row">


                        <div class="mb-3 col-sm-2" id="div_Course" runat="server" visible="false">
                            <label for="Mapped _Subject" class="form-label">Course Type<span class="text-danger"> *</span></label>
                            <asp:DropDownList ID="ddl_admissionclasstype" runat="server" CssClass="form-select">
                                <asp:ListItem Value="UG" Text="UG"></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="mb-3 col-sm-2">
                            <label for="Mapped _Subject" class="form-label">Select Type<span class="text-danger"> *</span></label>
                            <asp:DropDownList ID="ddl_type" runat="server" CssClass="form-select" AutoPostBack="True" OnSelectedIndexChanged="ddl_type_SelectedIndexChanged"></asp:DropDownList>
                        </div>

                        <div class="mb-3 col-sm-2">
                            <label for="Mapped _Subject" class="form-label">Select Course<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_admissionclass" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged" CssClass="form-select"></asp:DropDownList>
                        </div>

                        <div class="mb-3 col-sm-2">
                            <label for="Mapped _Subject" class="form-label">Sem<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_part" runat="server" CssClass="form-select" AutoPostBack="True" OnSelectedIndexChanged="ddl_part_SelectedIndexChanged"></asp:DropDownList>
                        </div>

                        <div class="mb-3 col-sm-2">
                            <label for="Mapped Subject" class="form-label">Combination <span class="text-danger">(Optional)</span></label>
                            <asp:DropDownList ID="ddl_combination" runat="server" CssClass="form-select" AutoPostBack="True" OnSelectedIndexChanged="ddl_combination_SelectedIndexChanged"></asp:DropDownList>
                        </div>

                        <div class="mb-3 col-sm-2">
                            <label for="Mapped _Subject" class="form-label">Discipline <span class="text-danger">(Optional)</span></label>
                            <asp:DropDownList ID="ddl_discipline" runat="server" CssClass="form-select" AutoPostBack="True" OnSelectedIndexChanged="ddl_discipline_SelectedIndexChanged"></asp:DropDownList>
                        </div>

                        <div class="mb-3 col-sm-2">
                            <label for="Mapped _Subject" class="form-label">Select Group<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_group" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_group_SelectedIndexChanged" CssClass="form-select"></asp:DropDownList>
                        </div>

                    </div>
                </div>

            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body" id="advanced-table">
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

                                        <asp:TemplateField HeaderText="SUBJECT_NAME">

                                            <ItemTemplate>
                                                <span style="word-break: break-all; white-space: normal;">
                                                    <%# Eval("SUBJECT_NAME") %>
                                                </span>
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
                                <asp:GridView ID="gv_coursesubject" runat="server" EnableModelValidation="True" AutoGenerateColumns="False" CssClass="table table-vcenter table-selectable"
                                    HeaderStyle-CssClass="bg-azure-lt text-white" DataKeyNames="SUBJECT_TYPE_ID">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SN">
                                            <HeaderStyle CssClass="bg-azure-lt text-white text-center" HorizontalAlign="Left" />
                                            <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:BoundField DataField="SUBJECT_ID" HeaderText="SUBJECT_ID" Visible="False"></asp:BoundField>
                                        <asp:BoundField DataField="SUBJECT_NAME" HeaderText="Subject"></asp:BoundField>
                                        <asp:BoundField DataField="SUBJECT_TYPE" HeaderText="Type"></asp:BoundField>
                                        <asp:TemplateField HeaderText="Remove">
                                            <ItemTemplate>
                                                <asp:ImageButton runat="server" ID="img_remove" Height="16px" ImageUrl="~/Images/remove.png" OnClick="img_remove_Click"></asp:ImageButton>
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

