<%@ Page Title="" Language="C#" MasterPageFile="~/Home.master" AutoEventWireup="true" CodeFile="AdmissionLateralEntry.aspx.cs" Inherits="AdmissionLateralEntry" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        #dvPreviewphoto {
            filter: progid:DXImageTransform.Microsoft.AlphaImageLoader(sizingMethod=image);
            max-height: 300px;
            max-width: 200px;
            display: none;
        }
    </style>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script language="javascript" type="text/javascript">
        $(function () {
            $("#fileuploadphoto").change(function () {
                $("#dvPreviewphoto").html("");
                var regex = /^([a-zA-Z0-9\s_\\.\-:])+(.jpg|.jpeg|.gif|.png|.bmp)$/;
                if (regex.test($(this).val().toLowerCase())) {
                    if ($.browser.msie && parseFloat(jQuery.browser.version) <= 9.0) {
                        $("#dvPreviewphoto").show();
                        $("#dvPreviewphoto")[0].filters.item("DXImageTransform.Microsoft.AlphaImageLoader").src = $(this).val();
                    }
                    else {
                        if (typeof (FileReader) != "undefined") {
                            $("#dvPreviewphoto").show();
                            $("#dvPreviewphoto").append("<img />");
                            var reader = new FileReader();
                            reader.onload = function (e) {
                                $("#dvPreviewphoto img").attr("src", e.target.result);
                            }
                            reader.readAsDataURL($(this)[0].files[0]);
                        } else {
                            alert("This browser does not support FileReader.");
                        }
                    }
                } else {
                    alert("Please upload a valid image file.");
                }
            });
        });

        function ValidateSize(file) {
            var FileSize = file.files[0].size / 1024; // in KB
            if (FileSize > 50) {
                alert('File size exceeds 50KB');
                // $(file).val(''); //for clearing with Jquery
            } else {

            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="card p-3">
        <div class="card-header">
            <h4>Lateral Admission Entry (Only for those who left in between, and now came back to join)</h4>
            <asp:Label runat="server" ID="lbl_message" ForeColor="Red"></asp:Label>
        </div>
 
        <asp:Label runat="server" ID="lbl_id" Visible="false"></asp:Label>
        <asp:Label runat="server" ID="lbl_registrationYear" Visible="false"></asp:Label>
        <asp:Label runat="server" ID="lbl_combinationId" Visible="false"></asp:Label>
        <asp:Label runat="server" ID="lbl_tcombinationId" Visible="false"></asp:Label>
        <asp:Label runat="server" ID="lbl_admissionclasstype" Visible="false"></asp:Label>
        <asp:Label runat="server" ID="REGISTRATION_ID" Visible="false"></asp:Label>
        <asp:Label runat="server" ID="DISCIPLINE_ID" Visible="false"></asp:Label>
        <asp:Label runat="server" ID="TDISCIPLINE_ID" Visible="false"></asp:Label>
        <asp:Label runat="server" ID="COURSE_ID" Visible="false"></asp:Label>
        <asp:Label runat="server" ID="lbl_registrationSemesterId" Visible="false"></asp:Label>
        <asp:Label ID="lblUserType" runat="server" Visible="false"></asp:Label>

        <div class="card-block">
            <div class="form-material">
                <div class="row mb-2">
                    <div class="form-group form-default  col-sm-4">
                        <div class="md-input-wrapper">
                            Registration Number<br />
                            <strong>
                                <asp:Label runat="server" ID="lbl_regid"></asp:Label></strong>
                        </div>
                    </div>
                    <div class="form-group form-default col-md-4">
                        Course Name:<br />
                        <strong>
                            <asp:Label runat="server" ID="coursename"></asp:Label>
                            Sem-
                            <asp:Label runat="server" ID="lblSemester"></asp:Label>
                        </strong>
                    </div>
                    <div class="form-group form-default col-md-4">
                        Name:<br />
                        <strong>
                            <asp:Label runat="server" ID="studentName"></asp:Label></strong>
                    </div>

                </div>
                <div class="row mb-4">
                    <div class="form-group form-default col-md-4">
                        Father Name:<br />
                        <strong>
                            <asp:Label runat="server" ID="fathername"></asp:Label></strong>
                    </div>
                    <div class="form-group form-default col-md-4">
                        DOB:<br />
                        <strong>
                            <asp:Label runat="server" ID="dob"></asp:Label></strong>
                    </div>
                    <div class="form-group form-default col-md-4">
                        Gender:<br />
                        <strong>
                            <asp:Label runat="server" ID="lblgender"></asp:Label></strong>
                    </div>

                </div>
                <div class="row mb-2">
                    <div class="form-group form-default col-md-4">
                        Category:<br />
                        <strong>
                            <asp:Label runat="server" ID="lblCategory"></asp:Label></strong>
                    </div>
                    <div class="form-group form-default col-md-4">
                        Group:<br />
                        <strong>
                            <asp:Label runat="server" ID="lbl_group"></asp:Label></strong>
                    </div>
                    <div class="form-group form-default col-sm-4" runat="server" id="dv_combination">
                        <asp:DropDownList ID="ddl_combination" runat="server" class=" form-control " AutoPostBack="true" OnSelectedIndexChanged="ddl_combination_SelectedIndexChanged"></asp:DropDownList>
                        <label class="float-label">Subject Combination<span class="text-danger"></span></label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="form-group form-default col-sm-4" runat="server" id="dvDiscipline">
                        <asp:DropDownList ID="ddl_discipline" runat="server" class=" form-control "></asp:DropDownList>
                        <label class="float-label">Subject Discipline<span class="text-danger"></span></label>
                    </div>
                    <div class="form-group form-default col-sm-4">
                        <asp:TextBox ID="txt_transferdate" runat="server" class="form-control " placeholder="(DD-MM-YYYY)" MaxLength="10"></asp:TextBox>
                        <asp:CalendarExtender ID="txt_dob_CalendarExtender" runat="server" Enabled="True" TargetControlID="txt_transferdate" Format="dd-MM-yyyy"></asp:CalendarExtender>
                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True" TargetControlID="txt_transferdate" ValidChars="0123456789-">
                        </asp:FilteredTextBoxExtender>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" runat="server" ErrorMessage="Enter Fees Due Date" ControlToValidate="txt_transferdate" ValidationGroup="g1" Display="Dynamic" Text="Enter Fees Due Date"></asp:RequiredFieldValidator>
                        <label class="float-label">Admission Date<span class="text-danger">*</span> </label>
                    </div>
                    <div class="form-group form-default col-md-4">
                        <asp:DropDownList ID="ddl_verifiedby" runat="server" CssClass=" form-control " ValidationGroup="g1">
                        </asp:DropDownList>
                        <label class="float-label" for="ddl_courseEnable">Admitted By</label>
                    </div>
                </div>
                <div class="row mb-2 justify-content-end">
                    <div class="form-group form-default col-md-1">
                        <asp:Button Text="Submit" runat="server" ID="btnSubmit" ValidationGroup="g1" OnClick="btnSubmit_Click" CssClass="btn btn-sm btn-success" />
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="form-group form-default col-sm-12">
                        <h6 class="text-danger">पासपोर्ट साइज़ फोटो अपलोड करें| (Upload Your Passport Size Photo )<br />
                            <br />
                            फोटो का साइज़ 50KB अथवा उससे कम होंना अनिवार्य है| (Image size should not be exceed 50KB.)
                                                
                        </h6>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="form-group form-default col-sm-6">
                        पासपोर्ट साइज़ फोटो अपलोड करें<br />
                        (Upload Your Passport Size Photo)<br />
                        <br />
                        <asp:FileUpload ID="fileuploadphoto" runat="server" onchange="ValidateSize(this)" />
                        <br />
                        <br />
                        <div id="dvPreviewphoto">
                        </div>
                        <asp:Image ID="img_photo" runat="server" CssClass="img-fluid" /><br />
                        <br />
                        <asp:Button ID="btn_submitphoto" runat="server" Text="Upload Photo" class="btn btn-danger waves-effect waves-light m-r-30" ValidationGroup="g2" OnClick="btn_submitphoto_Click" />
                        <asp:Button ID="btn_changephoto" runat="server" Text="Change Photo" class="btn btn-success waves-effect waves-light m-r-30" ValidationGroup="g2" OnClick="btn_changephoto_Click" />
                    </div>
                </div>
            </div>
        </div>

    </div>
</asp:Content>

