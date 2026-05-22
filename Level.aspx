<%@ Page Title="法規體系" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Level.aspx.cs" Inherits="Level" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
    	<div class="row align-items-center page-header">
            <div id="title">法規體系
                <ul class="memo">
                    <li><div>請點選<span class="highlight">法規類別</span>，顯示該類所有法規</div></li>
                    <li><div>查詢系統每 2周更新，如需查閱最新資料，請點選「<a href="/index.aspx">法規動態</a>」。</div></li>
                </ul>
            </div>
        </div>
        <!--法規體系內容 開始-->
        <div class="content">
			<div class="leveltitle">新北市政府主管法規</div>
            <ul class="level">
              <li><a href="Scripts/Query2.aspx?no=C000&amp;name=<%= SafeIO.UrlEncode("組織類") %>" rel="noopener noreferrer">組織類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C002&amp;name=<%= SafeIO.UrlEncode("民政類") %>" rel="noopener noreferrer">民政類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C003&amp;name=<%= SafeIO.UrlEncode("財政類") %>" rel="noopener noreferrer">財政類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C004&amp;name=<%= SafeIO.UrlEncode("經濟發展類") %>" rel="noopener noreferrer">經濟發展類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C005&amp;name=<%= SafeIO.UrlEncode("教育類") %>" rel="noopener noreferrer">教育類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C006&amp;name=<%= SafeIO.UrlEncode("社政類") %>" rel="noopener noreferrer">社政類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C007&amp;name=<%= SafeIO.UrlEncode("農林類") %>" rel="noopener noreferrer">農林類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C009&amp;name=<%= SafeIO.UrlEncode("地政類") %>" rel="noopener noreferrer">地政類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C010&amp;name=<%= SafeIO.UrlEncode("人事類") %>" rel="noopener noreferrer">人事類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C011&amp;name=<%= SafeIO.UrlEncode("主計類") %>" rel="noopener noreferrer">主計類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C012&amp;name=<%= SafeIO.UrlEncode("警政類") %>" rel="noopener noreferrer">警政類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C013&amp;name=<%= SafeIO.UrlEncode("衛生類") %>" rel="noopener noreferrer">衛生類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C015&amp;name=<%= SafeIO.UrlEncode("城鄉發展類") %>" rel="noopener noreferrer">城鄉發展類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C016&amp;name=<%= SafeIO.UrlEncode("研考類") %>" rel="noopener noreferrer">研考類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C017&amp;name=<%= SafeIO.UrlEncode("工務類") %>" rel="noopener noreferrer">工務類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C018&amp;name=<%= SafeIO.UrlEncode("新聞類") %>" rel="noopener noreferrer">新聞類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C019&amp;name=<%= SafeIO.UrlEncode("法制類") %>" rel="noopener noreferrer">法制類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C020&amp;name=<%= SafeIO.UrlEncode("勞工類") %>" rel="noopener noreferrer">勞工類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C021&amp;name=<%= SafeIO.UrlEncode("環境保護類") %>" rel="noopener noreferrer">環境保護類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C022&amp;name=<%= SafeIO.UrlEncode("秘書類") %>" rel="noopener noreferrer">秘書類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C023&amp;name=<%= SafeIO.UrlEncode("交通類") %>" rel="noopener noreferrer">交通類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C024&amp;name=<%= SafeIO.UrlEncode("文化類") %>" rel="noopener noreferrer">文化類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C025&amp;name=<%= SafeIO.UrlEncode("政風類") %>" rel="noopener noreferrer">政風類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C026&amp;name=<%= SafeIO.UrlEncode("消防類") %>" rel="noopener noreferrer">消防類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C027&amp;name=<%= SafeIO.UrlEncode("原住民族行政類") %>" rel="noopener noreferrer">原住民族行政類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C028&amp;name=<%= SafeIO.UrlEncode("水利類") %>" rel="noopener noreferrer">水利類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C029&amp;name=<%= SafeIO.UrlEncode("觀光旅遊類") %>" rel="noopener noreferrer">觀光旅遊類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C030&amp;name=<%= SafeIO.UrlEncode("客家事務類") %>" rel="noopener noreferrer">客家事務類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C031&amp;name=<%= SafeIO.UrlEncode("區政類") %>" rel="noopener noreferrer">區政類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C032&amp;name=<%= SafeIO.UrlEncode("捷運類") %>" rel="noopener noreferrer">捷運類</a></li>
			  <li><a href="Scripts/Query2.aspx?no=C033&amp;name=<%= SafeIO.UrlEncode("青年類") %>" rel="noopener noreferrer">青年類</a></li>
              <li><a href="Scripts/Query2.aspx?no=C034&amp;name=<%= SafeIO.UrlEncode("體育類") %>" rel="noopener noreferrer">體育類</a></li>
            </ul>
            <div class="leveltitle mt-4">地方政府常用法規<a href="list.aspx" class="levelinfo" rel="noopener noreferrer">說明</a></div>
            <ul class="level">
              <li><a href="Scripts/Query2.aspx?no=B000&amp;name=<%= SafeIO.UrlEncode("法制類") %>" rel="noopener noreferrer">法制類</a></li>
              <li><a href="Scripts/Query2.aspx?no=B001&amp;name=<%= SafeIO.UrlEncode("工務類") %>" rel="noopener noreferrer">工務類</a></li>
              <li><a href="Scripts/Query2.aspx?no=B002&amp;name=<%= SafeIO.UrlEncode("社政類") %>" rel="noopener noreferrer">社政類</a></li>
              <li><a href="Scripts/Query2.aspx?no=B003&amp;name=<%= SafeIO.UrlEncode("秘書類") %>" rel="noopener noreferrer">秘書類</a></li>
              <li><a href="Scripts/Query2.aspx?no=B004&amp;name=<%= SafeIO.UrlEncode("民政類") %>" rel="noopener noreferrer">民政類</a></li>
              <li><a href="Scripts/Query2.aspx?no=B005&amp;name=<%= SafeIO.UrlEncode("農林類") %>" rel="noopener noreferrer">農林類</a></li>
              <li><a href="Scripts/Query2.aspx?no=B006&amp;name=<%= SafeIO.UrlEncode("地政類") %>" rel="noopener noreferrer">地政類</a></li>
              <li><a href="Scripts/Query2.aspx?no=B007&amp;name=<%= SafeIO.UrlEncode("城鄉發展類") %>" rel="noopener noreferrer">城鄉發展類</a></li>
              <li><a href="Scripts/Query2.aspx?no=B008&amp;name=<%= SafeIO.UrlEncode("警政類") %>" rel="noopener noreferrer">警政類</a></li>
              <li><a href="Scripts/Query2.aspx?no=B009&amp;name=<%= SafeIO.UrlEncode("消防類") %>" rel="noopener noreferrer">消防類</a></li>
              <li><a href="Scripts/Query2.aspx?no=B010&amp;name=<%= SafeIO.UrlEncode("建設類") %>" rel="noopener noreferrer">建設類</a></li>
              <li><a href="Scripts/Query2.aspx?no=B011&amp;name=<%= SafeIO.UrlEncode("教育類") %>" rel="noopener noreferrer">教育類</a></li>
              <li><a href="Scripts/Query2.aspx?no=B012&amp;name=<%= SafeIO.UrlEncode("文化類") %>" rel="noopener noreferrer">文化類</a></li>
              <li><a href="Scripts/Query2.aspx?no=B013&amp;name=<%= SafeIO.UrlEncode("新聞類") %>" rel="noopener noreferrer">新聞類</a></li>
              <li><a href="Scripts/Query2.aspx?no=B014&amp;name=<%= SafeIO.UrlEncode("人事類") %>" rel="noopener noreferrer">人事類</a></li>
              <li><a href="Scripts/Query2.aspx?no=B015&amp;name=<%= SafeIO.UrlEncode("財政類") %>" rel="noopener noreferrer">財政類</a></li>
              <li><a href="Scripts/Query2.aspx?no=B016&amp;name=<%= SafeIO.UrlEncode("稅捐類") %>" rel="noopener noreferrer">稅捐類</a></li>
              <li><a href="Scripts/Query2.aspx?no=B017&amp;name=<%= SafeIO.UrlEncode("交通類") %>" rel="noopener noreferrer">交通類</a></li>
              <li><a href="Scripts/Query2.aspx?no=B018&amp;name=<%= SafeIO.UrlEncode("勞工類") %>" rel="noopener noreferrer">勞工類</a></li>
              <li><a href="Scripts/Query2.aspx?no=B019&amp;name=<%= SafeIO.UrlEncode("衛生類") %>" rel="noopener noreferrer">衛生類</a></li>
              <li><a href="Scripts/Query2.aspx?no=B020&amp;name=<%= SafeIO.UrlEncode("環境保護類") %>" rel="noopener noreferrer">環境保護類</a></li>
              <li><a href="Scripts/Query2.aspx?no=B021&amp;name=<%= SafeIO.UrlEncode("研考類") %>" rel="noopener noreferrer">研考類</a>　　
              <li><a href="Scripts/Query2.aspx?no=B022&amp;name=<%= SafeIO.UrlEncode("客家事務類") %>" rel="noopener noreferrer">客家事務類</a></li>
              <li><a href="Scripts/Query2.aspx?no=B023&amp;name=<%= SafeIO.UrlEncode("原住民族行政類") %>" rel="noopener noreferrer">原住民族行政類</a></li>
            </ul>
        </div>
        <!--法規體系內容 結束-->
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
</asp:Content>

