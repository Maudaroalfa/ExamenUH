<%@ Page Title="Resultado" Language="C#" MasterPageFile="~/CapaPresentacion/Site.Master" AutoEventWireup="true" CodeBehind="Notafinal.aspx.cs" Inherits="ExamenUH.CapaPresentacion.Notafinal" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Contenido" runat="server">
    <h1>Resultado del examen</h1>
    <div class="tarjeta">
        <p>Intento <asp:Label ID="lblIntento" runat="server"></asp:Label> de <asp:Label ID="lblNombre" runat="server"></asp:Label></p>
        <p class="nota">Nota: <asp:Label ID="lblNota" runat="server"></asp:Label></p>
        <p>Estado: <asp:Label ID="lblEstado" runat="server"></asp:Label></p>
        <p>Aciertos: <asp:Label ID="lblAciertos" runat="server"></asp:Label></p>
    </div>

    <h2>Preguntas falladas</h2>
    <div class="tabla-scroll">
        <asp:GridView ID="gvFalladas" runat="server" CssClass="tabla" EmptyDataText="No falló ninguna pregunta."></asp:GridView>
    </div>
</asp:Content>
