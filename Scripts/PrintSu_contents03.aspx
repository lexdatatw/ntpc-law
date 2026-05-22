<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintSu_contents03.aspx.cs" Inherits="Scripts_PrintSu_contents03" %>

<!DOCTYPE html>

<html lang="zh-Hant-TW">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>查閱內容</title>
    <%:Styles.Render("~/Content/print") %>
</head>
<body>
<h1 style="display:none;">新北市政府電子法規查詢系統</h1>
    <form id="form1" runat="server">
        <table border="0" align="center" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    <img src="/images/icon_title.gif" alt="" width="55" height="34" /></td>
                <td><span class="title">訴願決定書</span></td>
            </tr>
        </table>
        <table width="610" border="0" align="center">
            <tr valign="top">
                <td width="95" height="22">案　　號：</td>
                <td width="515" align="left">
                    <asp:Literal ID="litEANO" runat="server"></asp:Literal></td>
            </tr>
            <tr valign="top">
                <td height="22">要　　旨：</td>
                <td align="left">
                    <asp:Literal ID="litEDATA" runat="server"></asp:Literal></td>
            </tr>
            <tr valign="top">
                <td height="22">發文日期：</td>
                <td align="left">
                    <asp:Literal ID="litEDATE" runat="server"></asp:Literal></td>
            </tr>
            <tr valign="top" id="trECASE" runat="server">
                <td height="22">發文字號：</td>
                <td align="left">
                    <asp:Literal ID="litECASE" runat="server"></asp:Literal></td>
            </tr>
            <tr valign="top" id="trRelaLaw" runat="server">
                <td>
                    <asp:Literal ID="hlkRelaLawTitle" runat="server" Text="相關法條"></asp:Literal>：
                </td>
                <td align="left">
                    <asp:Literal ID="litRelaLaw" runat="server"></asp:Literal>
                </td>
            </tr>
            <tr valign="top">
                <td height="22">全　　文：</td>
                <td>&nbsp;</td>
            </tr>
            <tr valign="top">
                <td colspan="2" height="22" align="left">
                    <pre><asp:Literal ID="litEFULL" runat="server"></asp:Literal></pre>
                </td>
            </tr>
            <asp:Repeater ID="rptFPE" runat="server" OnItemDataBound="rptFPE_ItemDataBound">
                <ItemTemplate>
                    <tr>
                        <td colspan="2" align="left">相關圖表：<asp:Literal ID="hlkFPE" runat="server"></asp:Literal>
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
    </form>
</body>
</html>
