<%@ Page Title="最新法規訊息內容" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="news.aspx.cs" Inherits="news" %>
<%@ Register Src="~/controls/printer.ascx" TagPrefix="uc1" TagName="printer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
    	<div class="row align-items-center page-header">
        	<div class="col-md-9" id="title"><asp:Literal ID="litTitle" runat="server" Text="最新動態"></asp:Literal></div>
            <div class="col-md-3 btn-tools">
                <uc1:printer runat="server" ID="printer" />
            </div>
        </div>
        <!--內容 開始-->
        <div class="content">
            <div class="d-flex flex-nowrap edit-title">
                <div class="col-th"><asp:Literal ID="litPOSTDATE" runat="server"></asp:Literal></div>
                <div class="col-td">
                    <span class="lawname"><asp:Literal ID="litABSTRACT" runat="server"></asp:Literal></span>
                </div>
            </div>
         	<hr />
            <div class="worddisaplay">
            	<asp:Literal ID="litCOMMENT" runat="server"></asp:Literal>
            </div>
            <div class="fileZone">
            <asp:Repeater ID="rptZFILES" runat="server" OnItemDataBound="rptZFILES_ItemDataBound">
                <ItemTemplate>
                    相關圖表：<asp:HyperLink ID="hlkFILENAME" runat="server" NavigateUrl="DownloadNews.ashx?msgid="></asp:HyperLink><br />
                </ItemTemplate>
            </asp:Repeater>
            </div>
    	</div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
</asp:Content>

