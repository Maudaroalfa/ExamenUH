<%@ Page Title="Historial" Language="C#" MasterPageFile="~/CapaPresentacion/Site.Master" AutoEventWireup="true" CodeBehind="Historial.aspx.cs" Inherits="ExamenUH.CapaPresentacion.Historial" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Contenido" runat="server">
    <h1>Historial de intentos</h1>

    <div class="formulario">
        <label>Número de intento</label>
        <asp:TextBox ID="txtIntento" runat="server"></asp:TextBox>
    </div>
    <div class="botones">
        <asp:Button ID="btnVer" runat="server" Text="Ver resultado" CssClass="boton" OnClick="btnVer_Click" />
    </div>
    <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje"></asp:Label>

    <div class="tabla-scroll">
        <asp:GridView ID="gvHistorial" runat="server" CssClass="tabla" EmptyDataText="Todavía no hay intentos."></asp:GridView>
    </div>
</asp:Content>
