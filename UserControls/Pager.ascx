<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Pager.ascx.cs" Inherits="UserControls_Pager" %>


<!-- Pager -->
<div id="PagerContainer" class="pagination pagination-centered" runat="server">
    <asp:BulletedList ID="BLT_Pager" runat="server" DisplayMode="LinkButton" OnClick="Pager_Click"></asp:BulletedList>
    <div id="PagerSummaryContainer" runat="server">
        <asp:Label ID="LBL_Resumen" runat="server"></asp:Label>
    </div>
</div>
<!-- End Pager -->
