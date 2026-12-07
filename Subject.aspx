<%@ Page Title="" Language="C#" MasterPageFile="~/Student.master" AutoEventWireup="true" CodeFile="Subject.aspx.cs" Inherits="Subject" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="card">
        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
        <div class="card-header">
            <asp:Label runat="server" ID="lblNextSemesterRegistrationStatus" Visible="false"></asp:Label>
            <h4 class="card-title">Course Details</h4>
        </div>
        <div class="card-block">
            <div class="form-material " id="htmlForm">
                <div class="row mb-4">
                    <div class="form-group form-default p-0 col-sm-12">
                        <asp:Label runat="server" ID="lblNextSemRegistrationStatusMessage"></asp:Label><br />
                        <asp:Label runat="server" ID="lblComment" Font-Bold="true" Style="font-size: 18px;" ForeColor="Red"></asp:Label>
                    </div>
                </div>
                <div class="row mb-4">
                    <div class="form-group form-default p-0 col-sm-3">
                        Registration Id-
                                <asp:Label runat="server" ID="lbl_id"></asp:Label>
                        <asp:Label runat="server" ID="lblCourseId" Visible="false"></asp:Label>
                        <asp:Label runat="server" ID="lblGroup" Visible="false"></asp:Label>
                        <asp:Label runat="server" ID="lblRegistrationType" Visible="false"></asp:Label>
                        <asp:Label runat="server" ID="lblRegSemId" Visible="false"></asp:Label>
                        <asp:Label runat="server" ID="lblFeesDueDate" Visible="false"></asp:Label>
                        <asp:Label runat="server" ID="lblDisciplineId" Text="0" Visible="false"></asp:Label>
                    </div>
                    <div class="form-group form-default p-0 col-sm-3">
                        Course -
                                <asp:Label runat="server" ID="lblAdmissionClass"></asp:Label>
                    </div>
                    <div class="form-group form-default p-0 col-sm-3">
                        Semester -
                                <asp:Label runat="server" ID="lblSemester"></asp:Label>
                    </div>
                    <div class="form-group form-default p-0 col-sm-">
                        Combination -
                                <asp:Label runat="server" ID="lblCombination"></asp:Label>
                        <div runat="server" id="dvDiscipline">
                            <br />
                            Discipline -
                                    <asp:Label runat="server" ID="lblDiscipline"></asp:Label>
                        </div>
                    </div>
                    <asp:Label ID="notallowed" runat="server" ForeColor="Red" Font-Size="Large" Visible="false"></asp:Label>
                </div>
                <div class="row mb-4" runat="server" id="dvSubjectSelected">
                    <h6 class="text-danger">Selected Subjects</h6>
                    <asp:GridView ID="grid_subjects" runat="server" Width="100%" DataKeyNames="SUBJECT_ID,TYPE_ID,ADDITIONAL_EXAM_FEES" AutoGenerateColumns="False" class="table-hover table-bordered table-striped gv-custom p-0">
                        <Columns>
                            <asp:TemplateField HeaderText="SN">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="TYPE" HeaderText="TYPE" />
                            <asp:BoundField DataField="SUBJECT_NAME" HeaderText="SUBJECT_NAME" />
                        </Columns>
                    </asp:GridView>
                    <br />
                    <h6 class="text-danger">यदि आप चुने गए विषयों में परिवर्तन करना चाहते हैं, तो दिए गए Edit बटन पर क्लिक करें। उसके पश्चात सही विषय चुनकर पुनः Submit बटन पर क्लिक करें।</h6>
                    <div class="row mb-4">
                        <div class="col-md-12">
                            <asp:Button runat="server" CssClass="btn btn-sm btn-warning" ID="btnEdit" Text="Edit Subjects" OnClick="btnEdit_Click" />
                        </div>
                    </div>
                </div>
                <div class="row mb-4" runat="server" id="dvSubjectNotSelected">
                    <div class="row mb-4">
                        <div class="form-group form-default p-0 col-sm-6">
                            DSC -
                                        <asp:GridView ID="gv_subjects" runat="server" Width="100%" AutoGenerateColumns="False" DataKeyNames="SUBJECT_ID" class="table table-hover text-uppercase">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SN">
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="SUBJECT_NAME" HeaderText="SUBJECT_NAME" />
                                            </Columns>
                                        </asp:GridView>
                        </div>
                        <div class="form-group form-default p-0 col-sm-6" id="dvNextSemRegistration" runat="server">
                            <h6 class="text-danger">
                                <asp:Label runat="server" ID="lblNextSemRegistrationNotice"></asp:Label>
                            </h6>
                        </div>
                    </div>
                    <div class="row mb-4">
                        <div class="form-group form-default p-0 col-sm-4" runat="server" id="dv_VAC">
                            <label for="ddl_courseEnable">VAC</label>
                            <asp:DropDownList ID="ddl_vac" runat="server" class="default-select  form-control wide">
                            </asp:DropDownList>
                        </div>
                        <div class="form-group form-default p-0 col-sm-4" runat="server" id="dv_AEC">
                            <label for="ddl_courseEnable">AEC</label>
                            <asp:DropDownList ID="ddl_aec" runat="server" class="default-select  form-control wide">
                            </asp:DropDownList>
                        </div>
                        <div class="form-group form-default p-0 col-sm-4" runat="server" id="dv_GEC">
                            <label for="ddl_courseEnable">GEC</label>
                            <asp:DropDownList ID="ddl_gec" runat="server" class="default-select  form-control wide">
                            </asp:DropDownList>
                        </div>
                        <div class="form-group form-default p-0 col-sm-4" runat="server" id="db_SEC">
                            <label for="ddl_courseEnable">SEC</label>
                            <asp:DropDownList ID="ddl_sec" runat="server" class="default-select  form-control wide">
                            </asp:DropDownList>
                        </div>
                        <div class="form-group form-default p-0 col-sm-4" runat="server" id="dv_DSE_I">
                            <label for="ddl_courseEnable">DSE_I</label>
                            <asp:DropDownList ID="ddl_dse_i" runat="server" class="default-select  form-control wide">
                            </asp:DropDownList>
                        </div>
                        <div class="form-group form-default p-0 col-sm-4" runat="server" id="dv_DSE_II">
                            <label for="ddl_courseEnable">DSE_II</label>
                            <asp:DropDownList ID="ddl_dse_ii" runat="server" class="default-select  form-control wide">
                            </asp:DropDownList>
                        </div>
                        <div class="form-group form-default p-0 col-sm-4" runat="server" id="dv_DSE_III">
                            <label for="ddl_courseEnable">DSE_III</label>
                            <asp:DropDownList ID="ddl_dse_iii" runat="server" class="default-select  form-control wide">
                            </asp:DropDownList>
                        </div>
                        <div class="form-group form-default p-0 col-sm-4" runat="server" id="dv_DSE_IV">
                            <label for="ddl_courseEnable">DSE_IV</label>
                            <asp:DropDownList ID="ddl_dse_iv" runat="server" class="default-select  form-control wide">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row mb-4">
                        <div class="form-group form-default p-0 col-sm-12">
                            <asp:Button runat="server" CssClass="btn btn-sm btn-success" ID="btnSubmit" Text="Submit" OnClick="btnSubmit_Click" />&nbsp;
                                    <asp:Label runat="server" ID="lbl_error" ForeColor="Red" Font-Bold="true"></asp:Label>
                        </div>
                    </div>
                </div> 
            </div>
        </div>
    </div>
</asp:Content>

