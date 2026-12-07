<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="StudentTCRegister.aspx.cs" Inherits="StudentTCRegister" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="card">
        <div class="card-header">
            <h5>Student TC Register</h5>
        </div>
        <div class="card-block  ">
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
                    <asp:DropDownList ID="ddl_admissionclass" runat="server" CssClass="form-control f-s-10" AutoPostBack="True" ></asp:DropDownList>
                    <span class="form-bar"></span>
                    <label class="float-label">
                        Select Course<span class="text-danger"> *
                                <asp:Label runat="server" ID="lblRegistrationType"></asp:Label></span></label>
                </div>
                 

                <div class="form-group form-default form-static-label col-sm-1">
                    <asp:DropDownList ID="ddl_part" runat="server" class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddl_part_SelectedIndexChanged"></asp:DropDownList>
                    <label for="Type" class="float-label">Semester<span class="text-danger">*</span></label>
                </div>
                <div class="form-group form-default col-sm-2">
                    <asp:DropDownList ID="ddl_tcissued" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddl_tcissued_SelectedIndexChanged">
                        <asp:ListItem Text="TC Issued" Value="YES"></asp:ListItem>
                        <asp:ListItem Text="TC Not Issued" Value="NO"></asp:ListItem>
                        <asp:ListItem Text="All Students" Value="ALL" Selected="True"></asp:ListItem> 
                    </asp:DropDownList>
                    <label class="float-label">T.C Issued</label>
                </div>
                <div class="form-group form-default p-10-0 col-sm-1=2 ">
                    <asp:Button ID="btn_search" runat="server" Text="Search" CssClass="btn btn-sm waves-effect waves-light btn-grd-success" OnClick="btn_search_Click" ValidationGroup="g1" />
                    <asp:Button ID="btnExportExcel" runat="server" Text="Export Excel" CssClass="btn btn-sm btn-primary" OnClick="btnExportExcel_Click" />
                </div>
            </div>

            <div class="row">
                <div class="col-md-12">
                    <asp:GridView ID="gvAdmission" runat="server"
    AutoGenerateColumns="False"
    CssClass="table table-bordered table-hover table-striped"
    DataKeyNames="REGISTRATION_ID"
    OnRowCommand="gvAdmission_RowCommand">

    <HeaderStyle CssClass="bg-primary text-white" />

    <Columns>

        <asp:BoundField DataField="SR_NO" HeaderText="S.No." />

        <asp:BoundField DataField="ADMISSION_NUMBER" HeaderText="Admission No." />

        <asp:BoundField DataField="ENROLLMENT_NUMBER" HeaderText="Enrollment No." />

        <asp:BoundField DataField="ABC_ID" HeaderText="ABC ID" />

        <asp:BoundField DataField="STUDENT_NAME" HeaderText="Student Name" />

        <asp:BoundField DataField="FATHER_NAME" HeaderText="Father Name" />

        <asp:BoundField DataField="COURSE_NAME" HeaderText="Course" />

        <asp:BoundField DataField="SEMESTER" HeaderText="Sem" />

        <asp:BoundField DataField="COMBINATION_NAME" HeaderText="Combination" />

        <asp:BoundField DataField="MOBILE_NUMBER" HeaderText="Mobile" />
         
        <asp:TemplateField HeaderText="TC Issued">
            <ItemTemplate>

                <asp:DropDownList ID="ddlExited"
                    runat="server"
                    CssClass="form-control form-control-sm">

                    <asp:ListItem Value="NO">No</asp:ListItem>
                    <asp:ListItem Value="YES">Yes</asp:ListItem>

                </asp:DropDownList>

            </ItemTemplate>
        </asp:TemplateField> 

        <asp:TemplateField HeaderText="TC Date">
            <ItemTemplate>

                <asp:TextBox ID="txtExitDate"
                    runat="server"
                    CssClass="form-control form-control-sm"
                    TextMode="Date"
                    Text='<%# Eval("EXIT_DATE","{0:yyyy-MM-dd}") %>'>
                </asp:TextBox>

            </ItemTemplate>
        </asp:TemplateField>
         
        <asp:TemplateField HeaderText="Save">
            <ItemTemplate>

                <asp:Button ID="btnSave"
                    runat="server"
                    Text="Save"
                    CssClass="btn btn-success btn-sm"
                    CommandName="Save"
                    CommandArgument='<%# Eval("REGISTRATION_ID") %>' />

            </ItemTemplate>
        </asp:TemplateField>

    </Columns>

</asp:GridView>
                </div>
            </div>

        </div>
    </div>

</asp:Content>

