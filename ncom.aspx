<%@ Page Title="綜合查詢" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ncom.aspx.cs" Inherits="ncom" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
        <div class="row align-items-center page-header">
            <div id="title">
                綜合查詢
                <ul class="memo">
                    <li>
                        <div>請點選<span class="highlight">查詢類別</span>，輸入<span class="highlight">查詢條件</span>後按下<span class="highlight"> [ 查詢鍵 ] </span></div>
                    </li>
                    <li>
                        <div>查詢系統每 2周更新，如需查閱最新資料，請點選「<a href="/index.aspx" rel="noopener noreferrer">法規動態</a>」。</div>
                    </li>
                </ul>
            </div>
        </div>
        <!--綜合查詢內容 開始-->
        <input type="hidden" name="LCount" value="21" />
        <input type="hidden" name="CCount" value="19" />
        <input type="hidden" name="ECount" value="25" />
        <input type="hidden" name="SCount" value="11" />
        <div class="content c-ncom">
            <table class="tab-qry">
                <tr>
                    <th>
                        <div class="t1">查詢類別：</div>
                    </th>
                    <td>
                        <div class="form-check form-check-inline">
                            <%--<asp:CheckBox ID="ALL" runat="server" CssClass="form-check-input" onclick="CtrlCheckBox(this)" /><label for="ALL" class="form-check-label">全選</label>--%>
                            <input type="checkbox" id="ALL" runat="server" onclick="CtrlCheckBox(this)" /><label for="cph_content_ALL">全選</label><span class="form-check-label"></span>
                        </div>
                        <div class="form-check form-check-inline">
                            <%--<asp:CheckBox ID="C1" runat="server" CssClass="form-check-input" /><label for="C1" class="form-check-label">法規</label>--%>
                            <input type="checkbox" id="C1" runat="server"><label for="cph_content_C1" class="form-check-label">法規</label><span class="form-check-label"></span>
                        </div>
                        <div class="form-check form-check-inline">
                            <%--<asp:CheckBox ID="C2" runat="server" CssClass="form-check-input" /><label for="C2" class="form-check-label">司法判解</label>--%>
                            <input type="checkbox" id="C2" runat="server"><label for="cph_content_C2" class="form-check-label">司法判解</label><span class="form-check-label"></span>
                        </div>
                        <div class="form-check form-check-inline">
                            <%--<asp:CheckBox ID="C3" runat="server" CssClass="form-check-input" /><label for="C3" class="form-check-label">行政函釋</label>--%>
                            <input type="checkbox" id="C3" runat="server"><label for="cph_content_C3" class="form-check-label">行政函釋</label><span class="form-check-label"></span>
                        </div>
                    </td>
                </tr>
                <tr>
                    <th>檢索字詞：</th>
                    <td>
                        <div class="row no-gutters">
                            <div class="col-sm-9">
                                <div class="input-group mb-2">
                                    <div class="input-group-prepend">
                                        <div class="input-group-text">
                                            <label for="<%=K1.ClientID %>" class="col-form-label">含有</label></div>
                                    </div>
                                    <asp:TextBox ID="K1" runat="server" onfocus="theText = this;" CssClass="form-control" list="words"></asp:TextBox>
                                </div>
                                <div class="input-group mb-2">
                                    <div class="input-group-prepend">
                                        <div class="input-group-text">
                                            <label for="<%=K2.ClientID %>" class="col-form-label">且含</label></div>
                                    </div>
                                    <asp:TextBox ID="K2" runat="server" onfocus="theText = this;" CssClass="form-control" list="words"></asp:TextBox>
                                </div>
                                <div class="input-group mb-2">
                                    <div class="input-group-prepend">
                                        <div class="input-group-text">
                                            <label for="<%=K3.ClientID %>" class="col-form-label">或</label></div>
                                    </div>
                                    <asp:TextBox ID="K3" runat="server" onfocus="theText = this;" CssClass="form-control" list="words"></asp:TextBox>
                                </div>
                                <div class="input-group mb-2">
                                    <div class="input-group-prepend">
                                        <div class="input-group-text">
                                            <label for="<%=K4.ClientID %>" class="col-form-label">不含</label></div>
                                    </div>
                                    <asp:TextBox ID="K4" runat="server" onfocus="theText = this;" CssClass="form-control" list="words"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </td>
                </tr>
                <tr class="q-nowrap q-no">
                    <th><span style="padding-right: 2em;">文</span>號：</th>
                    <td>
                        <div class="row no-gutters">
                            <div class="col-sm-3">
                                <asp:TextBox ID="N1" runat="server" onfocus="theText = this;" CssClass="form-control"></asp:TextBox></div>
                            <label for="<%=N1.ClientID %>" class="col-sm-1 col-form-label text-center">字</label>
                            <div class="col-sm-3">
                                <asp:TextBox ID="N2" runat="server" onfocus="theText = this;" CssClass="form-control"></asp:TextBox></div>
                            <label for="<%=N2.ClientID %>" class="col-sm-1 col-form-label text-center">號</label>
                        </div>
                    </td>
                </tr>
                <tr class="q-nowrap q-date">
                    <th><span style="padding-right: 2em;">期</span>間：</th>
                    <td>
                        <div class="row no-gutters mb-2">
                            <div class="col-sm-1 col-form-label text-center">自</div>
                            <div class="col-sm-2">
                                <asp:DropDownList ID="Y1" runat="server" CssClass="custom-select" onchange="Y1change();" title="開始日期的年度"></asp:DropDownList><asp:HiddenField ID="hfldY1" runat="server" />
                            </div>
                            <label for="<%=Y1.ClientID %>" class="col-sm-1 col-form-label text-center">年</label>
                            <div class="col-sm-2">
                                <asp:DropDownList ID="M1" runat="server" CssClass="custom-select" onchange="M1change();" title="開始日期的月份"></asp:DropDownList><asp:HiddenField ID="hfldM1" runat="server" />
                            </div>
                            <label for="<%=M1.ClientID %>" class="col-sm-1 col-form-label text-center">月</label>
                            <div class="col-sm-2">
                                <asp:DropDownList ID="D1" runat="server" CssClass="custom-select" onchange="D1change();" title="開始日期的日"></asp:DropDownList><asp:HiddenField ID="hfldD1" runat="server" />
                            </div>
                            <label for="<%=D1.ClientID %>" class="col-sm-1 col-form-label text-center">日</label>
                        </div>
                        <div class="row no-gutters">
                            <div class="col-sm-1 col-form-label text-center">至</div>
                            <div class="col-sm-2">
                                <asp:DropDownList ID="Y2" runat="server" CssClass="custom-select" onchange="Y2change();" title="結束日期的年度"></asp:DropDownList><asp:HiddenField ID="hfldY2" runat="server" />
                            </div>
                            <label for="<%=Y2.ClientID %>" class="col-sm-1 col-form-label text-center">年</label>
                            <div class="col-sm-2">
                                <asp:DropDownList ID="M2" runat="server" CssClass="custom-select" onchange="M2change();" title="結束日期的月份"></asp:DropDownList><asp:HiddenField ID="hfldM2" runat="server" />
                            </div>
                            <label for="<%=M2.ClientID %>" class="col-sm-1 col-form-label text-center">月</label>
                            <div class="col-sm-2">
                                <asp:DropDownList ID="D2" runat="server" CssClass="custom-select" onchange="D2change();" title="結束日期的日"></asp:DropDownList><asp:HiddenField ID="hfldD2" runat="server" />
                            </div>
                            <label for="<%=D2.ClientID %>" class="col-sm-1 col-form-label text-center">日</label>
                        </div>
                    </td>
                </tr>
            </table>
            <datalist id="words">
                <option value="訂定">
                訂定
          <option value="施行">
                施行
          <option value="適用">
                適用
          <option value="修正">
                修正
          <option value="廢止">
                廢止
          <option value="管理">
                管理
          <option value="規程">
                規程
          <option value="規則">
                規則
          <option value="細則">
                細則
          <option value="辦法">
                辦法
          <option value="綱要">
                綱要
          <option value="標準">
                標準
          <option value="準則">
                準則
          <option value="授權">
                授權
          <option value="職權">
                職權
          <option value="憲法">
                憲法
          <option value="法律">
                法律
          <option value="條例">
                條例
          <option value="村里">
                村里
          <option value="公告">
                公告
          <option value="教育">
                教育
          <option value="自治">
                自治
          <option value="縣庫">
                縣庫
          <option value="徵收">
                徵收
          <option value="新聞">
                新聞
          <option value="原住民">
                原住民
          <option value="不再援">
                不再援
          <option value="都市更新">
                都市更新
          <option value="公共造產">
                公共造產
          <option value="北縣政府">
                北縣政府
          <option value="地方制度">
                地方制度
          <option value="自治條例">
                自治條例
          <option value="委辦規則">
                委辦規則
          <option value="行政規則">
                行政規則
          <option value="身心障礙">
                身心障礙
          <option value="空氣污染">
                空氣污染
          <option value="風景特定區">
                風景特定區
          <option value="鄉鎮市公所">
                鄉鎮市公所
            </datalist>
        </div>
        <div class="btnZone">
            <asp:Button ID="btnEXEC" runat="server" Text="查  詢" CssClass="btn my_buttom" OnClientClick="return Check();" OnClick="btnEXEC_Click" />
            <input name="CLEAR" type="reset" class="btn my_buttom" value="清  除" />
            <input name="HELP" type="button" class="btn my_buttom" onclick="OpenHelp();" value="說  明" title="另開新視窗" />
            <input type="hidden" name="CSRFToken" value="" />
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
    <script type="text/javascript">
        function CtrlCheckBox(sender) {
            var isChecked = $(sender).prop('checked');
            $("#<%= C1.ClientID %>, #<%= C2.ClientID %>, #<%= C3.ClientID %>").prop('checked', isChecked);
        }
        function Check() {
            var ValidFlag = true

            if (!(($("#<%= C1.ClientID %>").prop('checked')) || ($("#<%= C2.ClientID %>").prop('checked')) || ($("#<%= C3.ClientID %>").prop('checked')))) {
                alert("請先勾選查詢類別後，再按查詢鍵查詢!!");
                return false;
            }
            var K1 = $.trim($("#<%= K1.ClientID %>").val());
            if (K1 == null || K1 == "") {
                if ($("#<%= C1.ClientID %>").prop('checked')) {
                    ValidFlag = false;
                    alert("查詢法規時，'關鍵字' 欄不可以為空白，請輸入！");
                    $("#<%= K1.ClientID %>").focus();
                }
                return ValidFlag;
            }
        }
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
        $(document).ready(function () {
            CheckAllItems("#<%= ALL.ClientID %>", "input[name^='<%= C1.UniqueID.Substring(0, C1.UniqueID.Length - 1) %>']");
        });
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

