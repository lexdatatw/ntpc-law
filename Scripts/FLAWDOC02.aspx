<%@ Page Title="相關實務見解" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="FLAWDOC02.aspx.cs" Inherits="Scripts_FLAWDOC02" %>

<%@ Register Src="~/controls/printer.ascx" TagPrefix="uc1" TagName="printer" %>
<%@ Register Src="~/controls/lawheader.ascx" TagPrefix="uc1" TagName="lawheader" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
        <div class="row align-items-center page-header">
            <div class="col-md-9" id="title">相關實務見解</div>
            <div class="col-md-3 btn-tools">
                <uc1:printer runat="server" ID="printer" />
            </div>
        </div>
        <!--相關實務見解內容 開始-->
        <%-- 司法解釋 --%>
        <asp:Repeater ID="rptC" runat="server" OnItemDataBound="rptC_ItemDataBound">
            <HeaderTemplate>
                <div class="content2">
                    <table class="my-table tab-flaw">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td width="4%" nowrap="nowrap">
                        <asp:Literal ID="litRowNo" runat="server"></asp:Literal></td>
                    <td>
                        <div class="row f-no">
                            <div class="col-th">解釋字號：</div>
                            <div class="col-td">
                                <asp:HyperLink ID="hlkTitle" runat="server"></asp:HyperLink></div>
                        </div>
                        <div class="row f-txt">
                            <div class="col-th"><span style="margin-right: .5em;">解</span><span style="margin-right: .5em;">釋</span>文：</div>
                            <div class="col-td">
                                <asp:Literal ID="litCDATA" runat="server"></asp:Literal></div>
                        </div>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </div>
            </FooterTemplate>
        </asp:Repeater>
        <%-- 判例裁判 --%>
        <asp:Repeater ID="rptJ" runat="server" OnItemDataBound="rptJ_ItemDataBound">
            <HeaderTemplate>
                <div class="content2">
                    <table class="my-table tab-flaw">
                        <!-- <tr>
                        <td valign="middle" height="40" colspan="3" align="left"><b>
                            <asp:HyperLink ID="hlkrtype" runat="server"></asp:HyperLink>第
                            <asp:Literal ID="litRNO" runat="server"></asp:Literal>
                            條相關裁判</b></td>
                    </tr>-->
            </HeaderTemplate>
            <ItemTemplate>
                <%--判例、裁判--%>
                <tr>
                    <td width="4%" nowrap="nowrap">
                        <asp:Literal ID="litRowNo" runat="server"></asp:Literal></td>
                    <td>
                        <div class="row f-no">
                            <div class="col-th">裁判字號：</div>
                            <div class="col-td">
                                <asp:HyperLink ID="hlkTitle" runat="server"></asp:HyperLink></div>
                        </div>
                        <div class="row f-txt">
                            <div class="col-th"><span style="margin-right: 2em;">要</span>旨：</div>
                            <div class="col-td">
                                <asp:Literal ID="litJDATA" runat="server"></asp:Literal></div>
                        </div>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
                </div>
            </FooterTemplate>
        </asp:Repeater>
        <%-- 決議 --%>
        <asp:Repeater ID="rptD" runat="server" OnItemDataBound="rptD_ItemDataBound">
            <HeaderTemplate>
                <div class="content2">
                    <table class="my-table tab-flaw">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td width="4%" nowrap="nowrap">
                        <asp:Literal ID="litRowNo" runat="server"></asp:Literal></td>
                    <td>
                        <div class="row f-no">
                            <div class="col-th">會議次別：</div>
                            <div class="col-td">
                                <asp:HyperLink ID="hlkTitle" runat="server"></asp:HyperLink></div>
                        </div>
                        <div class="row f-txt">
                            <div class="col-th"><span style="margin-right: 2em;">決</span>議：</div>
                            <div class="col-td">
                                <asp:Literal ID="litDDATA" runat="server"></asp:Literal></div>
                        </div>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
                </div>
            </FooterTemplate>
        </asp:Repeater>
        <%-- 法律問題 --%>
        <asp:Repeater ID="rptQ" runat="server" OnItemDataBound="rptQ_ItemDataBound">
            <HeaderTemplate>
                <div class="content2">
                    <table class="my-table tab-flaw">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td width="4%" nowrap="nowrap">
                        <asp:Literal ID="litRowNo" runat="server"></asp:Literal></td>
                    <td>
                        <div class="row f-no">
                            <div class="col-th">發文字號：</div>
                            <div class="col-td">
                                <asp:HyperLink ID="hlkTitle" runat="server"></asp:HyperLink></div>
                        </div>
                        <div class="row f-txt">
                            <div class="col-th">法律問題：</div>
                            <div class="col-td">
                                <asp:Literal ID="litQDATA" runat="server"></asp:Literal></div>
                        </div>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
                </div>
            </FooterTemplate>
        </asp:Repeater>
        <%-- 行政函釋 --%>
        <asp:Repeater ID="rptE" runat="server" OnItemDataBound="rptE_ItemDataBound">
            <HeaderTemplate>
                <div class="content2">
                    <table class="my-table tab-flaw">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td width="4%" nowrap="nowrap">
                        <asp:Literal ID="litRowNo" runat="server"></asp:Literal></td>
                    <td>
                        <div class="row f-no">
                            <div class="col-th">發文字號：</div>
                            <div class="col-td">
                                <asp:HyperLink ID="hlkTitle" runat="server"></asp:HyperLink><asp:Image ID="imgFPE" runat="server" /></div>
                        </div>
                        <div class="row f-txt">
                            <div class="col-th"><span style="margin-right: 2em;">要</span>旨：</div>
                            <div class="col-td">
                                <asp:Literal ID="litEDATA" runat="server"></asp:Literal></div>
                        </div>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
                </div>
            </FooterTemplate>
        </asp:Repeater>
        <%-- 訴願決定書 --%>
        <asp:Repeater ID="rptS" runat="server" OnItemDataBound="rptS_ItemDataBound">
            <HeaderTemplate>
                <table class="tab-News">
                    <thead>
                        <tr>
                            <th width="5%" nowrap="nowrap">No.</th>
                            <th width="10%">公布日期</th>
                            <th>標題</th>
                            <th width="13%">案號</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td align="center" valign="top" nowrap="nowrap">
                        <asp:Literal ID="litRowNo" runat="server"></asp:Literal></td>
                    <td align="center" valign="top" nowrap="nowrap" class="date">
                        <asp:Literal ID="litEDATE" runat="server"></asp:Literal></td>
                    <td align="left" valign="top">
                        <asp:HyperLink ID="hlkEDATA" runat="server"></asp:HyperLink><asp:Image ID="imgFPE" runat="server" />
                    </td>
                    <td valign="top" align="center">
                        <asp:Literal ID="litEANO" runat="server"></asp:Literal></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </tbody>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <%-- 相關法條 --%>
        <asp:Repeater ID="rptL" runat="server" OnItemDataBound="rptL_ItemDataBound">
            <HeaderTemplate>
                <div class="content2 c-flawdoc">
                    <table class="my-table">
            </HeaderTemplate>
            <ItemTemplate>
                <uc1:lawheader runat="server" ID="lawheader" />
                <tr>
                    <td colspan="2">
                        <div class="row">
                            <div class="col-th">
                                <asp:HyperLink ID="hlkFLNO" runat="server"></asp:HyperLink></div>
                            <div class="col-td">
                                <asp:Literal ID="litFLDATA" runat="server"></asp:Literal></div>
                        </div>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
                </div>
            </FooterTemplate>
        </asp:Repeater>
        <%-- 歷史法條 --%>
        <asp:Repeater ID="rptH" runat="server" OnItemDataBound="rptH_ItemDataBound">
            <HeaderTemplate>
                <div class="content2">
                    <table class="my-table">
                        <uc1:lawheader runat="server" ID="lawheader" />
                        <tr>
                            <th>現行條文：</th>
                            <td>
                                <asp:Literal ID="litFLDATA" runat="server"></asp:Literal></td>
                        </tr>
                        <tr>
                            <th style="padding-top:6px;">修正時間：</th>
                            <td>
                                <asp:DropDownList ID="ddlLOTIME" runat="server" CssClass="my_buttom2" onchange="Jump(this)"></asp:DropDownList>
                                <%--<asp:DropDownList ID="ddlLOTIME" runat="server" CssClass="my_buttom2"></asp:DropDownList>--%>                                
                                <%--<asp:Button ID="btnExec" runat="server" class="my_buttom" Text="送出" OnClick="btnExec_Click" />--%>
                            </td>
                        </tr>
                    </table>
                    <div class="mt-3 c-history">
            </HeaderTemplate>
            <ItemTemplate>
                <div class="row h-title">
                    <div>
                        <asp:HyperLink ID="hlkTag" runat="server"></asp:HyperLink>
                        <asp:Literal ID="litLOTIME" runat="server"></asp:Literal>修正前原條文
                    </div>
                    <div>
                        <asp:HyperLink ID="hlkHome" runat="server" NavigateUrl="#">回頁首</asp:HyperLink>
                    </div>
                </div>
                <div class="row h-content">
                    <asp:Literal ID="litLODATA" runat="server"></asp:Literal>
                </div>
            </ItemTemplate>
            <FooterTemplate>
                </div>   
                </div>
                <script type="text/javascript">
                    function Jump(param) {
                        var j = 0;
                        var Text = "";
                        j = param.selectedIndex;
                        Text = param.options[j].value;
                        window.document.location.href = "#" + Text;
                    }
                </script>
            </FooterTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
</asp:Content>

