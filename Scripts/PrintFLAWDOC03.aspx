<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintFLAWDOC03.aspx.cs" Inherits="Scripts_PrintFLAWDOC03" %>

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
        <%--司法解釋 --%>
        <asp:Panel ID="plctype" runat="server" Visible="false">
            <table border="0">
                <tr>
                    <td colspan="2" height="30" align="left"><b>司法解釋：</b></td>
                </tr>
                <tr valign="top">
                    <td width="90" height="22">發文單位：</td>
                    <td align="left">司法院</td>
                </tr>
                <tr valign="top">
                    <td height="22">解釋字號：</td>
                    <td align="left">
                        <asp:Literal ID="litCCASE" runat="server"></asp:Literal></td>
                </tr>
                <tr valign="top">
                    <td height="22">解釋日期：</td>
                    <td align="left">
                        <asp:Literal ID="litCDATE" runat="server"></asp:Literal></td>
                </tr>
                <tr valign="top">
                    <td height="22">資料來源：</td>
                    <td align="left">
                        <pre><asp:Literal ID="litCSOURCE" runat="server"></asp:Literal></pre>
                    </td>
                </tr>
                <tr valign="top" id="trCRelaLaw" runat="server">
                    <td>
                        <asp:Literal ID="hlkCRelaLawTitle" runat="server" Text="相關法條"></asp:Literal>：
                    </td>
                    <td align="left">
                        <asp:Literal ID="litCRelaLaw" runat="server"></asp:Literal>
                    </td>
                </tr>
                <tr valign="top" id="trCDATA" runat="server" visible="false">
                    <td height="22">解&nbsp;&nbsp;釋&nbsp;&nbsp;文：</td>
                    <td align="left">
                        <pre><asp:Literal ID="litCDATA" runat="server"></asp:Literal></pre>
                    </td>
                </tr>
                <tr valign="top" id="trCFULL" runat="server" visible="false">
                    <td colspan="2" height="22" align="left">
                        <pre><asp:Literal ID="litCFULL" runat="server"></asp:Literal></pre>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <%--判例裁判--%>
        <asp:Panel ID="pljtype" runat="server" Visible="false">
            <table border="0">
                <tr>
                    <td colspan="2" height="30" align="left"><b>判例裁判：</b></td>
                </tr>
                <tr valign="top">
                    <td width="90" height="22">裁判字號：</td>
                    <td align="left">
                        <asp:Literal ID="litJCASE" runat="server"></asp:Literal></td>
                </tr>
                <tr valign="top">
                    <td height="22">裁判日期：</td>
                    <td align="left">
                        <asp:Literal ID="litJDATE" runat="server"></asp:Literal></td>
                </tr>
                <tr valign="top">
                    <td height="22">資料來源：</td>
                    <td align="left">
                        <pre><asp:Literal ID="litJSOURCE" runat="server"></asp:Literal></pre>
                    </td>
                </tr>
                <tr valign="top" id="trJRelaLaw" runat="server">
                    <td>
                        <asp:Literal ID="hlkJRelaLawTitle" runat="server" Text="相關法條"></asp:Literal>：
                    </td>
                    <td align="left">
                        <asp:Literal ID="litJRelaLaw" runat="server"></asp:Literal>
                    </td>
                </tr>
                <tr valign="top" id="trJDATA" runat="server" visible="false">
                    <td height="22">要　　旨：</td>
                    <td align="left">
                        <pre><asp:Literal ID="litJDATA" runat="server"></asp:Literal></pre>
                    </td>
                </tr>
                <tr valign="top" id="trJEDITNOTE" runat="server" visible="false">
                    <td height="22">編　　註：</td>
                    <td align="left">
                        <pre><asp:Literal ID="litJEDITNOTE" runat="server"></asp:Literal></pre>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <%-- 決議 --%>
        <asp:Panel ID="pldtype" runat="server" Visible="false">
            <table border="0">
                <tr>
                    <td colspan="2" height="30" align="left"><b>決議：</b></td>
                </tr>
                <tr valign="top">
                    <td width="90" height="22">會議次別：</td>
                    <td align="left">
                        <asp:Literal ID="litDMEETING" runat="server"></asp:Literal></td>
                </tr>
                <tr valign="top">
                    <td height="22">會議日期：</td>
                    <td align="left">
                        <asp:Literal ID="litDDATE" runat="server"></asp:Literal></td>
                </tr>
                <tr valign="top">
                    <td height="22">資料來源：</td>
                    <td align="left">
                        <pre><asp:Literal ID="litDSOURCE" runat="server"></asp:Literal></pre>
                    </td>
                </tr>
                <tr valign="top" id="trDRelaLaw" runat="server">
                    <td>
                        <asp:Literal ID="hlkDRelaLawTitle" runat="server" Text="相關法條"></asp:Literal>：
                    </td>
                    <td align="left">
                        <asp:Literal ID="litDRelaLaw" runat="server"></asp:Literal>
                    </td>
                </tr>
                <tr valign="top" id="trDDATA" runat="server" visible="false">
                    <td height="22">決　　議：</td>
                    <td align="left">
                        <pre><asp:Literal ID="litDDATA" runat="server"></asp:Literal></pre>
                    </td>
                </tr>
                <tr valign="top" id="trDFULL" runat="server" visible="false">
                    <td colspan="2" height="22" align="left">
                        <pre><asp:Literal ID="litDFULL" runat="server"></asp:Literal></pre>
                    </td>
                </tr>
                <tr valign="top" id="trDEDITNOTE" runat="server" visible="false">
                    <td height="22">編　　註：</td>
                    <td align="left">
                        <pre><asp:Literal ID="litDEDITNOTE" runat="server"></asp:Literal></pre>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <%-- 法律問題 --%>
        <asp:Panel ID="plqtype" runat="server" Visible="false">
            <table border="0" cellpadding="0" cellspacing="2">
                <tr>
                    <td colspan="2" height="30" valign="top"><b>法律問題：</b></td>
                </tr>
                <tr valign="top">
                    <td width="110" height="22">發文字號：</td>
                    <td align="left">
                        <asp:Literal ID="litQWORD" runat="server"></asp:Literal></td>
                </tr>
                <tr valign="top">
                    <td height="22">發文日期：</td>
                    <td align="left">
                        <asp:Literal ID="litQDATE" runat="server"></asp:Literal></td>
                </tr>
                <tr valign="top">
                    <td height="22">座談機關：</td>
                    <td align="left">
                        <asp:Literal ID="litQUNIT" runat="server"></asp:Literal></td>
                </tr>
                <tr valign="top">
                    <td height="22">資料來源：</td>
                    <td align="left">
                        <pre><asp:Literal ID="litQSOURCE" runat="server"></asp:Literal></pre>
                    </td>
                </tr>
                <tr valign="top" id="trQRelaLaw" runat="server">
                    <td>
                        <asp:Literal ID="hlkQRelaLawTitle" runat="server" Text="相關法條"></asp:Literal>：
                    </td>
                    <td align="left">
                        <asp:Literal ID="litQRelaLaw" runat="server"></asp:Literal>
                    </td>
                </tr>
                <tr valign="top" id="trQFULL" runat="server" visible="false">
                    <td colspan="2" height="22" align="left">
                        <pre><asp:Literal ID="litQFULL" runat="server"></asp:Literal></pre>
                    </td>
                </tr>
                <tr valign="top" id="trQEDITNOTE" runat="server" visible="false">
                    <td height="22">編　　註：</td>
                    <td align="left">
                        <pre><asp:Literal ID="litQEDITNOTE" runat="server"></asp:Literal></pre>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <%-- 行政函釋 --%>
        <asp:Panel ID="pletype" runat="server" Visible="false">
            <table border="0">
                <tr>
                    <td colspan="2" height="30" align="left"><b>行政函釋：</b></td>
                </tr>
                <tr valign="top">
                    <td width="90" height="22">發文單位：</td>
                    <td width="560" align="left">
                        <asp:Literal ID="litEUNIT" runat="server"></asp:Literal></td>
                </tr>
                <tr valign="top">
                    <td height="22">發文字號：</td>
                    <td align="left">
                        <asp:Literal ID="litECASE" runat="server"></asp:Literal></td>
                </tr>
                <tr valign="top">
                    <td height="22">發文日期：</td>
                    <td align="left">
                        <asp:Literal ID="litEDATE" runat="server"></asp:Literal></td>
                </tr>
                <tr valign="top">
                    <td height="22">資料來源：</td>
                    <td align="left">
                        <pre><asp:Literal ID="litESOURCE" runat="server"></asp:Literal></pre>
                    </td>
                </tr>
                <tr valign="top" id="trERelaLaw" runat="server">
                    <td>
                        <asp:Literal ID="hlkERelaLawTitle" runat="server" Text="相關法條"></asp:Literal>：
                    </td>
                    <td align="left">
                        <asp:Literal ID="litERelaLaw" runat="server"></asp:Literal>
                    </td>
                </tr>
                <tr id="trEDATA" runat="server" valign="top">
                    <td height="22">要　　旨：</td>
                    <td align="left">
                        <pre><asp:Literal ID="litEDATA" runat="server"></asp:Literal></pre>
                    </td>
                </tr>
                <tr valign="top">
                    <td colspan="2" height="22" align="left">
                        <pre><asp:Literal ID="litEFULL" runat="server"></asp:Literal></pre>
                    </td>
                </tr>
                <tr valign="top" id="trEEDITNOTE" runat="server" visible="false">
                    <td height="22">編　　註：</td>
                    <td align="left">
                        <pre><asp:Literal ID="litEEDITNOTE" runat="server"></asp:Literal></pre>
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </form>
</body>
</html>
