<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Printnews.aspx.cs" Inherits="Printnews" %>

<!DOCTYPE html>

<html lang="zh-Hant-TW">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>最新法規訊息內容</title>
    <style type="text/css">
        body {
            background-color: #FFFFFF;
        }

        .title {
            font-family: Arial, Helvetica, sans-serif, "微軟正黑體";
            font-size: 1em;
            font-weight: bold;
            color: #333;
            line-height: 20px;
        }
		IMG {vertical-align:baseline;margin:-4px 4px 0 0;}
		a {color:#000; text-decoration:none;}
    </style>
</head>
<body>
<h1 style="display:none;">新北市政府電子法規查詢系統</h1>
    <form id="form1" runat="server">
    <table border="0" align="center" cellpadding="0" cellspacing="0">
            <tr>
                <td width="69">
                    <img src="../Images/icon_title.gif" alt="" width="55" height="34" /></td>
                <td width="881"><span class="title">
                    <asp:Literal ID="litTitle" runat="server" Text="最新動態"></asp:Literal></span></td>
            </tr>
        </table>
        <table border="0" align="center" cellpadding="0" cellspacing="0">
            <tr>
                <td align="left" width="12%" valign="top" style="color:#002F8F; font-weight:bold;">
                    <asp:Literal ID="litPOSTDATE" runat="server"></asp:Literal></td>
                <td width="540" align="left" valign="top" style="color:#0000ff; font-weight:bold;">
                    <asp:Literal ID="litABSTRACT" runat="server"></asp:Literal></td>
            </tr>
        </table>
        <table border="0" align="center" cellpadding="0" cellspacing="0">
            <tr>
                <td align="left" width="615" height="48" style="padding-top:.5em; padding-bottom:.5em;">
                    <asp:Literal ID="litCOMMENT" runat="server"></asp:Literal></td>
            </tr>
            <asp:Repeater ID="rptZFILES" runat="server" OnItemDataBound="rptZFILES_ItemDataBound">
                <ItemTemplate>
                    <tr>
                        <td>
                            <%--<span color="font-weight:bold;">相關圖表：</span><asp:HyperLink ID="hlkFILENAME" runat="server" NavigateUrl="download.ashx?msgid="></asp:HyperLink>--%>
                            <span color="font-weight:bold;">相關圖表：</span><asp:Label id="hlkFILENAME" runat="server" />
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
    </form>
</body>
</html>
