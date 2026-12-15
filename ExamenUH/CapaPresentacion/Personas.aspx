<%@ Page Title="Personas" Language="C#" MasterPageFile="~/CapaPresentacion/Site.Master" AutoEventWireup="true" CodeBehind="Personas.aspx.cs" Inherits="ExamenUH.CapaPresentacion.Personas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Contenido" runat="server">
    <h1>Personas</h1>

    <div class="formulario">
        <label>Código (solo para actualizar o eliminar)</label>
        <asp:TextBox ID="txtCodigo" runat="server"></asp:TextBox>
        <label>Identificación</label>
        <asp:TextBox ID="txtIdentificacion" runat="server"></asp:TextBox>
        <label>Nombre</label>
        <asp:TextBox ID="txtNombre" runat="server"></asp:TextBox>
        <label>Apellidos</label>
        <asp:TextBox ID="txtApellidos" runat="server"></asp:TextBox>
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
