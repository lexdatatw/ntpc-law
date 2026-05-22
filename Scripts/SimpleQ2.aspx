<%@ Page Title="查詢結果" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SimpleQ2.aspx.cs" Inherits="Scripts_SimpleQ2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
    	<div class="row align-items-center page-header">
        	<div id="title">查詢結果</div>
        </div>
        <!--查詢內容 開始-->
        <div class="content" id="mytableL" runat="server" visible="false">
            <div class="list-title">法規</div>
            <div class="tab-nodata" id="NoLegislationData" runat="server" visible="false">查無資料</div>
            <table class="tab-list2">
                <%--原臺北縣法規--%>
                <asp:Repeater ID="rptLegislationA" runat="server" OnItemDataBound="rptLegislationA_ItemDataBound">
                    <HeaderTemplate>
                        <tr>
                            <th colspan="2" scope="colgroup" class="list-title02"><asp:Literal ID="litTitle" runat="server"></asp:Literal></th>
                        </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td width="5%" nowrap="nowrap">[
                            <asp:Literal ID="litCount" runat="server"></asp:Literal>
                                ]</td>
                            <td width="95%">
                                <asp:HyperLink ID="hlkQuery1A" runat="server" NavigateUrl="FLAWQRY03.aspx?fname=1"></asp:HyperLink></td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
                <%--地方政府常用法規--%>
                <asp:Repeater ID="rptLegislationB" runat="server" OnItemDataBound="rptLegislationB_ItemDataBound">
                    <HeaderTemplate>
                        <tr>
                            <th colspan="2" scope="colgroup" class="list-title02"><asp:Literal ID="litTitle" runat="server"></asp:Literal></th>
                        </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td width="5%" nowrap="nowrap">[
                            <asp:Literal ID="litCount" runat="server"></asp:Literal>
                                ]</td>
                            <td width="95%">
                                <asp:HyperLink ID="hlkQuery1A" runat="server" NavigateUrl="FLAWQRY03.aspx?fname=1"></asp:HyperLink></td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
                <%--新北市政府新訂法規--%>
                <asp:Repeater ID="rptLegislationC" runat="server" OnItemDataBound="rptLegislationC_ItemDataBound">
                    <HeaderTemplate>
                        <tr>
                            <th colspan="2" scope="colgroup" class="list-title02"><asp:Literal ID="litTitle" runat="server"></asp:Literal></th>
                        </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td width="5%" nowrap="nowrap">[
                            <asp:Literal ID="litCount" runat="server"></asp:Literal>
                                ]</td>
                            <td width="95%">
                                <asp:HyperLink ID="hlkQuery1A" runat="server" NavigateUrl="FLAWQRY03.aspx?fname=1"></asp:HyperLink></td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
                <%--原鄉鎮市繼續適用法規--%>
                <asp:Repeater ID="rptLegislationD" runat="server" OnItemDataBound="rptLegislationD_ItemDataBound">
                    <HeaderTemplate>
                        <tr>
                            <th colspan="2" scope="colgroup" class="list-title02"><asp:Literal ID="litTitle" runat="server"></asp:Literal></th>
                        </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td width="5%" nowrap="nowrap">[
                            <asp:Literal ID="litCount" runat="server"></asp:Literal>
                                ]</td>
                            <td width="95%">
                                <asp:HyperLink ID="hlkQuery1A" runat="server" NavigateUrl="FLAWQRY03.aspx?fname=1"></asp:HyperLink></td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </table>
        </div>
        <div class="content mt-4" id="mytableJ" runat="server" visible="false">
        	<div class="list-title"><asp:Literal ID="litTitle" runat="server"></asp:Literal></div>
            <div class="tab-nodata" id="NoJudicialData" runat="server" visible="false">查無資料</div>
            <table class="tab-list2">
            <%--司法判解--%>
            <asp:Repeater ID="rptJudicialC" runat="server" OnItemDataBound="rptJudicialC_ItemDataBound">
                <ItemTemplate>
                    <tr>
                        <td width="5%" nowrap="nowrap">[
                            <asp:Literal ID="litCount" runat="server"></asp:Literal>
                            ]</td>
                        <td width="95%">
                            <asp:HyperLink ID="hlkQuery1A" runat="server" NavigateUrl="FLAWDOC02_Search.aspx?rtype=C"></asp:HyperLink></td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
            <%--判例裁判--%>
            <asp:Repeater ID="rptJudicialJ" runat="server" OnItemDataBound="rptJudicialJ_ItemDataBound">
                <ItemTemplate>
                    <tr>
                        <td width="5%" nowrap="nowrap">[
                            <asp:Literal ID="litCount" runat="server"></asp:Literal>
                            ]</td>
                        <td width="95%">
                            <asp:HyperLink ID="hlkQuery1A" runat="server" NavigateUrl="FLAWDOC02_Search.aspx?rtype=J"></asp:HyperLink></td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
            <%--決議--%>
            <asp:Repeater ID="rptJudicialD" runat="server" OnItemDataBound="rptJudicialD_ItemDataBound">
                <ItemTemplate>
                    <tr>
                        <td width="5%" nowrap="nowrap">[
                            <asp:Literal ID="litCount" runat="server"></asp:Literal>
                            ]</td>
                        <td width="95%">
                            <asp:HyperLink ID="hlkQuery1A" runat="server" NavigateUrl="FLAWDOC02_Search.aspx?rtype=D"></asp:HyperLink></td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
            <%--刑事法律問題座談--%>
            <asp:Repeater ID="rptJudicialQ" runat="server" OnItemDataBound="rptJudicialQ_ItemDataBound">
                <ItemTemplate>
                    <tr>
                        <td width="5%" nowrap="nowrap">[
                            <asp:Literal ID="litCount" runat="server"></asp:Literal>
                            ]</td>
                        <td width="95%">
                            <asp:HyperLink ID="hlkQuery1A" runat="server" NavigateUrl="FLAWDOC02_Search.aspx?rtype=Q"></asp:HyperLink></td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
            </table>
        </div>
        <div class="content mt-4" id="mytableA" runat="server" visible="false">
        	<div class="list-title"><asp:Literal ID="litTitleE" runat="server"></asp:Literal></div>
            <div class="tab-nodata" id="NoAdministrativenData" runat="server" visible="false">查無資料</div>
            <%--行政函釋--%>
            <asp:Repeater ID="rptAdministrativenE" runat="server" OnItemDataBound="rptAdministrativenE_ItemDataBound">
                <HeaderTemplate>
                    <table class="tab-list2">
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td width="5%" nowrap="nowrap">[
                            <asp:Literal ID="litCount" runat="server"></asp:Literal>
                            ]</td>
                        <td width="95%">
                            <asp:HyperLink ID="hlkQuery1A" runat="server" NavigateUrl="FLAWDOC02_Search.aspx?rtype=E"></asp:HyperLink></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
</asp:Content>

