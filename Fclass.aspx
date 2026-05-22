<%@ Page Title="法規位階" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Fclass.aspx.cs" Inherits="Fclass" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
    	<div class="row align-items-center page-header">
            <div id="title">法規位階
                <ul class="memo">
                    <li><div>請點選<span class="highlight">位階類別</span>，顯示該位階所有法規</div></li>
                    <li><div>查詢系統每 2周更新，如需查閱最新資料，請點選「<a href="/index.aspx" rel="noopener noreferrer">法規動態</a>」。</div></li>
                </ul>
            </div>
        </div>
        <!--法規位階內容 開始-->
        <div class="content">
            <ul class="fclass">
              <li><a href="Scripts/Query5.aspx?name=A" rel="noopener noreferrer">自治條例</a></li>
              <li><a href="Scripts/Query5.aspx?name=B" rel="noopener noreferrer">自治規則</a></li>
              <li><a href="Scripts/Query5.aspx?name=C" rel="noopener noreferrer">委辦規則</a></li>
              <li><a href="Scripts/Query5.aspx?name=D" rel="noopener noreferrer">行政規則</a></li>
            </ul>
            <div class="memoZone">查詢資料範圍：新北市自治法規與行政規則，測試2026</div>
        </div>
        <!--法規位階內容 結束-->
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
</asp:Content>

