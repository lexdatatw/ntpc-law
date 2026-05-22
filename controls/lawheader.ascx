<%@ Control Language="C#" AutoEventWireup="true" CodeFile="lawheader.ascx.cs" Inherits="controls_lawheader" %>
<tr class="sub-title">
    <th id="title" runat="server">法規名稱：</th>
    <td id="law" runat="server">
        <asp:HyperLink ID="hlkLNNAME" runat="server"></asp:HyperLink>
        <asp:Literal ID="litLNNDATE" runat="server"></asp:Literal><asp:Literal ID="litFLNO" runat="server"></asp:Literal></td>
</tr>