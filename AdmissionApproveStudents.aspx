<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="AdmissionApproveStudents.aspx.cs" Inherits="AdmissionApproveStudents" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %> 
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server"> 
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

     <div class="card">
        <div class="card-header">
            <h5>ADMISSION FEES PAY STUDENTS </h5>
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

                    <div class="form-group form-default form-static-label col-sm-2">
                        <asp:DropDownList ID="ddl_admissionclasstype" runat="server" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclasstype_SelectedIndexChanged"></asp:DropDownList>
                        <label for="Type" class="float-label">Course Type<span class="text-danger">*</span></label>
                    </div>

                    <div class="form-group form-default  col-sm-2">
                        <asp:DropDownList ID="ddl_admissionclass" runat="server" CssClass="form-control f-s-10" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged"></asp:DropDownList>
                        <span class="form-bar"></span>
                        <label class="float-label">Select Course<span class="text-danger"> * <asp:Label runat="server" ID="lblRegistrationType"></asp:Label></span></label>
                    </div>


                    <div class="form-group form-default col-sm-2">
                        <asp:DropDownList ID="ddl_combination" runat="server" CssClass="form-control f-s-10" AutoPostBack="True"></asp:DropDownList>
                        <span class="form-bar"></span>
                        <label for="Mapped _Subject" class="float-label">Select Combination <span class="text-danger"></span></label>
                    </div>

                    <div class="form-group form-default form-static-label col-sm-1">
                        <asp:DropDownList ID="ddl_part" runat="server" class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddl_part_SelectedIndexChanged"></asp:DropDownList>
                        <label for="Type" class="float-label">Semester<span class="text-danger">*</span></label>
                    </div>
                    <div class="form-group form-default col-sm-2">
                        <asp:DropDownList ID="ddlFeesStatus" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlFeesStatus_SelectedIndexChanged"> 
                            <asp:ListItem Text="Paid Students" Value="YES"></asp:ListItem>
                            <asp:ListItem Text="Unpaid Students" Value="NO"></asp:ListItem>
                            <asp:ListItem Text="All Students" Value="ALL" Selected="True"></asp:ListItem> 
                        </asp:DropDownList> 
                        <label class="float-label">Fees Status</label>
                    </div>
                    <div class="form-group form-default p-10-0 col-sm-1=2 ">
                        <asp:Button ID="btn_search" runat="server" Text="Search" CssClass="btn btn-sm waves-effect waves-light btn-grd-success" OnClick="btn_search_Click" ValidationGroup="g1" />
                    <asp:Button ID="btnExportExcel" runat="server" Text="Export Excel"  CssClass="btn btn-sm btn-primary"  OnClick="btnExportExcel_Click" />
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
                            <asp:TemplateField HeaderText="Fees Status">
                                <ItemTemplate>
                                    <span class='<%# Convert.ToString(Eval("FEES_PAID")) == "YES" ? "badge bg-success text-dark" : "badge bg-warning text-dark" %>'>
                                        <%# Convert.ToString(Eval("FEES_PAID")) == "YES" ? "Paid" : "Unpaid" %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>

                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>

</asp:Content>

