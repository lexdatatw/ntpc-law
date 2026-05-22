<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Su_list02pager.ascx.cs" Inherits="controls_Su_list02pager" %>
<div class="page02" id="pager" runat="server">
    <div class="p-left">查詢結果共計：<asp:Literal ID="lblRecordCount" runat="server"></asp:Literal>筆</div>
    <div class="p-right">
        <asp:HyperLink ID="hlFirst" runat="server" CssClass="btn btn-light">第一頁</asp:HyperLink>
        <asp:HyperLink ID="hlPriv" runat="server" CssClass="btn btn-light">上一頁</asp:HyperLink>
        <asp:HyperLink ID="hlNext" runat="server" CssClass="btn btn-light">下一頁</asp:HyperLink>
        <asp:HyperLink ID="hlLast" runat="server" CssClass="btn btn-light">最後一頁</asp:HyperLink>
        頁次：<span class="highlight"><asp:Literal ID="lblCurrentPage" runat="server"></asp:Literal>/<asp:Literal ID="lblPageCount" runat="server"></asp:Literal></span>
        <span class="pageinfo ml-2">顯示第<asp:DropDownList ID="ddlPage" runat="server"></asp:DropDownList>頁
        <asp:Button ID="btnNext" runat="server" class="my_buttom" Text="送出" OnClick="btnNext_Click" />
        </span>
    </div>
</div>

<asp:Literal ID="litNoData" runat="server" Visible="False" Text="查無資料"></asp:Literal>
<%:Scripts.Render("~/bundles/pager") %>
