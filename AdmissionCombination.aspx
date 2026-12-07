<%@ Page Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="AdmissionCombination.aspx.cs" Inherits="AdmissionCombination " %>

<%@ Import Namespace="System.Data" %>
<%@ Import Namespace="System.Data.SqlClient" %>
<%@ Import Namespace="System.IO" %>
<%@ Register Assembly="MSCaptcha" Namespace="MSCaptcha" TagPrefix="cc1" %>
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
                            <h1 class="page-title">Combination Section Mapping</h1>
                            <div class="text-secondary mt-1"></div>

                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-2 mx-2">
                <div class="card-body">
                    <div class="row">
                        <div class="mb-2 col-sm-2">
                            <label class="form-label">COMBINATION</label>
                            <asp:Label ID="lbl_oldCode" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lbl_id" runat="server" Visible="false"></asp:Label>
                            <input type="text" name="invityname" id="txt_totalhp" runat="server" class="form-control" placeholder="Enter Combination Code" minlength="3">
                        </div>

                        <div class="mb-2 col-sm-2">
                            <label for="Type" class="form-label">Select Course<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_admissionclass" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged" class="form-select"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please Select Any Course" ControlToValidate="ddl_admissionclass" InitialValue="0" ValidationGroup="g1"></asp:RequiredFieldValidator>
                        </div>

                        <div class="mb-2  col-sm-2">
                            <label class="form-label">Subject Combination</label>
                            <input type="text" name="invityname" id="txt_subject" runat="server" class="form-control" placeholder="Enter Subject Names" minlength="3">
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter subject combination" ControlToValidate="txt_subject" ValidationGroup="g1"></asp:RequiredFieldValidator>
                        </div>

                        <div class="mb-2  col-sm-2">
                            <label class="form-label">Code Number</label>
                            <asp:TextBox type="text" name="invityname" ID="txt_codenumber" runat="server" class="form-control" placeholder="Enter Code Number" minlength="2"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Please code number" ControlToValidate="txt_codenumber" ValidationGroup="g1"></asp:RequiredFieldValidator>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True" ValidChars="0123456789" TargetControlID="txt_codenumber"></asp:FilteredTextBoxExtender>
                        </div>

                        <div class="mb-2 col-sm-2">
                            <label class="form-label">Select Section<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_section" runat="server" class="form-select"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Please Select Any Course" ControlToValidate="ddl_admissionclass" InitialValue="0" ValidationGroup="g1"></asp:RequiredFieldValidator>
                        </div>

                        <div class="mb-2 col-sm-2">
                            <label class="form-label">Select Group<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_group" runat="server" class="form-select"></asp:DropDownList>
                        </div>

                    </div>
                    <div class="row justify-content-end align-content-end">
                        <div class="col-sm-2">
                            <asp:Button ID="btn_submit" runat="server" Text="Submit" CssClass="btn btn-sm btn-success" OnClick="btn_submit_Click" ValidationGroup="g1" />
                            <asp:Button ID="btn_edit" runat="server" Text="Edit" CssClass="btn btn-sm btn-success" OnClick="btn_edit_Click" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-2 mx-2">
                <div class="card-body p-0">
                    <div class="row">
                        <div class="col-sm-12">
                            <div class="table-responsive">
                                <div class="body table-responsive">
                                    <asp:GridView ID="grid_product" runat="server" Width="100%" AutoGenerateColumns="False" DataKeyNames="SECTION_ID,COURSE_ID, COMBINATION_GROUP, COMBINATION_ID"
                                        CssClass="table table-vcenter table-selectable" HeaderStyle-CssClass="bg-azure-lt text-white">
                                        <Columns>
                                            <asp:TemplateField HeaderText="SN">
                                                <HeaderStyle CssClass="bg-azure-lt text-white text-center" />
                                                <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:BoundField DataField="COMBINATION_ID" HeaderText="COMBINATION_ID" Visible="False" />
                                            <asp:BoundField DataField="CourseName" HeaderText="Course" />
                                            <asp:BoundField DataField="COMBINATION" HeaderText="Code" />
                                            <asp:BoundField DataField="COMBINATION_CODE_NUMBER" HeaderText="CodeNumber" />
                                            <asp:BoundField DataField="COMBINATION_SUBJECTS" HeaderText="Subjects" />
                                            <asp:BoundField DataField="SECTION" HeaderText="Section" />
                                            <asp:BoundField DataField="COMBINATION_GROUP" HeaderText="Group" />


                                            <asp:TemplateField HeaderText="Enable">
                                                <ItemTemplate>
                                                    <asp:LinkButton runat="server" ID="lnk_enabledisable" Text='<%# Eval("COMBINATION_ENABLE") %>' OnClick="lnk_enabledisable_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="PR Fees">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txt_PR_Fees" runat="server" Text='<%# Eval("PR_Fees") %>' CssClass="form-control" Width="50px"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Non PR Fees">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txt_Non_PR_Fees" runat="server" Text='<%# Eval("Non_PR_Fees") %>' CssClass="form-control" Width="50px"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Update" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Button ID="btn_UpdateFees" runat="server" Text="Update" CssClass="btn btn-sm btn-sm btn-primary" OnClick="btn_UpdateFees_Click" />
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

