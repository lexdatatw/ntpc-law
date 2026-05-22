<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintFLAWDOC02.aspx.cs" Inherits="Scripts_PrintFLAWDOC02" %>

<%@ Register Src="~/controls/printerlawheader.ascx" TagPrefix="uc1" TagName="printerlawheader" %>

<!DOCTYPE html>

<html lang="zh-Hant-TW">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>相關實務見解</title>
    <%:Styles.Render("~/Content/print") %>
</head>
<body>
<h1 style="display:none;">新北市政府電子法規查詢系統</h1>
    <form id="form1" runat="server">
    	<noscript>您的瀏覽器，不支援javascript script語法，恐影響到網頁的閱讀</noscript>
        <table border="0" align="center" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    <img src="/images/icon_title.gif" alt="" width="55" height="34" /></td>
                <td><span class="title">相關實務見解</span></td>
            </tr>
        </table>
        <div class="divp"></div>
        <%-- 司法解釋 --%>
        <asp:Repeater ID="rptC" runat="server" OnItemDataBound="rptC_ItemDataBound">
            <HeaderTemplate>
                <table border="0">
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
                    <td valign="top" nowrap="nowrap" align="left">解&nbsp;釋&nbsp;文：</td>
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
                <table border="0">
                    <tr>
                        <td valign="middle" colspan="3" align="left"><b>
                            <asp:Literal ID="litrtype" runat="server"></asp:Literal>第
                            <asp:Literal ID="litRNO" runat="server"></asp:Literal>
                            條相關裁判</b><div class="divp"></div>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <%--判例、裁判--%>
                <tr>
                    <td valign="top" width="30" nowrap="nowrap">
                        <asp:Literal ID="litRowNo" runat="server"></asp:Literal></td>
                    <td valign="top" width="90" nowrap="nowrap" align="left">裁判字號：</td>
                    <td>
                        <asp:Literal ID="litTitle" runat="server"></asp:Literal></td>
                </tr>
                <tr>
                    <td valign="top" nowrap="nowrap">&nbsp;</td>
                    <td valign="top" nowrap="nowrap" align="left">要　　旨：</td>
                    <td valign="top">
                        <asp:Literal ID="litJDATA" runat="server"></asp:Literal><div class="divp"></div>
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
                <table border="0">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td valign="top" width="30" nowrap="nowrap">
                        <asp:Literal ID="litRowNo" runat="server"></asp:Literal></td>
                    <td valign="top" width="90" nowrap="nowrap">會議次別：</td>
                    <td>
                        <asp:Literal ID="litTitle" runat="server"></asp:Literal>
                    </td>
                </tr>
                <tr>
                    <td valign="top" nowrap="nowrap">&nbsp;</td>
                    <td valign="top" nowrap="nowrap" align="left">決　　議：</td>
                    <td valign="top" align="left">
                        <asp:Literal ID="litDDATA" runat="server"></asp:Literal><div class="divp"></div>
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
                <table border="0">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td valign="top" width="30" nowrap="nowrap">
                        <asp:Literal ID="litRowNo" runat="server"></asp:Literal></td>
                    <td valign="top" width="90" nowrap="nowrap">發文字號：</td>
                    <td>
                        <asp:Literal ID="litTitle" runat="server"></asp:Literal>
                    </td>
                </tr>
                <tr>
                    <td valign="top" nowrap="nowrap">&nbsp;</td>
                    <td valign="top" nowrap="nowrap" align="left">法律問題：</td>
                    <td valign="top">
                        <asp:Literal ID="litQDATA" runat="server"></asp:Literal>
                        <div class="divp"></div>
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
                <table border="0">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td valign="top" width="30" nowrap="nowrap">
                        <asp:Literal ID="litRowNo" runat="server"></asp:Literal></td>
                    <td valign="top" width="90" nowrap="nowrap">發文字號：</td>
                    <td>
                        <asp:Literal ID="litTitle" runat="server"></asp:Literal><asp:Image ID="imgFPE" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td valign="top">&nbsp;</td>
                    <td valign="top" nowrap="nowrap" align="left">要　　旨：</td>
                    <td valign="top">
                        <asp:Literal ID="litEDATA" runat="server"></asp:Literal>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <%-- 訴願決定書 --%>
        <asp:Repeater ID="rptS" runat="server" OnItemDataBound="rptS_ItemDataBound">
            <HeaderTemplate>
                <table width="620" border="0">
                    <tr>
                        <td height="30" width="5%">No.</td>
                        <td width="13%">公布日期</td>
                        <td>標題</td>
                        <td width="15%">案號</td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td valign="top" width="4%" nowrap="nowrap">
                        <asp:Literal ID="litRowNo" runat="server"></asp:Literal></td>
                    <td valign="top">
                        <asp:Literal ID="litEDATE" runat="server"></asp:Literal></td>
                    <td align="left">
                        <pre><asp:Literal ID="litEDATA" runat="server"></asp:Literal><asp:Image ID="imgFPE" runat="server" /></pre>
                    </td>
                    <td valign="top" align="left">
                        <asp:Literal ID="litEANO" runat="server"></asp:Literal></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <%-- 相關法條 --%>
        <asp:Repeater ID="rptL" runat="server" OnItemDataBound="rptL_ItemDataBound">
            <HeaderTemplate>
                <table border="0">
            </HeaderTemplate>
            <ItemTemplate>
                <uc1:printerlawheader runat="server" ID="printerlawheader" />
                <tr>
                    <td colspan="2">
                        <div class="divp"></div>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="15%" nowrap="nowrap" align="left">
                        <pre><asp:Literal ID="litFLNO" runat="server"></asp:Literal></pre>
                    </td>
                    <td valign="top">
                        <asp:Literal ID="litFLDATA" runat="server"></asp:Literal>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                <tr>
                    <td colspan="2">
                        <div class="divp"></div>
                    </td>
                </tr>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <%-- 歷史法條 --%>
        <asp:Repeater ID="rptH" runat="server" OnItemDataBound="rptH_ItemDataBound">
            <HeaderTemplate>
                <table border="0">
                    <uc1:printerlawheader runat="server" ID="printerlawheader" />
                    <tr>
                        <td valign="top" nowrap="nowrap"><b><span style="color:#003366;">現行條文：</span></b></td>
                        <td>
                            <asp:Literal ID="litFLDATA" runat="server"></asp:Literal>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <div align="left">
                                <asp:DropDownList ID="ddlLOTIME" runat="server" onchange="Jump(this)" Visible = "false"></asp:DropDownList>
                            </div>
                        </td>
                    </tr>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td colspan="2" bgcolor="#fdc689">
                        <table width="100%" border="0">
                            <tr>
                                <td width="76%" align="left">
                                    <asp:HyperLink ID="hlkTag" runat="server"></asp:HyperLink>
                                    <asp:Literal ID="litLOTIME" runat="server"></asp:Literal>修正前原條文</td>
                                <td width="24%" align="right">
                                    <asp:HyperLink ID="hlkHome" runat="server" NavigateUrl="#">回頁首</asp:HyperLink></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr bgcolor="#FFFFFF">
                    <td colspan="2" align="left">
                        <asp:Literal ID="litLODATA" runat="server"></asp:Literal>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
                <script type="text/javascript">
                    function Jump(param) {
                        var j = 0;
                        var Text = "";
                        j = param.selectedIndex;
                        Text = param.options[j].value;
                        window.document.location.href = "#" + Text;
                    }
                </script>
            </FooterTemplate>
        </asp:Repeater>
    </form>
</body>
</html>
