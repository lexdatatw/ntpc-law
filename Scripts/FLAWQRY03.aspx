<%@ Page Title="查閱內容" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="FLAWQRY03.aspx.cs" Inherits="Scripts_FLAWQRY03" %>

<%@ Register Src="~/controls/printer.ascx" TagPrefix="uc1" TagName="printer" %>
<%@ Register Src="~/controls/lawheader.ascx" TagPrefix="uc1" TagName="lawheader" %>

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
        <div class="content2">
        <table class="my-table">
            <uc1:lawheader runat="server" ID="lawheader" />
        </table>
        <table class="my-table tab-law-s">
            <asp:Repeater ID="rptList" runat="server" OnItemDataBound="rptList_ItemDataBound">
                <ItemTemplate>
                    <tr>
                        <td class="col-th">
                            <asp:HyperLink ID="hlkFLAWDOC01" runat="server"></asp:HyperLink>&nbsp;<asp:Literal ID="litFile" runat="server"></asp:Literal>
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
    <script type="text/javascript">
        $(function () {
            $().ready(function () {
                GoogleAnanlytice('資料瀏覽記錄', '法規');
            });
        });
    </script>
</asp:Content>

