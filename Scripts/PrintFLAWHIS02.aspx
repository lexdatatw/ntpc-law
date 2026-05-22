<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintFLAWHIS02.aspx.cs" Inherits="Scripts_PrintFLAWHIS02" %>

<%@ Register Src="~/controls/printerlawheader.ascx" TagPrefix="uc1" TagName="printerlawheader" %>

<!DOCTYPE html>

<html lang="zh-Hant-TW">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>相關法條</title>
    <%:Styles.Render("~/Content/print") %>
</head>
<body>
<h1 style="display:none;">新北市政府電子法規查詢系統</h1>
    <form id="form1" runat="server">
        <table border="0" align="center" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    <img src="/images/icon_title.gif" alt="" width="55" height="34" /></td>
                <td><span class="title">相關法條</span></td>
            </tr>
        </table>
        <table border="0">
            <asp:Repeater ID="rptList" runat="server" OnItemDataBound="rptList_ItemDataBound">
                <ItemTemplate>
                    <uc1:printerlawheader runat="server" ID="printerlawheader" />
                    <tr>
                        <td valign="top" align="left">
                            <pre><asp:Literal ID="hlkFLNO" runat="server"></asp:Literal></pre>
                        </td>
                        <td valign="top" align="left">
                            <asp:Literal ID="litFLDATA" runat="server"></asp:Literal>
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
    </form>
</body>
</html>
