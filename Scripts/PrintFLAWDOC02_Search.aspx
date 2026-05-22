<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintFLAWDOC02_Search.aspx.cs" Inherits="Scripts_PrintFLAWDOC02_Search" %>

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
        <table border="0" cellspacing="0" cellpadding="3">
            <tr>
                <td>
                    <img src="/images/icon_title.gif" alt="" width="55" height="34" /></td>
                <td><span class="title">查閱內容</span></td>
            </tr>
        </table>
        <div class="divp"></div>
        <%-- 司法解釋 --%>
        <asp:Repeater ID="rptC" runat="server" OnItemDataBound="rptC_ItemDataBound">
            <HeaderTemplate>
                <table border="0" cellspacing="0" cellpadding="3">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td valign="top" width="30" nowrap="nowrap">
                        <asp:Literal ID="litRowNo" runat="server"></asp:Literal></td>
                    <td valign="top" width="90" nowrap="nowrap">解釋字號：</td>
                    <td align="left">
                        <asp:Literal ID="litTitle" runat="server"></asp:Literal>
                    </td>
                </tr>
                <tr>
                    <td valign="top">&nbsp;</td>
                    <td valign="top" nowrap="nowrap">解&nbsp;釋&nbsp;文：</td>
                    <td valign="top" align="left">
                        <div align="left">
                            <asp:Literal ID="litCDATA" runat="server"></asp:Literal>
                        </div>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <%-- 判例裁判 --%>
        <asp:Repeater ID="rptJ" runat="server" OnItemDataBound="rptJ_ItemDataBound">
            <HeaderTemplate>
                <table border="0" cellspacing="0" cellpadding="3">
            </HeaderTemplate>
            <ItemTemplate>
                <%--判例、裁判--%>
                <tr>
                    <td valign="top" width="30" nowrap="nowrap">
                        <asp:Literal ID="litRowNo" runat="server"></asp:Literal></td>
                    <td valign="top" width="90" nowrap="nowrap">裁判字號：</td>
                    <td align="left">
                        <asp:Literal ID="litTitle" runat="server"></asp:Literal></td>
                </tr>
                <tr>
                    <td valign="top" nowrap="nowrap">&nbsp;</td>
                    <td valign="top" nowrap="nowrap">要　　旨：</td>
                    <td valign="top" align="left">
                        <asp:Literal ID="litJDATA" runat="server"></asp:Literal>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <%-- 決議 --%>
        <asp:Repeater ID="rptD" runat="server" OnItemDataBound="rptD_ItemDataBound">
            <HeaderTemplate>
                <table border="0" cellspacing="0" cellpadding="3">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td valign="top" width="30" nowrap="nowrap">
                        <asp:Literal ID="litRowNo" runat="server"></asp:Literal></td>
                    <td valign="top" width="90" nowrap="nowrap">會議次別：</td>
                    <td align="left">
                        <asp:Literal ID="litTitle" runat="server"></asp:Literal>
                    </td>
                </tr>
                <tr>
                    <td valign="top" nowrap="nowrap">&nbsp;</td>
                    <td valign="top" nowrap="nowrap">決　　議：</td>
                    <td valign="top" align="left">
                        <asp:Literal ID="litDDATA" runat="server"></asp:Literal>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <%-- 法律問題 --%>
        <asp:Repeater ID="rptQ" runat="server" OnItemDataBound="rptQ_ItemDataBound">
            <HeaderTemplate>
                <table border="0" cellspacing="0" cellpadding="3">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td valign="top" width="30" nowrap="nowrap">
                        <asp:Literal ID="litRowNo" runat="server"></asp:Literal></td>
                    <td valign="top" width="90" nowrap="nowrap">發文字號：</td>
                    <td align="left">
                        <asp:Literal ID="litTitle" runat="server"></asp:Literal>
                    </td>
                </tr>
                <tr>
                    <td valign="top" nowrap="nowrap">&nbsp;</td>
                    <td valign="top" nowrap="nowrap">法律問題：</td>
                    <td valign="top" align="left">
                        <asp:Literal ID="litQDATA" runat="server"></asp:Literal>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <%-- 行政函釋 --%>
        <asp:Repeater ID="rptE" runat="server" OnItemDataBound="rptE_ItemDataBound">
            <HeaderTemplate>
                <table border="0" cellspacing="0" cellpadding="3">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td valign="top" width="30" nowrap="nowrap">
                        <asp:Literal ID="litRowNo" runat="server"></asp:Literal></td>
                    <td valign="top" width="90" nowrap="nowrap">發文字號：</td>
                    <td align="left">
                        <asp:Literal ID="litTitle" runat="server"></asp:Literal><asp:Image ID="imgFPE" runat="server" />
                    </td>
                </tr>
                <tr id="trEDATA" runat="server">
                    <td valign="top">&nbsp;</td>
                    <td valign="top" nowrap="nowrap">要　　旨：</td>
                    <td valign="top" align="left">
                        <asp:Literal ID="litEDATA" runat="server"></asp:Literal>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
    </form>
</body>
</html>
