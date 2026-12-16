<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="AdmissionApproveStatus.aspx.cs" Inherits="AdmissionApproveStatus" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%--<asp:UpdatePanel ID="upAdmission" runat="server" UpdateMode="Conditional">
        <ContentTemplate>--%>

    <div class="page-header d-print-none mb-4">
        <div class="container-xl">
            <div class="row g-2 align-items-center">
                <div class="col">
                    <h1 class="page-title">REGULAR ADMISSION FEES PAY STUDENTS</h1>
                    <div class="text-secondary mt-1"></div>
                </div>
            </div>
        </div>
    </div>

    <div class="card mb-3 mx-2">
        <div class="card-body">
            <div class="row">
                <div class="mb-3 col-sm-2">
                    <label class="form-label">Course Type<span class="text-danger">*</span></label>
                    <asp:DropDownList ID="ddl_admissionclasstype" runat="server" class="form-select form-select-sm" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclasstype_SelectedIndexChanged"></asp:DropDownList>
                </div>

                <div class="mb-3 col-sm-2">
                    <label class="form-label">
                        Select Course<span class="text-danger"> *
                            <asp:Label runat="server" ID="lblRegistrationType"></asp:Label></span></label>
                    <asp:DropDownList ID="ddl_admissionclass" runat="server" CssClass="form-select form-select-sm" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged"></asp:DropDownList>
                    <span class="form-bar"></span>
                </div>


                <div class="mb-3 col-sm-2">
                    <label for="Mapped _Subject" class="form-label">Select Combination <span class="text-danger"></span></label>
                    <asp:DropDownList ID="ddl_combination" runat="server" CssClass="form-select form-select-sm" AutoPostBack="True"></asp:DropDownList>
                    <span class="form-bar"></span>
                </div>

                <div class="mb-3 col-sm-1">
                    <label for="Type" class="form-label">Semester<span class="text-danger">*</span></label>
                    <asp:DropDownList ID="ddl_part" runat="server" class="form-select form-select-sm"></asp:DropDownList>
                </div>
                <div class="mb-3 col-sm-2">
                    <label class="form-label">Fees Status</label>
                    <asp:DropDownList ID="ddlFeesStatus" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlFeesStatus_SelectedIndexChanged">
                        <asp:ListItem Text="Paid Students" Value="YES"></asp:ListItem>
                        <asp:ListItem Text="Unpaid Students" Value="NO"></asp:ListItem>
                        <asp:ListItem Text="All Students" Value="ALL" Selected="True"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-sm-auto ms-auto text-end">
                    <asp:Button ID="btn_search" runat="server" Text="Search" CssClass="btn btn-sm btn-success my-4" OnClick="btn_search_Click" ValidationGroup="g1" />
                    <asp:Button ID="btnExportExcel" runat="server" Text="Export Excel" CssClass="btn btn-sm btn-primary my-4" OnClick="btnExportExcel_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="card mb-3 mx-2">
        <div class="card-body p-1">
            <div class="row">
                <div class="col-md-12">
                    <div id="advanced-table">
                        <div class="table-responsive" style="width: 100%; font-size: 10px; height: 600px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                            <asp:GridView ID="grid_product" runat="server" AutoGenerateColumns="False" Width="100%" GridLines="None" DataKeyNames="REGISTRATION_ID,ABC_ID,SEMESTER"
                                EmptyDataText="No Record Found" OnRowCommand="grid_product_RowCommand"
                                CssClass="table table-bordered table-vcenter text-nowrap" HeaderStyle-CssClass="bg-azure-lt text-white">

                                <Columns>
                                    <asp:TemplateField HeaderText="SN">
                                        <HeaderStyle CssClass="bg-azure-lt text-white text-center" />
                                        <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="REGISTRATION_ID" HeaderText="REGISTRATION ID" />
                                    <asp:BoundField DataField="ABC_ID" HeaderText="ABC Id" />

                                    <asp:TemplateField HeaderText="Name">
                                        <ItemTemplate>
                                            <span class="fw-bold text-primary">
                                                <%# Eval("STUDENT_NAME") %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="ADMISSION_NUMBER" HeaderText="ADMISSION NO" />
                                    <asp:BoundField DataField="FATHERNAME" HeaderText="Father Name" />

                                    <asp:TemplateField HeaderText="Gender">
                                        <ItemTemplate>
                                            <span class='badge <%# Eval("GENDER").ToString() == "MALE" ? "bg-info" : "bg-danger" %> text-dark'>
                                                <%# Eval("GENDER") %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="COMBINATION" HeaderText="COMBINATION" />
                                    <asp:BoundField DataField="SUBJECT_VAC_NAME" HeaderText="Subject 1 (VAC)" />
                                    <asp:BoundField DataField="SUBJECT_SEC_NAME" HeaderText="Subject 1 (SEC)" />
                                    <asp:BoundField DataField="SUBJECT_GE_NAME" HeaderText="Subject 1 (GE)" />
                                    <asp:BoundField DataField="SUBJECT_DSE_NAME" HeaderText="Subject 2 (DSE)" />

                                    <asp:BoundField DataField="CATEGORY" HeaderText="Category" />
                                    <asp:BoundField DataField="MOBILENO" HeaderText="Contact NO." />

                                    <asp:TemplateField HeaderText="Password" Visible="false">
                                        <ItemTemplate>
                                            <%# Eval("PASSWORD") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ACTUAL_AMT">
                                        <ItemTemplate>
                                            <span class='<%# Eval("total") != DBNull.Value && Convert.ToDecimal(Eval("total")) < 830 ? "d-block bg-warning text-dark p-1 rounded" : "" %>'>
                                                <%# Eval("total") %>        
                                            </span>
                                        </ItemTemplate>
                                        <HeaderStyle CssClass="text-center" />
                                        <ItemStyle CssClass="text-center" />
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="PAID_AMT">
                                        <ItemTemplate>
                                            <span class='<%# (Eval("total") != DBNull.Value && Eval("PAID_AMT") != DBNull.Value && Convert.ToDecimal(Eval("total")) == Convert.ToDecimal(Eval("PAID_AMT"))) ? "fw-bold text-success" : "fw-bold text-danger" %>'>
                                                <%# Eval("PAID_AMT") %>
                                            </span>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="text-center" />
                                        <HeaderStyle CssClass="text-center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fees Status">
                                        <ItemTemplate>
                                            <span class='<%# Convert.ToString(Eval("FEES_PAID")) == "YES" ? "badge bg-success text-dark" : "badge bg-warning text-dark" %>'>
                                                <%# Convert.ToString(Eval("FEES_PAID")) == "YES" ? "Paid" : "Unpaid" %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="FEES_DATE" HeaderText="FEES_DATE" />

                                    <asp:TemplateField HeaderText="Fees Difference Amount">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtFeesDifference" runat="server"
                                                Text='<%# Eval("FEES_DIFFERENCE_AMOUNT") %>'
                                                CssClass="form-control form-control-sm">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Settlement Date">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtSettlementDate" runat="server"
                                                Text='<%# Eval("SETTLEMENT_DATE", "{0:yyyy-MM-dd}") %>'
                                                CssClass="form-control form-control-sm"
                                                TextMode="Date">
                                            </asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Settlement Status">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="ddlSettlementStatus" runat="server"
                                                CssClass="form-select form-select-sm"
                                                SelectedValue='<%# string.IsNullOrEmpty(Convert.ToString(Eval("SETTLEMENT_STATUS"))) ? "" : Eval("SETTLEMENT_STATUS").ToString() %>'>
                                                <asp:ListItem Text="Select" Value=""></asp:ListItem>
                                                <asp:ListItem Text="Pending" Value="PENDING"></asp:ListItem>
                                                <asp:ListItem Text="Settled" Value="SETTLED"></asp:ListItem>
                                            </asp:DropDownList>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Settlement Mode">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="ddlSettlementMode" runat="server"
                                                CssClass="form-select form-select-sm"
                                                SelectedValue='<%# string.IsNullOrEmpty(Convert.ToString(Eval("SETTLEMENT_MODE"))) ? "" : Eval("SETTLEMENT_MODE").ToString() %>'>
                                                <asp:ListItem Text="Select" Value=""></asp:ListItem>
                                                <asp:ListItem Text="Online" Value="Online"></asp:ListItem>
                                                <asp:ListItem Text="Ofline" Value="Ofline"></asp:ListItem>
                                            </asp:DropDownList>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Action">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnUpdateRow" runat="server"                                             
                                                CommandName="UpdateRow"
                                                CommandArgument='<%# Container.DataItemIndex %>'
                                                CssClass="btn btn-sm btn-primary"> Update </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="DOCUMENT_VERIFY_BY" HeaderText="Verified By" />

                                </Columns>
                            </asp:GridView>
                            <asp:GridView ID="grid_product_PG" runat="server" AutoGenerateColumns="False" Width="100%" GridLines="None" DataKeyNames="REGISTRATION_ID,ABC_ID,SEMESTER"
                                EmptyDataText="No Record Found" OnRowCommand="grid_product_PG_RowCommand"
                                CssClass="table table-bordered table-vcenter text-nowrap" HeaderStyle-CssClass="bg-azure-lt text-white">

                                <Columns>
                                    <asp:TemplateField HeaderText="SN">
                                        <HeaderStyle CssClass="bg-azure-lt text-white text-center" />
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

                                    <asp:BoundField DataField="ADMISSION_NUMBER" HeaderText="ADMISSION NO" />
                                    <asp:BoundField DataField="FATHERNAME" HeaderText="Father Name" />

                                    <asp:TemplateField HeaderText="Gender">
                                        <ItemTemplate>
                                            <span class='badge <%# Eval("GENDER").ToString() == "MALE" ? "bg-info" : "bg-danger" %> text-dark'>
                                                <%# Eval("GENDER") %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:BoundField DataField="CATEGORY" HeaderText="Category" />
                                    <asp:BoundField DataField="MOBILENO" HeaderText="Contact NO." />

                                    <asp:TemplateField HeaderText="Password" Visible="false">
                                        <ItemTemplate>
                                            <%# Eval("PASSWORD") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ACTUAL_AMT">
                                        <ItemTemplate>
                                            <span class='<%# Eval("total") != DBNull.Value && Convert.ToDecimal(Eval("total")) < 830 ? "d-block bg-warning text-dark p-1 rounded" : "" %>'>
                                                <%# Eval("total") %>        
                                            </span>
                                        </ItemTemplate>
                                        <HeaderStyle CssClass="text-center" />
                                        <ItemStyle CssClass="text-center" />
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="PAID_AMT">
                                        <ItemTemplate>
                                            <span class='<%# (Eval("total") != DBNull.Value && Eval("PAID_AMT") != DBNull.Value && Convert.ToDecimal(Eval("total")) == Convert.ToDecimal(Eval("PAID_AMT"))) ? "fw-bold text-success" : "fw-bold text-danger" %>'>
                                                <%# Eval("PAID_AMT") %>
                                            </span>
                                        </ItemTemplate>
                                        <ItemStyle CssClass="text-center" />
                                        <HeaderStyle CssClass="text-center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Fees Status">
                                        <ItemTemplate>
                                            <span class='<%# Convert.ToString(Eval("FEES_PAID")) == "YES" ? "badge bg-success text-dark" : "badge bg-warning text-dark" %>'>
                                                <%# Convert.ToString(Eval("FEES_PAID")) == "YES" ? "Paid" : "Unpaid" %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="DOCUMENT_VERIFY_BY" HeaderText="Verified By" />

                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <%-- </ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>

