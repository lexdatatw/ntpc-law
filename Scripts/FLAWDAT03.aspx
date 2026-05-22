<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="FLAWDAT03.aspx.cs" Inherits="Scripts_FLAWDAT03" %>

<%@ Register Src="~/controls/printer.ascx" TagPrefix="uc1" TagName="printer" %>
<%@ Register Src="~/controls/lawheader.ascx" TagPrefix="uc1" TagName="lawheader" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
    	<div class="row align-items-center page-header">
            <div id="title">編章節</div>
            <!--<div class="btn-tools"></div>-->
        </div>
        <!--內容 開始-->
        <!--編章節內容 開始-->
        <div class="content2">
            <table class="my-table">
                <uc1:lawheader runat="server" ID="lawheader" />
            </table>
            <div class="my-table c-chapter mt-3" id="mytable" runat="server"></div>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
</asp:Content>

