<%@ Page Title="法規名稱" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Fname.aspx.cs" Inherits="Fname" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
    <%:Styles.Render("~/Content/autocomplete") %>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
    	<div class="row align-items-center page-header">
            <div id="title">法規名稱
                <ul class="memo">
                  <li><div>請輸入<span class="highlight">法規名稱關鍵字</span>並按<span class="highlight"> [ 查詢鍵 ] </span></div></li>
                  <li><div>查詢系統每 2周更新，如需查閱最新資料，請點選「<a href="/index.aspx" rel="noopener noreferrer">法規動態</a>」。</div></li>
                </ul>
            </div>
        </div>
        <!--法規名稱內容 開始-->
        <div class="content c-fname">
            <div class="form-group row no-gutters mt-5 mb-3">
                <label for="<%=txtFN.ClientID %>" class="col-sm-4 col-form-label"><span class="mr-3">法規名稱</span>含有：</label>
                <div class="col-sm-6">
                <asp:TextBox ID="txtFN" runat="server" onfocus="theText = this;" placeholder="請輸入法規名稱關鍵字" CssClass="form-control" list="words"></asp:TextBox>
                </div>
            </div>
            <datalist id="words">
              <option value="訂定">訂定
              <option value="施行">施行
              <option value="適用">適用
              <option value="修正">修正
              <option value="廢止">廢止
              <option value="管理">管理
              <option value="規程">規程
              <option value="規則">規則
              <option value="細則">細則
              <option value="辦法">辦法
              <option value="綱要">綱要
              <option value="標準">標準
              <option value="準則">準則
              <option value="授權">授權
              <option value="職權">職權
              <option value="憲法">憲法
              <option value="法律">法律
              <option value="條例">條例
              <option value="村里">村里
              <option value="公告">公告
              <option value="教育">教育
              <option value="自治">自治
              <option value="縣庫">縣庫
              <option value="徵收">徵收
              <option value="新聞">新聞
              <option value="原住民">原住民
              <option value="不再援">不再援
              <option value="都市更新">都市更新
              <option value="公共造產">公共造產
              <option value="北縣政府">北縣政府
              <option value="地方制度">地方制度
              <option value="自治條例">自治條例
              <option value="委辦規則">委辦規則
              <option value="行政規則">行政規則
              <option value="身心障礙">身心障礙
              <option value="空氣污染">空氣污染
              <option value="風景特定區">風景特定區
              <option value="鄉鎮市公所">鄉鎮市公所
            </datalist>
        </div>
        <div class="btnZone">
            <asp:Button ID="btnEXEC" runat="server" Text="查  詢" CssClass="btn my_buttom" OnClick="btnEXEC_Click" />
            <input type="reset" value="清  除" name="CLEAR" class="btn my_buttom" />
            <input type="button" value="說  明" name="HELP" onclick="OpenHelp()" class="btn my_buttom" title="另開新視窗" />
            <input type="hidden" name="CSRFToken" value="" />       
        </div>
        <!--法規名稱內容 結束-->
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
    <%:Scripts.Render("~/bundles/autocomplete") %>
    <script type="text/javascript">
        var theText = null;
        function PasteIt(Fusekey) {
            if (theText != null) {
                j = Fusekey.selectedIndex;
                if (j > 0) {
                    theText.value = Fusekey.options[j].value;
                    Fusekey.selectedIndex = 0;
                }
                theText.focus();
            }
        }
        $(function () {
            $("#<%= txtFN.ClientID %>").autocomplete({
                source: function (request, response) {
                    $.ajax({
                        type: "POST",
                        url: "AutocompleteHandler.ashx",
                        dataType: "json",
                        data: { term: request.term },
                        success: function (data) {
                            response(data);
                        }
                    });
                }
            });
        });
    </script>
</asp:Content>

