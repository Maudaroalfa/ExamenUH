<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/CapaPresentacion/Site.Master" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="ExamenUH.CapaPresentacion.Inicio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Contenido" runat="server">
    <h1>Bienvenido</h1>
    <div class="tarjeta">
        <p>El examen tiene <asp:Label ID="lblCantidad" runat="server"></asp:Label> preguntas.</p>
        <p>Puede moverse con Anterior y Siguiente y cambiar sus respuestas antes de finalizar.
           Se aprueba con <asp:Label ID="lblMinima" runat="server"></asp:Label>.</p>
        <p>Si dejó un examen sin terminar, continúa donde lo dejó.</p>
        <asp:Button ID="btnIniciar" runat="server" Text="Iniciar examen" CssClass="boton" OnClick="btnIniciar_Click" />
    </div>
</asp:Content>
