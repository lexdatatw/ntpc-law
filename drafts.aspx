<%@ Page Title="法規草案" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="drafts.aspx.cs" Inherits="drafts" %>

<%@ Register Src="~/controls/pager.ascx" TagPrefix="uc1" TagName="pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
        <div class="row align-items-center page-header">
            <div id="title">法規草案</div>
        </div>
        <!--法規草案 開始-->
        <asp:Panel ID="pnlNoData" runat="server" Visible="False">
            <table class="tab-News">
                <thead>
                    <tr>
                        <th scope="col" width="10%">公(發)布日</th>
                        <th scope="col" width="10%">類別</th>
                        <th scope="col" width="80%"><span class="th-memo">摘要</span></th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td scope="row" align="center" colspan="3"><span class="tab-nodata">目前無資料</span></td>
                    </tr>
                </tbody>
            </table>
        </asp:Panel>
        <asp:Repeater ID="rptDrafts" runat="server" OnItemDataBound="rptDrafts_ItemDataBound">
            <HeaderTemplate>
                <table class="tab-News">
                    <thead>
                        <tr>
                            <th width="10%">公(發)布日</th>
                            <th width="10%">類別</th>
                            <th width="80%"><span class="th-memo">摘要</span></th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr valign="top">
                    <td align="center" valign="top" class="date">
                        <asp:Literal ID="litPOSTDATE" runat="server"></asp:Literal></td>
                    <td align="center" valign="top" nowrap="nowrap">
                        <asp:Literal ID="litCLASS" runat="server"></asp:Literal></td>
                    <td align="left" valign="top">
                    	<div class="d-flex flex-nowrap">
                            <div class="col-flie"><asp:Image ID="imgFID" runat="server"/></div>
                            <div class="col-title"><asp:HyperLink ID="hlkMSGID" runat="server" NavigateUrl="news.aspx?msgid="></asp:HyperLink></div>
                        </div></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </tbody>
            </table>
            <uc1:pager runat="server" ID="pager" />
            </FooterTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
</asp:Content>

