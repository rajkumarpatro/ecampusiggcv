<%@ Page Title="Student Registration" Language="C#" MasterPageFile="~/AdmissionMaster.master" AutoEventWireup="true" CodeFile="admissionphoto.aspx.cs" Inherits="admissionphoto" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<style type="text/css">
    #dvPreviewphoto
{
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
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<div class="row">
                                        <div class="col-sm-12">
                                            <h6 class="text-danger">पासपोर्ट साइज़ फोटो अपलोड करें| (Upload Your Passport Size Photo )<br /><br />
                                                फोटो तथा हस्ताक्षर का साइज़ 50KB अथवा उससे कम होंना अनिवार्य है| (Image size should not be exceed 50KB.)
                                                
                                            </h6>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-6">
                                            <div class="md-input-wrapper text-center">
                                                पासपोर्ट साइज़ फोटो अपलोड करें<br />
                                                (Upload Your Passport Size Photo)<br /><br />
                                                <asp:FileUpload ID="fileuploadphoto" runat="server" onchange="ValidateSize(this)" />

                                                <br />
                                                <br />
                                                <div id="dvPreviewphoto">
                                                </div>
                                                <asp:Image ID="img_photo" runat="server" CssClass="img-fluid"/><br />
                                                <br />
                                                <asp:Button ID="btn_submitphoto" runat="server" Text="Upload Photo" class="btn btn-danger waves-effect waves-light m-r-30" ValidationGroup="g1" OnClick="btn_submitphoto_Click" />
                                                <asp:Button ID="btn_changephoto" runat="server" Text="Change Photo" class="btn btn-success waves-effect waves-light m-r-30" ValidationGroup="g1" OnClick="btn_changephoto_Click" />
                                            </div>
                                        </div>
                                        
                                    </div>
                                    
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="text-center">
                                                <asp:Button ID="btn_next" runat="server" Text="Submit and Print" class="btn btn-primary waves-effect waves-light m-r-30" OnClick="btn_next_Click" />
                                            </div>
                                        </div>
                                    </div>
</asp:Content>