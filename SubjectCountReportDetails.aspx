<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="SubjectCountReportDetails.aspx.cs" Inherits="SubjectCountReportDetails" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%--<asp:UpdatePanel ID="upAdmission" runat="server" UpdateMode="Conditional">
        <ContentTemplate>--%>

            <div class="card">
                <div class="card-header">
                    <h4>Subject Count Report Details</h4>
                    <asp:Label runat="server" Font-Size="Large" ID="lbl_message" ForeColor="Red"></asp:Label>
                </div>


                <div class="card-block">

                    <div class="form-material">
                        <div class="row">
                            <div class="col-md-9">
                                <h4 class="text-primary">
                                    <asp:Label runat="server" ID="lblMsg"></asp:Label></h4>
                            </div>

                            <div class="col-sm-3">
                                <asp:Button ID="btn_download" runat="server" Text="Download Excel" class="btn btn-sm btn-primary btn-sm mt-3 has-ripple" OnClick="btn_download_Click" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-12">&nbsp;</div>
                        </div>
                        <div style="overflow: auto; height: 1000px;" class="body table-responsive">
                            <asp:GridView runat="server" ID="gv_admission" CssClass="table-hover table-bordered  gv-custom"
                                AutoGenerateColumns="False" Width="100%">

                                <Columns>
                                    <asp:TemplateField HeaderText="SN">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Left" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="REGISTRATION_ID" HeaderText="REG_ID"></asp:BoundField>
                                    <asp:BoundField DataField="ADMISSION_NUMBER" HeaderText="ADM_NO"></asp:BoundField>
                                    <asp:BoundField DataField="STUDENT_NAME" HeaderText="STUDENT_NAME"></asp:BoundField>
                                    <asp:BoundField DataField="GENDER" HeaderText="GENDER"></asp:BoundField>
                                    <asp:BoundField DataField="FATHERNAME" HeaderText="FATHERNAME"></asp:BoundField>
                                    <asp:BoundField DataField="CATEGORY" HeaderText="CATE"></asp:BoundField>
                                    <asp:BoundField DataField="MOBILENO" HeaderText="MOBILENO"></asp:BoundField>
                                    <asp:BoundField DataField="ROLL_NUMBER" HeaderText="ROLL_NUMBER" Visible="false"></asp:BoundField>
                                    <asp:BoundField DataField="CourseName" HeaderText="COURSE"></asp:BoundField>
                                    <asp:BoundField DataField="SEMESTER" HeaderText="SEM"></asp:BoundField>
                                    <asp:BoundField DataField="COMBINATION" HeaderText="COMBINATION" ItemStyle-CssClass="text-normal"></asp:BoundField>
                                    <asp:BoundField DataField="SUBJECT_NAME" HeaderText="SUBJECT_NAME"></asp:BoundField>
                                    <asp:BoundField DataField="SECTION" HeaderText="SECTION"></asp:BoundField>
                                    <asp:BoundField DataField="BATCH" HeaderText="BATCH"></asp:BoundField>
                                </Columns>

                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
      <%--  </ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>

