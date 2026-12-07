<%@ Page Title="" Language="C#" MasterPageFile="~/Student.master" AutoEventWireup="true" CodeFile="OtherFeesReceipt.aspx.cs" Inherits="OtherFeesReceipt" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <style>
        .receipt-area {
            background: #f3f5f9;
            padding: 25px;
            border-radius: 8px;
        }

        .receipt-copy {
            background: #fff;
            border: 1px solid #d9dee8;
            padding: 12px;
            margin-bottom: 25px;
            border-radius: 6px;
        }

        .copy-label {
            text-align: right;
            font-size: 11px;
            font-weight: 700;
            color: #7c2638;
            text-transform: uppercase;
            letter-spacing: 1px;
            margin-bottom: 8px;
        }

        .receipt-wrapper {
            border: 1px solid #243b64;
            font-family: Arial, Helvetica, sans-serif;
            color: #202938;
            background: #fff;
            padding: 15px;
        }

        .receipt-college {
            text-align: center;
            border-bottom: 3px solid #7c2638;
            padding-bottom: 10px;
            margin-bottom: 12px;
        }

        .receipt-college-name {
            font-size: 20px;
            font-weight: bold;
            color: #243b64;
            text-transform: uppercase;
        }

        .receipt-college-location {
            font-size: 13px;
            color: #555;
            margin-top: 3px;
        }

        .receipt-title {
            display: inline-block;
            margin-top: 10px;
            background: #7c2638;
            color: #fff;
            padding: 5px 25px;
            font-size: 14px;
            font-weight: bold;
            letter-spacing: 1px;
        }

        .receipt-fee-type {
            background: #f5f6fa;
            border-left: 4px solid #7c2638;
            padding: 8px 10px;
            font-size: 13px;
            margin-bottom: 12px;
        }

        .receipt-note {
            font-size: 12px;
            color: #555;
            margin-top: 3px;
        }

        .receipt-table {
            width: 100%;
            border-collapse: collapse;
            margin-bottom: 12px;
            table-layout: fixed;
        }

        .receipt-table td {
            border: 1px solid #cbd2dc;
            padding: 8px;
            font-size: 12px;
            line-height: 17px;
            overflow-wrap: anywhere;
            vertical-align: top;
        }

        .receipt-label {
            width: 19%;
            background: #f2f4f8;
            color: #34445d;
            font-weight: bold;
        }

        .receipt-value {
            width: 31%;
            color: #111827;
            font-weight: 600;
        }

        .receipt-amount-section {
            text-align: center;
            background: #f8f1f3;
            border: 1px dashed #7c2638;
            padding: 10px;
            margin-bottom: 12px;
        }

        .receipt-amount-label {
            font-size: 11px;
            font-weight: bold;
            color: #7c2638;
            letter-spacing: 1px;
        }

        .receipt-amount {
            font-size: 24px;
            font-weight: bold;
            color: #243b64;
            margin-top: 3px;
        }

        .receipt-status {
            text-align: center;
            color: #167044;
            font-size: 13px;
            font-weight: bold;
            border: 1px solid #b7dfc9;
            background: #eefaf3;
            padding: 7px;
        }

        .receipt-status-icon {
            font-size: 16px;
            margin-right: 5px;
        }

        .receipt-footer {
            text-align: center;
            font-size: 10px;
            color: #666;
            margin-top: 10px;
        }

        .receipt-signatures {
            display: flex;
            justify-content: space-between;
            margin-top: 30px;
            font-size: 11px;
            font-weight: bold;
        }

        .receipt-signatures div {
            width: 35%;
            text-align: center;
            border-top: 1px solid #555;
            padding-top: 5px;
        }

        @media print {
            .receipt-area {
                background: #fff;
                padding: 0;
            }

            .receipt-copy {
                border: none;
                padding: 0;
                margin-bottom: 15px;
            }
        }
    </style>

    <script>
        function printDivContent(divId) {

            var content = document.getElementById(divId).innerHTML;

            var printWindow = window.open(
                '',
                'ReceiptPrint',
                'height=900,width=1000'
            );

            if (!printWindow) {
                alert('Please allow pop-ups to print the receipt.');
                return;
            }

            printWindow.document.open();

            printWindow.document.write(`
                <!DOCTYPE html>
                <html>
                <head>
                    <title>Payment Receipt</title>

                    <style>
                        @page {
                            size: A4;
                            margin: 10mm;
                        }

                        * {
                            box-sizing: border-box;
                        }

                        body {
                            font-family: Arial, Helvetica, sans-serif;
                            color: #202938;
                            background: #fff;
                            margin: 0;
                            font-size: 12px;
                        }

                        .receipt-copy {
                            margin-bottom: 12mm;
                            page-break-inside: avoid;
                            break-inside: avoid;
                        }

                        .copy-label {
                            text-align: right;
                            font-size: 10px;
                            font-weight: bold;
                            color: #7c2638;
                            text-transform: uppercase;
                            margin-bottom: 5px;
                        }

                        .receipt-wrapper {
                            border: 1px solid #243b64;
                            padding: 12px;
                        }

                        .receipt-college {
                            text-align: center;
                            border-bottom: 3px solid #7c2638;
                            padding-bottom: 8px;
                            margin-bottom: 10px;
                        }

                        .receipt-college-name {
                            font-size: 18px;
                            font-weight: bold;
                            color: #243b64;
                            text-transform: uppercase;
                        }

                        .receipt-college-location {
                            font-size: 12px;
                            color: #555;
                            margin-top: 3px;
                        }

                        .receipt-title {
                            display: inline-block;
                            margin-top: 8px;
                            background: #7c2638;
                            color: #fff;
                            padding: 5px 20px;
                            font-size: 13px;
                            font-weight: bold;
                        }

                        .receipt-fee-type {
                            background: #f5f6fa;
                            border-left: 4px solid #7c2638;
                            padding: 7px 10px;
                            font-size: 12px;
                            margin-bottom: 10px;
                        }

                        .receipt-note {
                            font-size: 11px;
                            color: #555;
                            margin-top: 3px;
                        }

                        .receipt-table {
                            width: 100%;
                            border-collapse: collapse;
                            table-layout: fixed;
                            margin-bottom: 10px;
                        }

                        .receipt-table td {
                            border: 1px solid #999;
                            padding: 6px;
                            font-size: 11px;
                            line-height: 15px;
                            overflow-wrap: anywhere;
                            vertical-align: top;
                        }

                        .receipt-label {
                            width: 19%;
                            background: #f2f4f8;
                            color: #34445d;
                            font-weight: bold;
                        }

                        .receipt-value {
                            width: 31%;
                            color: #111;
                            font-weight: 600;
                        }

                        .receipt-amount-section {
                            text-align: center;
                            background: #f8f1f3;
                            border: 1px dashed #7c2638;
                            padding: 8px;
                            margin-bottom: 10px;
                        }

                        .receipt-amount-label {
                            font-size: 10px;
                            font-weight: bold;
                            color: #7c2638;
                        }

                        .receipt-amount {
                            font-size: 22px;
                            font-weight: bold;
                            color: #243b64;
                            margin-top: 3px;
                        }

                        .receipt-status {
                            text-align: center;
                            color: #167044;
                            font-size: 12px;
                            font-weight: bold;
                            border: 1px solid #b7dfc9;
                            background: #eefaf3;
                            padding: 6px;
                        }

                        .receipt-status-icon {
                            font-size: 14px;
                            margin-right: 5px;
                        }

                        .receipt-footer {
                            text-align: center;
                            font-size: 9px;
                            color: #666;
                            margin-top: 8px;
                        }

                        .receipt-signatures {
                            display: flex;
                            justify-content: space-between;
                            margin-top: 25px;
                            font-size: 10px;
                            font-weight: bold;
                        }

                        .receipt-signatures div {
                            width: 35%;
                            text-align: center;
                            border-top: 1px solid #555;
                            padding-top: 5px;
                        }
                    </style>
                </head>

                <body>
                    ${content}
                </body>
                </html>
            `);

            printWindow.document.close();

            printWindow.onload = function () {
                printWindow.focus();

                setTimeout(function () {
                    printWindow.print();
                }, 300);
            };
        }
    </script>

