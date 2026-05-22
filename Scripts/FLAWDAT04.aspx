<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="FLAWDAT04.aspx.cs" Inherits="Scripts_FLAWDAT04" %>

<%@ Register Src="~/controls/lawheader.ascx" TagPrefix="uc1" TagName="lawheader" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
    	<div class="row align-items-center page-header">
        	<div id="title">條文檢索</div>
        </div>
        <!--內容 開始-->
        <!--條文檢索內容 開始-->
        <div class="content2">
        <table class="my-table">
            <uc1:lawheader runat="server" ID="lawheader" />
        </table>
        
        <div class="row no-gutters justify-content-center mt-3 div-qry">
            <div class="col-sm-9">
                <div class="input-group mb-2">
                    <div class="input-group-prepend">
                      <div class="input-group-text"><label for="<%=txtK1.ClientID %>" class="col-form-label">內容含有：</label></div>
                    </div>
                    <asp:TextBox ID="txtK1" runat="server" onfocus="theText = this;" CssClass="form-control" list="words"></asp:TextBox>
                </div>
                <div class="input-group mb-2">
                    <div class="input-group-prepend">
                      <div class="input-group-text"><label for="<%=txtK2.ClientID %>" class="col-form-label"><span style="margin-right:2em;">且</span>含：</label></div>
                    </div>
                    <asp:TextBox ID="txtK2" runat="server" onfocus="theText = this;" CssClass="form-control" list="words"></asp:TextBox>
                </div>
                <div class="input-group mb-2">
                    <div class="input-group-prepend">
                      <div class="input-group-text"><label for="<%=txtK3.ClientID %>" class="col-form-label">或：</label></div>
                    </div>
                    <asp:TextBox ID="txtK3" runat="server" onfocus="theText = this;" CssClass="form-control" list="words"></asp:TextBox>
                </div>
                <div class="input-group mb-2">
                    <div class="input-group-prepend">
                      <div class="input-group-text"><label for="<%=txtK4.ClientID %>" class="col-form-label"><span style="margin-right:2em;">不</span>含：</label></div>
                    </div>
                    <asp:TextBox ID="txtK4" runat="server" onfocus="theText = this;" CssClass="form-control" list="words"></asp:TextBox>
                </div>
            </div>
        </div>
                    
        <div class="btnZone">
            <input type="hidden" name="no" value="1" />
            <asp:Button ID="btnEXEC2" runat="server" Text="查  詢" CssClass="btn my_buttom" OnClick="btnEXEC2_Click" />
            <input type="reset" value="清  除" name="CLEAR2" class="btn my_buttom" />
            <input type="button" value="說  明" name="HELP2" class="btn my_buttom" onclick="OpenHelp()" title="另開新視窗" />
            <input type="hidden" name="CSRFToken" value="" />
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
    </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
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
    </script>
</asp:Content>

