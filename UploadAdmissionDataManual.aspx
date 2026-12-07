<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="UploadAdmissionDataManual.aspx.cs" Inherits="UploadAdmissionDataManual" %>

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
                            <h1 class="page-title">Manual Add/Edit Admission Data</h1>
                            <div class="text-secondary mt-1">
                                <asp:Label runat="server" ID="lbl_id" Visible="false"></asp:Label>
                            </div>

                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2" id="divFees" runat="server">
                <div class="card-body">
                    <div class="row mt-3">

                        <div class="col-sm-2">
                            <label for="Type" class="form-label">Course Type<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_admissionclasstype" runat="server" class="form-select mb-3" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclasstype_SelectedIndexChanged"></asp:DropDownList>
                        </div>

                        <div class="col-sm-2">
                            <label for="Type" class="form-label">Select Course<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_admissionclass" runat="server" class="form-select mb-3"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please Select Any Course" ControlToValidate="ddl_admissionclass" InitialValue="0" ValidationGroup="g1" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>

                        <div class="col-sm-2">
                            <label for="Type" class="form-label">Semester<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_part" runat="server" class="form-select mb-3" AutoPostBack="true" OnSelectedIndexChanged="ddl_part_SelectedIndexChanged"></asp:DropDownList>
                        </div>

                        <div class="col-sm-1">
                            <label class="form-label">Admitted<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_admitted" runat="server" class="form-select mb-3">
                                <asp:ListItem Text="YES" Value="YES"></asp:ListItem>
                                <asp:ListItem Text="NO" Value="NO"></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-sm-2">
                            <label class="form-label">Student Type<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_StudentType" runat="server" class="form-select mb-3">
                                <asp:ListItem Text="Regular" Value="Regular"></asp:ListItem>
                                <asp:ListItem Text="Private" Value="Private"></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-sm-3 d-flex align-items-end gap-2">
                            <asp:Button ID="btnsearch" runat="server" Text="SEARCH" CssClass="btn btn-sm btn-primary mb-3" OnClick="btnsearch_Click" />
                            <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-sm btn-warning mb-3" OnClick="btnReset_Click" />
                        </div>
                    </div>

                    <div class="row mt-3">

                        <div class="col-sm-2">
                            <label class="form-label">Name</label>
                            <asp:TextBox type="text" name="invityname" ID="txt_studenName" runat="server" class="form-control mb-3" placeholder="Enter Student Name" minlength="2"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please Enter Student Name" ControlToValidate="txt_studenName" ValidationGroup="g1add" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>

                        <div class="col-sm-2">
                            <label class="form-label">Fathers Name :</label>
                            <asp:TextBox type="text" name="invityname" ID="txt_fname" runat="server" class="form-control mb-3" placeholder="Enter Fathers Name" minlength="2"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Please Enter Fathers Name" ControlToValidate="txt_fname" ValidationGroup="g1add" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>

                        <div class="col-sm-2">
                            <label class="form-label">Mothers Name :</label>
                            <asp:TextBox type="text" name="invityname" ID="txt_mname" runat="server" class="form-control mb-3" placeholder="Enter Mothers Name" minlength="2"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Please Enter Mothers Name" ControlToValidate="txt_fname" ValidationGroup="g1add" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>

                        <div class="col-sm-2">
                            <label for="Type" class="form-label">Gender<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_gender" runat="server" class="form-select mb-3" AutoPostBack="true" OnSelectedIndexChanged="ddl_part_SelectedIndexChanged"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator32" ForeColor="Red" runat="server" ErrorMessage="कृपया लिंग चुनिये" ControlToValidate="ddl_gender" ValidationGroup="g1" Display="Dynamic" Text="कृपया लिंग चुनिये" InitialValue="0"></asp:RequiredFieldValidator>
                        </div>

                        <div class="col-sm-2">
                            <label for="Type" class="form-label">Category<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_category" runat="server" class="form-select mb-3" AutoPostBack="true" OnSelectedIndexChanged="ddl_part_SelectedIndexChanged"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ForeColor="Red" runat="server" ErrorMessage="कृपया वर्ग चुनिये" ControlToValidate="ddl_category" ValidationGroup="g1" Display="Dynamic" Text="कृपया वर्ग चुनिये" InitialValue="Select (चुनिये)"></asp:RequiredFieldValidator>
                        </div>

                        <div class="col-sm-2">
                            <label class="form-label">Medium <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_medium" runat="server" class="form-select mb-3">
                                <asp:ListItem Text="HINDI" Value="HINDI"></asp:ListItem>
                                <asp:ListItem Text="ENGLISH" Value="ENGLISH"></asp:ListItem>
                            </asp:DropDownList>
                        </div>


                    </div>

                    <div class="row mt-3">

                        <div class="col-sm-2">
                            <label class="form-label">ABCD ID :</label>
                            <asp:TextBox type="text" name="invityname" ID="txtabcdid" runat="server" class="form-control mb-3" placeholder="Enter ABCD ID" minlength="2"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" Enabled="True" TargetControlID="txtabcdid" ValidChars="0123456789"></asp:FilteredTextBoxExtender>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server"
                                ErrorMessage="Please enter your 12 digit ABC ID" ControlToValidate="txtabcdid"
                                ValidationExpression="\d{12}" ValidationGroup="g1add" Display="Dynamic" CssClass="text-danger" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Please enter your 12 digit ABC ID" ControlToValidate="txtabcdid" ValidationGroup="g1add" Display="Dynamic" CssClass="text-danger" />
                        </div>

                        <div class="col-sm-2">
                            <label class="form-label">Roll Number :</label>
                            <asp:TextBox type="text" name="invityname" ID="txt_rollnumber" runat="server" class="form-control mb-3" placeholder="Enter Roll Number" minlength="2"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="Please Enter Roll Number" ControlToValidate="txt_rollnumber" ValidationGroup="g1add" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>

                        <div class="col-sm-2">
                            <label class="form-label" for="txtname">WhatsApp No. :</label>
                            <asp:TextBox type="text" name="invityname" ID="txt_mobile" runat="server" class="form-control mb-3" placeholder="Enter Mobile Number" MaxLength="13"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" Enabled="True" TargetControlID="txt_mobile" ValidChars="0123456789"></asp:FilteredTextBoxExtender>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
                                ErrorMessage="Please enter your 10 digit mobile number" ControlToValidate="txt_mobile"
                                ValidationExpression="\d{10}" ValidationGroup="g1add" Display="Dynamic" CssClass="text-danger" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ErrorMessage="Please enter your 10 digit mobile number" ControlToValidate="txt_mobile" ValidationGroup="g1add" Display="Dynamic" CssClass="text-danger" />
                        </div>

                        <div class="col-sm-2">
                            <label class="form-label" for="txtname">Email Id</label>
                            <asp:TextBox type="text" name="invityname" ID="txt_emailid" runat="server" class="form-control mb-3" placeholder="Enter Email Id"></asp:TextBox>
                        </div>

                        <div class="col-sm-2">
                            <label class="form-label">Due Date<span class="text-danger">*</span> (DD-MM-YYYY)</label>
                            <asp:TextBox type="text" name="invityname" ID="txt_duedate" runat="server" class="form-control mb-3" placeholder="Enter Fees Due Date" minlength="2"></asp:TextBox>
                            <asp:CalendarExtender ID="txt_dob_CalendarExtender" runat="server" Enabled="True" TargetControlID="txt_duedate" Format="dd-MM-yyyy"></asp:CalendarExtender>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True" TargetControlID="txt_duedate" ValidChars="0123456789-"></asp:FilteredTextBoxExtender>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" ForeColor="Red" runat="server" ErrorMessage="Enter Fees Due Date" ControlToValidate="txt_duedate" ValidationGroup="g1add" Display="Dynamic" Text="Enter Fees Due Date"></asp:RequiredFieldValidator>
                        </div>

                        <div class="col-sm-2">
                            <label class="form-label">Password :</label>
                            <asp:TextBox type="text" name="invityname" ID="txt_password" runat="server" class="form-control mb-3" placeholder="Enter Password" minlength="2"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="Please Enter Password" ControlToValidate="txt_password" ValidationGroup="g1add" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>

                    </div>

                    <div class="row mt-3 justify-content-end">
                        <div class="col-sm-2" runat="server" id="dvSeventhSem">
                            <div class="col-sm-2">
                                <label class="form-label">Marks Obtained <span class="text-danger">*</span></label>
                                <asp:TextBox type="text" name="invityname" ID="txt_marks_obtained" runat="server" class="form-control mb-3" placeholder="" minlength="2"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True" TargetControlID="txt_duedate" ValidChars="0123456789"></asp:FilteredTextBoxExtender>
                            </div>
                        </div>

                        <div class="p-10-0 col-sm-2">
                            <asp:Button ID="btn_add" runat="server" Text="Submit" CssClass="btn btn-sm btn-success mb-3" OnClick="btn_add_Click" ValidationGroup="g1add" />
                        </div>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row mt-3">
                        <div class="col-sm-12">
                            <asp:Label ID="lbl_msg" runat="server" Font-Size="Large" ForeColor="#339933"></asp:Label>
                        </div>
                    </div>
                    <div id="advanced-table">
                        <div class="table-responsive" style="width: 100%; font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                            <asp:GridView ID="grid_record" runat="server" CssClass="table table-vcenter table-selectable p-5" HeaderStyle-CssClass="bg-azure-lt text-white" DataKeyNames="REGISTRATION_TYPE, COURSE_ID, REGISTRATION_ID" AutoGenerateColumns="False" EnableModelValidation="True">
                                <Columns>
                                    <asp:TemplateField HeaderText="SN">
                                        <HeaderStyle CssClass="bg-azure-lt text-white text-center" />
                                        <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="STUDENT_NAME" HeaderText="STUDENT NAME"></asp:BoundField>
                                    <asp:BoundField DataField="FATHERNAME" HeaderText="FATHER NAME"></asp:BoundField>
                                    <asp:BoundField DataField="MOTHERNAME" HeaderText="MOTHER NAME"></asp:BoundField>
                                    <asp:BoundField DataField="GENDER" HeaderText="GENDER"></asp:BoundField>
                                    <asp:BoundField DataField="CATEGORY" HeaderText="CATEGORY"></asp:BoundField>
                                    <asp:BoundField DataField="ABC_ID" HeaderText="ABC ID"></asp:BoundField>
                                    <asp:BoundField DataField="ROLL_NUMBER" HeaderText="ROLL NUMBER" Visible="false"></asp:BoundField>
                                    <asp:BoundField DataField="PASSWORD" HeaderText="PASSWORD"></asp:BoundField>
                                    <asp:BoundField DataField="REGISTRATION_ID" HeaderText="REG_ID"></asp:BoundField>
                                    <asp:BoundField DataField="STUDY_MEDIUM" HeaderText="MEDIUM"></asp:BoundField>
                                    <asp:BoundField DataField="MOBILENO" HeaderText="MOBILENO"></asp:BoundField>
                                    <asp:BoundField DataField="E_MAIL" HeaderText="E_MAIL"></asp:BoundField>
                                    <asp:BoundField DataField="STUDENT_TYPE" HeaderText="STUDENT TYPE"></asp:BoundField>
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



                    <%-- </form>--%>
                    <br />
                    <asp:PlaceHolder ID="msg" runat="server"></asp:PlaceHolder>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>


