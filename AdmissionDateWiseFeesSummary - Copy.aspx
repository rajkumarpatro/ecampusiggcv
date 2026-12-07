<%@ Page Title="" Language="C#" MasterPageFile="~/home.master" AutoEventWireup="true" CodeFile="AdmissionDateWiseFeesSummary - Copy.aspx.cs" Inherits="AdmissionDateWiseFeesSummary" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
    <div class="card">
        <div class="card-header">
            <h5>Regular Student Date Wise Fees Summary</h5>
            <asp:Label runat="server" ID="lbl_message" ForeColor="Red"></asp:Label>
        </div>
        <div class="card-block  ">

            <div class="form-material row justify-content-end" id="htmlForm">
                <div class="form-group form-default col-sm-3">
                    <asp:DropDownList ID="ddl_year" runat="server" class="form-control"></asp:DropDownList>
                    <label class="float-label">Year<span class="text-danger">*</span></label>
                </div>
                <div class="form-group form-default col-sm-3">
                    <asp:Button ID="btnsearch" runat="server" Text="SEARCH" CssClass="btn btn-sm waves-effect waves-light btn-grd-primary" OnClick="btnsearch_Click" />
                    &nbsp; 
                        <asp:Button ID="btn_download" runat="server" Text="Download Excel" class="btn btn-sm waves-effect waves-light btn-grd-success" OnClick="btn_download_Click" />
                </div>
                <div class="form-group form-default col-sm-3"> 
                    <a href="AllDatesFeesReport.aspx" class="btn btn-sm waves-effect waves-light btn-grd-info">
                        <i class="icofont icofont-eye-alt"></i>See All Dates Fees
                    </a>
                </div>
            </div>

            <div class="row">
                <div class="col-md-12" style="font-size: 12px; overflow-x: scroll; width: 100%; overflow-y: scroll; height: 800px;">
                    <asp:GridView ID="grid_product" runat="server" Width="100%"
                        AutoGenerateColumns="False"
                        CssClass="table-hover table-bordered table-striped gv-custom p-0"
                        ShowFooter="True">

                        <Columns>
                            <%-- Index 0: SN --%>
                            <asp:TemplateField HeaderText="SN">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <%-- Index 1: DATE --%>
                            <asp:TemplateField HeaderText="DATE">
                                <ItemTemplate>
                                    <a href='AdmissionDateWiseFeesDetails.aspx?dt=<%# Eval("FEES_DATE","{0:dd-MM-yyyy}") %>' style="color: blue;">
                                        <%# Eval("FEES_DATE","{0:dd-MM-yyyy}") %>
                                    </a>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <%-- Index 2: STUDENT --%>
                            <asp:BoundField DataField="STUDENT" HeaderText="STUDENT" />

                            <%-- Index 3-6: Govt Fees --%>
                            <asp:BoundField DataField="TF" HeaderText="TF">
                                <ItemStyle BackColor="#B7E8FF" />
                            </asp:BoundField>
                            <asp:BoundField DataField="LAB" HeaderText="LAB">
                                <ItemStyle BackColor="#B7E8FF" />
                            </asp:BoundField>
                            <asp:BoundField DataField="AD" HeaderText="AD">
                                <ItemStyle BackColor="#B7E8FF" />
                            </asp:BoundField>
                            <asp:BoundField DataField="ST" HeaderText="ST">
                                <ItemStyle BackColor="#B7E8FF" />
                            </asp:BoundField>

                            <%-- Index 7-26: All Other Heads --%>
                            <asp:BoundField DataField="UNI" HeaderText="UNI">
                                <ItemStyle BackColor="#FFC6C6" />
                            </asp:BoundField>
                            <asp:BoundField DataField="PF" HeaderText="AF">
                                <ItemStyle BackColor="#FFC6C6" />
                            </asp:BoundField>
                            <asp:BoundField DataField="AF" HeaderText="SG">
                                <ItemStyle BackColor="#FFC6C6" />
                            </asp:BoundField>
                            <asp:BoundField DataField="SPORTS" HeaderText="SPORTS">
                                <ItemStyle BackColor="#FFC6C6" />
                            </asp:BoundField>
                            <asp:BoundField DataField="DEV" HeaderText="CDF">
                                <ItemStyle BackColor="#FFC6C6" />
                            </asp:BoundField>
                            <asp:BoundField DataField="PBF" HeaderText="PBF">
                                <ItemStyle BackColor="#FFC6C6" />
                            </asp:BoundField>
                            <asp:BoundField DataField="CR" HeaderText="CR">
                                <ItemStyle BackColor="#FFC6C6" />
                            </asp:BoundField>
                            <asp:BoundField DataField="LIB" HeaderText="PGLIB">
                                <ItemStyle BackColor="#FFC6C6" />
                            </asp:BoundField>
                            <asp:BoundField DataField="PWF" HeaderText="REF">
                                <ItemStyle BackColor="#FFC6C6" />
                            </asp:BoundField>
                            <asp:BoundField DataField="ID" HeaderText="ID">
                                <ItemStyle BackColor="#FFC6C6" />
                            </asp:BoundField>
                            <asp:BoundField DataField="CYC" HeaderText="CYC">
                                <ItemStyle BackColor="#FFC6C6" />
                            </asp:BoundField>
                            <asp:BoundField DataField="IEF" HeaderText="IEF">
                                <ItemStyle BackColor="#FFC6C6" />
                            </asp:BoundField>
                            <asp:BoundField DataField="CM" HeaderText="CM">
                                <ItemStyle BackColor="#FFC6C6" />
                            </asp:BoundField>
                            <asp:BoundField DataField="PW" HeaderText="PWF">
                                <ItemStyle BackColor="#FFC6C6" />
                            </asp:BoundField>
                            <asp:BoundField DataField="REDCROSS" HeaderText="REDCROSS">
                                <ItemStyle BackColor="#FFC6C6" />
                            </asp:BoundField>
                            <asp:BoundField DataField="PROS" HeaderText="PROS">
                                <ItemStyle BackColor="#FFC6C6" />
                            </asp:BoundField>
                            <asp:BoundField DataField="MED" HeaderText="MED">
                                <ItemStyle BackColor="#FFC6C6" />
                            </asp:BoundField>
                            <asp:BoundField DataField="JBS" HeaderText="JBS">
                                <ItemStyle BackColor="#FFD595" />
                            </asp:BoundField>
                            <asp:BoundField DataField="MIGRATION" HeaderText="MIGRATION">
                                <ItemStyle BackColor="#FFC6C6" />
                            </asp:BoundField>
                            <asp:BoundField DataField="SELF" HeaderText="SELF">
                                <ItemStyle BackColor="#CDCDCD" />
                            </asp:BoundField>
                            <asp:BoundField DataField="OTHER" HeaderText="OTHER">
                                <ItemStyle BackColor="#FFC6C6" />
                            </asp:BoundField>
                            <asp:BoundField DataField="PHD" HeaderText="PHD">
                                <ItemStyle BackColor="#FFC6C6" />
                            </asp:BoundField>

                            <%-- Index 27: TOTAL --%>
                            <asp:BoundField DataField="TOTAL" HeaderText="TOTAL" />
                        </Columns>

                        <FooterStyle BackColor="Maroon" ForeColor="White" Font-Bold="true" />
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>




</asp:Content>

