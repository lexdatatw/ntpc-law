<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="FLAWDAT08.aspx.cs" Inherits="Scripts_FLAWDAT08" %>

<%@ Register Src="~/controls/lawheader.ascx" TagPrefix="uc1" TagName="lawheader" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
        <div class="row align-items-center page-header">
            <div id="title">歷史法規</div>
        </div>
        <!--歷史法規內容 開始-->
        <div class="content2">
            <table class="my-table">
                <uc1:lawheader runat="server" ID="lawheader" />
                <tr>
                    <th style="padding-top:6px;">修正時間：</th>
                    <td>
                        <asp:DropDownList ID="ddlLOTIME" runat="server" CssClass="my_buttom2" onchange="Jump(this)"></asp:DropDownList>
                        <%--<asp:Button ID="btnExec" runat="server" class="my_buttom" Text="送出" OnClick="btnExec_Click" />--%>
                    </td>
                </tr>
             </table>
             <div class="mt-3 c-history">
             <asp:Repeater ID="rptList" runat="server" OnItemDataBound="rptList_ItemDataBound">
                    <ItemTemplate>
             <div class="row h-title">
                 <div>
                      <asp:HyperLink ID="hlkTag" runat="server"></asp:HyperLink>
                      <asp:Literal ID="litLOTIME" runat="server"></asp:Literal>修正前原條文
                  </div>
                  <div>
                      <asp:HyperLink ID="hlkHome" runat="server" NavigateUrl="#C">回頁首</asp:HyperLink>
                  </div>
             </div>
             <div class="row h-content">
             <asp:Literal ID="litLODATA" runat="server"></asp:Literal>
             </div>
             </ItemTemplate>
                </asp:Repeater>
             </div>
        </div>
    </div>
                    <script type="text/javascript">
                    function Jump(param) {
                        var j = 0;
                        var Text = "";
                        j = param.selectedIndex;
                        Text = param.options[j].value;
                        window.document.location.href = "#" + Text;
                    }
                    </script>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
</asp:Content>

