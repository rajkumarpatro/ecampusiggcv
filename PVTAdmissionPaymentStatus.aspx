<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="PVTAdmissionPaymentStatus.aspx.cs" Inherits="PVTAdmissionPaymentStatus" %>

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
                            <h1 class="page-title">Private Payment Status</h1>
                            <div class="text-secondary mt-1">
                                <asp:Label runat="server" ID="lbl_id" Visible="false"></asp:Label>
                            </div>

                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body">
                    <div class="row mb-3 justify-content-sm-start">

                        <div class="mb-3 col-sm-3">
                            <label class="form-label">Registration No.</label>
                            <asp:TextBox type="text" name="invityname" ID="txt_registration" runat="server" class="form-control" placeholder="Enter Registration Number" minlength="2"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Enter Registration Number" ControlToValidate="txt_registration" ValidationGroup="g1" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-2  d-flex align-items-center gap-2">
                            <asp:Button ID="btn_check" runat="server" Text="Check" CssClass="btn btn-sm btn-success" OnClick="btn_check_Click" />
                        </div>
                        s

                    </div>
                    <div class="row mb-3">
                        <asp:Label ID="lbl_courseid" runat="server" Visible="false" Text="-"></asp:Label>
                    </div>
                    <div class="row mb-3">

                        <div class="col-sm-2">
                            Registration Type:
                            <asp:Label ID="lbl_registrationtype" runat="server" Text="-"></asp:Label>
                        </div>
                        <div class="col-sm-3">
                            Name:
                            <asp:Label ID="lbl_name" runat="server" Text="-"></asp:Label>
                        </div>
                        <div class="col-md-2">
                            Course:
                            <asp:Label ID="lbl_course" runat="server" Text="-"></asp:Label>
                        </div>
                        <div class="col-sm-2">
                            Sem:
                            <asp:Label ID="lbl_part" runat="server" Text="-"></asp:Label>
                        </div>
                        <div class="col-sm-3">
                            Mobile No:
                            <asp:Label ID="lbl_mobile1" runat="server" Text="-"></asp:Label>
                        </div>
                    </div>
                    <div class="row mb-3">
                        <div class="col-sm-2">
                            Paid Amt:
                            <asp:Label ID="lbl_fees" runat="server" Text="-"></asp:Label>
                        </div>
                        <div class="col-sm-2">
                            Paid Status:
                            <asp:Label ID="lbl_paid" runat="server" Text="-"></asp:Label>
                        </div>
                    </div>
                    <div class="row mb-3">
                        <div class="col-md-12">&nbsp;</div>
                    </div>
                    <div class="row mb-3">
                        <div class="mb-3 col-sm-3">
                            <label class="form-label">Transaction ID</label>
                            <asp:TextBox type="text" name="invityname" ID="txt_transaction_id" runat="server" class="form-control" placeholder="Enter Transaction ID" minlength="2"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Please Enter Transaction ID" ControlToValidate="txt_transaction_id" ValidationGroup="g1" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                        <div class="mb-3 col-sm-3">
                            <label class="form-label">Tr. Date (DD-MM-YYYY)</label>
                            <asp:TextBox ID="txt_transaction_date" runat="server" class="form-control" placeholder="Enter Transaction Date" minlength="3"></asp:TextBox>
                            <asp:CalendarExtender ID="txt_transaction_date_CalendarExtender" runat="server" Enabled="True" TargetControlID="txt_transaction_date" Format="dd-MM-yyyy">
                            </asp:CalendarExtender>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please Enter Transaction Date" ControlToValidate="txt_transaction_date" Display="Dynamic" ValidationGroup="g1"></asp:RequiredFieldValidator>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <div class="mb-3 col-sm-3">
                            <asp:Button ID="btn_submit" runat="server" Text="Update as Fees Paid" CssClass="btn btn-sm btn-success" OnClick="btn_submit_Click" ValidationGroup="g1" />
                        </div>
                    </div>
                    <div class="row mb-3">
                        <div class="alert alert-warning" role="alert">
                            <div class="alert-icon">
                                <!-- Download SVG icon from http://tabler.io/icons/icon/alert-triangle -->
                                <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" focusable="false" class="icon alert-icon">
                                    <path d="M12 9v4" />
                                    <path d="M10.363 3.591l-8.106 13.534a1.914 1.914 0 0 0 1.636 2.871h16.214a1.914 1.914 0 0 0 1.636 -2.87l-8.106 -13.536a1.914 1.914 0 0 0 -3.274 0" />
                                    <path d="M12 16h.01" />
                                </svg>
                            </div>

                            Note: Be careful while submitting record, please ensure date & transaction id correct, do not add any record untill you match from report dowloaded from payment gateway
                        </div>
                    </div>
                    <br />

                    <!-- </form> -->
                    <br />
                    <asp:PlaceHolder ID="msg" runat="server"></asp:PlaceHolder>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

