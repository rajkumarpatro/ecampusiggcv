<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="AdmissionSudentList.aspx.cs" Inherits="AdmissionSudentList" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .f-s-10 th,
        .f-s-10 td {
            font-size: 10px;
            padding: 8px 2px;
            font-weight: 500
        }

        .f-s-12 {
            font-size: 12px;
        }

        input::placeholder {
            font-size: 12px; /* Adjust as needed */
            color: #888; /* Frequently paired with lighter color */
        }

        select, option {
            font-size: 12px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="card">
        <div class="card-header">
            <h5>ADMISSION STUDENTS MASTER</h5>
        </div>
        <div class="card-block  ">
            <div>
                <div class="form-material row" id="htmlForm">
                    <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                        <ProgressTemplate>
                            <img src="assets/images/loading.gif" style="left: 50%; top: 50%; position: absolute;" alt="Loading..." />
                        </ProgressTemplate>
                    </asp:UpdateProgress>
                    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

                    <div class="form-group form-default form-static-label col-sm-1">
                        <asp:DropDownList ID="ddl_admissionclasstype" runat="server" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclasstype_SelectedIndexChanged"></asp:DropDownList>
                        <label for="Type" class="float-label">Course Type<span class="text-danger">*</span></label>
                    </div>

                    <div class="form-group form-default  col-sm-2">
                        <asp:DropDownList ID="ddl_admissionclass" runat="server" CssClass="form-control f-s-10" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged"></asp:DropDownList>
                        <span class="form-bar"></span>
                        <label class="float-label">Select Course<span class="text-danger"> *
                            <asp:Label runat="server" ID="lblRegistrationType"></asp:Label></span></label>
                    </div>
                     
                    <div class="form-group form-default form-static-label col-sm-2">
                        <asp:DropDownList ID="ddl_part" runat="server" class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddl_part_SelectedIndexChanged"></asp:DropDownList>
                        <label for="Type" class="float-label">Semester<span class="text-danger">*</span></label>
                    </div>

                    <div class="form-group form-default col-sm-2">
                        <asp:DropDownList ID="ddl_combination" runat="server" CssClass="form-control f-s-10" AutoPostBack="True"></asp:DropDownList>
                        <span class="form-bar"></span>
                        <label for="Mapped _Subject" class="float-label">Select Combination <span class="text-danger"></span></label>
                    </div> 
                    <div class="form-group form-default col-sm-2">
                        <asp:TextBox ID="txt_ABCIDSearch" runat="server" CssClass="form-control" placeholder="Enter ABC ID"> </asp:TextBox>
                        <label class="float-label">Enter ABC ID TO FIND </label>
                    </div>
                    <div class="form-group form-default col-sm-2">
                        <asp:DropDownList ID="ddlVerifyStatus" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlVerifyStatus_SelectedIndexChanged">
                            <asp:ListItem Text="Non-Verified" Value="0" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Verified" Value="1"></asp:ListItem>
                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                        </asp:DropDownList>
                        <label class="float-label">Verification Status</label>
                    </div>
                    <div class="form-group form-default  col-sm-1">
                        <asp:Button ID="btn_search" runat="server" Text="Search" CssClass="btn btn-sm waves-effect waves-light btn-grd-success" OnClick="btn_search_Click" ValidationGroup="g1" />
                    </div>
                </div>
                 

                <div class="form-group row">

                    <div class="">
                        <label class="col-sm-4 col-form-label">Select Excel Sheet  </label>
                        <div class="row">

                            <div class="col-sm-4">
                                <asp:FileUpload ID="fileuploadExcel" runat="server" class="form-control" />
                            </div>

                            <div class="col-sm-3">
                                <asp:Button ID="btnimport" runat="server" Text="Import Data" CssClass="btn btn-sm waves-effect waves-light btn-grd-primary" OnClick="btnimport_Click" />
                            </div>
                            <div class="col-sm-3">
                                <asp:Button ID="btnsubmit" runat="server" Text="Submit Data" CssClass="btn btn-sm waves-effect waves-light btn-grd-success" OnClick="btnsubmit_Click" />
                            </div>
                            <div class="col-sm-2">
                                <asp:Button ID="btnreset" runat="server" Text="Reset" CssClass="btn btn-sm waves-effect waves-light btn-grd-info" OnClick="btnreset_Click" />
                            </div>

                        </div>
                    </div>
                    <br />
                    <asp:PlaceHolder ID="msg" runat="server"></asp:PlaceHolder>
                </div>

                <div class="row">
                    <div class="col-sm-12">
                        <div class="">
                            <div class="card-block">
                                <div class="md-card-block">
                                    <div>

                                        <div class="row">
                                            <div class="col-sm-12">


                                                <label for="txtplace" style="color: red;">Upload Excel Sheet Format Should Be Like This</label>
                                                <div class="form-group">
                                                    <div class="form-line">
                                                        <div class="table-responsive">
                                                            <img src="images/AdmissionExcelSheet.jpeg" class="img-responsive" alt="Data Upload Format" />
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="body table-responsive">
                                                    <asp:GridView ID="grid_record" runat="server" class="table-hover table-bordered table-striped gv-custom p-0"></asp:GridView>
                                                </div>
                                            </div>
                                        </div>
                                        <br />
                                    </div>

                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div>
            </div>
        </div>
    </div>
    <div class="card  ">
        <div class="card-header">
            <h5>STUDENTS LIST</h5>
        </div>

        <div class="card-block  ">
            <div class="row">
                <div class="col-md-12">
                    <asp:GridView ID="grid_product" runat="server"
                        AutoGenerateColumns="False"
                        CssClass="table-hover table-bordered table-striped gv-custom p-0"
                        Width="100%"
                        GridLines="None"
                        DataKeyNames="ABC_ID"
                        EmptyDataText="No Record Found"
                        OnRowCommand="grid_product_RowCommand">

                        <Columns>
                            <asp:TemplateField HeaderText="#">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                                <HeaderStyle CssClass="ps-3" />
                                <ItemStyle CssClass="ps-3" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="ABC_ID" HeaderText="ABC Id" />
                            <asp:TemplateField HeaderText="Name">
                                <ItemTemplate>
                                    <span class="fw-bold text-primary">
                                        <%# Eval("STUDENT_NAME") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="FATHERNAME" HeaderText="Father Name" />
                            <asp:TemplateField HeaderText="Gender">
                                <ItemTemplate>
                                    <span class='badge <%# Eval("GENDER").ToString() == "Male" ? "bg-info" : "bg-danger" %> text-dark'>
                                        <%# Eval("GENDER") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="COMBINATION" HeaderText="COMBINATION" />
                            <asp:BoundField DataField="CATEGORY" HeaderText="Category" />
                            <asp:BoundField DataField="MOBILENO" HeaderText="Contact Number" />
                            <asp:TemplateField HeaderText="Password">
                                <ItemTemplate>
                                    <%# Eval("PASSWORD") %>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Status">
                                <ItemTemplate> 
                                    <asp:CheckBox ID="chkverify" runat="server" AutoPostBack="true" Checked='<%# Convert.ToInt32(Eval("VERIFY")) == 1 %>' OnCheckedChanged="chkverify_CheckedChanged" /> 
                                    <span class='badge <%# Convert.ToInt32(Eval("VERIFY")) == 1 ? "bg-success" : "bg-danger" %>'> <%# Convert.ToInt32(Eval("VERIFY")) == 1 ? "Verified" : "Unverified" %> </span> 
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>

                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>

</asp:Content>

