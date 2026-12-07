<%@ Page Title="" Language="C#" MasterPageFile="~/Student.master" AutoEventWireup="true" CodeFile="FeeReciept.aspx.cs" Inherits="FeeReciept" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .card {
            border-radius: 6px;
        }

        .card-header h4 {
            font-size: 24px;
            font-weight: 700;
        }

        .card-header small {
            font-size: 14px;
        }

        .table th {
            background: #f5f5f5;
            font-weight: bold;
            font-size: 14px;
            vertical-align: middle;
        }

        .table td {
            font-size: 14px;
            vertical-align: middle;
        }

        .badge {
            font-size: 13px;
        }

        .alert h4 {
            margin: 0;
        }

        @media(max-width:576px) {
            .card-header h4 {
                font-size: 18px;
            }

            .table th, .table td {
                font-size: 12px;
                padding: 6px;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="upAdmission" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <div class="page-header d-print-none mb-4">
                <div class="container-xl">
                    <div class="row g-2 align-items-center">
                        <div class="col">
                            <h1 class="page-title">Fee Receipt</h1>
                            <div class="text-secondary mt-1">View and download your fee receipts.</div>
                            <div class="text-secondary mt-1">अपनी शुल्क रसीदें देखें और डाउनलोड करें।</div>
                            <asp:Label runat="server" Visible="false" ID="lblCourseId"></asp:Label>
                            <asp:Label runat="server" Visible="false" ID="lblSemester"></asp:Label>
                            <asp:Label runat="server" Visible="false" ID="lblPhotoPath"></asp:Label>
                            <asp:Label runat="server" Visible="false" ID="lblRegistrationType"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card">
                <div class="card-body">
                    <!-- FIXED: Added a wrapper div around the repeater for the JavaScript Print function -->
                    <div id="receiptContainer">
                        <asp:Repeater ID="rptFeeReceipts" runat="server">
                            <ItemTemplate>
                                <div class="card shadow-lg border-0 mb-4">
                                    <!-- Header -->
                                    <div class="card-header bg-primary text-white text-center py-3">
                                        <h4 class="mb-1 text-white">Indira Gandhi Government College Vaishali Nagar, Bhilai</h4>
                                        <p class="mb-0 text-white">Payment Receipt for Online Admission Payment</p>
                                    </div>

                                    <div class="card-body">
                                        <!-- Success -->
                                        <div class="text-center mb-4">
                                            <span class="badge bg-success p-2">Payment Successful</span>
                                        </div>

                                        <!-- Registration -->
                                        <div class="row mb-3">
                                            <div class="col-12 col-md-4 mb-2 mb-md-0">
                                                <strong>Registration No :</strong> <%# Eval("REGISTRATION_ID") %>
                                            </div>
                                            <div class="col-12 col-md-4 text-md-end">
                                                <strong>Admission No :</strong> <%# Eval("ADMISSION_NUMBER") %>
                                            </div>
                                            <div class="col-12 col-md-4 text-md-end">
                                                <strong>Student type : </strong><%# Eval("STUDENT_TYPE") %>
                                            </div>
                                        </div>
                                        <hr />

                                        <!-- Details Table -->
                                        <div class="table-responsive">
                                            <table class="table table-bordered table-striped">
                                                <tbody>
                                                    <tr>
                                                        <th>Student Name</th>
                                                        <td><%# Eval("STUDENT_NAME") %></td>
                                                        <th>Father Name</th>
                                                        <td><%# Eval("FATHERNAME") %></td>
                                                    </tr>
                                                    <tr>
                                                        <th>Gender</th>
                                                        <td><%# Eval("GENDER") %></td>
                                                        <th>Category</th>
                                                        <td><%# Eval("CATEGORY") %></td>
                                                    </tr>
                                                    <tr>
                                                        <th>Course Name</th>
                                                        <td><%# Eval("CourseName") %></td>
                                                        <th>Mobile No</th>
                                                        <td><%# Eval("MOBILENO") %></td>
                                                    </tr>
                                                    <tr>
                                                        <th>Transaction Date</th>
                                                        <td><%# Convert.ToDateTime(Eval("FEES_DATE")).ToString("dd-MM-yyyy hh:mm tt") %></td>
                                                        <th>Order ID</th>
                                                        <td style="word-break: break-all;"><%# Eval("ORDER_ID") %></td>
                                                    </tr>
                                                    <tr>
                                                        <th>Transaction ID</th>
                                                        <td><%# Eval("TRANSACTIONID") %></td>
                                                        <th>Tracking Id</th>
                                                        <td><%# Eval("TRACKING_ID") %></td>
                                                    </tr>
                                                    <tr>
                                                        <th>Combination</th>
                                                        <td colspan="3"><%# Eval("COMBINATION") %> (<%# Eval("COMBINATION_SUBJECTS") %>)</td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </div>

                                        <!-- Amount -->
                                        <div class="alert alert-success text-center mt-4">
                                            <h4 class="mb-0">Amount Paid : ₹ <%# Eval("PAID_AMT") %></h4>
                                        </div>

                                        <!-- Message -->
                                        <div class="alert alert-info mt-4 text-center">
                                            <strong>Your payment has been successfully received.</strong>
                                            <br />
                                            Please keep this receipt for future reference.
                                        </div>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>

                    <div class="row mt-2 justify-content-end">
                        <div class="col-sm-3" runat="server" id="dv_print_reciept">
                            <!-- FIXED: Targets 'receiptContainer' instead of 'rptFeeReceipts' -->
                            <div class="btn  btn-sm btn-success" onclick="printDivContent('receiptContainer')">
                                Print Receipt
                            </div>
                        </div>
                    </div>
                </div>
            </div>



            <script type="text/javascript" src="vendor/global/global.min.js"></script>
            <script type="text/javascript" src="js/dlabnav-init.js"></script>
            <script type="text/javascript" src="js/custom.min.js"></script>
            <script>
        function printDivContent(divId) {
            var divElement = document.getElementById(divId);
            if (!divElement) return;

            var divContent = divElement.innerHTML;
            var myWindow = window.open('', '', 'height=700,width=900');

            myWindow.document.write('<html><head><title>Receipt</title>');
            myWindow.document.write('<link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css">');
            myWindow.document.write('<link rel="stylesheet" href="css/style.css">');
            myWindow.document.write(`
                <style>
                    body { padding:20px; background:#fff; }
                    .card { border:1px solid #dee2e6 !important; }
                    .card-header { background:#0d6efd !important; color:#fff !important; -webkit-print-color-adjust: exact; print-color-adjust: exact; }
                    .badge.bg-success, .alert-success, .alert-info { -webkit-print-color-adjust: exact; print-color-adjust: exact; }
                    @media print { body { margin:0; } .btn { display:none !important; } }
                </style>
            `);
            myWindow.document.write('</head><body>');
            myWindow.document.write(divContent);
            myWindow.document.write('</body></html>');
            myWindow.document.close();

            setTimeout(function () {
                myWindow.print();
                myWindow.close();
            }, 500);
        }
            </script>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
