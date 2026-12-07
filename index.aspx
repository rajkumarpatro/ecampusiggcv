<%@ Page Title="Student Registration" Language="C#" MasterPageFile="Registration.master" AutoEventWireup="true" CodeFile="index.aspx.cs" Inherits="index" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server"> 
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="row row-cards">
        <div class="col-md-7 col-lg-7 col-sm-12">
            <div class="card">
                <div class="card-body">
                    <h2 class="card-title"><span class="me-2">📑</span> Instructions</h2>
                    <div class="overflow-auto p-2 mb-3 bg-light rounded border border-light-subtle flex-grow-1" style="max-height: 450px;">
                        <small class="fw-bold text-danger d-block mb-3">फॉर्म भरने से पूर्व दिशा निर्देश अवश्य पढ़ें: </small>

                        <div class="text-secondary small lh-lg">
                            <p class="mb-1"><strong>1.</strong> महाविद्यालय में सत्र 2025 -26 में एनईपी 2020 के तहत ( बी. ए., बी. काम. एवं बी. एस. सी. ) तृतीय सेमेस्टर/भाग 3 एवं ऍम ए / ऍम एस सी / ऍम कॉम तृतीय सेमेस्टर के विद्यार्थी ही ऑनलाइन पद्धति से अपना आवेदन प्रस्तुत करे |</p>
                            <p class="mb-1"><strong>2.</strong> विश्वविद्यालय परीक्षा परिणाम घोषित होने के 10 दिवस के भीतर प्रवेश लेना आवशयक है|</p>
                            <p class="mb-1"><strong>3.</strong> किस कक्षा में प्रवेश लेना है एवं कौन सा विषय लेना है, फॉर्म भरने से पहले सुनिश्चित कर लें|</p>
                            <p class="mb-1"><strong>4.</strong> प्रवेश के लिए सर्वप्रथम <strong>"Student Registration"</strong> बटन पर क्लिक करें एवं रजिस्ट्रेशन प्रक्रिया पूरी करें|</p>
                            <p class="mb-1"><strong>5.</strong> रजिस्ट्रेशन के पश्चात अपने मोबाइल नं. एवं पासवर्ड की सहायता से लॉग इन करें|</p>
                            <p class="mb-1"><strong>6.</strong> लॉग इन करने के पश्चात् <strong>"Application Form"</strong> बटन पर क्लिक करें |</p>
                            <p class="mb-1"><strong>7.</strong> समस्त जानकारी ध्यान पूर्वक भरें, लाल तारांकित (<span class="text-danger">*</span>) प्रविष्टियाँ भरना अनिवार्य है।</p>
                            <p class="mb-1"><strong>8.</strong> फॉर्म भरने के पश्चात् <strong>"Submit"</strong> बटन पर क्लिक करें, "Submit" बटन पर क्लिक करने से पहले सभी जानकारी सही है यह सुनिश्चित कर लें|</p>
                            <p class="mb-1"><strong>9.</strong> पहले पासपोर्ट साइज़ फोटो अपलोड करें फिर हस्ताक्षर अपलोड करें| फोटो तथा हस्ताक्षर का साइज़ 100 KB अथवा उससे कम होंना अनिवार्य है|</p>
                            <p class="mb-1"><strong>10.</strong> फोटो और हस्ताक्षर अपलोड करने के पश्चात् <strong>"Print Application"</strong> बटन आएगा जिस पर क्लिक करना है|</p>
                            <p class="mb-1"><strong>11.</strong> ऑनलाइन आवेदन की हार्ड कॉपी के साथ निम्नांकित दस्तावेज की स्वप्रमाणित फोटोकॉपी संलग्न करे |</p>
                        </div>

                        <ul class="list-group list-group-flush rounded border border-light-subtle small text-secondary mt-2">
                            <li class="list-group-item bg-transparent py-2">✓ 10 वी कक्षा की सूची</li>
                            <li class="list-group-item bg-transparent py-2">✓ 12 वी कक्षा की सूची</li>
                            <li class="list-group-item bg-transparent py-2">✓ पिछली उत्तीर्ण परीक्षाओं की अंक सूची</li>
                            <li class="list-group-item bg-transparent py-2">✓ निवासी प्रमाण पत्र</li>
                            <li class="list-group-item bg-transparent py-2">✓ जाति प्रमाण पत्र</li>
                            <li class="list-group-item bg-transparent py-2">✓ बैंक पासबुक की फोटोकॉपी</li>
                            <li class="list-group-item bg-transparent py-2">✓ आधारकार्ड की फोटोकॉपी</li>
                            <li class="list-group-item bg-transparent py-2">✓ रैगिंग सम्बन्धी प्रमाण पत्र</li>
                        </ul>
                    </div>
                    <div class="alert alert-danger" role="alert">
                        <div class="alert-icon">
                            <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" focusable="false" class="icon alert-icon">
                                <path d="M12 9v4" />
                                <path d="M10.363 3.591l-8.106 13.534a1.914 1.914 0 0 0 1.636 2.871h16.214a1.914 1.914 0 0 0 1.636 -2.87l-8.106 -13.536a1.914 1.914 0 0 0 -3.274 0" />
                                <path d="M12 16h.01" />
                            </svg>
                        </div>
                        टीप : आवेदन फॉर्म भरने के पश्चात् प्रिंटआउट अवश्य लें और महाविद्यालय में जमा करें ।
                    </div>

                </div>
            </div>
        </div>
        <div class="col-md-5 col-lg-5 col-sm-12">
            <div class="card">
                <div class="card-body">
                    <h2 class="card-title"><span class="me-2">🎓</span> Online Admission Login</h2>
                    <div class="small text-secondary mb-4">
                        <p class="lh-base mb-3">
                            आवेदन में किसी भी प्रकार की त्रुटी को सुधारने के लिये आवेदक अपना रजिस्ट्रेशन नं. तथा पासवर्ड की सहायता से लॉग इन करके आवेदन में सुधार कर सकते है, अथवा प्रिंट आउट ले सकते है|
                        </p>
                        <p class="lh-base mb-0">
                            पासवर्ड भूल जाने की स्तिथि में <strong>Forgot Password</strong> क्लिक करें तथा अपना पंजीकृत मोबाइल नं. प्रविष्ट करें, उसके बाद Forgot Password बटन पर क्लिक करने पर रजिस्ट्रेशन नं. एवं पासवर्ड आपको प्राप्त होगा|
                        </p>
                    </div>
                    <!-- Regular Student Buttons -->
                    <div class="row g-3 mb-4">

                        <!-- REGULAR STUDENT SECTION (Primary Blue Theme) -->
                        <div class="col-12 border border-primary border-opacity-25 rounded-4 p-3 bg-light shadow-sm mb-2">
                            <div class="d-flex align-items-center mb-2">
                                <span class="badge bg-primary text-white me-2 px-2 py-1 fs-6">Regular</span>
                                <small class="text-muted fw-semibold">नियमित छात्र/छात्राएं (Regular Students)</small>
                            </div>
                            <div class="row g-2">
                                <div class="col-sm-6">
                                    <asp:LinkButton ID="btnRegLogin" runat="server" OnClick="RedirectStudent" CommandName="Login" CommandArgument="regular"
                                        CssClass="btn btn-sm btn-primary">
