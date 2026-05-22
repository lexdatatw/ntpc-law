<%@ Control Language="C#" AutoEventWireup="true" CodeFile="pager.ascx.cs" Inherits="controls_pager" %>
<div class="page">
	<img src="/images/icon_page_left.gif" alt="" width="11" height="11" />
	<span class="pageinfo">
        第
        <asp:Literal ID="lblCurrentPage" runat="server"></asp:Literal>
        頁 / 共
        <asp:Literal ID="lblPageCount" runat="server"></asp:Literal>
        頁
	</span>
    <asp:HyperLink ID="hlFirst" runat="server" CssClass="btn btn-light">第一頁</asp:HyperLink><asp:Literal ID="litInterval1" runat="server"></asp:Literal>
    <asp:HyperLink ID="hlPriv" runat="server" CssClass="btn btn-light">上一頁</asp:HyperLink><asp:Literal ID="litInterval2" runat="server"></asp:Literal>
    <asp:HyperLink ID="hlNext" runat="server" CssClass="btn btn-light">下一頁</asp:HyperLink><asp:Literal ID="litInterval3" runat="server"></asp:Literal>
    <asp:HyperLink ID="hlLast" runat="server" CssClass="btn btn-light">最末頁</asp:HyperLink>
    <img src="/Images/icon_page_right.gif" alt="" width="11" height="11" />
</div>