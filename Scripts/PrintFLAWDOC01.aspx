<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintFLAWDOC01.aspx.cs" Inherits="Scripts_PrintFLAWDOC01" %>

<%@ Register Src="~/controls/printerlawheader.ascx" TagPrefix="uc1" TagName="printerlawheader" %>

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
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    <img src="/images/icon_title.gif" alt="" width="55" height="34" /></td>
                <td><span class="title">查閱內容</span></td>
            </tr>
        </table>
        <div class="divp"></div>
        <table border="0" cellspacing="0" cellpadding="3">
            <uc1:printerlawheader runat="server" ID="printerlawheader" />
            <tr>
                <td colspan="2">
                    <div class="divp"></div>
                </td>
            </tr>
            <tr>
                <td valign="top" nowrap>
                    <pre><asp:Literal ID="litFLNO" runat="server"></asp:Literal></pre>
                </td>
                <td valign="top" align="left"><asp:Literal ID="litFplaFull" runat="server"></asp:Literal><asp:Literal ID="litFLDATA" runat="server"></asp:Literal></td>
            </tr>
        </table>
    </form>
</body>
</html>
