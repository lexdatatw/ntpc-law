<%@ Page Title="法規異動" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Fchange.aspx.cs" Inherits="Fchange" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
    	<div class="row align-items-center page-header">
            <div id="title">法規異動
                <ul class="memo">
                    <li><div>請點選<span class="highlight">查詢類別</span>，選擇<span class="highlight">查詢時間</span>後按下<span class="highlight">[ 查詢鍵 ]</span></div></li>
                    <li><div>查詢系統每 2周更新，如需查閱最新資料，請點選「<a href="/index.aspx" rel="noopener noreferrer">法規動態</a>」。</div></li>
                </ul>
            </div>
        </div>
        <div class="content c-fchange">
        <table class="tab-qry">
            <tr>
                <th><div class="t1">查詢類別：</div></th>
                <td>
                	<div class="form-check form-check-inline chk-all">
                    	<%--<asp:CheckBox ID="ALL" runat="server" CssClass="form-check-input" /><label for="ALL" class="form-check-label">全選</label>--%>
                        <input type="checkbox" id="ALL" runat="server"><label for="cph_content_ALL">全選</label><span class="form-check-label"></span>
                    </div>
                    <div class="form-check form-check-inline">
                    	<%--<asp:CheckBox ID="CA" runat="server" CssClass="form-check-input" /><label for="CA" class="form-check-label">自治條例</label>--%>
                        <input type="checkbox" id="CA" runat="server"><label for="cph_content_CA">自治條例</label><span class="form-check-label"></span>
                    </div>
                    <div class="form-check form-check-inline">
                    	<%--<asp:CheckBox ID="CB" runat="server" CssClass="form-check-input" /><label for="CB" class="form-check-label">自治規則</label>--%>
                        <input type="checkbox" id="CB" runat="server"><label for="cph_content_CB">自治規則</label><span class="form-check-label"></span>
                    </div>
                    <div class="form-check form-check-inline">
                    	<%--<asp:CheckBox ID="CC" runat="server" CssClass="form-check-input" /><label for="CC" class="form-check-label">委辦規則</label>--%>
                        <input type="checkbox" id="CC" runat="server"><label for="cph_content_CC">委辦規則</label><span class="form-check-label"></span>
                    </div>
                    <div class="form-check form-check-inline">
                    	<%--<asp:CheckBox ID="CD" runat="server" CssClass="form-check-input" /><label for="CD" class="form-check-label">行政規則</label>--%>
                         <input type="checkbox" id="CD" runat="server"><label for="cph_content_CD">行政規則</label><span class="form-check-label"></span>
                    </div>
                </td>
            </tr>
            <tr class="q-nowrap q-date">
                <th>查詢期間：</th>
                <td>
                <div class="row no-gutters mb-2">
                	<div class="col-sm-1 col-form-label">自</div>
                    <div class="col-sm-2"><asp:DropDownList ID="Y1" runat="server" CssClass="custom-select" onchange="Y1change();" title="開始日期的年度"></asp:DropDownList><asp:HiddenField ID="hfldY1" runat="server" /></div>
                    <label for="Y1" class="col-sm-1 col-form-label text-center">年</label>
                    <div class="col-sm-2"><asp:DropDownList ID="M1" runat="server" CssClass="custom-select" onchange="M1change();" title="開始日期的月份"></asp:DropDownList><asp:HiddenField ID="hfldM1" runat="server" /></div>
                    <label for="M1" class="col-sm-1 col-form-label text-center">月</label>
                    <div class="col-sm-2"><asp:DropDownList ID="D1" runat="server" CssClass="custom-select" onchange="D1change();" title="開始日期的日"></asp:DropDownList><asp:HiddenField ID="hfldD1" runat="server" /></div>
                    <label for="D1" class="col-sm-1 col-form-label text-center">日</label>
                </div>
                <div class="row no-gutters">
                	<div class="col-sm-1 col-form-label">至</div>
                    <div class="col-sm-2"><asp:DropDownList ID="Y2" runat="server" CssClass="custom-select" onchange="Y2change();" title="結束日期的年度"></asp:DropDownList><asp:HiddenField ID="hfldY2" runat="server" /></div>
                    <label for="Y2" class="col-sm-1 col-form-label text-center">年</label>
                    <div class="col-sm-2"><asp:DropDownList ID="M2" runat="server" CssClass="custom-select" onchange="M2change();" title="結束日期的月份"></asp:DropDownList><asp:HiddenField ID="hfldM2" runat="server" /></div>
                    <label for="M2" class="col-sm-1 col-form-label text-center">月</label> 
                    <div class="col-sm-2"><asp:DropDownList ID="D2" runat="server" CssClass="custom-select" onchange="D2change();" title="結束日期的日"></asp:DropDownList><asp:HiddenField ID="hfldD2" runat="server" /></div>
                    <label for="D2" class="col-sm-1 col-form-label text-center">日</label>
                </div>
                </td>
            </tr>
        </table>
        </div>
        <div class="btnZone">
            <asp:Button ID="btnEXEC" runat="server" Text="查  詢" CssClass="btn my_buttom" OnClientClick="return Check();" OnClick="btnEXEC_Click" />
            <input type="reset" value="清  除" name="CLEAR" class="btn my_buttom" />
            <input type="hidden" name="CSRFToken" value="" />
        </div>
        <div class="memoZone">查詢資料範圍：新北市自治法規與行政規則，測試2026。</div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            CheckAllItems("#<%= ALL.ClientID %>", "input[name^='<%= CA.UniqueID.Substring(0, CA.UniqueID.Length - 1) %>']");
        });
        function chk_c() {
            if (document.getElementById("<%= CA.ClientID %>").checked) {
                return true;
            }
            if (document.getElementById("<%= CB.ClientID %>").checked) {
                return true;
            }
            if (document.getElementById("<%= CC.ClientID %>").checked) {
                return true;
            }
            if (document.getElementById("<%= CD.ClientID %>").checked) {
                return true;
            }
            return false;
        }
        function Check() {
            if (!(chk_c())) {
                alert("請先勾選查詢類別後，再按查詢鍵查詢!!");
                return false;
            }
            Y1change();
            M1change();
            D1change();
            Y2change();
            M2change();
            D2change();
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

