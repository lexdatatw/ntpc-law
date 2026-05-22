<%@ Page Title="網站導覽" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="sitemap.aspx.cs" Inherits="sitemap" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
    	<div class="row align-items-center page-header">
        	<div id="title">網站導覽</div>
        </div>
        <!--網站地圖內容 開始-->
        <div class="content c-map">
        <p>本網站依無障礙網頁設計原則建置，網站的主要內容分為三大區塊：<br />
        1. 上方功能區塊、2. 中央內容區塊、3.下方網站資訊區塊。</p>
        <p>本網站的快速鍵﹝Accesskey﹞設定如下：<p>
        <div class="card hotkey mb-4">
            <div class="card-body">
                <p><strong>Alt+U：</strong>右上方功能區塊，此區塊列有本網站的主要功能連結。</p>
                <p><strong>Alt+C：</strong>中央內容區塊，此區塊為本頁主要內容區。</p>
                <p style="margin-bottom:0;"><strong>Alt+Z：</strong>網站資訊區塊，此區塊列有地址、電話及服務時間。 </p>
            </div>
        </div>
		<p>如果您的瀏覽器是Firefox，快速鍵的使用方法是 Shift+Alt+(快速鍵字母)，例如 Shift+Alt+C會跳至網頁中央區塊，以此類推。</p>
        
       	  <div class="sitemap mt-4">
            	<div class="col-tr">
                    <a href="/index.aspx" rel="noopener noreferrer" class="col-th">1.法規動態</a>
                    <ul class="items col-td">
                        <li>提供新北市政府公布自治條例、自治規則、行政規則與行政函釋之最新訊息。</li>
                        <li>顯示發文日期及訊息摘要，使用者點選訊息摘要，可查看內容。</li>
                    </ul>
                </div>
                <div class="col-tr">
                    <a href="/Level.aspx" rel="noopener noreferrer" class="col-th">2.法規體系</a>
                    <ul class="items col-td">
                        <li>提供點選法規類別，查看該類別所有法規，並可進ㄧ步點選所欲查詢之法規。</li>
                    </ul>
                </div>
                <div class="col-tr">
					<a href="/Fclass.aspx" rel="noopener noreferrer" class="col-th">3.法規位階</a>
                	<ul class="items col-td">
                    	<li>提供點選法規位階，查看該位階所有法規，並可進ㄧ步點選所欲查詢之法規。</li>
                    </ul>
                </div>
                <div class="col-tr">
                	<a href="/Fname.aspx" rel="noopener noreferrer" class="col-th">4.法規名稱</a>
                	<ul class="items col-td">
                    	<li>提供輸入法規名稱部份相鄰字，查詢符合條件之法規。</li>
                    </ul>
                </div>
                <div class="col-tr">
                	<a href="/ncom.aspx" rel="noopener noreferrer" class="col-th">5.綜合查詢</a>
                	<ul class="items col-td">
                    	<li>提供設定查詢條件，輸入法規、司法判解、行政函釋內容部份相鄰字，發文字、號、發文日期區間，查詢符合查詢條件之內容。</li>
                    </ul>
                </div>
                <div class="col-tr">
                	<a href="/Fchange.aspx" rel="noopener noreferrer" class="col-th">6.法規異動</a>
                	<ul class="items col-td">
                    	<li>提供設定發布日期區間，查詢法規異動情形。</li>
                    </ul>
                </div>
                <div class="col-tr">
                	<a href="/drafts.aspx" rel="noopener noreferrer" class="col-th">7.法規草案</a>
                	<ul class="items col-td">
                    	<li>提供新北市政府公布之法規草案預告訊息。</li>
                    	<li>顯示公發布日、類別及訊息摘要，使用者點選訊息摘要，可察看內容。</li>
                    </ul>
                </div>
                <div class="col-tr">
                	<a href="/Su_search01.aspx" rel="noopener noreferrer" class="col-th">8.訴願決定書</a>
                	<ul class="items col-td">
                    	<li>提供設定查詢條件，輸入訴願決定書內容部份相鄰字，發文文號、發文案號、發文日期區間，查詢符合查詢條件之內容。</li>
                    </ul>
                </div>
                <div class="col-tr">
                	<a href="/otherlink.aspx" rel="noopener noreferrer" class="col-th">9.相關網站</a>
                	<ul class="items col-td">
                    	<li>提供相關網站連結。</li>
                    </ul>
                </div>
        </div>
        </div>
        <!--網站地圖內容 結束-->
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
</asp:Content>

