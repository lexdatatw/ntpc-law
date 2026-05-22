<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Printindex.aspx.cs" Inherits="Printindex" %>

<!DOCTYPE html>

<html lang="zh-Hant-TW">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
<title>新北市政府電子法規查詢系統</title>
<style type="text/css">
IMG {vertical-align:baseline;margin:-4px 4px 0 0;}
</style>
</head>
<body>
<h1 style="display:none;">新北市政府電子法規查詢系統</h1>
    <form id="form1" runat="server">
        <asp:Panel ID="pnlNoData" runat="server" Visible="False">
            <table class="tab-News" style="margin-top: 10px;">
            	<thead>
                	<tr>
                        <th scope="col" width="10%">公(發)布日</th>
                        <th scope="col" width="10%" class="line">類　別</th>
                        <th scope="col" align="left">摘　　　要</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td scope="row" align="center" colspan="3"><span class="tab-nodata">目前無資料</span></td>
                    </tr>
                </tbody>
            </table>
        </asp:Panel>
        <asp:Repeater ID="rptNews" runat="server" OnItemDataBound="rptNews_ItemDataBound">
            <HeaderTemplate>
                <table class="tab-News" style="margin-top: 10px;">
                	<thead>
                    	<tr>
                            <th width="10%">公(發)布日</th>
                            <th width="10%">類別</th>
                            <th align="left">摘要</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr valign="top">
                    <td align="center" valign="top" class="date">
                        <asp:Literal ID="litPOSTDATE" runat="server"></asp:Literal></td>
                    <td align="center" valign="top" nowrap="nowrap">
                        <asp:Literal ID="litCLASS" runat="server"></asp:Literal></td>
                    <td width="76%" align="left" valign="top">
                        <asp:Image ID="imgFID" runat="server"/><asp:Literal ID="litABSTRACT" runat="server"></asp:Literal></td>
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
