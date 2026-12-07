<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="AdmissionUser.aspx.cs" Inherits="AdmissionUser" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="upAdmission" runat="server" UpdateMode="Conditional">
        <ContentTemplate>


            <div class="page-header d-print-none mb-4">
                <div class="container-xl">
                    <div class="row g-2 align-items-center">
                        <div class="col">
                            <h1 class="page-title">Admission User</h1>
                            <div class="text-secondary mt-1"></div>

                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body">
                    <div class="row">
                        <div class="mb-3 col-sm-3">
                            <label class="form-label">Enter Name</label>
                            <asp:Label ID="lbl_id" runat="server" Visible="false"></asp:Label>
                            <asp:TextBox type="text" name="invityname" ID="txt_full_name" runat="server" class="form-control" placeholder="Please Enter Your FullName"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Please Enter Your FullName" ControlToValidate="txt_full_name" ValidationGroup="g1" Display="Dynamic" Text="*"></asp:RequiredFieldValidator>
                        </div>

                        <div class="mb-3 col-sm-3">
                            <label class="form-label">Enter Mobile Number</label>
                            <asp:TextBox type="text" name="invityname" ID="txt_mobile_number" runat="server" class="form-control" placeholder="Please Enter Your Mobile Number"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Please Enter Your Mobile Number" ControlToValidate="txt_mobile_number" ValidationGroup="g1"></asp:RequiredFieldValidator>
                        </div>

                        <div class="mb-3 col-sm-3">
                            <label class="form-label">Enter Email_ID</label>
                            <asp:TextBox type="text" name="invityname" ID="txt_emailid" runat="server" class="form-control" placeholder="Please Enter Your Email Id"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Please Enter Your Email ID" ControlToValidate="txt_emailid" ValidationGroup="g1"></asp:RequiredFieldValidator>
                        </div>

                        <div class="mb-3 col-sm-3">
                            <label class="form-label">Enter Password</label>
                            <asp:TextBox type="text" name="invityname" ID="txt_password" runat="server" class="form-control" placeholder="Please Enter Passowrd "></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please Enter Password" ControlToValidate="txt_password" ValidationGroup="g1"></asp:RequiredFieldValidator>
                        </div>

                    </div>
                    <div class="row">
                        <div class="mb-3 col-sm-3">
                            <label for="Mapped _Subject" class="form-label">Enter User Type </label>
                            <asp:DropDownList ID="ddl_user_type" runat="server" CssClass="form-select " AutoPostBack="True">
                                <asp:ListItem Value="Select User Type"></asp:ListItem>
                                <asp:ListItem Value="User"></asp:ListItem>
                                <asp:ListItem Value="Admin"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="Please Select User Type" ControlToValidate="ddl_user_type" ValidationGroup="g1" InitialValue="0" Display="Dynamic" Text="*"></asp:RequiredFieldValidator>
                        </div>

                        <div class="mb-3 col-sm-3">
                            <label for="Mapped _Subject" class="form-label">Enter User Status</label>
                            <asp:DropDownList ID="ddl_user_status" runat="server" AutoPostBack="true" CssClass="form-select ">
                                <asp:ListItem Value="Select User Status"></asp:ListItem>
                                <asp:ListItem Value="Active"></asp:ListItem>
                                <asp:ListItem Value="Deactivated"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" ForeColor="Red" runat="server" ErrorMessage="Please Select User Type" ControlToValidate="ddl_user_status" ValidationGroup="g1" InitialValue="0" Display="Dynamic" Text="*"></asp:RequiredFieldValidator>
                        </div>

                        <div class="col-sm-auto ms-auto text-end ">
                            <asp:Button ID="btn_submit" runat="server" Text="Submit" CssClass="btn btn-sm btn-success my-4 align-content-center" OnClick="btn_submit_Click" ValidationGroup="g1" />&nbsp; &nbsp; &nbsp;
                    <asp:Button ID="btn_edit" runat="server" Text="Update" CssClass="btn btn-sm btn-success my-4" OnClick="btn_edit_Click" />
                        </div>

                    </div>
                    <div class="row" id="advanced-table">

                        <div class="col-md-3 mb-3">
                            <h4>
                                <label class="text-capitalize font-weight-bold text-dark">Select Course </label>
                            </h4>
                            <div class="table-responsive" style="width: 100%; font-size: 11px; height: auto; overflow-x: auto; border-radius: 5px;" tabindex="0">

                                <asp:GridView runat="server"
                                    ID="gv_Course"
                                    AutoGenerateColumns="False"
                                    Width="100%"
                                    CssClass="table table-vcenter table-selectable p-5"
                                    HeaderStyle-CssClass="bg-azure-lt text-white"
                                    DataKeyNames="CourseId">

                                    <Columns>

                                        <asp:TemplateField HeaderText="Select">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chk_course"
                                                    runat="server"
                                                    CssClass="form-check-input"></asp:CheckBox>
                                            </ItemTemplate>

                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Course">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCourse"
                                                    runat="server"
                                                    Text='<%# Eval("CourseName") %>'>
                                                </asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>

                                </asp:GridView>
                            </div>
                        </div>

                        <div class="col-md-9">
                            <h4>
                                <label class="text-capitalize font-weight-bold text-dark">Exiting Users</label></h4>
                            <div class="table-responsive" style="width: 100%; font-size: 11px; height: auto; overflow-x: auto; border-radius: 5px;" tabindex="0">
                                <asp:GridView ID="gv_user" runat="server" Width="100%" AutoGenerateColumns="False"
                                    DataKeyNames="User_id,User_password,User_fullname,User_mobile,User_email,User_type,User_status"
                                    CssClass="table table-vcenter table-selectable" HeaderStyle-CssClass="bg-azure-lt text-white">

                                    <Columns>

                                        <asp:TemplateField HeaderText="SN">
                                            <HeaderStyle CssClass="bg-azure-lt text-white text-center" />
                                            <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblName" runat="server" Text='<%# Eval("User_fullname") %>'>
                                                </asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Mobile">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMobile" runat="server" Text='<%# Eval("User_mobile") %>'>
                                                </asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Email">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmail" runat="server" Text='<%# Eval("User_email") %>'>
                                                </asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>



                                        <asp:TemplateField HeaderText="Password">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPassword" runat="server" Text='<%# Eval("User_password") %>'>
                                                </asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>



                                        <asp:TemplateField HeaderText="User Type">
                                            <ItemTemplate>
                                                <asp:Label ID="lblType" runat="server" Text='<%# Eval("User_type") %>' CssClass="badge bg-orange text-orange-fg">
                                                </asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>



                                        <asp:TemplateField HeaderText="Status">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("User_status") %>' CssClass='<%# Eval("User_status").ToString()=="Active"  ? "badge bg-green text-green-fg"  : "badge bg-red text-red-fg" %>'>
                                                </asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>



                                        <asp:TemplateField HeaderText="Edit">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgbtn_edit" runat="server" ImageUrl="~/Images/edit.png" Height="16px" ToolTip="Edit User" OnClick="imgbtn_edit_Click" />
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

