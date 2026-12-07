<%@ Page Language="C#" AutoEventWireup="true" Inherits="OtherFeesResponseHandler" CodeFile="OtherFeesResponseHandler.aspx.cs" %>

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
    <form id="form1" runat="server">
        <div class="authincation h-100" style="background-image: url(images/student-bg.jpg); background-repeat: no-repeat; background-size: cover;">
            <div class="container h-100">
                <div class="row h-100 align-items-center">
                    <div class="row">
                        <div class="col-md-3">&nbsp;</div>
                        <div class="col-md-6">
                            <div class="text-center">
                                <a href="admissionindex.aspx">
                                    <img src="images/logo-blue.png" alt="logo" class="img-fluid" /></a>
                            </div>
                        </div>
                        <div class="col-md-3">&nbsp;</div>

                    </div>
                    <br />
                    <div class="row">
                        <div class="col-md-12 text-center">
                            <h5>Other Fees Type Reciept</h5>

                        </div>
                    </div>
                    <hr />
                    <br />
                    <div class="row" runat="server" id="dv_failed">
                        <div class="col-md-12">
                            <h4>Hi,
                                <asp:Label runat="server" ID="studentName2"></asp:Label><br />
                                Your Transaction is
                                <asp:Label runat="server" ID="lblOrderStatus"></asp:Label><br />
                                Your Order Id is
                                <asp:Label runat="server" ID="lblOrderId"></asp:Label><br />
                                Please log in again and retry the payment.
                            </h4>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <div id="dv_feespaid" runat="server" clientidmode="Static">
                                <table width="100%" border="1" cellpadding="0" cellspacing="0" bordercolor="#000000">
                                    <tr>
                                        <td width="100%" colspan="4" align="center">
                                            <h4>Indira Gandhi Government College Vaishali Nagar, Bhilai</h4>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="100%" colspan="4" align="center">
                                            <h6 style="color: #000000;">Payment Reciept For</h6>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="100%" colspan="4" align="center">
                                            <h6 style="color: #000000;">
                                                <asp:Label runat="server" ID="lblFeesType"></asp:Label></h6>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="25%">Registration No:
                                            <br />
                                            <asp:Label runat="server" ID="lbl_id"></asp:Label>
                                        </td>
                                        <td width="25%">Name: 
                                            <br />
                                            <asp:Label runat="server" ID="studentName1"></asp:Label>
                                        </td>
                                        <td width="25%">Father Name: 
                                            <br />
                                            <asp:Label runat="server" ID="fathername1"></asp:Label>
                                        </td>
                                        <td width="25%">Gender:<br />
                                            <asp:Label ID="lblgender1" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="25%">Category:<br />
                                            <asp:Label ID="lblCategory1" runat="server"></asp:Label>
                                        </td>
                                        <td width="25%">Course Name:
                                            <br />
                                            <asp:Label runat="server" ID="coursename1"></asp:Label>
                                        </td>
                                        <td width="25%">Mobile No.:<br />
                                            <asp:Label runat="server" ID="lbl_mobile1"></asp:Label>
                                        </td> 
                                    </tr>
                                    <tr> 
                                        <td width="25%">Amount Paid:<br />
                                            Rs.
                                            <asp:Label runat="server" ID="lblpaidamt"></asp:Label>/-
                                        </td>
                                        <td width="25%">Transaction Date: <br />
                                            <asp:Label runat="server" ID="lbltranscationdate"></asp:Label>
                                        </td>
                                        <td width="25%">Order ID:<br />
                                            <asp:Label runat="server" ID="lbltransactionid"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="100%" colspan="4" align="center">
                                            <h6 style="color: #000000;">Your payment has been successfully completed. Please take a printout of your receipt for future reference.<br />
                                                You can download or print your receipt by logging in to the student portal and visiting the Payment History section.
                                            </h6>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            &nbsp;
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-6">
                            &nbsp;
                        </div>
                        <div class="col-sm-3">
                            &nbsp;
                        </div>
                        <div class="col-sm-3">
                            <a href="StudentDashboard.aspx" class="btn btn-primary">Go back to Dashboard</a>
                        </div>
                    </div>

                </div>
            </div>
        </div>
    </form>

    <script type="text/javascript" src="vendor/global/global.min.js"></script>
    <script type="text/javascript" src="js/dlabnav-init.js"></script>
    <script type="text/javascript" src="js/custom.min.js"></script>

</body>
</html>
