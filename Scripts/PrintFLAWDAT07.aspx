<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintFLAWDAT07.aspx.cs" Inherits="Scripts_PrintFLAWDAT07" %>
<%@ Register Src="~/controls/printerlawheader.ascx" TagPrefix="uc1" TagName="printerlawheader" %>

<!DOCTYPE html>
<html lang="zh-Hant-TW">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>法規沿革 -- 列印頁</title>
    <%:Styles.Render("~/Content/print") %>
    <style type="text/css">
        /* 確保標題列齊頭對齊 */
        #mytable th {
            width: 120px;
            text-align: right; /* 靠右對齊，冒號就會齊頭 */
            font-weight: bold;
            white-space: nowrap;
            padding-right: 5px;
            vertical-align: top;
        }
        #mytable td {
            text-align: left;
            vertical-align: top;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td><img src="/images/icon_title.gif" alt="" width="55" height="34" /></td>
                <td><span class="title">法規沿革</span></td>
            </tr>
        </table>
        <div class="divp"></div>
        <table border="0" cellspacing="0" cellpadding="3">
            <uc1:printerlawheader runat="server" ID="printerlawheader" />
        </table>
        <div class="divp"></div>
        <table border="0" cellspacing="0" cellpadding="3" id="mytable" runat="server" style="width: 100%;">
        </table>
    </form>
</body>
</html>