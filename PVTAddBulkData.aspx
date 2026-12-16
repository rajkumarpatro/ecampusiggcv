<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="PVTAddBulkData.aspx.cs" Inherits="PVTAddBulkData" %>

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
                            <h1 class="page-title">PRIVATE ADMISSION STUDENTS MASTER</h1>
                            <div class="text-secondary mt-1"></div>

                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body">
                    <div class="row">

                        <div class="mb-3 col-sm-2">
                            <label for="Type" class="form-label">Course Type<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_admissionclasstype" runat="server" class="form-select form-select-sm" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclasstype_SelectedIndexChanged"></asp:DropDownList>
                        </div>

                        <div class="mb-3  col-sm-2">
                            <label class="form-label">Select Course<span class="text-danger"> *
                            <asp:Label runat="server" ID="lblRegistrationType"></asp:Label></span></label>
                            <asp:DropDownList ID="ddl_admissionclass" runat="server" CssClass="form-select form-select-sm" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged"></asp:DropDownList>
                            <span class="form-bar"></span>
                        </div>

                        <div class="mb-3 col-sm-1">
                            <label for="Type" class="form-label">Semester<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_part" runat="server" class="form-select form-select-sm"></asp:DropDownList>
                        </div>

                        <div class="mb-3 col-sm-2">
                            <label for="Mapped _Subject" class="form-label">Select Combination <span class="text-danger"></span></label>
                            <asp:DropDownList ID="ddl_combination" runat="server" CssClass="form-select form-select-sm"></asp:DropDownList>
                            <span class="form-bar"></span>
                        </div>
                        <div class="mb-3 col-sm-2">
                            <label class="form-label">Enter ABC ID TO FIND </label>
                            <asp:TextBox ID="txt_ABCIDSearch" runat="server" CssClass="form-control form-control-sm" placeholder="Enter ABC ID"> </asp:TextBox>
                        </div>

                        <div class="mb-3 col-sm-2">
                            <label class="form-label">Verification Status</label>
                            <asp:DropDownList ID="ddlVerifyStatus" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlVerifyStatus_SelectedIndexChanged">
                                <asp:ListItem Text="All" Value="-1" Selected="True"></asp:ListItem>
                                <asp:ListItem Text="Merit" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Demerit" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                         <div class="col-sm-auto ms-auto text-end my-4">
                            <asp:Button ID="btn_search" runat="server" Text="Search" CssClass="btn btn-sm btn-success" OnClick="btn_search_Click" ValidationGroup="g1" />
                        </div>
                    </div> 
                    <div id="pnlUpdate" runat="server" visible="false" class="form-material row my-2 bg-yellow">
                        <div class="row">
                            <div class="mb-3 col-sm-12">
                                <asp:HiddenField ID="hfOldABCID" runat="server" />
                                <br />
                                <span class="blink text-danger">This section is for updating existing student records only
                            <br />
                                    If you also want to change the course type and semester, you can do so by selecting from the dropdown above.
                                </span>
                            </div>
                        </div>
                        <div class="row">
                            <div class="mb-3 col-sm-2">
                                <label class="form-label">ABC ID</label>
                                <asp:TextBox ID="txt_ABCID" runat="server" CssClass="form-control form-control-sm" placeholder="Enter ABC ID"></asp:TextBox>
                            </div>

                            <div class="mb-3 col-sm-2">
                                <label class="form-label">Student Name</label>
                                <asp:TextBox ID="txt_StudentName" runat="server" CssClass="form-control form-control-sm" placeholder="Enter Student Name "></asp:TextBox>
                            </div>

                            <div class="mb-3 col-sm-2">
                                <label class="form-label">Father's Name</label>
                                <asp:TextBox ID="txt_FatherName" runat="server" CssClass="form-control form-control-sm" placeholder="Enter Father's Name"></asp:TextBox>
                            </div>
                            <div class="col-sm-2">
                                <label class="form-label">लिंग (Gender)<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_gender" runat="server" class="form-select form-select-sm" placeholder="(DD-MM-YYYY)"></asp:DropDownList>
                            </div>
                            <div class="mb-3 col-sm-1">
                                <label class="form-label">Category</label>
                                <asp:TextBox ID="txt_Category" runat="server" CssClass="form-control form-control-sm" placeholder="Enter Category"></asp:TextBox>
                            </div>

                            <div class="mb-3 col-sm-2">
                                <label class="form-label">Mobile</label>
                                <asp:TextBox ID="txt_Mobile" runat="server" CssClass="form-control form-control-sm" placeholder="Enter Mobile"></asp:TextBox>
                            </div>

                            <div class="mb-3 col-sm-2">
                                <label class="form-label">Password</label>
                                <asp:TextBox ID="txt_Password" runat="server" CssClass="form-control form-control-sm" placeholder="Enter Password"></asp:TextBox>
                            </div>

                            <div class="mb-3 col-sm-1">
                                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-sm btn-success" Visible="false" OnClick="btnUpdate_Click" />
                            </div>
                        </div>
                    </div>


                    <div class="row mb-3">
                        <label class="col-sm-4">Select Excel Sheet</label>
                        <div class="row">

                            <div class="col-sm-4">
                                <asp:FileUpload ID="fileuploadExcel" runat="server" class="form-control form-control-sm" />
                            </div>

                            <div class="col-sm-3">
                                <asp:Button ID="btnimport" runat="server" Text="Import Data" CssClass="btn btn-sm btn-primary" OnClick="btnimport_Click" />
                            </div>
                            <div class="col-sm-3">
                                <asp:Button ID="btnsubmit" runat="server" Text="Submit Data" CssClass="btn btn-sm btn-success" OnClick="btnsubmit_Click" />
                            </div>
                            <div class="col-sm-2">
                                <asp:Button ID="btnreset" runat="server" Text="Reset" CssClass="btn btn-sm btn-info" OnClick="btnreset_Click" />
                            </div>

                        </div>
                        <asp:PlaceHolder ID="msg" runat="server"></asp:PlaceHolder>
                    </div>

                    <div class="row">
                        <div class="col-sm-12">
                            <label for="txtplace" style="color: red;">Upload Excel Sheet Format Should Be Like This</label>
                            <div class="form-group">
                                <div class="form-line">
                                    <div class="table-responsive">
                                        <img src="images/AdmissionExcelSheet.jpeg" class="img-responsive-1x1 rounded-3 border" alt="Data Upload Format" />
                                    </div>
                                </div>
                            </div>
                            <div class="body table-responsive">
                                <asp:GridView ID="grid_record" runat="server" class="table-hover table-bordered table-striped gv-custom p-0"></asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="card-body p-0">
                    <div class="row">
                        <div class="col-md-12 mb-2 mx-2">
                            <div class="text-secondary mt-1"><h5 class="page-title">STUDENTS LIST</h5></div> 
                        </div>
                        <div class="col-md-12">
                            <div id="advanced-table">
                                <div class="table-responsive" style="font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                                    <asp:GridView ID="grid_product" runat="server" AutoGenerateColumns="False" Width="100%" GridLines="None"
                                        DataKeyNames="ABC_ID" EmptyDataText="No Record Found" OnRowCommand="grid_product_RowCommand"
                                        CssClass="table table-bordered table-vcenter text-nowrap align-middle" HeaderStyle-CssClass="bg-azure-lt text-white">
                                        <Columns>
                                            <asp:TemplateField HeaderText="SN">
                                                <HeaderStyle CssClass="bg-azure-lt text-white text-center" Width="50px" />
                                                <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:BoundField DataField="ABC_ID" HeaderText="ABC Id" />

                                            <asp:TemplateField HeaderText="Name">
                                                <ItemTemplate>
                                                    <span class="fw-bold text-primary">
                                                        <%# Eval("STUDENT_NAME") %>
                                                    </span>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Merit">
                                                <ItemStyle CssClass="text-center" />
                                                <ItemTemplate>
                                                    <div class="d-inline-flex align-items-center gap-2">
                                                        <asp:CheckBox ID="chkverify"
                                                            runat="server"
                                                            AutoPostBack="true"
                                                            Checked='<%# Convert.ToBoolean(Eval("VERIFY")) %>'
                                                            OnCheckedChanged="chkverify_CheckedChanged" />

                                                        <span class='badge <%# Convert.ToBoolean(Eval("VERIFY")) ? "bg-success text-white" : "bg-warning text-dark" %>'>
                                                            <%# Convert.ToBoolean(Eval("VERIFY")) ? "Merit" : "Demerit" %>
                                                        </span>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:BoundField DataField="FATHERNAME" HeaderText="Father Name" />

                                            <asp:TemplateField HeaderText="Gender">
                                                <ItemStyle CssClass="text-center" />
                                                <ItemTemplate>
                                                    <span class='badge <%# Eval("GENDER").ToString() == "MALE" ? "bg-info text-white" : "bg-danger text-white" %>'>
                                                        <%# Eval("GENDER") %>
                                                    </span>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:BoundField DataField="COMBINATION" Visible="false" HeaderText="COMBINATION" />
                                            <asp:BoundField DataField="CATEGORY" HeaderText="Category" />
                                            <asp:BoundField DataField="MOBILENO" HeaderText="Contact" />

                                            <asp:TemplateField HeaderText="Password" Visible="false">
                                                <ItemTemplate>
                                                    <code><%# Eval("PASSWORD") %></code>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:BoundField DataField="MERIT_BY" HeaderText="Merit By" />

                                            <asp:TemplateField HeaderText="Action">
                                                <ItemStyle CssClass="text-center" Width="80px" />
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CssClass="btn btn-primary btn-sm px-3" CommandName="EditRow" CommandArgument='<%# Eval("ABC_ID") %>' />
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
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

