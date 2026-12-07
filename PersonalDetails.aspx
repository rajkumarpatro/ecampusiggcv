<%@ Page Title="" Language="C#" MasterPageFile="~/Student.master" AutoEventWireup="true" CodeFile="PersonalDetails.aspx.cs" Inherits="PersonalDetails" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="upAdmission" runat="server" UpdateMode="Conditional">
    <ContentTemplate>

            <div class="page-header d-print-none mb-4">
                <div class="container-xl">
                    <div class="row g-2 align-items-center">
                        <div class="col">
                            <h1 class="page-title">Personal Details</h1>
                            <div class="text-secondary mt-1">View and manage your personal information.</div>
                            <div class="text-secondary mt-1">पनी व्यक्तिगत जानकारी देखें और अपडेट करें।</div>

                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2" id="divFees" runat="server">
                <div class="card-header">
                    <div>
                        <h2 class="card-title">Admission Course Fess Details</h2>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="d-flex flex-wrap gap-2 align-items-center p-2 border rounded bg-light shadow-sm">
                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">TF:</span>
                                    <asp:Label ID="lblTF" runat="server"></asp:Label>
                                </div>
                                <br />

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">LAB:</span>
                                    <asp:Label ID="lblLAB" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">AD:</span>
                                    <asp:Label ID="lblAD" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">ST:</span>
                                    <asp:Label ID="lblST" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">UNI:</span>
                                    <asp:Label ID="lblUNI" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">AF:</span>
                                    <asp:Label ID="lblPF" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">SG:</span>
                                    <asp:Label ID="lblAF" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">PBF:</span>
                                    <asp:Label ID="lblPBF" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">Sports:</span>
                                    <asp:Label ID="lblSports" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">CDF:</span>
                                    <asp:Label ID="lblDEV" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">CR:</span>
                                    <asp:Label ID="lblCR" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">PGLIB:</span>
                                    <asp:Label ID="lblLIB" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">REF:</span>
                                    <asp:Label ID="lblPWF" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">ID:</span>
                                    <asp:Label ID="lblID" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">CYC:</span>
                                    <asp:Label ID="lblCYC" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">IEF:</span>
                                    <asp:Label ID="lblIEF" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">CM:</span>
                                    <asp:Label ID="lblCM" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">PWF:</span>
                                    <asp:Label ID="lblPW" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">RED:</span>
                                    <asp:Label ID="lblRED" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">PROS:</span>
                                    <asp:Label ID="lblPROS" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">MED:</span>
                                    <asp:Label ID="lblMED" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">JBS:</span>
                                    <asp:Label ID="lblJBS" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">SELF:</span>
                                    <asp:Label ID="lblSELF" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">MIGRATION:</span>
                                    <asp:Label ID="lblMIGRATION" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">OTHER:</span>
                                    <asp:Label ID="lblOTHER" runat="server"></asp:Label>
                                </div>

                                <div class="border rounded bg-white px-2 py-1 shadow-sm">
                                    <span class="text-danger fw-bold small">PHD:</span>
                                    <asp:Label ID="lblPHD" runat="server"></asp:Label>
                                </div>
                                <br />
                                <div class="border rounded bg-c-blue px-2 py-1 mz-4 shadow-sm">
                                    <span class="badge rounded-pill bg-primary p-1 px-1 fs-6">Total Amount: ₹
                <asp:Label ID="lblTotal" runat="server"></asp:Label></span>
                                </div>
                                <asp:Label ID="lbl_feesdetails" runat="server" Font-Size="18px"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-header">
                    <div>
                        <h2 class="card-title">Course Details</h2>
                        <span>Combination :- <asp:Label runat="server" ID="lblCombination"></asp:Label></span>
                    </div>
                </div>
                <div class="card-body">
                    <div class=" row">
                        <div class="col-sm-3 mb-3">
                            <label class="form-label">प्रवेश कक्षा का स्तर (Select Class Type)<span class="text-danger">*</span></label>
                            <asp:Label runat="server" ID="lblRegistrationType" Visible="false">Registration Type -</asp:Label>
                            <asp:DropDownList ID="ddl_admissionclasstype" runat="server" Enabled="false" class="form-select" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclasstype_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                        <div class="col-sm-2 mb-3">
                            <label class="form-label">पाठ्यक्रम (Course)<span class="text-danger">*</span></label>
                            <asp:Label ID="lblAdmissionClass" runat="server" Visible="false">Course - </asp:Label>
                            <asp:DropDownList ID="ddl_admissionclass" runat="server" Enabled="false" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator20" ForeColor="Red" runat="server" ErrorMessage="कृपया पाठ्यक्रम / कक्षा  चुनिये" ControlToValidate="ddl_admissionclass" ValidationGroup="g1" Display="Dynamic" Text="कृपया पाठ्यक्रम / कक्षा  चुनिये" InitialValue="0"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-sm-2 mb-3">
                            <label class="form-label">र्सेमेस्टर (Semester)<span class="text-danger">*</span></label>
                            <asp:Label ID="lblSemester" runat="server" Visible="false">Semester - </asp:Label>
                            <asp:DropDownList ID="ddl_semester" runat="server" Enabled="false" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddl_semester_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator21" ForeColor="Red" runat="server" ErrorMessage="कृपया र्सेमेस्टर (semester) प्रविष्ट करें" ControlToValidate="ddl_semester" ValidationGroup="g1" Display="Dynamic" Text="कृपया र्सेमेस्टर (semester) प्रविष्ट करें"></asp:RequiredFieldValidator>
                        </div>

                        <div class="col-sm-3 mb-3" runat="server" id="dvCombination">
                            <label class="form-label ">Subject Combination<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_combinationSubject" runat="server" AutoPostBack="True" CssClass="form-select" OnSelectedIndexChanged="ddl_combinationSubject_SelectedIndexChanged"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator19" ForeColor="Red" runat="server" ErrorMessage="Select subject Combination" ControlToValidate="ddl_combinationSubject" ValidationGroup="g1" Display="Dynamic" Text="Select subject Combination" InitialValue="0"></asp:RequiredFieldValidator>
                            <span class="form-bar"></span>
                        </div>
                        <div class="col-sm-3 mb-3" runat="server" id="PastUGCollege">
                            <label class="form-label ">Past College<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_Pastcollege" runat="server" CssClass="form-select mb-2" AutoPostBack="True" OnSelectedIndexChanged="ddl_PastUGCollege_SelectedIndexChanged">
                                <asp:ListItem> -- select --</asp:ListItem>
                                <asp:ListItem>Indira Gandhi Government P.G. College</asp:ListItem>
                                <asp:ListItem> Other College </asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator23" ForeColor="Red" runat="server" ErrorMessage="Select subject Combination" ControlToValidate="ddl_Pastcollege" ValidationGroup="g1" Display="Dynamic" Text="Select subject Combination" InitialValue="0"></asp:RequiredFieldValidator>
                        </div>

                        <div class="col-sm-2 mb-3">
                            <label class="form-label">Student type<span class="text-danger">*</span></label>
                            <asp:Label ID="lblStudentType" runat="server" Visible="false">Student Type - </asp:Label>
                            <asp:DropDownList ID="ddl_StudentType" runat="server" Enabled="false" CssClass="form-select">
                            </asp:DropDownList>
                        </div>

                    </div>
                </div>
            </div>

            <div class="card mb-3  mx-2" runat="server" id="dvPersonalDetails">
                <div class="card-header">
                    <div>
                        <h2 class="card-title">Personal Details</h2>
                        <div class="text-secondary mt-1">
                            <strong>Registration Id - </strong>
                            <asp:Label runat="server" ID="lbl_id" CssClass="text-c-green"></asp:Label>
                            <asp:Label runat="server" ID="lblCourseId" Visible="false"></asp:Label> 
                        </div>

                    </div>
                </div>
                <div class="card-body">
                    <div class="row mb-3">
                        <div class="col-sm-3 mb-3">
                            <label class="form-label ">Student Name<span class="text-danger">*</span></label>
                            <asp:Label ID="Label1" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="Label2" runat="server" Visible="false"></asp:Label>
                            <asp:TextBox ID="txt_name" runat="server" CssClass="form-control" minlength="3" required="required" autofocus="autofocus"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="txt_name_FilteredTextBoxExtender" runat="server" Enabled="True" TargetControlID="txt_name" ValidChars="abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ">
                            </asp:FilteredTextBoxExtender>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator17" ForeColor="Red" runat="server" ErrorMessage="कृपया आवेदक का नाम प्रविष्ट करें" ControlToValidate="txt_name" ValidationGroup="g1" Display="Dynamic" Text="कृपया आवेदक का नाम प्रविष्ट करें"></asp:RequiredFieldValidator>

                        </div>

                        <div class="col-sm-3 mb-3">
                            <label class="form-label ">Father's Name<span class="text-danger">*</span></label>
                            <asp:Label ID="Label12" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="Label13" runat="server" Visible="false"></asp:Label>
                            <asp:TextBox ID="txt_father" runat="server" CssClass="form-control" minlength="3" required="required"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" Enabled="True" TargetControlID="txt_father" ValidChars="abcdefghijklmnopqrstuvwxyz . ABCDEFGHIJKLMNOPQRSTUVWXYZ">
                            </asp:FilteredTextBoxExtender>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" ForeColor="Red" runat="server" ErrorMessage="कृपया पिता का नाम प्रविष्ट करें" ControlToValidate="txt_father" ValidationGroup="g1" Display="Dynamic" Text="कृपया पिता का नाम प्रविष्ट करें"></asp:RequiredFieldValidator>
                        </div>

                        <div class="col-sm-3 mb-3">
                            <label class="form-label ">Mother's Name<span class="text-danger">*</span></label>
                            <asp:Label ID="Label14" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="Label15" runat="server" Visible="false"></asp:Label>
                            <asp:TextBox ID="txt_mother" runat="server" CssClass="form-control" minlength="3" required="required"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" Enabled="True" TargetControlID="txt_mother" ValidChars="abcdefghijklmnopqrstuvwxyz . ABCDEFGHIJKLMNOPQRSTUVWXYZ">
                            </asp:FilteredTextBoxExtender>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" ForeColor="Red" runat="server" ErrorMessage="कृपया माता का नाम प्रविष्ट करें" ControlToValidate="txt_mother" ValidationGroup="g1" Display="Dynamic" Text="कृपया माता का नाम  प्रविष्ट करें"></asp:RequiredFieldValidator>
                        </div>

                        <div class="col-sm-3 mb-3">
                            <label class="form-label">Gender<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_gender" runat="server" AutoPostBack="True" CssClass="form-select" OnSelectedIndexChanged="ddl_gender_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator32" ForeColor="Red" runat="server" ErrorMessage="कृपया लिंग चुनिये" ControlToValidate="ddl_gender" ValidationGroup="g1" Display="Dynamic" Text="कृपया लिंग चुनिये" InitialValue="0"></asp:RequiredFieldValidator>
                            <span class="form-bar"></span>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <div class="col-sm-3 mb-3">
                            <label class="form-label ">DOB<span class="text-danger">*</span> (DD-MM-YYYY)</label>
                            <asp:TextBox ID="txt_dob" runat="server" CssClass="form-control" minlength="3" required="required"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True" TargetControlID="txt_dob" ValidChars="0123456789-">
                            </asp:FilteredTextBoxExtender>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ForeColor="Red" runat="server" ErrorMessage="कृपया जन्मतिथि प्रविष्ट करें" ControlToValidate="txt_dob" ValidationGroup="g1" Display="Dynamic" Text="कृपया जन्मतिथि प्रविष्ट करें"></asp:RequiredFieldValidator>
                        </div>

                        <div class="col-sm-3 mb-3">
                            <label class="form-label ">Category<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_category" runat="server" AutoPostBack="True" CssClass="form-select" OnSelectedIndexChanged="ddl_category_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ForeColor="Red" runat="server" ErrorMessage="कृपया वर्ग चुनिये" ControlToValidate="ddl_category" ValidationGroup="g1" Display="Dynamic" Text="कृपया वर्ग चुनिये" InitialValue="Select (चुनिये)"></asp:RequiredFieldValidator>
                            <span class="form-bar"></span>
                        </div>
                        <div class="col-sm-3 mb-3">
                            <label class="form-label ">Caste Certificate<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_categoryClassification" runat="server" class="form-select">
                                <asp:ListItem Text="Select (चुनिये)" Value="" />
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator15" ForeColor="Red" runat="server" ErrorMessage="कृपया वर्ग वर्गीकरण" ControlToValidate="ddl_categoryClassification" ValidationGroup="g1" Display="Dynamic" Text="कृपया वर्ग वर्गीकरण चुनिये" InitialValue=""> </asp:RequiredFieldValidator>
                        </div>
                        <div class="col-sm-3 mb-3">
                            <label class="form-label ">अल्पसंख्यक (Minority)<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_minority" runat="server" AutoPostBack="True" CssClass="form-select">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="कृपया अल्पसंख्यक चुनिये" ControlToValidate="ddl_minority" ValidationGroup="g1" Display="Dynamic" Text="कृपया अल्पसंख्यक चुनिये" InitialValue="Select"></asp:RequiredFieldValidator>
                            <span class="form-bar"></span>
                        </div>
                    </div>

                    <div class="row mb-3">
                        <div class="col-sm-3 mb-3">
                            <label class="form-label ">धर्म (Religion)<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_religion" runat="server" AutoPostBack="True" CssClass="form-select">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator10" ForeColor="Red" runat="server" ErrorMessage="कृपया धर्म चुनिये" ControlToValidate="ddl_religion" ValidationGroup="g1" Display="Dynamic" Text="कृपया धर्म चुनिये" InitialValue="Select"></asp:RequiredFieldValidator>
                            <span class="form-bar"></span>
                        </div>
                        <div class="col-sm-3 mb-3">
                            <label class="form-label ">ब्लड ग्रुप (Blood Group)<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_bloodgroup" runat="server" AutoPostBack="True" CssClass="form-select">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" ForeColor="Red" runat="server" ErrorMessage="कृपया ब्लड ग्रुप चुनिये" ControlToValidate="ddl_bloodgroup" ValidationGroup="g1" Display="Dynamic" Text="कृपया ब्लड ग्रुप चुनिये" InitialValue="Select (चुनिये"></asp:RequiredFieldValidator>
                            <span class="form-bar"></span>
                        </div>

                        <div class="col-sm-3 mb-3">
                            <label class="form-label ">Handicapped (विकलांगता) <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_ph" runat="server" AutoPostBack="True" CssClass="form-select">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator11" ForeColor="Red" runat="server" ErrorMessage="कृपया विकलांगता चुनिये" ControlToValidate="ddl_ph" ValidationGroup="g1" Display="Dynamic" Text="कृपया विकलांगता चुनिये" InitialValue="Select"></asp:RequiredFieldValidator>
                            <span class="form-bar"></span>
                        </div>

                        <div class="col-sm-3 mb-3">
                            <label class="form-label ">बी.पी.एल. कार्ड है? <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_bpl" runat="server" AutoPostBack="True" CssClass="form-select">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator12" ForeColor="Red" runat="server" ErrorMessage="कृपया बी.पी.एल. कार्ड चुनिये" ControlToValidate="ddl_bpl" ValidationGroup="g1" Display="Dynamic" Text="कृपया बी.पी.एल. कार्ड चुनिये" InitialValue="Select"></asp:RequiredFieldValidator>
                            <span class="form-bar"></span>
                        </div>

                    </div>

                    <div class="row mb-3">
                        <div class="col-sm-3 mb-3">
                            <label class="form-label ">वैवाहिक स्तिथि (Marital Status)<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_marital" runat="server" AutoPostBack="True" CssClass="form-select">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator14" ForeColor="Red" runat="server" ErrorMessage="कृपया वैवाहिक स्तिथि चुनिये" ControlToValidate="ddl_marital" ValidationGroup="g1" Display="Dynamic" Text="कृपया वैवाहिक स्तिथि चुनिये" InitialValue="Select"></asp:RequiredFieldValidator>
                            <span class="form-bar"></span>
                        </div>

                        <div class="col-sm-6 mb-3">
                            <label class="form-label ">छ.ग. के स्थायी निवासी है? (Domicile of CG?)<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_domicile" runat="server" AutoPostBack="True" CssClass="form-select"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator16" ForeColor="Red" runat="server" ErrorMessage="कृपया छ.ग. के स्थायी निवासी स्तिथि चुनिये" ControlToValidate="ddl_domicile" ValidationGroup="g1" Display="Dynamic" Text="कृपया छ.ग. के स्थायी निवासी स्तिथि चुनिये" InitialValue="Select"></asp:RequiredFieldValidator>
                            <span class="form-bar"></span>
                        </div>

                        <div class="col-sm-3 mb-3">
                            <label class="form-label ">पिछली परीक्षा का माध्यम (Medium)<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_medium" runat="server" AutoPostBack="True" CssClass="form-select">
                                <asp:ListItem Value="Hindi">Hindi</asp:ListItem>
                                <asp:ListItem Value="English">English</asp:ListItem>
                            </asp:DropDownList>
                            <span class="form-bar"></span>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2" runat="server" id="dvContact">
                <div class="card-header">
                    <div>
                        <h2 class="card-title">Contact Details </h2>
                        <div class="text-secondary mt-1">
                        </div>

                    </div>
                </div>
                <div class="card-body">
                    <div class="row mb-3">
                        <div class="col-sm-4 mb-3">
                            <label class="form-label ">12 अंको का आधार नंबर <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txt_aadharnumber" runat="server" class="form-control" MaxLength="12" required="required" autofocus="autofocus"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" Enabled="True" TargetControlID="txt_aadharnumber" ValidChars="0123456789">
                            </asp:FilteredTextBoxExtender>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ErrorMessage="कृपया 12 अंको का आधार नं. प्रविष्ट करें" ControlToValidate="txt_aadharnumber" ValidationExpression="\d{12}" ValidationGroup="g1" Display="Dynamic"></asp:RegularExpressionValidator>
                        </div>

                        <div class="col-sm-4 mb-3">
                            <label class="form-label ">ई-मेल (E-mail)<span class="text-danger">*</span></label>
                            <asp:TextBox ID="txt_emailid" runat="server" class="form-control" TextMode="Email" required="required"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="कृपया सही ईमेल आईडी प्रविष्ट करें" ValidationGroup="g1" ControlToValidate="txt_emailid" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ForeColor="Red" runat="server" ErrorMessage="कृपया अपना ई-मेल प्रविष्ट करें" ControlToValidate="txt_emailid" ValidationGroup="g1" Display="Dynamic" Text="कृपया अपना ई-मेल प्रविष्ट करें"></asp:RequiredFieldValidator>
                        </div>

                        <div class="col-sm-4 mb-3">
                            <label class="form-label ">मोबाइल नं. (Whatsapp Mobile No.)<span class="text-danger">*</span></label>
                            <asp:TextBox ID="txt_mobile" runat="server" class="form-control" MaxLength="10" required="required"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" Enabled="True" TargetControlID="txt_mobile" ValidChars="0123456789">
                            </asp:FilteredTextBoxExtender>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ErrorMessage="कृपया 10 अंको का मोबाइल नं. प्रविष्ट करें" ControlToValidate="txt_mobile" ValidationExpression="\d{10}" ValidationGroup="g1" Display="Dynamic"></asp:RegularExpressionValidator>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator13" ForeColor="Red" runat="server" ErrorMessage="कृपया मोबाईल नंबर प्रविष्ट करें" ControlToValidate="txt_mobile" ValidationGroup="g1" Display="Dynamic" Text="कृपया मोबाईल नंबर प्रविष्ट करें"></asp:RequiredFieldValidator>
                        </div>
                    </div>

                    <%--स्थायी पता Permanent Address--%>
                    <div class="row mb-3">
                        <div class="col-sm-12 mb-3">
                            <label><span class="text-danger">स्थायी पता Permanent Address</span></label>
                        </div>
                        <div class="col-sm-8 mb-3">
                            <label class="form-label ">पत्र व्यव्हार का पूर्ण पता (Address) <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txt_address" runat="server" class="form-control" required="required"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" Enabled="True" TargetControlID="txt_address" ValidChars="abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ -/.,()[] 0123456789">
                            </asp:FilteredTextBoxExtender>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ForeColor="Red" runat="server" ErrorMessage="कृपया पत्र व्यव्हार का पूर्ण पता प्रविष्ट करें" ControlToValidate="txt_address" ValidationGroup="g1" Display="Dynamic" Text="कृपया पत्र व्यव्हार का पूर्ण पता प्रविष्ट करें"></asp:RequiredFieldValidator>
                        </div>

                        <div class="col-sm-2 mb-3">
                            <label class="form-label ">जिला (District)<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_district" runat="server" AutoPostBack="True" CssClass="form-select">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator34" ForeColor="Red" runat="server" ErrorMessage="Select District" ControlToValidate="ddl_district" ValidationGroup="g1" Display="Dynamic" Text="Select District" InitialValue="0"></asp:RequiredFieldValidator>
                            <span class="form-bar"></span>
                        </div>

                        <div class="col-sm-2 mb-3">
                            <label class="form-label ">पिन कोड (Pin Code)<span class="text-danger">*</span></label>
                            <asp:TextBox ID="txt_pincode" runat="server" class="form-control" TextMode="Number" MaxLength="6" required="required"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator29" ForeColor="Red" runat="server" ErrorMessage="Enter Pin Code" ControlToValidate="txt_pincode" ValidationGroup="g1" Display="Dynamic" Text="Enter Pin Code"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="rev_pincode" runat="server" ControlToValidate="txt_pincode" ValidationExpression="^\d{6}$" ForeColor="Red" ErrorMessage="Pin Code must be 6 digits" Display="Dynamic" Text="Pin Code must be exactly 6 digits" ValidationGroup="g1"></asp:RegularExpressionValidator>
                            <span class="form-bar"></span>
                        </div>

                    </div>


                    <%--स्थानीय पता Local Address--%>
                    <div class="row mb-2">
                        <div class="col-sm-12 mb-3">
                            <label for="exampleFormControlInput1" class="form-label mb-2 fs-13 text-danger font-w500">स्थानीय पता Local Address</label>
                            <asp:CheckBox runat="server" Text=" Same as Permanent Address" Font-Bold="true" AutoPostBack="true" OnCheckedChanged="chk_same_as_permanent_CheckedChanged" ID="chk_same_as_permanent" CssClass="checkbox checkbox-primary checkbox-inline text-primary" /><br />
                        </div>
                    </div>

                    <div class="row mb-3">
                        <div class="col-sm-8 mb-3">
                            <label class="form-label ">पत्र व्यव्हार का पूर्ण पता (Address)<span class="text-danger">*</span></label>
                            <asp:TextBox ID="txt_localaddress" runat="server" class="form-control" required="required"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" Enabled="True" TargetControlID="txt_localaddress" ValidChars="abcdefghijklmnopqrstuvwxyz ABCDEFGHIJKLMNOPQRSTUVWXYZ -/.,()[] 0123456789">
                            </asp:FilteredTextBoxExtender>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" ForeColor="Red" runat="server" ErrorMessage="कृपया पत्र व्यव्हार का पूर्ण पता प्रविष्ट करें" ControlToValidate="txt_localaddress" ValidationGroup="g1" Display="Dynamic" Text="कृपया पत्र व्यव्हार का पूर्ण पता प्रविष्ट करें"></asp:RequiredFieldValidator>
                            <span class="form-bar"></span>
                        </div>

                        <div class="col-sm-2 mb-3">
                            <label class="form-label ">जिला (District) <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_localdistrict" runat="server" AutoPostBack="True" CssClass="form-select">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator18" ForeColor="Red" runat="server" ErrorMessage="Select District" ControlToValidate="ddl_localdistrict" ValidationGroup="g1" Display="Dynamic" Text="Select District" InitialValue="0"></asp:RequiredFieldValidator>
                            <span class="form-bar"></span>
                        </div>


                        <div class="col-sm-2 mb-3">
                            <label class="form-label ">पिन कोड (Pin Code)<span class="text-danger">*</span></label>
                            <asp:TextBox ID="txt_localpincode" runat="server" class="form-control" TextMode="Number" MaxLength="6" required="required"></asp:TextBox>
                            <span class="form-bar"></span>
                        </div>

                    </div>

                    <div class="row mb-3">
                        <div class="col-md-4">
                            <asp:Label runat="server" ID="lblMsg" ForeColor="Red"></asp:Label>
                        </div>
                        <div class="col-sm-2">
                            <asp:Button ID="btn_submit" runat="server" Text="Submit & Next" class="btn btn-sm btn-success mb-3" ValidationGroup="g1" OnClick="btn_submit_Click" />

                        </div>
                        <div class="col-sm-3">
                            <asp:Label ID="notallowed" runat="server" ForeColor="Red" Font-Size="Large" Visible="false"></asp:Label>
                            <asp:Button ID="btn_print" runat="server" Text="Print Your Application Form" Visible="false" class="btn btn-sm btn-success mb-3" OnClick="btn_print_Click" />
                        </div>
                        <div class="col-sm-2">
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ShowSummary="False" ValidationGroup="g1" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="card">
                <div class="card-block">
                    <div runat="server" id="dvSeventhSem" visible="false">
                        <div class="row mb-4">
                            <div class=" form-group form-default  col-sm-6">
                                <label for="exampleFormControlInput1" class="form-label mb-2 fs-12 label-color font-w500">क्या आपने इस महाविद्यालय या अन्य किसी महाविद्यालय में किसी भी अन्य कोर्स हेतु प्रवेश लिया है?<span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddl_admitted_in_other" runat="server" class="form-select"></asp:DropDownList>
                            </div>
                        </div>
                        <div class="text-danger">Please enter total marks obtained in 3 years of graduation</div>
                        <div class="row ">
                            <div class="col-sm-4">
                                <label for="exampleFormControlInput1" class="form-label mb-2 fs-13 label-color font-w500">Total Marks<span class="text-danger">*</span></label>
                                <asp:TextBox ID="txt_total_marks" Enabled="false" runat="server" class="form-control"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" Enabled="True" TargetControlID="txt_total_marks" ValidChars="0123456789">
                                </asp:FilteredTextBoxExtender>
                            </div>
                            <div class="col-sm-4">
                                <label for="exampleFormControlInput1" class="form-label mb-2 fs-13 label-color font-w500">Marks Obtained<span class="text-danger">*</span></label>
                                <asp:TextBox ID="txt_marks_obtained" Enabled="false" AutoPostBack="true" OnTextChanged="txt_marks_obtained_TextChanged" runat="server" class="form-control"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" Enabled="True" TargetControlID="txt_marks_obtained" ValidChars="0123456789.">
                                </asp:FilteredTextBoxExtender>
                            </div>
                            <div class="col-sm-4">
                                <label for="exampleFormControlInput1" class="form-label mb-2 fs-13 label-color font-w500">Percentage<span class="text-danger">*</span></label>
                                <asp:TextBox ID="txt_percentage" Enabled="false" runat="server" class="form-control"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" Enabled="True" TargetControlID="txt_percentage" ValidChars="0123456789.">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>
                        <div class="row mb-4">
                            <div class="col-sm-4">
                                <div class="body table-responsive">
                                    <asp:GridView ID="gv_dsc" runat="server" Width="100%" AutoGenerateColumns="False" DataKeyNames="SUBJECT_ID" class="table table-hover text-uppercase">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Choose" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chk_course" class="checkbox-inline" runat="server" Text="Choose" AutoPostBack="true" OnCheckedChanged="chk_course_CheckedChanged"></asp:CheckBox>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" />
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="SUBJECT_NAME" HeaderText="DISCIPLINE" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="row">
                                    <div class="col-sm-12">
                                        Choice 1:
                                        <asp:Label runat="server" ID="lblChoice1SubjectName1" Font-Bold="true"></asp:Label><asp:Label runat="server" ID="lblChoice1SubjectId1" Visible="false"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        Choice 2:
                                        <asp:Label runat="server" ID="lblChoice1SubjectName2" Font-Bold="true"></asp:Label><asp:Label runat="server" ID="lblChoice1SubjectId2" Visible="false"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        Choice 3:
                                        <asp:Label runat="server" ID="lblChoice1SubjectName3" Font-Bold="true"></asp:Label><asp:Label runat="server" ID="lblChoice1SubjectId3" Visible="false"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12 text-danger">
                                        Note: If you feel you selected incorrect choice please click on <b>Reset</b> button.<br />
                                        <br />
                                        Becareful while choosing your preferences, once your application verified then you will not be able to change your subject preference<br />
                                        चौथे वर्ष हेतु अपना Core Discipline प्राथिमकता अनुसार चुनें। (ध्यान रखें: उपलब्ध सीट के आधार पर आपके चुने गए प्राथिमकता अनुसार आपको Discipline आबंटित किया जावेगा)
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <asp:Button ID="btn_reset" runat="server" Text="Reset" class="btn me-2 btn-warning" OnClick="btn_reset_Click" />
                                <div class="text-danger">Note: Seats will be allotted based on your preference order and seat availability.</div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
             
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
