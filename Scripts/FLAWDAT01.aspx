<%@ Page Title="法規" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="FLAWDAT01.aspx.cs" Inherits="Scripts_FLAWDAT01" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
        <div class="row align-items-center page-header">
            <div id="title">查詢結果</div>
        </div>
        <!--查詢結果內容 開始-->
        <div class="content2 c-law">
            <table class="tab-edit">
                <tr>
                    <th>法規名稱：</th>
                    <td>
                        <span class="lawname">
                            <asp:Literal ID="litLNNAME" runat="server"></asp:Literal></span>
                        <asp:HiddenField ID="hfldLNNAME" runat="server" />
                    </td>
                </tr>
                <tr>
                    <th>
                        <asp:Literal ID="litTitle" runat="server"></asp:Literal>：</th>
                    <td><span class="lawname">
                        <asp:Literal ID="litDATE" runat="server"></asp:Literal></span></td>
                </tr>
            </table>
            <div class="search-menu">
                <asp:Button ID="B5" runat="server" Text="所有條文" CssClass="btn my_buttom" OnClick="B5_Click" />
                <asp:Button ID="B4" runat="server" Text="編 章 節" CssClass="btn my_buttom" Visible="False" OnClick="B4_Click" />
                <asp:Button ID="B0" runat="server" Text="條文檢索" CssClass="btn my_buttom" OnClick="B0_Click" />
                <asp:Button ID="B1" runat="server" Text="條號查詢" CssClass="btn my_buttom" OnClick="B1_Click" />
                <asp:Button ID="B2" runat="server" Text="法規沿革" CssClass="btn my_buttom" OnClick="B2_Click" />
                <asp:Button ID="B3" runat="server" Text="歷史法規" CssClass="btn my_buttom" Visible="False" OnClick="B3_Click" />
            </div>
            <!-- 依「法規所屬附表、條文所屬附表（依條文前後）」排序 -->
            <table class="tab-edit">
                <asp:Repeater ID="rptZFILES" runat="server" OnItemDataBound="rptZFILES_ItemDataBound">
                    <HeaderTemplate>
                        <tr>
                            <th>相關圖表：</th>
                            <td>
                                <ul>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <li>
                            <asp:Literal ID="litFLNO" runat="server"></asp:Literal>
                            <asp:Literal ID="litTitle" runat="server"></asp:Literal>
                            <asp:HyperLink ID="hlkPFNAME" runat="server" NavigateUrl="/Download.ashx?pfid="></asp:HyperLink></li>
                        <%--相關圖表--%>
                    </ItemTemplate>
                    <FooterTemplate>
                        </ul>
                                </td>
                            </tr>
                    </FooterTemplate>
                </asp:Repeater>
            </table>
        </div>
        <input type="hidden" value="" name="FNAME" />
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
    <script type="text/javascript">
        $(function () {
            $().ready(function () {
                GoogleAnanlytice('資料瀏覽記錄', '法規');
                var vLNNAME = $("#<%=hfldLNNAME.ClientID %>").val();
                if (vLNNAME != undefined) {
                    GoogleAnanlytice('熱門法規', vLNNAME);
                }
            });
        });
    </script>
</asp:Content>

