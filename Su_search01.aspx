<%@ Page Title="訴願決定書" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Su_search01.aspx.cs" Inherits="Su_search01" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
    	<div class="row align-items-center page-header">
        	<div id="title">訴願決定書
                <ul class="memo">
                    <li><div>輸入<span class="highlight">查詢條件</span>後按下 <span class="highlight">[ 查詢鍵 ]</span></div></li>
                </ul>
            </div>
        </div>
        <!--訴願決定書內容 開始-->
        <div class="content c-su">
        <table class="tab-qry">
            <tr>
                <th>檢索字詞：</th>
                <td>
                	<div class="row no-gutters">
                        <div class="col-sm-9">
                        	<div class="input-group mb-2">
                                <div class="input-group-prepend">
                                  <div class="input-group-text"><label for="<%=K1.ClientID %>" class="col-form-label">含有</label></div>
                                </div>
                                <asp:TextBox ID="K1" runat="server" onfocus="theText = this;" CssClass="form-control" list="words"></asp:TextBox>
                            </div>
                        	<div class="input-group mb-2">
                                <div class="input-group-prepend">
                                  <div class="input-group-text"><label for="<%=K2.ClientID %>" class="col-form-label">且含</label></div>
                                </div>
                                <asp:TextBox ID="K2" runat="server" onfocus="theText = this;" CssClass="form-control" list="words"></asp:TextBox>
                            </div>
                            <div class="input-group mb-2">
                                <div class="input-group-prepend">
                                  <div class="input-group-text"><label for="<%=K3.ClientID %>" class="col-form-label">或</label></div>
                                </div>
                                <asp:TextBox ID="K3" runat="server" onfocus="theText = this;" CssClass="form-control" list="words"></asp:TextBox>
                            </div>
                            <div class="input-group mb-2">
                                <div class="input-group-prepend">
                                  <div class="input-group-text"><label for="<%=K4.ClientID %>" class="col-form-label">不含</label></div>
                                </div>
                                <asp:TextBox ID="K4" runat="server" onfocus="theText = this;" CssClass="form-control" list="words"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </td>
            </tr>
            <tr class="q-nowrap q-no">
                <th><span style="padding-right:2em;">文</span>號：</th>
                <td>
                	<div class="row no-gutters">
                    	<div class="col-sm-3"><asp:TextBox ID="N1" runat="server" onfocus="theText = this;" CssClass="form-control"></asp:TextBox></div>
                        <label for="<%=N1.ClientID %>" class="col-sm-1 col-form-label text-center">字</label>
                        <div class="col-sm-3"><asp:TextBox ID="N2" runat="server" onfocus="theText = this;" CssClass="form-control"></asp:TextBox></div>
                        <label for="<%=N2.ClientID %>" class="col-sm-1 col-form-label text-center">號</label>
                    </div>
                </td>
            </tr>
            <tr class="q-nowrap q-no">
                <th><label for="<%=EANO.ClientID %>"><span style="padding-right:2em;">案</span>號：</label></th>
                <td>
                	<div class="row no-gutters">
                    	<div class="col-sm-3"><asp:TextBox ID="EANO" runat="server" onfocus="theText = this;" CssClass="form-control"></asp:TextBox></div>
                    </div>
                </td>
            </tr>
            <tr class="q-nowrap q-date">
                <th><span style="padding-right:2em;">期</span>間：</th>
                <td>
                <div class="row no-gutters mb-2">
                	<div class="col-sm-1 col-form-label text-center">自</div>
                    <div class="col-sm-2"><asp:DropDownList ID="Y1" runat="server" CssClass="custom-select" onchange="Y1change();" title="開始日期的年度"></asp:DropDownList><asp:HiddenField ID="hfldY1" runat="server" /></div>
                    <label for="<%=Y1.ClientID %>" class="col-sm-1 col-form-label text-center">年</label>
                    <div class="col-sm-2"><asp:DropDownList ID="M1" runat="server" CssClass="custom-select" onchange="M1change();" title="開始日期的月份"></asp:DropDownList><asp:HiddenField ID="hfldM1" runat="server" /></div>
                    <label for="<%=M1.ClientID %>" class="col-sm-1 col-form-label text-center">月</label>
                    <div class="col-sm-2"><asp:DropDownList ID="D1" runat="server" CssClass="custom-select" onchange="D1change();" title="開始日期的日"></asp:DropDownList><asp:HiddenField ID="hfldD1" runat="server" /></div>
                    <label for="<%=D1.ClientID %>" class="col-sm-1 col-form-label text-center">日</label>
                </div>
                <div class="row no-gutters">
                	<div class="col-sm-1 col-form-label text-center">至</div>
                    <div class="col-sm-2"><asp:DropDownList ID="Y2" runat="server" CssClass="custom-select" onchange="Y2change();" title="結束日期的年度"></asp:DropDownList><asp:HiddenField ID="hfldY2" runat="server" /></div>
                    <label for="<%=Y2.ClientID %>" class="col-sm-1 col-form-label text-center">年</label>
                    <div class="col-sm-2"><asp:DropDownList ID="M2" runat="server" CssClass="custom-select" onchange="M2change();" title="結束日期的月份"></asp:DropDownList><asp:HiddenField ID="hfldM2" runat="server" /></div>
                    <label for="<%=M2.ClientID %>" class="col-sm-1 col-form-label text-center">月</label> 
                    <div class="col-sm-2"><asp:DropDownList ID="D2" runat="server" CssClass="custom-select" onchange="D2change();" title="結束日期的日"></asp:DropDownList><asp:HiddenField ID="hfldD2" runat="server" /></div>
                    <label for="<%=D2.ClientID %>" class="col-sm-1 col-form-label text-center">日</label>
                </div>
                </td>
            </tr>
        </table>
        <datalist id="words">
            <option value="廢棄物清理">廢棄物清理  
            <option value="水污染">水污染  
            <option value="空氣污染">空氣污染  
            <option value="營利事業">營利事業  
            <option value="所有權">所有權  
            <option value="廣告">廣告  
            <option value="樹立廣告">樹立廣告  
            <option value="地價稅">地價稅  
            <option value="都市計畫">都市計畫  
            <option value="工廠">工廠  
            <option value="工廠管理">工廠管理  
            <option value="土地增值稅">土地增值稅  
            <option value="娛樂稅">娛樂稅  
            <option value="商業登記">商業登記  
            <option value="退稅">退稅  
            <option value="電子遊戲場">電子遊戲場  
            <option value="牌照稅">牌照稅  
            <option value="違章建築">違章建築  
            <option value="國民年金">國民年金  
            <option value="戶籍登記">戶籍登記  
            <option value="時效取得">時效取得  
            <option value="地上權">地上權  
            <option value="繼承登記">繼承登記  
            <option value="電信">電信  
            <option value="契稅">契稅  
            <option value="身心障礙">身心障礙  
            <option value="補助">補助  
            <option value="土地徵收">土地徵收  
            <option value="祭祀公業">祭祀公業  
            <option value="都市更新">都市更新  
            <option value="建造執照">建造執照  
            <option value="道路交通管理">道路交通管理  
            <option value="不動產">不動產  
            <option value="消防">消防  
            <option value="土地登記">土地登記  
            <option value="公共工程">公共工程  
            <option value="公寓大廈">公寓大廈  
            <option value="印花稅">印花稅  
            <option value="公共設施">公共設施  
            <option value="國家賠償">國家賠償  
        </datalist>
        </div>
        <div class="btnZone">
            <asp:Button ID="btnSEARCH" runat="server" Text="查  詢" CssClass="btn my_buttom" OnClientClick="return Check();" OnClick="btnSEARCH_Click" />
            <input name="CLEAR" type="reset" class="btn my_buttom" value="清  除" />
            <input name="HELP" type="button" class="btn my_buttom" onclick="OpenHelp()" value="說  明" title="另開新視窗" />
            <input type="hidden" name="CSRFToken" value="" />
        </div>
        <!--訴願決定書內容 結束-->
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
        function Check() {
            if ((document.getElementById("<%= K1.ClientID %>").value == null || document.getElementById("<%= K1.ClientID %>").value == "") && (document.getElementById("<%= K2.ClientID %>").value == null || document.getElementById("<%= K2.ClientID %>").value == "") && (document.getElementById("<%= K3.ClientID %>").value == null || document.getElementById("<%= K3.ClientID %>").value == "") && (document.getElementById("<%= K4.ClientID %>").value == null || document.getElementById("<%= K4.ClientID %>").value == "") && (document.getElementById("<%= N1.ClientID %>").value == null || document.getElementById("<%= N1.ClientID %>").value == "") && (document.getElementById("<%= N2.ClientID %>").value == null || document.getElementById("<%= N2.ClientID %>").value == "") && (document.getElementById("<%= EANO.ClientID %>").value == null || document.getElementById("<%= EANO.ClientID %>").value == "") && (document.getElementById("<%= Y1.ClientID %>").value == null || document.getElementById("<%= Y1.ClientID %>").value == "") && (document.getElementById("<%= Y2.ClientID %>").value == null || document.getElementById("<%= Y2.ClientID %>").value == "")) {
                alert("請至少輸入一個查詢條件！");
                return false;
            }
            return true;
        }
        function Y1change() {
            $('input[name="<%=hfldY1.UniqueID %>"]').val($('select[name="<%=Y1.UniqueID %>"]').val());
        }
        function M1change() {
            $('input[name="<%=hfldM1.UniqueID %>"]').val($('select[name="<%=M1.UniqueID %>"]').val());
        }
        function D1change() {
            $('input[name="<%=hfldD1.UniqueID %>"]').val($('select[name="<%=D1.UniqueID %>"]').val());
        }
        function Y2change() {
            $('input[name="<%=hfldY2.UniqueID %>"]').val($('select[name="<%=Y2.UniqueID %>"]').val());
        }
        function M2change() {
            $('input[name="<%=hfldM2.UniqueID %>"]').val($('select[name="<%=M2.UniqueID %>"]').val());
        }
        function D2change() {
            $('input[name="<%=hfldD2.UniqueID %>"]').val($('select[name="<%=D2.UniqueID %>"]').val());
        }
    </script>
</asp:Content>

