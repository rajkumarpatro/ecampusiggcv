<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="AdmissionCombinationSubject.aspx.cs" Inherits="AdmissionCombinationSubject" %>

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
                            <h1 class="page-title">Combination Discipline Mapping</h1>
                            <div class="text-secondary mt-1"></div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-header">
                    <div class="col-10">
                        <asp:Label ID="lbl_combination" runat="server" Visible="false"></asp:Label>
                        <span>Selected Combination -
                            <asp:Label ID="lbl_selectedCombination" Style="color: red;" runat="server"></asp:Label></span>
                    </div>
                    <div class="col-2">
                        <button href="AdmissionCombinationSubject.aspx" class="btn btn-sm btn-info"><i class="icofont icofont-user-alt-3"></i>RESET</button>
                    </div>
                </div>
                <div class="card-body p-0" id="advanced-table">
                    <div class="row">
                        <div class="col-sm-12">
                            <div class="row">
                                <div class="col-sm-6" style="max-width: 45%;">
                                    <h6>Combination & Status</h6>
                                    <div class="table-responsive" style="width: 100%; font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                                        <asp:GridView ID="gv_combination" runat="server" EnableModelValidation="True"
                                            CssClass="table table-vcenter table-selectable"
                                            HeaderStyle-CssClass="bg-azure-lt text-white" AutoGenerateColumns="False" DataKeyNames="COMBINATION,COMBINATION_ID,COMBINATION_SUBJECTS">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SN">
                                                    <HeaderStyle CssClass="bg-azure-lt text-white text-center" HorizontalAlign="Left" />
                                                    <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:BoundField DataField="CourseName" HeaderText="COURSE"></asp:BoundField>
                                                <asp:TemplateField HeaderText="COMBINATION">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="lnk_combination" Text='<%# Eval("COMBINATION") %>' OnClick="lnk_combination_Click"></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="COMBINATION_DISCIPLINE">
                                                    <HeaderStyle Width="20px" />
                                                    <ItemStyle Width="20px" />
                                                    <ItemTemplate>
                                                        <span style="word-break: break-all; white-space: normal;">
                                                            <%# Eval("COMBINATION_SUBJECTS") %>
                                                        </span>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:BoundField DataField="SubjectMappingStatus" HeaderText="STATUS"></asp:BoundField>
                                                <asp:TemplateField HeaderText="Add">
                                                    <ItemTemplate>
                                                        <asp:ImageButton runat="server" ID="img_add" Height="16px" ImageUrl="~/images/add.png" OnClick="img_add_Click"></asp:ImageButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <h6>Discipline</h6>
                                    <div class="table-responsive" style="width: 100%; font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                                        <asp:GridView ID="gv_allsubjects" runat="server" EnableModelValidation="True"
                                            CssClass="table table-vcenter table-selectable"
                                            HeaderStyle-CssClass="bg-azure-lt text-white" AutoGenerateColumns="False" DataKeyNames="SUBJECT_ID">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SN">
                                                    <HeaderStyle CssClass="bg-azure-lt text-white text-center" HorizontalAlign="Left" />
                                                    <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="DISCIPLINE">
                                                    <HeaderStyle Width="200px" />
                                                    <ItemStyle Width="200px" />
                                                    <ItemTemplate>
                                                        <span style="word-break: break-all; white-space: normal;">
                                                            <%# Eval("SUBJECT_NAME") %>
                                                        </span>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="SUBJECT_TYPE" HeaderText="TYPE"></asp:BoundField>
                                                <asp:TemplateField HeaderText="Add">
                                                    <ItemTemplate>
                                                        <asp:ImageButton runat="server" ID="img_add" Height="16px" ImageUrl="~/images/add.png" OnClick="img_add_Click"></asp:ImageButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <h6>Selected Subject in Discipline</h6>
                                    <div class="table-responsive" style="width: 100%; font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                                        <asp:GridView runat="server" EnableModelValidation="True"
                                            CssClass="table table-vcenter table-selectable"
                                            HeaderStyle-CssClass="bg-azure-lt text-white" AutoGenerateColumns="False" ID="gv_coursesubject" DataKeyNames="SUBJECT_ID">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SN">
                                                    <HeaderStyle CssClass="bg-azure-lt text-white text-center" HorizontalAlign="Left" />
                                                    <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="SUBJECT_NAME" HeaderText="Discipline"></asp:BoundField>
                                                <asp:BoundField DataField="SUBJECT_TYPE" HeaderText="TYPE"></asp:BoundField>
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
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

