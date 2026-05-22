<%@ Page Title="查閱內容" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="FLAWDOC01.aspx.cs" Inherits="Scripts_FLAWDOC01" %>

<%@ Register Src="~/controls/printer.ascx" TagPrefix="uc1" TagName="printer" %>
<%@ Register Src="~/controls/lawheader.ascx" TagPrefix="uc1" TagName="lawheader" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
    	<div class="row align-items-center page-header">
        	<div class="col-md-9" id="title">查閱內容</div>
            <div class="col-md-3 btn-tools">
                <uc1:printer runat="server" ID="printer" />
            </div>
        </div>
        <!--查詢內容 開始-->
        <div class="content2">
        <table class="my-table">
            <uc1:lawheader runat="server" ID="lawheader" />
        </table>
        <table class="my-table tab-law-s">
            <tr>
                <td class="col-th"><asp:Literal ID="litFLNO" runat="server"></asp:Literal></td>
                <td class="col-td">
                    <asp:Literal ID="litFplaFull" runat="server"></asp:Literal>
                    <asp:Literal ID="litFLDATA" runat="server"></asp:Literal>
                </td>
            </tr>
        </table>
        <div class="search-menu law-menu">
            <asp:HyperLink ID="hlkC" runat="server" NavigateUrl="FLAWDOC02.aspx" Enabled="False">司法解釋</asp:HyperLink>
            <asp:HyperLink ID="hlkJ1" runat="server" NavigateUrl="FLAWDOC02.aspx" Enabled="False">判例</asp:HyperLink>
            <asp:HyperLink ID="hlkJ2" runat="server" NavigateUrl="FLAWDOC02.aspx" Enabled="False">裁判</asp:HyperLink>
            <asp:HyperLink ID="hlkD" runat="server" NavigateUrl="FLAWDOC02.aspx" Enabled="False">決議</asp:HyperLink>
            <asp:HyperLink ID="hlkQ" runat="server" NavigateUrl="FLAWDOC02.aspx" Enabled="False">法律問題</asp:HyperLink>
            <asp:HyperLink ID="hlkE" runat="server" NavigateUrl="FLAWDOC02.aspx" Enabled="False">行政函釋</asp:HyperLink>
            <asp:HyperLink ID="hlkS" runat="server" NavigateUrl="FLAWDOC02.aspx" Enabled="False">訴願決定書</asp:HyperLink>
            <asp:HyperLink ID="hlkL" runat="server" NavigateUrl="FLAWDOC02.aspx" Enabled="False">相關法條</asp:HyperLink>
            <asp:HyperLink ID="hlkH" runat="server" NavigateUrl="FLAWDOC02.aspx" Enabled="False">歷史法條</asp:HyperLink>
        </div>
        <table class="my-table" id="tableFile" runat="server" visible="false"></table>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
</asp:Content>

