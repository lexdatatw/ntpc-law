<%@ Page Title="查閱內容" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Su_contents03.aspx.cs" Inherits="Scripts_Su_contents03" %>

<%@ Register Src="~/controls/printer.ascx" TagPrefix="uc1" TagName="printer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
    	<div class="row align-items-center page-header">
        	<div class="col-md-9" id="title">查閱內容</div>
            <div class="col-md-3 btn-tools">
                <uc1:printer runat="server" ID="printer" />
            </div>
        </div>
        <!--查詢內容 開始-->
        <div class="content2">
        <table class="my-table tab-ex tab-su">
            <tr>
                <th><span style="margin-right:2em;">案</span>號：</th>
                <td><asp:Literal ID="litEANO" runat="server"></asp:Literal></td>
            </tr>
            <tr>
                <th><span style="margin-right:2em;">要</span>旨：</th>
                <td><asp:Literal ID="litEDATA" runat="server"></asp:Literal></td>
            </tr>
            <tr>
                <th>發文日期：</th>
                <td><asp:Literal ID="litEDATE" runat="server"></asp:Literal></td>
            </tr>
            <tr id="trECASE" runat="server">
                <th>發文字號：</th>
                <td><asp:Literal ID="litECASE" runat="server"></asp:Literal></td>
            </tr>
            <tr id="trRelaLaw" runat="server">
                <th><asp:HyperLink ID="hlkRelaLawTitle" runat="server" Text="相關法條"></asp:HyperLink>：</th>
                <td><asp:Literal ID="litRelaLaw" runat="server"></asp:Literal></td>
            </tr>
            <tr>
                <th><span style="margin-right:2em;">全</span>文：</th>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td colspan="2" class="m-td">
                    <pre><asp:Literal ID="litEFULL" runat="server"></asp:Literal></pre>
                </td>
            </tr>
            <asp:Repeater ID="rptFPE" runat="server" OnItemDataBound="rptFPE_ItemDataBound">
                <ItemTemplate>
                    <tr>
                    	<th>相關圖表：</th>
                        <td><asp:HyperLink ID="hlkFPE" runat="server"></asp:HyperLink></td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>    
        <div class="btnZone"><input type="button" value="返回" onclick="history.go(-1); return true;" name="btBack" /></div>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
    <script type="text/javascript">
        $(function () {
            $().ready(function () {
                GoogleAnanlytice('資料瀏覽記錄', '訴願決定書');
            });
        });
    </script>
</asp:Content>

