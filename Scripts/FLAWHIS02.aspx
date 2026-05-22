<%@ Page Title="相關法條" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="FLAWHIS02.aspx.cs" Inherits="Scripts_FLAWHIS02" %>

<%@ Register Src="~/controls/printer.ascx" TagPrefix="uc1" TagName="printer" %>
<%@ Register Src="~/controls/lawheader.ascx" TagPrefix="uc1" TagName="lawheader" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
    	<div class="row align-items-center page-header">
            <div class="col-md-9" id="title">相關法條</div>
            <div class="col-md-3 btn-tools">
                <uc1:printer runat="server" ID="printer" />
            </div>
        </div>
        <!--相關法條內容 開始-->
        <div class="content2">
        <table class="my-table c-flawdoc">
            <asp:Repeater ID="rptList" runat="server" OnItemDataBound="rptList_ItemDataBound">
                <ItemTemplate>
                    <uc1:lawheader runat="server" ID="lawheader" />
                    <tr>
                        <td colspan="2">
                        <div class="row">
                            <div class="col-th"><asp:HyperLink ID="hlkFLNO" runat="server"></asp:HyperLink></div>
                            <div class="col-td"><asp:Literal ID="litFLDATA" runat="server"></asp:Literal></div>
                        </div>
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

