<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ONewsPrint.aspx.cs" Inherits="ONewsPrint" %>

<!DOCTYPE html>

<html lang="zh-Hant-TW">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>法規異動通報報表</title>
<style type="text/css">
IMG {vertical-align:baseline;margin:-4px 4px 0 0;}
</style>
</head>
<body>
<h1 style="display:none;">新北市政府電子法規查詢系統</h1>
    <form id="form1" runat="server">
        <br />
        <table border="1" cellspacing="0" cellpadding="5" align="center" bgcolor="#666666" width="700">
            <tr>
                <td bgcolor="#FFFFFF">登錄日期：<asp:TextBox ID="txtRDateS" runat="server" MaxLength="7" Columns="5"></asp:TextBox>至
                    <asp:TextBox ID="txtRDateE" runat="server" MaxLength="7" Columns="5"></asp:TextBox>（民國，如：1010101）
                    <asp:Button ID="btnSearch" runat="server" Text="查  詢" OnClick="btnSearch_Click" />
                </td>
            </tr>
        </table>
        <table border="1" cellspacing="0" cellpadding="5" align="center" bgcolor="#666666" width="700">
            <tr>
                <td height="33" align="center" bgcolor="#ffffff"><b>
                    <asp:Literal ID="litRDate" runat="server"></asp:Literal></b></td>
            </tr>
            <tr>
                <td bgcolor="#FFFFFF" valign="middle">
                    <div style="float: left"><b>最新通報訊息(範圍: 全部,依公發布日排序)</b></div>
                    <div style="float: right"><b><asp:Literal ID="litCount" runat="server" Text="共 0 筆"></asp:Literal></b></div>
                </td>
            </tr>
        </table>
        <table width="700" border="1" cellspacing="0" cellpadding="5" align="center">
            <tr>
                <td height="100">
                    <asp:Panel ID="pnlNoData" runat="server" HorizontalAlign="Center" Visible="False">無最新訊息資料</asp:Panel>
                    <asp:Repeater ID="rptList" runat="server" OnItemDataBound="rptList_ItemDataBound">
                        <HeaderTemplate>
                            <table width="687" border="0" cellspacing="0" align="center" cellpadding="3">
                                <tr valign="top">
                                    <td width="10" height="25">
                                        <div align="center">序</div>
                                    </td>
                                    <td width="60" height="25">
                                        <div align="center">公發布日</div>
                                    </td>
                                    <td width="70" height="25">
                                        <div align="center">類　　別</div>
                                    </td>
                                    <td width="96" height="25">
                                        <div align="center">法規體系</div>
                                    </td>
                                    <td width="270" height="25">
                                        <div align="left">摘要</div>
                                    </td>
                                    <td width="70" height="25">
                                        <div align="center">發布單位</div>
                                    </td>
                                    <td width="60" height="25">
                                        <div align="center">登錄日期</div>
                                    </td>
                                </tr>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr valign="top">
                                <td width="10"><asp:Literal ID="litRowNo" runat="server"></asp:Literal>.</td>
                                <td width="60" height="25" align="center"><asp:Literal ID="litPOSTDATE" runat="server"></asp:Literal></td>
                                <td width="70" height="25" align="center"><asp:Literal ID="litCLASS" runat="server"></asp:Literal></td>
                                <td width="96" height="25" align="center"><asp:Literal ID="litLEVELNAME" runat="server"></asp:Literal></td>
                                <td width="270" height="25" align="left"><asp:Literal ID="litABSTRACT" runat="server"></asp:Literal></td>
                                <td width="70" height="25" align="center"><asp:Literal ID="litNAME" runat="server"></asp:Literal></td>
                                <td width="60" height="25" align="center"><asp:Literal ID="litRDATE" runat="server"></asp:Literal></td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </table>
                        </FooterTemplate>
                    </asp:Repeater>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
