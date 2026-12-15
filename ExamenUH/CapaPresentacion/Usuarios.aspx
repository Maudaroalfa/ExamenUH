<%@ Page Title="Usuarios" Language="C#" MasterPageFile="~/CapaPresentacion/Site.Master" AutoEventWireup="true" CodeBehind="Usuarios.aspx.cs" Inherits="ExamenUH.CapaPresentacion.Usuarios" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Contenido" runat="server">
    <h1>Usuarios</h1>

    <div class="formulario">
        <label>Código (solo para actualizar o eliminar)</label>
        <asp:TextBox ID="txtCodigo" runat="server"></asp:TextBox>
        <label>Código de persona</label>
        <asp:TextBox ID="txtIdPersona" runat="server"></asp:TextBox>
        <label>Código de rol (1 = Administrador, 2 = Estudiante)</label>
        <asp:TextBox ID="txtIdRol" runat="server"></asp:TextBox>
        <label>Correo</label>
        <asp:TextBox ID="txtCorreo" runat="server"></asp:TextBox>
        <label>Clave (al actualizar, déjela vacía para no cambiarla)</label>
        <asp:TextBox ID="txtClave" runat="server" TextMode="Password"></asp:TextBox>
    </div>

    <div class="botones">
        <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="boton" OnClick="btnAgregar_Click" />
        <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" CssClass="boton" OnClick="btnActualizar_Click" />
        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="boton peligro" OnClick="btnEliminar_Click" />
    </div>
    <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje"></asp:Label>

    <div class="tabla-scroll">
        <asp:GridView ID="gvDatos" runat="server" CssClass="tabla"></asp:GridView>
    </div>
</asp:Content>
