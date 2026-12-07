<%@ Page Language="C#" AutoEventWireup="true" Inherits="ccavResponseHandlerPrivate" CodeFile="ccavResponseHandlerPrivate.aspx.cs" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="author" content="Ravi Solutions" />
    <meta name="robots" content="" />
    <title>Best Colleges in Bhilai | Durg | Bhilai | Raipur | Chhattisgarh | Indira Gandhi Government Arts Science And Commerce College Vaishali Nagar, Bhilai , Durg (C.G.)</title>

    <meta name="keywords" content="Best Colleges in Bhilai | Durg | Bhilai | Raipur | Chhattisgarh |Indira Gandhi Government Arts Science And Commerce College Vaishali Nagar, Bhilai , Durg (C.G.)" />
    <meta name="description" content="Government Indira Gandhi Government Arts Science And Commerce College Vaishali Nagar, Bhilai, Durg, Chhattisgarh, India is a leading higher education institution in Chhattisgarh. It is affiliated to Hemchand Yadav University, Durg." />
    <meta name="author" content="Powerd By Ravi Solutions" />
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <meta property="og:locale" content="india" />
    <meta property="og:type" content="https://ecampus.iggcv.com/StudentLogin.aspx" />
    <meta property="og:title" content="Online Admission Govt Science College, Durg (C.G.)" />
    <meta property="og:description" content="Government Indira Gandhi Government Arts Science And Commerce College Vaishali Nagar, Bhilai, Durg, Chhattisgarh, India is a leading higher education institution in Chhattisgarh. It is affiliated to Hemchand Yadav University, Durg." />
    <meta property="og:url" content="https://ecampus.iggcv.com/StudentLogin.aspx" />
    <meta property="og:site_name" content="Online Admission Science Colleges in Durg |  Best Colleges in Durg | Bhilai | Raipur | Chhattisgarh | Govt Science College, Durg (C.G.)" />
    <meta property="og:image" content="favicon.png" />


    <!-- FAVICONS ICON -->
    <link rel="shortcut icon" type="image/png" href="images/favicon.png" />
    <link href="css/style.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style type="text/css">
        td {
            padding: 2px;
            font-size: 14px;
            font-family: calibri;
            font-weight: bold;
            color: black;
            text-transform: capitalize;
            border-width: 1px;
            border-color: #000000;
        }

        .blinking {
            font-size: 16px;
            animation: blinkingText 0.8s infinite;
        }

        @keyframes blinkingText {
            0% {
                color: #f00;
            }

            25% {
                color: #f00;
            }

            49% {
                color: transparent;
            }

            50% {
                color: #f00;
            }

            99% {
                color: transparent;
            }

            75% {
                color: #f00;
            }

            100% {
                color: #f00;
            }
        }
    </style>



