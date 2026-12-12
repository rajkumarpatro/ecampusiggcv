<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="AdmissionSubject.aspx.cs" Inherits="AdmissionSubject" %>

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
                            <h1 class="page-title">SUBJECT MASTER</h1>
                            <div class="text-secondary mt-1"></div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body">
                    <div class="row">

                        <div class="col-sm-2 mb-3">
                            <label for="txtname" class="form-label">Suject Name</label>
                            <asp:Label ID="lbl_id" runat="server" Visible="false"></asp:Label>
                            <asp:TextBox type="text" name="invityname" ID="txt_subject" runat="server" class="form-control" placeholder="Enter Subject Name"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Enter Subject Name" ControlToValidate="txt_subject" ValidationGroup="g1"></asp:RequiredFieldValidator>
                        </div>

                        <div class="col-sm-2 mb-3">
                            <label for="Type" class="form-label">Type </label>
                            <asp:DropDownList ID="ddl_type" runat="server" CssClass="form-select" ValidationGroup="g1">
                                <asp:ListItem Value="TH"></asp:ListItem>
                                <asp:ListItem Value="PR"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-sm-1 mb-3">
                            <label for="Semester" class="form-label">Semester </label>
                            <asp:DropDownList ID="ddl_semester" runat="server" CssClass="form-select" ValidationGroup="g1">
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

                        <div class="col-sm-2 mb-3">
                            <label for="Mapped _Subject" class="form-label">Discipline<span class="text-danger">(Optional)</span></label>
                            <asp:DropDownList ID="ddl_mappedSubject" runat="server" CssClass="form-select"></asp:DropDownList>
                        </div>

                        <div class="col-sm-2 mb-3">
                            <label for="txtname" class="form-label">Self Finance Fees</label>
                            <asp:TextBox type="text" name="invityname" ID="txt_selffinance" runat="server" class="form-control" Text="0" placeholder="Self Finance Fees"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter Self Finance Fees, if not application then enter 0" ControlToValidate="txt_selffinance" ValidationGroup="g1"></asp:RequiredFieldValidator>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True" TargetControlID="txt_selffinance" ValidChars="0123456789">
                            </asp:FilteredTextBoxExtender>
                        </div>
                        <div class="col-sm-2 mb-3">
                            <label for="txtname" class="form-label">Additional Exam Fee</label>
                            <asp:TextBox type="text" name="invityname" ID="txt_additionalExamFees" runat="server" class="form-control" Text="0" placeholder="Additional Exam Fees"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Enter Additional Exam Fees, if not application then enter 0" ControlToValidate="txt_additionalExamFees" ValidationGroup="g1"></asp:RequiredFieldValidator>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True" TargetControlID="txt_additionalExamFees" ValidChars="0123456789">
                            </asp:FilteredTextBoxExtender>
                        </div>

                        <div class="col-sm-1">
                            <asp:Button ID="btn_submit" runat="server" Text="Submit" CssClass="btn btn-sm btn-success mb-3" OnClick="btn_submit_Click" ValidationGroup="g1" />
                        </div>

                    </div>

                    <div class="row">
                        <label class="col-sm-12 col-form-label">Select Excel Sheet  </label>
                        <div class="col-sm-4">
                            <asp:FileUpload ID="fileuploadExcel" runat="server" class="form-control" />
                        </div>

                        <div class="col-sm-8 d-flex align-items-center gap-2">
                            <asp:Button ID="btnimport" runat="server" Text="Import Data" CssClass="btn btn-sm btn-primary mb-3" OnClick="btnimport_Click" />
                            <asp:Button ID="btnsubmit" runat="server" Text="Submit Data" CssClass="btn btn-sm btn-success mb-3" OnClick="btnsubmit_Click" />
                            <asp:Button ID="btnreset" runat="server" Text="Reset" CssClass="btn btn-sm btn-info mb-3" OnClick="btnreset_Click" />
                        </div>
                        <div class="col-sm-12">
                            <asp:PlaceHolder ID="msg" runat="server"></asp:PlaceHolder>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-sm-12">
                            <label for="txtplace" style="color: red;">Upload Excel Sheet Format Should Be Like This</label>
                        </div>
                        <div class="col-sm-12">
                            <div class="table-responsive">
                                <img src="Images/subjectupload.JPG" class="img-responsive-3x1 rounded-3 border" alt="Data Upload Format" />
                            </div>
                        </div>
                        <div class="col-sm-12">
                            <div class="table-responsive">
                                <asp:GridView ID="grid_record" runat="server" CssClass="table table-vcenter table-selectable" HeaderStyle-CssClass="bg-azure-lt text-white"></asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-header">
                    <div>
                        <h2 class="card-title">SUBJECTS DETAILS </h2>
                    </div>
                </div>
                <div class="card-body p-0">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="table-responsive" style="width: 100%; font-size: 11px; height: 600px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                                <asp:GridView ID="grid_product" ForeColor="Black" runat="server" EmptyDataText="No Record Found" Width="100%" AutoGenerateColumns="False"
                                    CssClass="table table-vcenter table-selectable" HeaderStyle-CssClass="bg-azure-lt text-white"
                                    DataKeyNames="SUBJECT_ID, SUBJECT_TYPE, SEMESTER, MAPPED_SUBECT_ID, Discipline, SUBJECT_NAME, SELF_FINANCE, ADDITIONAL_EXAM_FEES">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SN">
                                            <HeaderStyle CssClass="bg-azure-lt text-white text-center" />
                                            <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="SUBJECT_ID" HeaderText="SUBJECT_ID"></asp:BoundField>
                                        <asp:TemplateField HeaderText="Subject Name"> 
                                            <ItemTemplate>
                                                <asp:Label ID="lblSubjectName" runat="server" Text='<%# Eval("SUBJECT_NAME") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Subject Type">
                                            <ItemTemplate>
                                                <asp:LinkButton runat="server" ID="lnk_Compulsory" Text='<%# Eval("SUBJECT_TYPE") %>' CssClass="text-info" OnClick="lnk_Compulsory_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="SEMESTER" HeaderText="SEMESTER" />

                                        <asp:TemplateField HeaderText="Self Finance">

                                            <ItemTemplate>
                                                <asp:Label ID="lblSelfFinance" runat="server" Text='<%# Eval("SELF_FINANCE") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Additional Exam FeeS">
                                            <ItemTemplate>
                                                <asp:Label ID="lblExamFees" runat="server" Text='<%# Eval("ADDITIONAL_EXAM_FEES") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Discipline">
                                            <ItemTemplate>
                                                <span style="word-break: break-all; white-space: normal;">
                                                    <%# Eval("MAPPED_SUBJECT_NAME") %>
                                                </span>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="IS_Discipline">
                                            <ItemTemplate>
                                                <asp:CheckBox
                                                    ID="chkDiscipline"
                                                    runat="server"
                                                    Checked='<%# Eval("Discipline") != DBNull.Value && Convert.ToBoolean(Eval("Discipline")) %>'
                                                    AutoPostBack="true"
                                                    OnCheckedChanged="chkDiscipline_CheckedChanged" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Edit" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgbtn_edit" runat="server" formnovalidate ImageUrl="~/Images/edit.png" Style="height: 16px" OnClick="imgbtn_edit_Click" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Delete" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgbtn_delete" runat="server" ImageUrl="~/Images/delete.png" Style="height: 16px"
                                                    OnClick="imgbtn_delete_Click" OnClientClick="return confirm('Are you sure you want to delete this record?');"
                                                    formnovalidate />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                    </Columns>
                                    <FooterStyle BackColor="#CCCC99" />
                                    <HeaderStyle BackColor="#ecf0f5" Font-Bold="True" ForeColor="#37474f" />

                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

