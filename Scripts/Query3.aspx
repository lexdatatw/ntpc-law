<%@ Page Title="法規名稱查詢結果" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Query3.aspx.cs" Inherits="Scripts_Query3" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
        <div class="row align-items-center page-header">
            <div id="title">查詢結果</div>
        </div>
        <!--法規名稱查詢結果內容 開始-->
        <div class="content">
            <table class="tab-list">
                <%-- 1. 新北市政府新訂法規 (由後端篩選 OrgType = 1 的資料) --%>
                <asp:Repeater ID="rptLegislationC" runat="server" OnItemDataBound="rptLegislationC_ItemDataBound">
                    <HeaderTemplate>
                        <tr>
                            <th colspan="2" scope="colgroup" class="list-title02">
                                <asp:Literal ID="litTitle" runat="server" Text="新北市政府新訂法規"></asp:Literal>
                            </th>
                        </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td width="5%" nowrap="nowrap"><asp:Literal ID="litCount" runat="server"></asp:Literal></td>
                            <td width="95%">
                                <asp:Literal ID="litFEI" runat="server"></asp:Literal>
                                <asp:HyperLink ID="hlkQuery1A" runat="server"></asp:HyperLink>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>

                <%-- 2. 地方政府常用法規 (由後端篩選 OrgType = 2 的資料) --%>
                <asp:Repeater ID="rptLegislationB" runat="server" OnItemDataBound="rptLegislationB_ItemDataBound">
                    <HeaderTemplate>
                        <tr>
                            <th colspan="2" scope="colgroup" class="list-title02">
                                <asp:Literal ID="litTitle" runat="server" Text="地方政府常用法規"></asp:Literal>
                            </th>
                        </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td width="5%" nowrap="nowrap"><asp:Literal ID="litCount" runat="server"></asp:Literal></td>
                            <td width="95%">
                                <asp:Literal ID="litFEI" runat="server"></asp:Literal>
                                <asp:HyperLink ID="hlkQuery1A" runat="server"></asp:HyperLink>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </table>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
</asp:Content>

