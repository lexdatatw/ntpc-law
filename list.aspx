<%@ Page Title="說明" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="list.aspx.cs" Inherits="list" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
        <div class="row align-items-center page-header">
            <div id="title">說明
                <ul class="memo">
                    <li><div>提供實務見解之法規清單如下：</div></li>
                </ul>
            </div>
        </div>
        <!--說明內容 開始-->
        <div class="content">
            <ul class="level-2">
            	<li><a href="/Scripts/FLAWDAT01.aspx?lncode=1B0000005" rel="noopener noreferrer">行政程序法</a></li>
                <li><a href="/Scripts/FLAWDAT01.aspx?lncode=1B0040004" rel="noopener noreferrer">地方行政機關組織準則</a></li>
                <%--<li><a href="/Scripts/FLAWDAT01.aspx?lncode=1B0040011">臺灣省各縣市政府組織規程準則</a></li>--%>
                <li><a href="/Scripts/FLAWDAT01.aspx?lncode=1B0000028" rel="noopener noreferrer">政府資訊公開法</a></li>
                <%--<li><a href="/Scripts/FLAWDAT01.aspx?lncode=1B0040005">臺灣省政府功能業務與組織調整暫行條例</a></li>--%>
                <%--<li><a href="/Scripts/FLAWDAT01.aspx?lncode=1B0040012">臺灣省鄉鎮縣轄市公所組織規程準則</a></li>--%>
                <li><a href="/Scripts/FLAWDAT01.aspx?lncode=1B0010006" rel="noopener noreferrer">政府採購法</a></li>
                <%--<li><a href="/Scripts/FLAWDAT01.aspx?lncode=1B0040006">臺灣省政府暫行組織規程</a></li>--%>
                <li><a href="/Scripts/FLAWDAT01.aspx?lncode=1B0100008" rel="noopener noreferrer">地方建設基金收支保管及運用辦法</a></li>
                <li><a href="/Scripts/FLAWDAT01.aspx?lncode=1B0040002" rel="noopener noreferrer">地方制度法</a></li>
                <%--<li><a href="/Scripts/FLAWDAT01.aspx?lncode=1B0040009">省縣自治法</a></li>--%>
                <%--<li><a href="/Scripts/FLAWDAT01.aspx?lncode=1B0140002">縣行政人員任用條例</a></li>--%>
                <li><a href="/Scripts/FLAWDAT01.aspx?lncode=1B0040003" rel="noopener noreferrer">地方立法機關組織準則</a></li>
                <%--<li><a href="/Scripts/FLAWDAT01.aspx?lncode=1B0040010">臺灣省各縣市實施地方自治綱要</a></li>--%>
                <%--<li><a href="/Scripts/FLAWDAT01.aspx?lncode=1B0150007">各級地方政府墊付款處理要點</a></li>--%>
            </ul>
        </div>
        <!--說明內容 結束-->
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
</asp:Content>

