<%@ Page Title="條文內容" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="FLAWDAT09.aspx.cs" Inherits="Scripts_FLAWDAT09" %>

<%@ Register Src="~/controls/lawheader.ascx" TagPrefix="uc1" TagName="lawheader" %>
<%@ Register Src="~/controls/printer.ascx" TagPrefix="uc1" TagName="printer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
    	<div class="row align-items-center page-header">
        	<div class="col-md-9" id="title">條文內容</div>
            <div class="col-md-3 btn-tools">
                <uc1:printer runat="server" ID="printer" />
            </div>
        </div>
        <!--條文內容 開始-->
        <div class="content2">
        <asp:Panel ID="pnlFile" runat="server" Visible="False">
            <div class="memoZone">條文含有附件者，請點選條號（底線連結）進入查閱。</div>
        </asp:Panel>
        <table class="my-table" width="100%">
            <uc1:lawheader runat="server" ID="lawheader" />
        </table>
        <table class="my-table tab-law-s">
            <asp:Repeater ID="rptList" runat="server" OnItemDataBound="rptList_ItemDataBound">
                <HeaderTemplate>
                    <tr>
                        <td colspan="2" align="center" class="highlight"></td>
                    </tr>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td class="col-th">
                            <asp:HyperLink ID="hlkFLAWDOC01" runat="server"></asp:HyperLink>&nbsp;&nbsp;<asp:Literal ID="litFile" runat="server"></asp:Literal>
                        </td>
                        <td class="col-td">
                            <asp:Literal ID="litFplaFull" runat="server"></asp:Literal>
                            <asp:Literal ID="litFLDATA" runat="server"></asp:Literal>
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

