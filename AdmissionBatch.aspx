<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="AdmissionBatch.aspx.cs" Inherits="AdmissionBatch" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="upAdmission" runat="server" UpdateMode="Conditional">
        <ContentTemplate>


            <div class="page-header d-print-none mb-4">
                <div class="container-xl">
                    <div class="row g-2 align-items-center">
                        <div class="col">
                            <h1 class="page-title">Admission Batch </h1>
                            <div class="text-secondary mt-1"></div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-header">
                    <div>
                        <h2 class="card-title"></h2>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row">
                        <div class="mb-3 col-sm-3">
                            <label class="form-label">Select Section </label>
                            <asp:DropDownList ID="ddl_section" runat="server" ValidationGroup="g1" AutoPostBack="true" OnSelectedIndexChanged="ddl_section_SelectedIndexChanged" class="form-select"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="Please Select Section" ControlToValidate="ddl_section" ValidationGroup="g1" InitialValue="0" Display="Dynamic" Text="*"></asp:RequiredFieldValidator>
                        </div>
                        <div class="mb-3 col-sm-3">
                            <asp:Label ID="lbl_id" runat="server" Visible="false"></asp:Label>
                            <label class="form-label">Enter Batch </label>
                            <asp:TextBox ID="txt_batch" runat="server" class="form-control" placeholder="Please Enter Batch " ValidationGroup="g1"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ForeColor="Red" runat="server" ErrorMessage="Please Enter Batch" ControlToValidate="txt_batch" ValidationGroup="g1" Display="Dynamic" Text="*"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-sm-3 d-flex align-items-center gap-2">
                            <asp:Button ID="btn_submit" runat="server" Text="Submit" CssClass="btn btn-sm btn-success mb-3 " OnClick="btn_submit_Click" ValidationGroup="g1" />&nbsp; &nbsp; &nbsp;
                    <asp:Button ID="btn_edit" runat="server" Text="Update" CssClass="btn btn-sm btn-success mb-3 " OnClick="btn_edit_Click" />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="body table-responsive">
                                <asp:GridView ID="gv_batch" CssClass="table table-vcenter table-selectable" HeaderStyle-CssClass="bg-azure-lt text-white" runat="server" Width="100%" AutoGenerateColumns="False" DataKeyNames="BATCH_ID,SECTION_ID,BATCH">
                                    <Columns>

                                        <asp:TemplateField HeaderText="SN">
                                            <HeaderStyle CssClass="bg-azure-lt text-white text-center" />
                                            <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="BATCH_ID" HeaderText="BATCH" Visible="False" />
                                        <asp:BoundField DataField="SECTION_ID" HeaderText="SECTION_ID" Visible="False" />
                                        <asp:BoundField DataField="BATCH" HeaderText="Batch" />
                                        <asp:BoundField DataField="SECTION" HeaderText="Section" />

                                        <asp:TemplateField HeaderText="Edit" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgbtn_edit" runat="server" formnovalidate ImageUrl="~/Images/edit.png" Style="height: 16px" OnClick="imgbtn_edit_Click" />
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
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

