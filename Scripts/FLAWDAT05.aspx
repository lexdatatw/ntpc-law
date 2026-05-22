<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="FLAWDAT05.aspx.cs" Inherits="Scripts_FLAWDAT05" %>

<%@ Register Src="~/controls/lawheader.ascx" TagPrefix="uc1" TagName="lawheader" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
    	<div class="row align-items-center page-header">
        	<div id="title">條號查詢</div>
        </div>
        <!--內容 開始-->
        <!--條號查詢內容 開始-->
        <div class="content2">
        <table class="my-table">
            <uc1:lawheader runat="server" ID="lawheader" />
            <tr>
                <th>條號範圍：</th>
                <td id="tdArticleNoRange" runat="server"></td>
		  </tr>
            <tr>
                <th style="vertical-align: middle;"><label for="<%=txtFLNO.ClientID %>">查閱範圍：</label></th>
                <td><asp:TextBox ID="txtFLNO" runat="server" placeholder="請輸入條號" CssClass="form-control"></asp:TextBox></td>
            </tr>
        </table>
        <div class="btnZone">
            <input type="hidden" name="Fcode" value="" />
            <asp:Button ID="btnEXEC" runat="server" Text="查  詢" CssClass="btn my_buttom" OnClick="btnEXEC_Click" />
            <input type="reset" value="清  除" name="CLEAR" class="btn my_buttom" />
            <asp:Button ID="btnFullDoc" runat="server" Text="所有條文" CssClass="btn my_buttom" OnClick="btnFullDoc_Click" />
            <!--<input type="button" value="說  明" name="HELP" class="btn my_buttom" onclick="OpenHelp()" title="另開新視窗" />-->
        </div>
        <table class="tab-help mt-3">
            <tr class="bg01">
                <th>說明：</th>
                <td>
                半型之逗點 "," 以區隔條號。<br>
                半型之減號 "-" 表示連續之條號區間。<br>
                半型之"."設定查詢第N-N條。
                </td>
            </tr>
            <tr class="bg02">
                <th>範例：</th>
                <td>
                查詢第 1 6 7 8 10 16-1 18-22 條。<br>
                設定方式：1,6-8,10,16.1,18-22。
                </td>
            </tr>
        </table>
      </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
</asp:Content>