</head>
<body class="vh-100">
    <div id="dv_feespaid" runat="server" class="container py-3">

        <div class="card shadow-lg border-0">

            <!-- Header -->
            <div class="card-header bg-primary text-white text-center py-3">
                <h4 class="mb-1">Indira Gandhi Government College Vaishali Nagar, Bhilai</h4>
                <p class="mb-0">Payment Receipt for Online Admission Payment</p>
            </div>

          
            <div class="card-body">

                <!-- Success -->
                <div class="text-center mb-4">
                    <span class="badge bg-success p-2">Payment Successful
                    </span>
                </div>

                <!-- Registration -->
                <div class="row mb-3">
                    <div class="col-12 col-md-4 mb-2 mb-md-0">
                        <strong>Registration No :</strong>
                        <asp:Label runat="server" ID="lbl_id"></asp:Label>
                    </div>

                    <div class="col-12 col-md-4 text-md-end">
                        <strong>Admission No :</strong>
                        <asp:Label runat="server" ID="lblAdmissionNumber"></asp:Label>
                    </div>

                    <div class="col-12 col-md-4 text-md-end">
                        <strong>Student Type :</strong>
                         <span> Private</span>
                    </div>
                      
                </div>

                <hr />

                <!-- Details Table -->
                <div class="table-responsive">
                    <table class="table table-bordered table-striped">
                        <tbody>

                            <tr>
                                <th>Student Name</th>
                                <td>
                                    <asp:Label runat="server" ID="studentName1"></asp:Label>
                                </td>

                                <th>Father Name</th>
                                <td>
                                    <asp:Label runat="server" ID="fathername1"></asp:Label>
                                </td>
                            </tr>

                            <tr>
                                <th>Gender</th>
                                <td>
                                    <asp:Label ID="lblgender1" runat="server"></asp:Label>
                                </td>

                                <th>Category</th>
                                <td>
                                    <asp:Label ID="lblCategory1" runat="server"></asp:Label>
                                </td>
                            </tr>

                            <tr>
                                <th>Course Name</th>
                                <td>
                                    <asp:Label runat="server" ID="coursename1"></asp:Label>
                                </td>

                                <th>Mobile No</th>
                                <td>
                                    <asp:Label runat="server" ID="lbl_mobile1"></asp:Label>
                                </td>
                            </tr>

                            <tr>
                                <th>Transaction Date</th>
                                <td>
                                    <asp:Label runat="server" ID="lbltranscationdate"></asp:Label>
                                </td>

                                <th>Order ID</th>
                                <td style="word-break: break-all;">
                                    <asp:Label runat="server" ID="lbltransactionid"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <th>Transaction ID</th>
                                <td>
                                    <asp:Label runat="server" ID="lbl_TxsnId"></asp:Label>
                                </td>
                                <th>Tracking Id</th>
                                <td>
                                    <asp:Label runat="server" ID="lbl_trackingId"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <th>Combination</th>
                                <td style="word-break: break-all;" colspan="3">
                                    <asp:Label runat="server" ID="lblCombination1"></asp:Label>
                                    (<asp:Label runat="server" ID="lblCombinationSubject1"></asp:Label>)
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>

                <!-- Amount -->
                <div class="alert alert-success text-center mt-4">
                    <h4 class="mb-0">Amount Paid :
                    ₹
                        <asp:Label runat="server" ID="lblpaidamt"></asp:Label>
                    </h4>
                </div>


                <!-- Message -->
                <div class="alert alert-info mt-4 text-center">
                    <strong>Your payment has been successfully received.</strong>
                    <br />
                    Please keep this receipt for future reference.
                </div>

            </div>
        </div>


        <!-- Buttons -->
        <div class="text-end mt-4">

            <div runat="server" id="dv_print_reciept" style="display: inline-block;">
                <button type="button" class="btn btn-success" onclick="printDivContent('dv_feespaid')">Print Receipt </button>
            </div>

            <a href="index.aspx" class="btn btn-primary">Go Back To Login
            </a>

        </div>
    </div>


    <div>
         <!-- Failed Transaction -->
       <div class="row p-3" runat="server" id="dv_failed" visible="false">
    <div class="col-12">

        <div class="card border-danger shadow">

            <div class="card-header bg-danger text-white text-center">
                <h4 class="mb-0">Payment Failed</h4>
            </div>

            <div class="card-body">

                <div class="alert alert-danger text-center">
                    Your transaction could not be completed.
                </div>

                <table class="table table-bordered table-striped">
                    <tr>
                        <th>Student Name</th>
                        <td><asp:Label ID="studentName2" runat="server" /></td>
                    </tr>

                    <tr>
                        <th>Registration No</th>
                        <td><asp:Label ID="lblFailedRegNo" runat="server" /></td>
                    </tr>

                    <tr>
                        <th>Course Name</th>
                        <td><asp:Label ID="lblFailedCourse" runat="server" /></td>
                    </tr>

                    <tr>
                        <th>Mobile No</th>
                        <td><asp:Label ID="lblFailedMobile" runat="server" /></td>
                    </tr>

                    <tr>
                        <th>Order ID</th>
                        <td><asp:Label ID="lblOrderId" runat="server" /></td>
                    </tr>

                    <tr>
                        <th>Tracking ID</th>
                        <td><asp:Label ID="lblFailedTrackingId" runat="server" /></td>
                    </tr>

                    <tr>
                        <th>Status</th>
                        <td>
                            <span class="badge bg-danger">
                                <asp:Label ID="lblOrderStatus" runat="server" />
                            </span>
                        </td>
                    </tr>

                    <tr>
                        <th>Amount</th>
                        <td>
                            ₹ <asp:Label ID="lblFailedAmount" runat="server" />
                        </td>
                    </tr>

                </table>

                <div class="alert alert-warning text-center mt-3">
                    Please login again and retry the payment.
                </div>

            </div>

        </div>

    </div>
</div>
        <div class="text-end mt-4" runat="server" id="dv_failed_print" visible="false">

    <button type="button"
        class="btn btn-danger"
        onclick="printDivContent('<%= dv_failed.ClientID %>')">
        Print Failed Receipt
    </button>

</div>
    </div>
     

     
    <script type="text/javascript" src="vendor/global/global.min.js"></script>
    <script type="text/javascript" src="js/dlabnav-init.js"></script>
    <script type="text/javascript" src="js/custom.min.js"></script>
    <script type="text/javascript">
        //function printDivContent(divId) {
        //    var divContent = document.getElementById(divId).innerHTML;
        //    var myWindow = window.open('', '', 'height=700,width=900');

        //    myWindow.document.write('<html><head>');

        //    myWindow.document.write('<style>');
        //    myWindow.document.write('body { font-family: Arial; color: #000; }');
        //    myWindow.document.write('table { border-collapse: collapse; width: 100%; }');
        //    myWindow.document.write('td, th { border: 1px solid black; padding: 8px; }');
        //    myWindow.document.write('h4, h6 { margin: 10px 0; }');
        //    myWindow.document.write('</style>');

        //    myWindow.document.write('</head><body>');
        //    myWindow.document.write(divContent);
        //    myWindow.document.write('</body></html>');

        //    myWindow.document.close();
        //    myWindow.focus();
        //    myWindow.print();
        //    myWindow.close();
        //}
        function printDivContent(divId) {
            var divContent = document.getElementById(divId).innerHTML;
            var myWindow = window.open('', '', 'height=700,width=900');

            myWindow.document.write('<html><head><title>Receipt</title>');

            // Bootstrap CSS
            myWindow.document.write('<link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css">');

            // Your CSS
            myWindow.document.write('<link rel="stylesheet" href="css/style.css">');

            myWindow.document.write(`
        <style>
            body{
                padding:20px;
                background:#fff;
            }

            .card{
                border:1px solid #dee2e6 !important;
            }

            .card-header{
                background:#0d6efd !important;
                color:#fff !important;
                -webkit-print-color-adjust: exact;
                print-color-adjust: exact;
            }

            .badge.bg-success,
            .alert-success,
            .alert-info{
                -webkit-print-color-adjust: exact;
                print-color-adjust: exact;
            }

            @media print{
                body{
                    margin:0;
                }

                .btn{
                    display:none !important;
                }
            }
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
</body>
</html>
