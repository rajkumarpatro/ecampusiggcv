<%@ Page Title="" Language="C#" MasterPageFile="~/Student.master" AutoEventWireup="true" CodeFile="PayOtherFees.aspx.cs" Inherits="PayOtherFees" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
  
            <asp:Label runat="server" ID="lblRegistrationType" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lbl_id" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblAdmissionNumber" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblOtherFeesDetailId" Visible="false"></asp:Label>
            <asp:Label runat="server" ID="lblCourseId" Visible="false"></asp:Label>

            <div class="page-header d-print-none mb-4">
                <div class="container-xl">
                    <div class="row g-2 align-items-center">
                        <div class="col">
                            <h1 class="page-title">Pay Fees</h1>
                            <div class="text-secondary mt-1"></div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-header">
                    <div>
                        <h2 class="card-title">Student Details</h2>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row">
                        <div class="col-md-6">
                            <div class="basic-form">
                                <div class="row mb-2">
                                    <div class="col-md-4">Name</div>
                                    <div class="col-md-8">
                                        <asp:Label runat="server" ID="lblStudentName"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-md-4">Gender</div>
                                    <div class="col-md-8">
                                        <asp:Label runat="server" ID="lblGender"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-md-4">DOB</div>
                                    <div class="col-md-8">
                                        <asp:Label runat="server" ID="lblDOB"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-md-4">Father Name</div>
                                    <div class="col-md-8">
                                        <asp:Label runat="server" ID="lblFatherName"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-md-4">Mother Name</div>
                                    <div class="col-md-8">
                                        <asp:Label runat="server" ID="lblMotherName"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-md-4">Course</div>
                                    <div class="col-md-8">
                                        <asp:Label runat="server" ID="lblExamCourse"></asp:Label>

                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-md-4">Semester</div>
                                    <div class="col-md-8">
                                        <asp:Label runat="server" ID="lblSemester"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-md-4">ABC Id</div>
                                    <div class="col-md-8">
                                        <asp:Label runat="server" ID="lblAbcId"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-md-4">Mobile No.</div>
                                    <div class="col-md-8">
                                        <asp:Label runat="server" ID="lblMobileNumber"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-md-4">Category</div>
                                    <div class="col-md-8">
                                        <asp:Label runat="server" ID="lblCategory"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-md-4">Aadhar Number</div>
                                    <div class="col-md-8">
                                        <asp:Label runat="server" ID="lblAadharNumber"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-md-4">Address</div>
                                    <div class="col-md-8">
                                        <asp:Label runat="server" ID="lblAddress"></asp:Label>
                                        DISTRICT :<asp:Label ID="lblDistrict" runat="server"></asp:Label>
                                        PIN :<asp:Label ID="lblPin" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-md-4">Email Id</div>
                                    <div class="col-md-8">
                                        <asp:Label runat="server" ID="lblEmail"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-md-4">Fees Type</div>
                                    <div class="col-md-8">
                                        <asp:Label runat="server" ID="lblFeesTypeId" Visible="false"></asp:Label>
                                        <asp:Label runat="server" ID="lblFeesType"></asp:Label>
                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-md-4">Fees Amount</div>
                                    <div class="col-md-8">
                                        <h6 class="text-danger">Rs.
                    <asp:Label runat="server" ID="lblAmt"></asp:Label>/-</h6>
                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-md-12">
                                        <div id="DZ_W_TimeLine11" class="widget-timeline dlab-scroll style-1 my-4 px-4">
                                            <ul class="timeline">
                                                <li>
                                                    <div class="timeline-badge danger">
                                                    </div>
                                                    <div class="timeline-panel text-muted">
                                                        <div class="text-danger">
                                                            Before clicking on the Submit button, please check all the details carefully. If you find any information that does not match your records, please contact the Admission Department for correction.<br />
                                                            Please keep in mind that once you pay the fees, it is <b>not refundable and not transferable to any other fee type.</b>
                                                        </div>
                                                    </div>
                                                </li>
                                                <li>
                                                    <div class="timeline-badge danger">
                                                    </div>
                                                    <div class="timeline-panel text-muted">
                                                        <div class="text-danger">
                                                            सबमिट बटन पर क्लिक करने से पहले कृपया सभी विवरण ध्यान से जाँच लें। यदि कोई जानकारी आपके रिकॉर्ड से मेल नहीं खाती है, तो सुधार के लिए कृपया एडमिशन विभाग से संपर्क करें।<br />
                                                            कृपया ध्यान रखें कि एक बार फीस का भुगतान हो जाने के बाद यह <b>न तो वापस की जाएगी और न ही किसी अन्य शुल्क प्रकार में ट्रांसफर की जाएगी।</b>
                                                        </div>
                                                    </div>
                                                </li>
                                            </ul>
                                        </div>

                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-md-12">
                                        <asp:Button runat="server" ID="btn_payfees" OnClick="btn_payfees_Click" ValidationGroup="g1" CssClass="btn btn-sm btn-success" Text="Submit" Width="100%" />
                                    </div>
                                </div>
                                <div class="row mb-2">
                                    <div class="col-md-12">
                                        &nbsp;
                                    </div>
                                </div>
                            </div>
                        </div>

                    </div>
                </div>
            </div>  
</asp:Content>

