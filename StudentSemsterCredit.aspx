<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="StudentSemsterCredit.aspx.cs" Inherits="StudentSemsterCredit" %>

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
                            <h1 class="page-title">Student Semster Credit </h1>
                            <div class="text-secondary mt-1">
                                <asp:Label runat="server" Font-Size="Large" ID="lbl_message" ForeColor="Green"></asp:Label>
                            </div>

                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body">
                    <div class=" row">
                        <div class="mb-3 col-sm-2">
                            <label for="Mapped _Subject" class="form-label">
                                Type<span class="text-danger">*</span><asp:Label runat="server" ID="Label1"></asp:Label>
                            </label>
                            <asp:DropDownList ID="ddl_admissionclasstype" runat="server" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclasstype_SelectedIndexChanged"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="कृपया पाठ्यक्रम / कक्षा  चुनिये" ControlToValidate="ddl_admissionclasstype" ValidationGroup="g1" Display="Dynamic" Text="कृपया पाठ्यक्रम / कक्षा  चुनिये" InitialValue="0"></asp:RequiredFieldValidator>
                        </div>

                        <div class="mb-3 col-sm-2">
                            <label for="Mapped _Subject" class="form-label">Course <span class="text-danger">*</span><asp:Label runat="server" ID="lblRegistrationType"></asp:Label></label>
                            <asp:DropDownList ID="ddl_admissionclass" runat="server" CssClass="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ForeColor="Red" runat="server" ErrorMessage="कृपया पाठ्यक्रम / कक्षा  चुनिये" ControlToValidate="ddl_admissionclass" ValidationGroup="g1" Display="Dynamic" Text="कृपया पाठ्यक्रम / कक्षा  चुनिये" InitialValue="0"></asp:RequiredFieldValidator>
                        </div>

                        <div class="mb-3 col-sm-3">
                            <label for="Mapped _Subject" class="form-label">Subject Combination <span class="text-danger"></span></label>
                            <asp:DropDownList ID="ddl_combination" runat="server" CssClass="form-control" AutoPostBack="True"></asp:DropDownList>
                        </div>

                        <div class="mb-3 col-sm-2">
                            <label for="Mapped _Subject" class="form-label">Semester<span class="text-danger">*</span> </label>
                            <asp:DropDownList ID="ddl_part" runat="server" CssClass="form-control" AutoPostBack="True"></asp:DropDownList>
                        </div>
                        <div class="col-sm-3 ">
                            <asp:Button ID="btn_Search" runat="server" Text="Search" CssClass="mb-3 btn btn-sm btn-success" OnClick="btn_Search_Click" ValidationGroup="g1" />
                            <asp:Button ID="btn_credits" runat="server" Text="Credit Update" CssClass="mb-3 btn btn-sm btn-info" OnClick="btn_Credit_Click" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body">
                    <div class="row">
                        <div id="advanced-table">
                            <div class="table-responsive" style="width: 100%; font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                                <asp:GridView runat="server" ID="gv_admission" DataKeyNames="REGISTRATION_ID"
                                    OnRowDataBound="gv_admission_RowDataBound"
                                    CssClass="table table-vcenter table-selectable"
                                    HeaderStyle-CssClass="bg-azure-lt text-white"
                                    AutoGenerateColumns="False" Width="100%">
                                    <Columns>

                                        <asp:TemplateField HeaderText="SN">
                                            <HeaderStyle CssClass="bg-azure-lt text-white text-center" HorizontalAlign="Left" />
                                            <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:BoundField DataField="ADMISSION_NUMBER" HeaderText="ADM_NO"></asp:BoundField>
                                        <asp:BoundField DataField="REGISTRATION_ID" HeaderText="REG_ID"></asp:BoundField>
                                        <asp:BoundField DataField="STUDENT_NAME" HeaderText="STUDENT_NAME"></asp:BoundField>
                                        <asp:BoundField DataField="GENDER" HeaderText="GENDER"></asp:BoundField>
                                        <asp:BoundField DataField="FATHERNAME" HeaderText="FATHERNAME"></asp:BoundField>
                                        <asp:BoundField DataField="CATEGORY" HeaderText="CAT"></asp:BoundField>
                                        <asp:BoundField DataField="COMBINATION" HeaderText="COMBINATION" ItemStyle-CssClass="text-normal"></asp:BoundField>
                                        <asp:TemplateField HeaderText="CREDITS">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtCREDITS" runat="server"
                                                    CssClass="form-control"
                                                    Width="70px"
                                                    MaxLength="3"
                                                    Text='<%# Eval("CREDITS") %>'
                                                    data-max="999"
                                                    oninput="validateCredits(this)">
                                                </asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server"
                                                    TargetControlID="txtCREDITS"
                                                    ValidChars="0123456789" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="REMARK">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtREMARK" runat="server"
                                                    CssClass="form-control"
                                                    Width="100px" MaxLength="10"
                                                    Text='<%# Eval("REMARK") %>'>
                                                </asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField Visible="false">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdnGender" runat="server" Value='<%# Eval("GENDER") %>' />
                                                <asp:HiddenField ID="hdnCategory" runat="server" Value='<%# Eval("CATEGORY") %>' />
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

    <script>
        function validateCredits(input) {
            // Remove non-numeric
            input.value = input.value.replace(/[^0-9]/g, '');

            // Max 3 digits
            if (input.value.length > 3) {
                input.value = input.value.slice(0, 3);
            }

            // Max value = 999
            if (parseInt(input.value) > 999) {
                input.value = 999;
            }
        }
    </script>
</asp:Content>

