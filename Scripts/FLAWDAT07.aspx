<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="FLAWDAT07.aspx.cs" Inherits="Scripts_FLAWDAT07" %>

<%@ Register Src="~/controls/printer.ascx" TagPrefix="uc1" TagName="printer" %>
<%@ Register Src="~/controls/lawheader.ascx" TagPrefix="uc1" TagName="lawheader" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
        <div class="row align-items-center page-header">
            <div class="col-md-9" id="title">法規沿革</div>
            <div class="col-md-3 btn-tools">
                <uc1:printer runat="server" ID="printer" />
            </div>
        </div>
        <!--法規沿革內容 開始-->
        <div class="content2">
            <table class="my-table">
                <uc1:lawheader runat="server" ID="lawheader" />
                <tr>
                    <th>公布時間：</th>
                    <td>
                        <asp:Literal ID="litLNODATE" runat="server"></asp:Literal></td>
                </tr>
                <tr>
                    <th>
                        <asp:Literal ID="litTitleDATE" runat="server"></asp:Literal></th>
                    <td>
                        <asp:Literal ID="litDATE" runat="server"></asp:Literal></td>
                </tr>
                <tr style="display: none">
                    <th>系統時間：</th>
                    <td>
                        <asp:Literal ID="litLNSDATE" runat="server"></asp:Literal></td>
                </tr>
            </table>
            <div class="mt-3 c-history">
                <asp:Literal ID="litLNSOURCE" runat="server"></asp:Literal>
            </div>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
</asp:Content>

