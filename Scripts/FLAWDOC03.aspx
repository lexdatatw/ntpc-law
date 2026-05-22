<%@ Page Title="查閱內容" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="FLAWDOC03.aspx.cs" Inherits="Scripts_FLAWDOC03" %>

<%@ Register Src="~/controls/printer.ascx" TagPrefix="uc1" TagName="printer" %>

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
            <%--司法解釋 --%>
            <asp:Panel ID="plctype" runat="server" Visible="false">
            <div class="list-title">司法解釋</div>
                <table class="my-table tab-ex">
                    <tr>
                        <th>發文單位：</th>
                        <td>司法院</td>
                    </tr>
                    <tr>
                        <th>解釋字號：</th>
                        <td><asp:Literal ID="litCCASE" runat="server"></asp:Literal></td>
                    </tr>
                    <tr>
                        <th>解釋日期：</th>
                        <td><asp:Literal ID="litCDATE" runat="server"></asp:Literal></td>
                    </tr>
                    <tr>
                        <th>資料來源：</th>
                        <td><pre><asp:Literal ID="litCSOURCE" runat="server"></asp:Literal></pre></td>
                    </tr>
                    <tr id="trCRelaLaw" runat="server">
                        <th><asp:HyperLink ID="hlkCRelaLawTitle" runat="server" Text="相關法條"></asp:HyperLink>：</th>
                        <td><asp:Literal ID="litCRelaLaw" runat="server"></asp:Literal></td>
                    </tr>
                    <tr id="trCDATA" runat="server" visible="false">
                        <th><span style="margin-right:.5em;">解</span><span style="margin-right:.5em;">釋</span>文：</th>
                        <td><pre><asp:Literal ID="litCDATA" runat="server"></asp:Literal></pre></td>
                    </tr>
                    <tr id="trCFULL" runat="server" visible="false">
                        <td colspan="2" class="m-td">
                            <pre><asp:Literal ID="litCFULL" runat="server"></asp:Literal></pre>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <%--判例裁判--%>
            <asp:Panel ID="pljtype" runat="server" Visible="false">
            <div class="list-title">判例裁判</div>
                <table class="my-table tab-ex">
                    <tr>
                        <th>裁判字號：</th>
                        <td><asp:Literal ID="litJCASE" runat="server"></asp:Literal></td>
                    </tr>
                    <tr>
                        <th>裁判日期：</th>
                        <td><asp:Literal ID="litJDATE" runat="server"></asp:Literal></td>
                    </tr>
                    <tr>
                        <th>資料來源：</th>
                        <td><pre><asp:Literal ID="litJSOURCE" runat="server"></asp:Literal></pre></td>
                    </tr>
                    <tr id="trJRelaLaw" runat="server">
                        <th><asp:HyperLink ID="hlkJRelaLawTitle" runat="server" Text="相關法條"></asp:HyperLink>：</th>
                        <td><asp:Literal ID="litJRelaLaw" runat="server"></asp:Literal></td>
                    </tr>
                    <tr id="trJDATA" runat="server" visible="false">
                        <th><span style="margin-right:2em;">要</span>旨：</th>
                        <td><pre><asp:Literal ID="litJDATA" runat="server"></asp:Literal></pre></td>
                    </tr>
                    <tr id="trJEDITNOTE" runat="server" visible="false">
                        <th><span style="margin-right:2em;">編</span>註：</th>
                        <td><pre><asp:Literal ID="litJEDITNOTE" runat="server"></asp:Literal></pre></td>
                    </tr>
                </table>
            </asp:Panel>
            <%-- 決議 --%>
            <asp:Panel ID="pldtype" runat="server" Visible="false">
            	<div class="list-title">決議</div>
                <table class="my-table tab-ex">
                    <tr>
                        <th>會議次別：</th>
                        <td><asp:Literal ID="litDMEETING" runat="server"></asp:Literal></td>
                    </tr>
                    <tr>
                        <th>會議日期：</th>
                        <td><asp:Literal ID="litDDATE" runat="server"></asp:Literal></td>
                    </tr>
                    <tr>
                        <th>資料來源：</th>
                        <td><pre><asp:Literal ID="litDSOURCE" runat="server"></asp:Literal></pre></td>
                    </tr>
                    <tr id="trDRelaLaw" runat="server">
                        <th><asp:HyperLink ID="hlkDRelaLawTitle" runat="server" Text="相關法條"></asp:HyperLink>：</th>
                        <td><asp:Literal ID="litDRelaLaw" runat="server"></asp:Literal></td>
                    </tr>
                    <tr id="trDDATA" runat="server" visible="false">
                        <th><span style="margin-right:2em;">決</span>議：</th>
                        <td><pre><asp:Literal ID="litDDATA" runat="server"></asp:Literal></pre></td>
                    </tr>
                    <tr id="trDFULL" runat="server" visible="false">
                        <td colspan="2" class="m-td">
                            <pre><asp:Literal ID="litDFULL" runat="server"></asp:Literal></pre>
                        </td>
                    </tr>
                    <tr id="trDEDITNOTE" runat="server" visible="false">
                        <th><span style="margin-right:2em;">編</span>註：</th>
                        <td><pre><asp:Literal ID="litDEDITNOTE" runat="server"></asp:Literal></pre></td>
                    </tr>
                </table>
            </asp:Panel>
            <%-- 法律問題 --%>
            <asp:Panel ID="plqtype" runat="server" Visible="false">
            	<div class="list-title">法律問題</div>
                <table class="my-table tab-ex">
                    <tr>
                        <th>發文字號：</th>
                        <td><asp:Literal ID="litQWORD" runat="server"></asp:Literal></td>
                    </tr>
                    <tr>
                        <th>發文日期：</th>
                        <td><asp:Literal ID="litQDATE" runat="server"></asp:Literal></td>
                    </tr>
                    <tr>
                        <th>座談機關：</th>
                        <td><asp:Literal ID="litQUNIT" runat="server"></asp:Literal></td>
                    </tr>
                    <tr>
                        <th>資料來源：</th>
                        <td><asp:Literal ID="litQSOURCE" runat="server"></asp:Literal></td>
                    </tr>
                    <tr id="trQRelaLaw" runat="server">
                        <th><asp:HyperLink ID="hlkQRelaLawTitle" runat="server" Text="相關法條"></asp:HyperLink>：</th>
                        <td><asp:Literal ID="litQRelaLaw" runat="server"></asp:Literal></td>
                    </tr>
                    <tr id="trQFULL" runat="server" visible="false">
                        <td colspan="2" class="m-td">
                        	<pre><asp:Literal ID="litQFULL" runat="server"></asp:Literal></pre>
                        </td>
                    </tr>
                    <tr id="trQEDITNOTE" runat="server" visible="false">
                        <th><span style="margin-right:2em;">編</span>註：</th>
                        <td><pre><asp:Literal ID="litQEDITNOTE" runat="server"></asp:Literal></pre></td>
                    </tr>
                </table>
            </asp:Panel>
            <%-- 行政函釋 --%>
            <asp:Panel ID="pletype" runat="server" Visible="false">
            	<div class="list-title">行政函釋</div>
                <table class="my-table tab-ex">
                    <tr>
                        <th>發文單位：</th>
                        <td><asp:Literal ID="litEUNIT" runat="server"></asp:Literal></td>
                    </tr>
                    <tr>
                        <th>發文字號：</th>
                        <td><asp:Literal ID="litECASE" runat="server"></asp:Literal></td>
                    </tr>
                    <tr>
                        <th>發文日期：</th>
                        <td><asp:Literal ID="litEDATE" runat="server"></asp:Literal></td>
                    </tr>
                    <tr>
                        <th>資料來源：</th>
                        <td><pre><asp:Literal ID="litESOURCE" runat="server"></asp:Literal></pre></td>
                    </tr>
                    <tr id="trERelaLaw" runat="server">
                        <th><asp:HyperLink ID="hlkERelaLawTitle" runat="server" Text="相關法條"></asp:HyperLink>：</th>
                        <td><asp:Literal ID="litERelaLaw" runat="server"></asp:Literal></td>
                    </tr>
                    <tr id="trEDATA" runat="server">
                        <th><span style="margin-right:2em;">要</span>旨：</th>
                        <td><pre><asp:Literal ID="litEDATA" runat="server"></asp:Literal></pre></td>
                    </tr>
                    <tr>
                        <td colspan="2" class="m-td">
                            <pre><asp:Literal ID="litEFULL" runat="server"></asp:Literal></pre>
                        </td>
                    </tr>
                    <tr id="trEEDITNOTE" runat="server" visible="false">
                        <th><span style="margin-right:2em;">編</span>註：</th>
                        <td><pre><asp:Literal ID="litEEDITNOTE" runat="server"></asp:Literal></pre></td>
                    </tr>
                </table>
                <table id="tableFile" runat="server" visible="false" class="my-table tab-ex"></table>
            </asp:Panel>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
    <%switch (rqrtype)
        {
            case "C":
            case "J1":
            case "J2":
            case "D":
            case "Q":
    %>
    <script type="text/javascript">
        $(function () {
            $().ready(function () {
                GoogleAnanlytice('資料瀏覽記錄', '司法判解');
            });
        });
    </script>
    <%  break;
        case "E":
            if (NTPC == "新北市政府")
            {
    %>
    <script type="text/javascript">
        $(function () {
            $().ready(function () {
                GoogleAnanlytice('資料瀏覽記錄', '本府主管行政函釋');
            });
        });
    </script>
    <%    }
        else
        {
    %>
    <script type="text/javascript">
        $(function () {
            $().ready(function () {
                GoogleAnanlytice('資料瀏覽記錄', '相關行政函釋');
            });
        });
    </script>
    <%   }
                break;
            default:
                break;
        }
    %>
</asp:Content>

