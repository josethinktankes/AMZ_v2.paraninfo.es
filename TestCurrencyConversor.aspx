<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DefaultLayout.master"
    AutoEventWireup="true" CodeFile="TestCurrencyConversor.aspx.cs" Inherits="TestCurrencyConversor" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
    <div class="page-header">
        <h1>
            Conversion de moneda <small>herramienta de simulacion</small></h1>
    </div>
    <div class="innertube">
        <div class="form-inline">
            <div class="form-group">
                <label for="TXT_FromCurrency">
                    De</label>
                <asp:TextBox ID="TXT_FromCurrency" runat="server" placeholder="EUR, USD, CAD, GBP,..."></asp:TextBox>
            </div>
            <div class="form-group">
                <label for="TXT_ToCurrency">
                    A</label>
                <asp:TextBox ID="TXT_ToCurrency" runat="server" placeholder="EUR, USD, CAD, GBP,..."></asp:TextBox>
            </div>
            <asp:LinkButton ID="LNK_Convert" runat="server" OnClick="LNK_Convert_Click" CssClass="btn btn-default">Obtener conversion</asp:LinkButton>
        </div>
    </div>
</asp:Content>
