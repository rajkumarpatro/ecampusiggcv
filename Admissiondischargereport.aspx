<%@ Page Title="Admission And Withdrawal Register" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="Admissiondischargereport.aspx.cs" Inherits="Admissiondischargereport" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<%--    <asp:UpdatePanel ID="upAdmission" runat="server" UpdateMode="Conditional">
        <ContentTemplate>--%>

            <div class="page-header d-print-none mb-4">
                <div class="container-xl">
                    <div class="row g-2 align-items-center">
                        <div class="col">
                            <h1 class="page-title">Admission And Withdrawal Register</h1>
                            <div class="text-secondary mt-1"></div>

                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2">
                <div class="card-body">
                    <div class="row">
                        <div class="mb-3 col-sm-2">
                            <label class="form-label">Type (प्रवेश प्रकार)<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_admissionclasstype" runat="server" CssClass="form-select form-select-sm" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclasstype_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_classtype" runat="server" ControlToValidate="ddl_admissionclasstype" InitialValue="" ErrorMessage="Select registration type." CssClass="text-danger" ValidationGroup="g1" Display="Dynamic" />
                        </div>

                        <div class="mb-3 col-sm-2">
                            <label class="form-label">Class (कक्षा)<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_admissionclass" runat="server" CssClass="form-select form-select-sm" AutoPostBack="True" OnSelectedIndexChanged="ddl_admissionclass_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_class" runat="server" ControlToValidate="ddl_admissionclass" InitialValue="" ErrorMessage="Select class." CssClass="text-danger" ValidationGroup="g1" Display="Dynamic" />
                        </div>

                        <div class="mb-3 col-sm-2" id="div_combination" runat="server">
                            <label class="form-label">Combination<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_combination" runat="server" CssClass="form-select form-select-sm">
                            </asp:DropDownList>
                        </div>

                        <div class="mb-3 col-sm-2">
                            <label class="form-label">Semester (सेमेस्टर)<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_semester" runat="server" CssClass="form-select form-select-sm">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_semester" runat="server" ControlToValidate="ddl_semester" InitialValue="" ErrorMessage="Select semester." CssClass="text-danger" ValidationGroup="g1" Display="Dynamic" />
                        </div>

                        <div class="mb-3 col-sm-1">
                            <label class="form-label">Year (वर्ष)<span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddl_year" runat="server" CssClass="form-select form-select-sm">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_year" runat="server" ControlToValidate="ddl_year" InitialValue="" ErrorMessage="Select year." CssClass="text-danger" ValidationGroup="g1" Display="Dynamic" />
                        </div>

                        <div class="col-sm-3 my-4">
                            <asp:Button ID="btn_submit" runat="server" Text="Search" CssClass="btn btn-sm btn-success mb-3 " ValidationGroup="g1" OnClick="btn_submit_Click" />
                            <asp:Button ID="btn_download" runat="server" Text="Download Excel" CssClass="btn btn-sm btn-primary mb-3 " ValidationGroup="g1" OnClick="btn_download_Click" />
                        </div>
                    </div>
                    <div class="row">
                        <div id="advanced-table">
                            <div class="table-responsive" style="width: 100%; font-size: 11px; height: 650px; overflow-x: auto; border-radius: 5px;" tabindex="0">
                                <asp:GridView ID="gv_dischargereport" runat="server"
                                    CssClass="table table-vcenter table-selectable"
                                    HeaderStyle-CssClass="bg-azure-lt text-white"
                                    AutoGenerateColumns="False" Width="100%" EmptyDataText="No records found." DataKeyNames="REGISTRATION_ID">
                                    <Columns>


                                        <asp:TemplateField HeaderText="SN">
                                            <HeaderStyle CssClass="bg-azure-lt text-white text-center" />
                                            <ItemStyle CssClass="bg-indigo-lt text-dark text-center fw-bold" />
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Admission Date<br />
                                                प्रवेश दिनांक
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("REGISTRATION_DATE", "{0:dd-MM-yyyy}") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Admission Type<br />
                                                प्रवेश प्रकार
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("REGISTRATION_TYPE") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Admission No.<br />
                                                प्रवेश क्रमांक
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("ADMISSION_NUMBER") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                ABC ID<br />
                                                एबीसी आईडी
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("ABC_ID") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Enrollment Number
                                    <br />
                                                नामांकन क्रमांक
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderStyle Width="180px" Wrap="false" />
                                            <HeaderTemplate>
                                                Student's Name<br />
                                                छात्र का नाम
                                            </HeaderTemplate>
                                            <ItemStyle Width="180px" Wrap="false" />
                                            <ItemTemplate>
                                                <%# Eval("STUDENT_NAME") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Father's Name<br />
                                                पिता का नाम
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("FATHERNAME") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Mother's Name<br />
                                                माता का नाम
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("MOTHERNAME") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Date of Birth<br />
                                                जन्मतिथि
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("DOB", "{0:dd-MM-yyyy}") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Father's Occupation<br />
                                                पिता का व्यवसाय
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("OCCUPATION") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Category<br />
                                                वर्ग
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("CATEGORY") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Religion<br />
                                                धर्म
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("RELIGION") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Gender<br />
                                                लिंग
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("GENDER") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Course ID<br />
                                                कक्षा आईडी
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("COURSE_ID") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Semester<br />
                                                सेमेस्टर
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("SEMESTER") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Subject Combination<br />
                                                विषय संयोजन
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("COMBINATION") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Subjects<br />
                                                विषय
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("COMBINATION_SUBJECTS") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                10th Passing Year<br />
                                                10वीं उत्तीर्ण वर्ष
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("10TH_YEAR") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                10th Board<br />
                                                10वीं बोर्ड
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("10TH_BOARD") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                12th Passing Year<br />
                                                12वीं उत्तीर्ण वर्ष
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("12TH_YEAR") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                12th Board<br />
                                                12वीं बोर्ड
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("12TH_BOARD") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Local Address<br />
                                                स्थानीय पता
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("LOCAL_ADDRESS") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Local District ID<br />
                                                स्थानीय जिला आईडी
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("LOCAL_DIST_ID") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Local PIN Code<br />
                                                स्थानीय पिनकोड
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("LOCAL_PINCODE") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Permanent Address<br />
                                                स्थायी पता
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("ADDRESS") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                District ID<br />
                                                जिला आईडी
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("DIST_ID") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                PIN Code<br />
                                                पिनकोड
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("PINCODE") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Aadhaar Number<br />
                                                आधार कार्ड नंबर
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("ADHARNUMBER") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Mobile Number<br />
                                                मोबाइल नंबर
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("MOBILENO") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Email Address<br />
                                                ईमेल
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("E_MAIL") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Admission Discontinued<br />
                                                छात्र ने प्रवेश छोड़ा
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("EXITED") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Exit Year<br />
                                                प्रवेश छोड़ने का वर्ष
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("EXIT_YEAR") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Exit Date<br />
                                                प्रवेश छोड़ने की दिनांक
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Eval("EXIT_DATE", "{0:dd-MM-yyyy}") %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Clerk / Transfer Certificate Verification<br />
                                                लिपिक टी.सी. प्रमाण
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Principal's Signature<br />
                                                प्राचार्य हस्ताक्षर
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
    <%--    </ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>
