<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="index.aspx.cs" Inherits="index" %>

<%@ Register Src="~/controls/pager.ascx" TagPrefix="uc1" TagName="pager" %>
<%@ Register Src="~/controls/printer.ascx" TagPrefix="uc1" TagName="printer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph_head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph_content" runat="Server">
    <div id="Law-Content">
        <div class="row align-items-center page-header">
            <div id="title" class="col-md-3">法規動態</div>
            <ul class="col-md-6 sub-menu">
                <li><a href="index.aspx" rel="noopener noreferrer"><span id="all">全　部</span></a></li>
                <li><a href="index.aspx?type=o" rel="noopener noreferrer"><span id="o">自治法規</span></a></li>
                <li><a href="index.aspx?type=r" rel="noopener noreferrer"><span id="r">行政規則</span></a></li>
                <li id="ld" runat="server" visible="false"><a href="index.aspx?type=d" rel="noopener noreferrer"><span id="d">行政函釋</span></a></li>
            </ul>
            <div class="col-md-3 btn-tools">
                <a class="rss" id="hlkRSS" runat="server" visible="false" href="/rss.aspx" target="_blank" rel="noopener noreferrer" title="另開新視窗">
                    <img src="/images/rss.png" alt="RSS" /></a>
                <uc1:printer runat="server" ID="printer" />
            </div>
        </div>
        <div id="divShowNews" name="divShowNews" class="row align-items-center page-header" ><font style="color:red">XXXXOOOOXOOXOXOXO</font></div>
        
        <asp:Panel ID="pnlNoData" runat="server" Visible="False">
            <table class="tab-News">
                <thead>
                    <tr>
                        <th scope="col" width="10%">公(發)布日</th>
                        <th scope="col" width="10%">類別</th>
                        <th scope="col" width="80%"><span class="th-memo">摘要</span></th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td scope="row" align="center" colspan="3"><span class="tab-nodata">目前無資料</span></td>
                    </tr>
                </tbody>
            </table>
        </asp:Panel>
        <asp:Repeater ID="rptNews" runat="server" OnItemDataBound="rptNews_ItemDataBound">
            <HeaderTemplate>
                <table class="tab-News">
                    <thead>
                        <tr>
                            <th width="10%">公(發)布日</th>
                            <th width="10%">類別</th>
                            <th width="80%"><span class="th-memo">摘要</span></th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr valign="top">
                    <td align="center" valign="top" class="date">
                        <asp:Literal ID="litPOSTDATE" runat="server"></asp:Literal></td>
                    <td align="center" valign="top" nowrap="nowrap">
                        <asp:Literal ID="litCLASS" runat="server"></asp:Literal></td>
                    <td align="left" valign="top">
                        <div class="d-flex flex-nowrap">
                            <div class="col-flie"><asp:Image ID="imgFID" runat="server"/></div>
                            <div class="col-title"><asp:HyperLink ID="hlkMSGID" runat="server" NavigateUrl="news.aspx?msgid="></asp:HyperLink></div>
                        </div></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                </tbody>
            </table>
            <uc1:pager runat="server" ID="pager" />
            </FooterTemplate>
        </asp:Repeater>
    </div>

    <script>
        checkStartDay = new Date('2024/8/30 11:00:00');
        checkEndDay = new Date('2024/8/30 23:59:59');
        const now = new Date();
        const day = now.getDay(); // returns a number representing the day of the week, starting with 0 for Sunday
        const hours = now.getHours();
        const minutes = now.getMinutes();

        element = document.getElementById('divShowNews');

        if (now >= checkStartDay && now <= checkEndDay) {
            element.style.display = 'block';
        } else {
            element.style.display = 'none';
        }//end if


    </script>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph_footer" runat="Server">
</asp:Content>


