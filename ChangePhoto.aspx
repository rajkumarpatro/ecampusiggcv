<%@ Page Title="" Language="C#" MasterPageFile="~/Student.master" AutoEventWireup="true" CodeFile="ChangePhoto.aspx.cs" Inherits="ChangePhoto" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        #dvPreviewphoto {
            max-height: 300px;
            max-width: 200px;
            display: none;
        }
        #dvPreviewphoto img {
            max-height: 300px;
            max-width: 200px;
            border-radius: 6px;
            border: 1px solid #dee2e6;
        }
    </style>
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
                            <h1 class="page-title">Upload/Change Photo</h1>
                            <div class="text-secondary mt-1">Upload or update your profile photo.</div>
                            <div class="text-secondary mt-1">अपनी प्रोफ़ाइल फ़ोटो अपलोड या अपडेट करें।</div>
                            <asp:Label runat="server" Visible="false" ID="lbl_id"></asp:Label>
                            <asp:Label runat="server" Visible="false" ID="lblCourseId"></asp:Label>
                            <asp:Label runat="server" Visible="false" ID="lblSemester"></asp:Label>
                            <asp:Label runat="server" Visible="false" ID="lblPhotoPath"></asp:Label>
                            <asp:Label runat="server" Visible="false" ID="lblRegistrationType"></asp:Label>
                            <asp:Label runat="server" Visible="false" ID="hf_semester"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card mb-3 mx-2" id="divFees" runat="server">
                <div class="card-body">
                    <div class="row mb-4">
                        <div class="form-group form-default form-static-label col-md-12">
                            <ul class="text-danger">
                                <li>Upload Your Passport Size Photo</li>
                                <li>Image size should not exceed 50KB (JPG, JPEG, or PNG only).</li>
                            </ul>
                        </div>
                    </div>
                    <div class="row mb-4 justify-content-center">
                        <div class="col-xl-6 col-lg-6">
                            <asp:FileUpload ID="fileuploadphoto" runat="server" accept=".jpg,.jpeg,.png" />

                            <br />
                            <br />
                            <div id="dvPreviewphoto">
                            </div>
                            <asp:Image ID="img_photo" runat="server" CssClass="img-responsive-1x1 rounded-3 border" /><br />
                            <br />
                            <asp:Button ID="btn_submitphoto" runat="server" Text="Upload Photo" class="btn btn-sm btn-success" ValidationGroup="g1" OnClick="btn_submitphoto_Click" />
                            <asp:Button ID="btn_changephoto" runat="server" Text="Change Photo" class="btn btn-sm btn-success" ValidationGroup="g1" OnClick="btn_changephoto_Click" />
                        </div>
                    </div>
                    <div class="row mb-4 justify-content-center">
                        <div class="col-xl-6 col-lg-6">
                            <asp:Button ID="btn_next" runat="server" Text="Preview Application" class="btn btn-sm btn-info" OnClick="btn_next_Click" />
                        </div>
                    </div>
                </div>
            </div>

        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btn_submitphoto" />
        </Triggers>
    </asp:UpdatePanel>

    <script type="text/javascript">
        $(function () {
            $(document).on("change", "[id$='fileuploadphoto']", function () {
                var input = this;
                var $preview =$("#dvPreviewphoto");
                $preview.empty().hide();

                if (!input.files || input.files.length === 0) {
                    return;
                }

                var file = input.files[0];
                var fileName = file.name.toLowerCase();
                var allowedExt = /\.(jpg|jpeg|png)$/i;

                if (!allowedExt.test(fileName)) {
                    alert("Only JPG, JPEG, and PNG formats are allowed.");
                    input.value = "";
                    return;
                }

                var fileSizeKB = file.size / 1024;
                if (fileSizeKB > 50) {
                    alert("File size exceeds 50KB");
                    input.value = "";
                    return;
                }

                if (typeof FileReader !== "undefined") {
                    var reader = new FileReader();
                    reader.onload = function (e) {
                        var $img =$("<img>").attr("src", e.target.result);
                        $preview.append($img).show();
                    };
                    reader.readAsDataURL(file);
                } else {
                    alert("This browser does not support FileReader.");
                }
            });
        });
    </script>
</asp:Content>