</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="page-header d-print-none mb-4">
        <div class="container-xl">
            <div class="row align-items-center">
                <div class="col">
                    <h1 class="page-title">Payment Receipt</h1>
                    <div class="text-secondary mt-1">
                        Your payment has been successfully processed.
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="card mb-3 mx-2">
        <div class="card-body">

            <asp:HiddenField ID="hdnFeesDetailId" runat="server" />

            <div id="dv_feespaid" class="receipt-area">

                <!-- Student Copy -->
                <div class="receipt-copy">
                    <div class="copy-label">
                        Student Copy
                    </div>

                    <%= ReceiptHtml %>
                </div>

                <!-- Office Copy -->
                <div class="receipt-copy">
                    <div class="copy-label">
                        Office Copy
                    </div>

                    <%= ReceiptHtml %>
                </div>

            </div>

            <!-- Action Buttons -->
            <div class="row mt-4 d-print-none">
                <div class="col-md-3 col-sm-6 mb-2">
                    <button type="button"
                            class="btn btn-success w-100"
                            onclick="printDivContent('dv_feespaid')">

                        <i class="ti ti-printer me-1"></i>
                        Print Receipt
                    </button>
                </div>

                <div class="col-md-3 col-sm-6 mb-2">
                    <a href="dashboard.aspx"
                       class="btn btn-primary w-100">

                        <i class="ti ti-arrow-left me-1"></i>
                        Go Back
                    </a>
                </div>
            </div>

        </div>
    </div>

</asp:Content>

