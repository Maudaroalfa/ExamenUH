<%@ Page Title="Examen" Language="C#" MasterPageFile="~/CapaPresentacion/Site.Master" AutoEventWireup="true" CodeBehind="Examen.aspx.cs" Inherits="ExamenUH.CapaPresentacion.Examen" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Contenido" runat="server">
    <h1>Examen</h1>
    <div class="tarjeta">
        <p class="numero">Pregunta <asp:Label ID="lblNumero" runat="server"></asp:Label> de <asp:Label ID="lblTotal" runat="server"></asp:Label></p>
        <asp:Label ID="lblPregunta" runat="server" CssClass="pregunta"></asp:Label>

        <%-- Las opciones salen de la base: puede haber 2, 3, 4 o las que sean --%>
        <asp:RadioButtonList ID="rblOpciones" runat="server" CssClass="opciones"></asp:RadioButtonList>

        <div class="botones">
            <asp:Button ID="btnAnterior" runat="server" Text="Anterior" CssClass="boton secundario" OnClick="btnAnterior_Click" />
            <asp:Button ID="btnSiguiente" runat="server" Text="Siguiente" CssClass="boton" OnClick="btnSiguiente_Click" />
            <asp:Button ID="btnFinalizar" runat="server" Text="Finalizar examen" CssClass="boton" OnClick="btnFinalizar_Click" />
        </div>
        <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje"></asp:Label>
    </div>
</asp:Content>
