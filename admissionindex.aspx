<%@ Page Title="Student Registration" Language="C#" MasterPageFile="~/Normal.master" AutoEventWireup="true" CodeFile="admissionindex.aspx.cs" Inherits="admissionindex" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <style> 
        /* ONLY MAIN GLASS EFFECT */
        .main-glass-box {
            background: rgba(255, 255, 255, 0.12);
            backdrop-filter: blur(14px);
            -webkit-backdrop-filter: blur(14px);
            border: 1px solid rgba(255,255,255,0.15);
            border-radius: 24px;
            box-shadow: 0 8px 32px rgba(0,0,0,0.25); 
        }
        p {
            font-size: 12px;
        }

        li {
            font-size: 12px;
        }
    </style>

  
</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

  <div class="container-fluid py-4">

    <div class=" card shadow-lg border-0 rounded-4 bg-light">

        <!-- HEADER -->
        <div class="card-body p-2 p-md-5">

            <div class="text-center mb-3 justify-content-center">
                <img src="sassets/images/logo-blue.png" alt="logo" style="width:60%;" />  
                <h6> APPLICATION FORM FOR NEP-2020 ADMISSION (3rd Semester) SESSION – 2025-2026 </h6>

            </div>
            <hr />

            <div class="row g-5">
                 
                <div class="col-lg-7">
                    <h4 class="fw-bold text-dark">📑 Instructions </h4>
                    <div class="overflow-auto p-2 mb-1" style="max-height: 500px;">
                        <small class="fw-semibold">फॉम भरने से पूर्व दिशा निर्देश अवश्य पढ़ें: </small>
                        <div class="p-2 ">
                            <p>
                                1. महाविद्यालय में सत्र 2025 -26 में एनईपी 2020 के तहत ( बी. ए., बी. काम. एवं बी. एस. सी. ) तृतीय सेमेस्टर/भाग 3 एवं ऍम ए / ऍम एस सी / ऍम कॉम तृतीय सेमेस्टर के विद्यार्थी ही ऑनलाइन पद्धति से अपना आवेदन प्रस्तुत करे |
                            <br />
                                <br />

                                2. विश्वविद्यालय परीक्षा परिणाम घोषित होने के 10 दिवस के भीतर प्रवेश लेना आवशयक है|
                            <br />
                                <br />

                                3. किस कक्षा में प्रवेश लेना है एवं कौन सा विषय लेना है, फॉर्म भरने से पहले सुनिश्चित कर लें|
                            <br />
                                <br />

                                4. प्रवेश के लिए सर्वप्रथम "Student Registration" बटन पर क्लिक करें एवं रजिस्ट्रेशन प्रक्रिया पूरी करें|
                            <br />
                                <br />

                                5. रजिस्ट्रेशन के पश्चात अपने मोबाइल नं. एवं पासवर्ड की सहायता से लॉग इन करें|
                            <br />
                                <br />

                                6. लॉग इन करने के पश्चात् "Application Form" बटन पर क्लिक करें |
                            <br />
                                <br />

                                7. समस्त जानकारी ध्यान पूर्वक भरें, लाल तारांकित (*) प्रविष्टियाँ भरना अनिवार्य है।
                            <br />
                                <br />

                                8. फॉर्म भरने के पश्चात् "Submit" बटन पर क्लिक करें, "Submit" बटन पर क्लिक करने से पहले सभी जानकारी सही है यह सुनिश्चित कर लें|
                            <br />
                                <br />

                                9. पहले पासपोर्ट साइज़ फोटो अपलोड करें फिर हस्ताक्षर अपलोड करें| फोटो तथा हस्ताक्षर का साइज़ 100 KB अथवा उससे कम होंना अनिवार्य है|
                            <br />
                                <br />

                                10. फोटो और हस्ताक्षर अपलोड करने के पश्चात् "Print Application" बटन आएगा जिस पर क्लिक करना है|
                            <br />
                                <br />

                                11. ऑनलाइन आवेदन की हार्ड कॉपी के साथ निम्नांकित दस्तावेज की स्वप्रमाणित फोटोकॉपी संलग्न करे | 
                            </p>
                            <ul class="ps-4">
                                <li>10 वी कक्षा की सूची</li>
                                <li>12 वी कक्षा की सूची</li>
                                <li>पिछली उत्तीर्ण परीक्षाओं की अंक सूची</li>
                                <li>निवासी प्रमाण पत्र</li>
                                <li>जाति प्रमाण पत्र</li>
                                <li>बैंक पासबुक की फोटोकॉपी</li>
                                <li>आधारकार्ड की फोटोकॉपी</li>
                                <li>रैगिंग सम्बन्धी प्रमाण पत्र</li>
                            </ul>
                        </div>
                    </div>
                    <p class="fw-bold text-danger">
                        टीप : आवेदन फॉर्म भरने के पश्चात् प्रिंटआउट
                            अवश्य लें और महाविद्यालय में जमा करें ।
                    </p>
                </div>


                <!-- RIGHT SIDE -->
                <div class="col-lg-5">
                    <h3 class="fw-bold text-primary mb-4">  🎓 Online Admission Login </h3>
                    <div class="p-3 h-100">
                         

                        <p class="text-secondary lh-lg">
                            आवेदन में किसी भी प्रकार की त्रुटी को सुधारने के लिये
                            आवेदक अपना रजिस्ट्रेशन नं. तथा पासवर्ड की सहायता से
                            लॉग इन करके आवेदन में सुधार कर सकते है,
                            अथवा प्रिंट आउट ले सकते है|
                        </p>

                        <p class="text-secondary lh-lg">
                            पासवर्ड भूल जाने की स्तिथि में
                            Forgot Password क्लिक करें तथा अपना
                            पंजीकृत मोबाइल नं. प्रविष्ट करें,
                            उसके बाद Forgot Password बटन पर क्लिक करने पर
                            रजिस्ट्रेशन नं. एवं पासवर्ड आपको प्राप्त होगा|
                        </p>


                        <!-- BUTTONS -->
                        <div class="d-grid gap-3 mt-4"> 
                            <a id="btnLogin"  href="StudentLogin.aspx" class="btn btn-primary btn-lg rounded-pill"> 🔐 Login to Portal  </a> 
                            <a href="AdmissionRegistration.aspx" class="btn btn-outline-primary btn-lg rounded-pill"> 📝 Student Registration </a>

                        </div>


                        <!-- HELP DESK -->
                        <div class="mt-5">

                            <h5 class="fw-bold text-dark">
                                Help Desk
                            </h5>

                            <p class="mb-1">
                                <b>Email:</b>
                                admission@igpgcollegebhilai.ac.in
                            </p>

                            <p>
                                <b>Mobile:</b>
                                +91 76469 25601
                            </p>

                        </div>


                        <!-- FOOTER -->
                        <div class="mt-4 small text-muted">

                            return from GetAdmissionTransactionDetails

                            <a href="adminlogin.aspx"
                                class="text-decoration-none">

                                🔐

                            </a>

                        </div>

                    </div>

                </div>

            </div>

        </div>

    </div>

</div>

</asp:Content>
