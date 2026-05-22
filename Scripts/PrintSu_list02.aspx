<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintSu_list02.aspx.cs" Inherits="Scripts_PrintSu_list02" %>

<!DOCTYPE html>

<html lang="zh-Hant-TW">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>訴願決定書查詢結果</title>
    <%:Styles.Render("~/Content/print") %>
</head>
<body>
<h1 style="display:none;">新北市政府電子法規查詢系統</h1>
    <form id="form1" runat="server">
        <table border="0" align="center" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    <img src="/images/icon_title.gif" alt="" width="55" height="34" /></td>
                <td><span class="title">查詢內容</span></td>
            </tr>
        </table>
        <asp:Repeater ID="rptAppeal" runat="server" OnItemDataBound="rptAppeal_ItemDataBound">
            <HeaderTemplate>
                <table border="0" cellspacing="0" cellpadding="0" align="center">
                    <tbody>
                        <tr>
                            <td height="30" width="35" align="center">No.</td>
                            <td width="100" align="center">公布日期</td>
                            <td width="500">標題</td>
                            <td width="100" align="center">案號</td>
                        </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td align="center" valign="top" nowrap="nowrap">
                        <asp:Literal ID="litRowNo" runat="server"></asp:Literal></td>
                    <td align="center" valign="top" nowrap="nowrap" class="date">
                        <asp:Literal ID="litEDATE" runat="server"></asp:Literal></td>
                    <td align="left" valign="top">
                        <asp:Literal ID="litEDATA" runat="server"></asp:Literal></td>
                    <td align="center" valign="top">
                        <asp:Literal ID="litEANO" runat="server"></asp:Literal></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </tbody>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </form>
</body>
</html>
