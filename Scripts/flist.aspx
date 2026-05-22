<%@ Page Title="異動結果" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="flist.aspx.cs" Inherits="Scripts_flist" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
    	<div class="row align-items-center page-header">
        	<div id="title">異動結果</div>
        </div>
        <!--異動結果內容 開始-->
        <div class="content">
        <%--自治條例--%>
        <div class="list-title" id="ListA2" runat="server" visible="False"><asp:Literal ID="litTitleA" runat="server"></asp:Literal></div>
        <div class="tab-nodata" id="ListA3" runat="server" visible="False">查無資料</div>
        <asp:Repeater ID="rptListA" runat="server" OnItemDataBound="rptListA_ItemDataBound">
            <HeaderTemplate>
                <div class="list-title"><asp:Literal ID="litTitle" runat="server"></asp:Literal></div>
                <table class="tab-list">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td width="5%" align="right" nowrap="nowrap"><asp:Literal ID="litRowNo" runat="server"></asp:Literal>.</td>
                    <td width="95%"><asp:Literal ID="litFILE" runat="server"></asp:Literal><asp:HyperLink ID="hlkLNCODE" runat="server"></asp:HyperLink></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <%--自治規則--%>
        <div class="list-title mt-4" id="ListB2" runat="server" visible="False"><asp:Literal ID="litTitleB" runat="server"></asp:Literal></div>
        <div class="tab-nodata" id="ListB3" runat="server" visible="False">查無資料</div>
        <asp:Repeater ID="rptListB" runat="server" OnItemDataBound="rptListB_ItemDataBound">
            <HeaderTemplate>
                <div class="list-title mt-4"><asp:Literal ID="litTitle" runat="server"></asp:Literal></div>
                <table class="tab-list">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td width="5%" align="right" nowrap="nowrap"><asp:Literal ID="litRowNo" runat="server"></asp:Literal>.</td>
                    <td width="95%"><asp:Literal ID="litFILE" runat="server"></asp:Literal><asp:HyperLink ID="hlkLNCODE" runat="server"></asp:HyperLink></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <%--委辦規則--%>
        <div class="list-title mt-4" id="ListC2" runat="server" visible="False"><asp:Literal ID="litTitleC" runat="server"></asp:Literal></div>
        <div class="tab-nodata" id="ListC3" runat="server" visible="False">查無資料</div>
        <asp:Repeater ID="rptListC" runat="server" OnItemDataBound="rptListC_ItemDataBound">
            <HeaderTemplate>
                <div class="list-title mt-4"><asp:Literal ID="litTitle" runat="server"></asp:Literal></div>
                <table class="tab-list">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td width="5%" align="right" nowrap="nowrap"><asp:Literal ID="litRowNo" runat="server"></asp:Literal>.</td>
                    <td width="95%"><asp:Literal ID="litFILE" runat="server"></asp:Literal><asp:HyperLink ID="hlkLNCODE" runat="server"></asp:HyperLink></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
            </FooterTemplate>
        </asp:Repeater>
        <%--行政規則--%>
        <div class="list-title mt-4" id="ListD2" runat="server" visible="False"><asp:Literal ID="litTitleD" runat="server"></asp:Literal></div>
        <div class="tab-nodata" id="ListD3" runat="server" visible="False">查無資料</div>
        <asp:Repeater ID="rptListD" runat="server" OnItemDataBound="rptListD_ItemDataBound">
            <HeaderTemplate>
                <div class="list-title mt-4"><asp:Literal ID="litTitle" runat="server"></asp:Literal></div>
                <table class="tab-list">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td width="5%" align="right" nowrap="nowrap"><asp:Literal ID="litRowNo" runat="server"></asp:Literal>.</td>
                    <td width="95%"><asp:Literal ID="litFILE" runat="server"></asp:Literal><asp:HyperLink ID="hlkLNCODE" runat="server"></asp:HyperLink></td>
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

