<%@ Control Language="C#" AutoEventWireup="true" CodeFile="pagerFLAWDOC02_SearchButtom.ascx.cs" Inherits="controls_pagerFLAWDOC02_SearchButtom" %>
<div class="page02 page02-buttom">
    <div class="p-right">
		<asp:HyperLink ID="hlFirst" runat="server" CssClass="btn btn-light">第一頁</asp:HyperLink><asp:Literal ID="litInterval1" runat="server" Text="  "></asp:Literal>
        <asp:HyperLink ID="hlPriv" runat="server" CssClass="btn btn-light">上一頁</asp:HyperLink><asp:Literal ID="litInterval2" runat="server" Text="  "></asp:Literal>
        <asp:HyperLink ID="hlNext" runat="server" CssClass="btn btn-light">下一頁</asp:HyperLink><asp:Literal ID="litInterval3" runat="server" Text="  "></asp:Literal>
        <asp:HyperLink ID="hlLast" runat="server" CssClass="btn btn-light">最後一頁</asp:HyperLink>
        頁次：<span class="highlight"><asp:Literal ID="lblCurrentPage" runat="server"></asp:Literal>/<asp:Literal ID="lblPageCount" runat="server"></asp:Literal></span>
    </div>
</div>
