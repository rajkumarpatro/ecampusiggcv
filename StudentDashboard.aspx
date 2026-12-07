<%@ Page Title="" Language="C#" MasterPageFile="~/Student.master" AutoEventWireup="true" CodeFile="StudentDashboard.aspx.cs" Inherits="StudentDashboard" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="upAdmission" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <asp:Label runat="server" ID="lblRegistrationType" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lbl_id" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblPhotopath" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblAdmissionNumber" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblFeesDueDate" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblExamCourseId" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblstudentType" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblAbcId" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblCombination" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblExamCourse" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblStudentName" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblFatherName" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblStatus" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="txtRollNumber" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblMotherName" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblGender" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblDOB" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblCategory" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblReligion" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblEmail" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblMobileNumber" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblAddress" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblPin" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblDistrict" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblAadharNumber" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblmedium" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblSemester" Visible="false"></asp:Label>

            <!-- BEGIN PAGE HEAD -->
            <div class="page-header d-print-none">
                <div class="container-xl">
                    <div class="row g-2 align-items-center">
                        <div class="col">
                            <h1 class="page-title">Dashboard</h1>
                            <div class="text-secondary mt-1">Welcome back — here's your overview.</div>
                            <div class="text-secondary mt-1">
                                <h6 runat="server" class="text-danger" id="balanceNote">आपका प्रवेश शुल्क एक से अधिक कक्षाओं में बकाया है। कृपया एडमिशन विभाग से संपर्क करें।</h6>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- BEGIN PAGE BODY -->
            <div class="page-body">
                <div class="container-xl">
                    <div class="row">
                        <div class="col-12">
                            <div class="row row-cards">
                                <div id="div_Approved" runat="server" visible="false" class="col-sm-12 col-lg-12">
                                    <div class="alert alert-success alert-dismissible" role="alert">
                                        <div class="alert-icon">
                                            <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" focusable="false" class="icon alert-icon">
                                                <path d="M5 12l5 5l10 -10" />
                                            </svg>
                                        </div>
                                        <div>
                                            <h3 class="alert-heading">Congratulations!</h3>
                                            <div class="alert-description">Your admission has been successfully approved.</div>
                                        </div>
                                        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="close"></button>
                                    </div>
                                </div>
                                <div id="div_Pending" runat="server" visible="false" class="col-sm-12 col-lg-12">
                                    <div class="alert alert-warning alert-dismissible" role="alert">
                                        <div class="alert-icon">
                                            <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" focusable="false" class="icon alert-icon">
                                                <path d="M12 9v4" />
                                                <path d="M10.363 3.591l-8.106 13.534a1.914 1.914 0 0 0 1.636 2.871h16.214a1.914 1.914 0 0 0 1.636 -2.87l-8.106 -13.536a1.914 1.914 0 0 0 -3.274 0" />
                                                <path d="M12 16h.01" />
                                            </svg>
                                        </div>
                                        <div>
                                            <h3 class="alert-heading">IMPORTANT NOTICE!</h3>
                                            <div class="alert-description">Your admission approval is under process. Please complete the fee payment to proceed.</div>
                                        </div>
                                        <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="close"></button>
                                    </div>
                                </div>
                            </div>

                            <div class="row row-cards" id="divDocumentMessage" runat="server" visible="false">
                                <div class="alert alert-warning alert-dismissible" role="alert">
                                    <div class="alert-icon">
                                        <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" focusable="false" class="icon alert-icon">
                                            <path d="M12 9v4" />
                                            <path d="M10.363 3.591l-8.106 13.534a1.914 1.914 0 0 0 1.636 2.871h16.214a1.914 1.914 0 0 0 1.636 -2.87l-8.106 -13.536a1.914 1.914 0 0 0 -3.274 0" />
                                            <path d="M12 16h.01" />
                                        </svg>
                                    </div>
                                    <div>
                                        <h3 class="alert-heading">महत्वपूर्ण सूचना</h3>
                                        <div class="alert-description">
                                            <p class="text-dark mb-3" style="font-size: 15px; line-height: 1.7;">
                                                आपके दस्तावेज़ अभी तक सत्यापित (Verify) नहीं हुए हैं। कृपया अपनी 
                                        <strong>व्यक्तिगत जानकारी, शैक्षणिक विवरण और आवश्यक दस्तावेज़</strong>
                                                जल्द से जल्द पूर्ण करें, ताकि आपके प्रवेश की प्रक्रिया सफलतापूर्वक पूरी हो सके। 
                                        सत्यापन प्रक्रिया पूर्ण होने के बाद ही आप आगामी प्रवेश और परीक्षा संबंधी सभी सुविधाओं का लाभ उठा सकेंगे।  
                                            </p>
                                        </div>
                                        <div class="alert-description">
                                            <p class="text-dark mb-3" style="font-size: 15px; line-height: 1.7;">
                                                Your documents have not been verified yet. Please complete 
                                        <strong>your personal information, academic details, and required documents </strong>
                                                at the earliest so that your admission can be successfully verified. 
                                        You will be able to access further admission and examination-related facilities only after the document verification is complete. 
                                            </p>
                                        </div>
                                        <div class="alert-description d-flex justify-content-end">
                                            <a href="PersonalDetails.aspx" class="btn btn-sm btn-info">
                                                <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" focusable="false" class="icon">
                                                    <path d="M9 5h-2a2 2 0 0 0 -2 2v12a2 2 0 0 0 2 2h10a2 2 0 0 0 2 -2v-12a2 2 0 0 0 -2 -2h-2" />
                                                    <path d="M9 5a2 2 0 0 1 2 -2h2a2 2 0 0 1 2 2a2 2 0 0 1 -2 2h-2a2 2 0 0 1 -2 -2" />
                                                </svg>
                                                प्रोफ़ाइल पूर्ण करें / Complete Profile </a>
                                        </div>
                                    </div>
                                    <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="close"></button>
                                </div>
                            </div>
                        </div>

                        <div class="col-12" id="dv_balance" runat="server">
                            <div class="alert alert-warning alert-dismissible" role="alert">
                                <div class="alert-icon">
                                    <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" focusable="false" class="icon alert-icon">
                                        <path d="M12 9v4" />
                                        <path d="M10.363 3.591l-8.106 13.534a1.914 1.914 0 0 0 1.636 2.871h16.214a1.914 1.914 0 0 0 1.636 -2.87l-8.106 -13.536a1.914 1.914 0 0 0 -3.274 0" />
                                        <path d="M12 16h.01" />
                                    </svg>
                                </div>
                                <div>
                                    <h3 class="alert-heading">Admission Fees Balance</h3>
                                    <div class="alert-description">This is a custom alert box with a description.</div>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <h4>आपका एडमिशन फीस का <b>₹<asp:Label ID="lblOtherFeesAmtHindi" runat="server"></asp:Label></b> बैलेंस बचा हुआ है। आप इसका भुगतान करके रसीद प्राप्त कर कॉलेज में जमा कर सकते हैं।
            <br />
                                                Your admission fee balance of <b>₹<asp:Label ID="lblOtherFeesAmt" runat="server"></asp:Label></b> is pending. You can make the payment, collect the receipt, and submit it to the college.</h4>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <asp:Button ID="btn_payfees" runat="server" Text="Click to Pay Fees" OnClick="btn_payfees_Click" CssClass="btn btn-danger" />
                                        </div>
                                    </div>
                                </div>
                                <%--<button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="close"></button>--%>
                            </div>
                        </div>

                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

