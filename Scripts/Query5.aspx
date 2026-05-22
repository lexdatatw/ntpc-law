<%@ Page Title="法規位階查詢結果" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Query5.aspx.cs" Inherits="Scripts_Query5" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
    	<div class="row align-items-center page-header">
        	<div id="title">查詢結果</div>
        </div>
        <!--異動結果內容 開始-->
        <div class="content">
        	<div class="list-title" ID="mybody" runat="server"><asp:Literal ID="litFNAME" runat="server"></asp:Literal></div>
        	<table class="tab-list">
            <asp:Repeater ID="rptList" runat="server" OnItemDataBound="rptList_ItemDataBound">
                <ItemTemplate>
                    <tr>
                        <td width="5%" align="right" nowrap="nowrap"><asp:Literal ID="litRowNo" runat="server"></asp:Literal>.</td>
                        <td><asp:Literal ID="litFILE" runat="server"></asp:Literal><asp:HyperLink ID="hlkLNCODE" runat="server"></asp:HyperLink></td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
            </table>
        </div>
    </div>
    <div class="memoZone"><span style="color: Red"><asp:Literal ID="Literror" runat="server"></asp:Literal></span></div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
</asp:Content>