🔐 Regular Student Login
                                    </asp:LinkButton>
                                </div>
                                <div class="col-sm-6">
                                    <asp:LinkButton ID="btnRegRegister" runat="server" OnClick="RedirectStudent" CommandName="Register" CommandArgument="regular"
                                        CssClass="btn btn-sm btn-outline btn-primary">
📝 Regular Registration
                                    </asp:LinkButton>
                                </div>
                            </div>
                        </div>

                        <!-- PRIVATE STUDENT SECTION (Dark / Custom Distinct Theme) -->
                        <div class="col-12 border border-dark border-opacity-25 rounded-4 p-3 bg-light shadow-sm">
                            <div class="d-flex align-items-center mb-2">
                                <span class="badge bg-dark text-white me-2 px-2 py-1 fs-6">Private</span>
                                <small class="text-muted fw-semibold">स्वाध्यायी/प्राइवेट छात्र/छात्राएं (Private Students)</small>
                            </div>
                            <div class="row g-2">
                                <div class="col-sm-6">
                                    <asp:LinkButton ID="btnPvtLogin" runat="server" OnClick="RedirectStudent" CommandName="Login" CommandArgument="private"
                                        CssClass="btn btn-sm btn-secondary">
🔐 Private Student Login
                                    </asp:LinkButton>
                                </div>
                                <div class="col-sm-6">
                                    <asp:LinkButton ID="btnPvtRegister" runat="server" OnClick="RedirectStudent" CommandName="Register" CommandArgument="private"
                                        CssClass="btn btn-sm btn-outline btn-secondary">
📝 Private Registration
                                    </asp:LinkButton>
                                </div>
                            </div>
                        </div>

                    </div>

                    <!-- Help Desk Section -->
                    <div class="mt-auto pt-3 border-top border-light-subtle">
                        <h5 class="fw-bold text-dark mb-2 small text-uppercase tracking-wider">Help Desk</h5>
                        <p class="mb-1 small text-secondary">
                            <b>Email:</b> <a href="mailto:admission@igpgcollegebhilai.ac.in" class="text-decoration-none text-primary">admission@igpgcollegebhilai.ac.in</a>
                        </p>
                        <p class="mb-0 small text-secondary">
                            <b>Mobile:</b> <a href="tel:+917646925601" class="text-decoration-none text-primary">+91 76469 25601</a>
                        </p>
                    </div>

                    <!-- Footer Meta -->
                    <div class="mt-3 pt-2 d-flex justify-content-between align-items-center border-top border-light-subtle text-muted text-opacity-50" style="font-size: 0.72rem;">
                        <span>return from GetAdmissionTransactionDetails</span>
                        <a href="adminlogin.aspx" class="text-decoration-none text-muted opacity-50">🔐</a>
                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
