<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ErrorMsg.aspx.cs" Inherits="ErrorMsg" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" Runat="Server">
    <div id="Law-Content">
	    <div class="row align-items-center page-header">
        	<div id="title">錯誤頁面</div>
        </div>
        <!--內容 開始-->
        <div class="memoZone"><asp:Literal ID="litMsg" runat="server"></asp:Literal></div>
        <!--內容 結束-->
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" Runat="Server">
</asp:Content>

