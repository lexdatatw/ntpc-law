<%@ Page Title="查閱內容" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="FLAWDOC02_Search.aspx.cs" Inherits="Scripts_FLAWDOC02_Search" %>

<%@ Register Src="~/controls/pagerFLAWDOC02_SearchTop.ascx" TagPrefix="uc1" TagName="pagerFLAWDOC02_SearchTop" %>
<%@ Register Src="~/controls/printer.ascx" TagPrefix="uc1" TagName="printer" %>
<%@ Register Src="~/controls/lawheader.ascx" TagPrefix="uc1" TagName="lawheader" %>
<%@ Register Src="~/controls/pagerFLAWDOC02_SearchButtom.ascx" TagPrefix="uc1" TagName="pagerFLAWDOC02_SearchButtom" %>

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
        <!--相關實務見解內容 開始-->
        <div class="content2">
        <%-- 司法解釋 --%>
        <asp:Repeater ID="rptC" runat="server" OnItemDataBound="rptC_ItemDataBound">
            <HeaderTemplate>
                <uc1:pagerFLAWDOC02_SearchTop runat="server" ID="pagerFLAWDOC02_SearchTop" />
                <table width="625" align="center" class="my-table">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td valign="top" width="4%" nowrap="nowrap">
                        <asp:Literal ID="litRowNo" runat="server"></asp:Literal></td>
                    <td valign="top" width="12%" nowrap="nowrap" align="left">解釋字號：</td>
                    <td width="84%" align="left">
                        <asp:HyperLink ID="hlkTitle" runat="server"></asp:HyperLink>
                    </td>
                </tr>
                <tr id="trCDATA" runat="server">
                    <td valign="top" width="4%">&nbsp;</td>
                    <td valign="top" width="12%" nowrap="nowrap" align="left">解&nbsp;&nbsp;釋&nbsp;&nbsp;文：</td>
                    <td valign="top" width="84%">
                        <div align="left">
                            <asp:Literal ID="litCDATA" runat="server"></asp:Literal>
                        </div>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
                <uc1:pagerFLAWDOC02_SearchButtom runat="server" ID="pagerFLAWDOC02_SearchButtom" />
            </FooterTemplate>
        </asp:Repeater>
        <%-- 判例裁判 --%>
        <asp:Repeater ID="rptJ" runat="server" OnItemDataBound="rptJ_ItemDataBound">
            <HeaderTemplate>
                <uc1:pagerFLAWDOC02_SearchTop runat="server" ID="pagerFLAWDOC02_SearchTop" />
                <table width="625" align="center" class="my-table">
            </HeaderTemplate>
            <ItemTemplate>
                <%--判例、裁判--%>
                <tr>
                    <td valign="top" width="4%" nowrap="nowrap">
                        <asp:Literal ID="litRowNo" runat="server"></asp:Literal></td>
                    <td valign="top" width="11%" nowrap="nowrap" align="left">裁判字號：</td>
                    <td width="750" align="left">
                        <asp:HyperLink ID="hlkTitle" runat="server"></asp:HyperLink></td>
                </tr>
                <tr id="trJDATA" runat="server">
                    <td valign="top" width="4%" nowrap="nowrap">&nbsp;</td>
                    <td valign="top" width="11%" nowrap="nowrap" align="left">要　　旨：</td>
                    <td valign="top" width="750" align="left">
                        <asp:Literal ID="litJDATA" runat="server"></asp:Literal>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
                <uc1:pagerFLAWDOC02_SearchButtom runat="server" ID="pagerFLAWDOC02_SearchButtom" />
            </FooterTemplate>
        </asp:Repeater>
        <%-- 決議 --%>
        <asp:Repeater ID="rptD" runat="server" OnItemDataBound="rptD_ItemDataBound">
            <HeaderTemplate>
                <uc1:pagerFLAWDOC02_SearchTop runat="server" ID="pagerFLAWDOC02_SearchTop" />
                <table width="625" align="center" class="my-table">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td valign="top" width="4%" nowrap="nowrap">
                        <asp:Literal ID="litRowNo" runat="server"></asp:Literal></td>
                    <td valign="top" width="11%" nowrap="nowrap" align="left">會議次別：</td>
                    <td width="750" align="left">
                        <asp:HyperLink ID="hlkTitle" runat="server"></asp:HyperLink>
                    </td>
                </tr>
                <tr id="trDDATA" runat="server">
                    <td valign="top" width="4%" nowrap="nowrap">&nbsp;</td>
                    <td valign="top" width="11%" nowrap="nowrap" align="left">決　　議：</td>
                    <td valign="top" width="750" align="left">
                        <asp:Literal ID="litDDATA" runat="server"></asp:Literal>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
                <uc1:pagerFLAWDOC02_SearchButtom runat="server" ID="pagerFLAWDOC02_SearchButtom" />
            </FooterTemplate>
        </asp:Repeater>
        <%-- 法律問題 --%>
        <asp:Repeater ID="rptQ" runat="server" OnItemDataBound="rptQ_ItemDataBound">
            <HeaderTemplate>
                <uc1:pagerFLAWDOC02_SearchTop runat="server" ID="pagerFLAWDOC02_SearchTop" />
                <table width="625" align="center" class="my-table">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td valign="top" width="4%" nowrap="nowrap">
                        <asp:Literal ID="litRowNo" runat="server"></asp:Literal></td>
                    <td valign="top" width="11%" nowrap="nowrap" align="left">發文字號：</td>
                    <td width="750" align="left">
                        <asp:HyperLink ID="hlkTitle" runat="server"></asp:HyperLink>
                    </td>
                </tr>
                <tr id="trQDATA" runat="server">
                    <td valign="top" width="4%" nowrap="nowrap">&nbsp;</td>
                    <td valign="top" width="11%" nowrap="nowrap" align="left">法律問題：</td>
                    <td valign="top" width="750" align="left">
                        <asp:Literal ID="litQDATA" runat="server"></asp:Literal>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
                <uc1:pagerFLAWDOC02_SearchButtom runat="server" ID="pagerFLAWDOC02_SearchButtom" />
            </FooterTemplate>
        </asp:Repeater>
        <%-- 行政函釋 --%>
        <asp:Repeater ID="rptE" runat="server" OnItemDataBound="rptE_ItemDataBound">
            <HeaderTemplate>
                <uc1:pagerFLAWDOC02_SearchTop runat="server" ID="pagerFLAWDOC02_SearchTop" />
                <table width="625" align="center" class="my-table">
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td valign="top" width="4%" nowrap="nowrap">
                        <asp:Literal ID="litRowNo" runat="server"></asp:Literal></td>
                    <td valign="top" width="12%" nowrap="nowrap" align="left">發文字號：</td>
                    <td width="84%" align="left">
                        <asp:HyperLink ID="hlkTitle" runat="server"></asp:HyperLink><asp:Image ID="imgFPE" runat="server" />
                    </td>
                </tr>
                <tr id="trEDATA" runat="server">
                    <td valign="top" width="4%">&nbsp;</td>
                    <td valign="top" width="12%" nowrap="nowrap" align="left">要　　旨：</td>
                    <td valign="top" width="84%" align="left">
                        <asp:Literal ID="litEDATA" runat="server"></asp:Literal>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </table>
                <uc1:pagerFLAWDOC02_SearchButtom runat="server" ID="pagerFLAWDOC02_SearchButtom" />
            </FooterTemplate>
        </asp:Repeater>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
</asp:Content>

