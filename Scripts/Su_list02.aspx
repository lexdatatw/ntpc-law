<%@ Page Title="查閱內容" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Su_list02.aspx.cs" Inherits="Scripts_Su_list02" EnableEventValidation="false" %>

<%@ Register Src="~/controls/printer.ascx" TagPrefix="uc1" TagName="printer" %>
<%@ Register Src="~/controls/Su_list02pager.ascx" TagPrefix="uc1" TagName="Su_list02pager" %>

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
        <uc1:Su_list02pager runat="server" ID="Su_list02pager" />
        <asp:Repeater ID="rptAppeal" runat="server" OnItemDataBound="rptAppeal_ItemDataBound">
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
                        <asp:HyperLink ID="hlkEDATA" runat="server"></asp:HyperLink><asp:Image ID="imgFPE" runat="server" /></td>
                    <td align="center" valign="top" nowrap="nowrap">
                        <asp:Literal ID="litEANO" runat="server"></asp:Literal></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </tbody>
                    </table>
            </FooterTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
</asp:Content>

