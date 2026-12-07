<%@ Page Title="Student Registration" Language="C#" MasterPageFile="Student.master" AutoEventWireup="true" CodeFile="test.aspx.cs" Inherits="test" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

   
<div class="container-fluid p-0">

    <!-- DIV 1: Header -->
    <div class="row m-0">
        <div class="col-12 border p-3">
            DIV 1 - Header
        </div>
    </div>

    <!-- DIV 2 and DIV 3 -->
    <div class="row m-0">

        <!-- DIV 2: Left Sidebar -->
        <div class="col-md-3 border p-3" style="min-height: 450px;">
            DIV 2 - Sidebar
        </div>

        <!-- DIV 3: Main Content -->
        <div class="col-md-9 border p-3" style="min-height: 450px;">
            DIV 3 - Main Content
        </div>

    </div>

</div>

</asp:Content>
