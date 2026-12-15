<%@ Page Title="Preguntas" Language="C#" MasterPageFile="~/CapaPresentacion/Site.Master" AutoEventWireup="true" CodeBehind="Preguntas.aspx.cs" Inherits="ExamenUH.CapaPresentacion.Preguntas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Contenido" runat="server">
    <h1>Preguntas y opciones</h1>

    <h2>Pregunta</h2>
    <div class="formulario">
        <label>Código de la pregunta (para actualizar, eliminar o ver opciones)</label>
        <asp:TextBox ID="txtIdPregunta" runat="server"></asp:TextBox>
        <label>Código del tipo (1 = Selección única, 2 = Falso o verdadero)</label>
        <asp:TextBox ID="txtIdTipo" runat="server"></asp:TextBox>
        <label>Enunciado</label>
        <asp:TextBox ID="txtEnunciado" runat="server"></asp:TextBox>
    </div>
    <div class="botones">
        <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="boton" OnClick="btnAgregar_Click" />
        <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" CssClass="boton" OnClick="btnActualizar_Click" />
        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="boton peligro" OnClick="btnEliminar_Click" />
        <asp:Button ID="btnVerOpciones" runat="server" Text="Ver opciones" CssClass="boton secundario" OnClick="btnVerOpciones_Click" />
    </div>
    <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje"></asp:Label>

    <h2><asp:Label ID="lblOpcionesDe" runat="server" Text="Opciones (escriba el código de una pregunta y presione Ver opciones)"></asp:Label></h2>
    <div class="formulario">
        <label>Código de la opción (para actualizar o eliminar)</label>
        <asp:TextBox ID="txtIdOpcion" runat="server"></asp:TextBox>
        <label>Descripción</label>
        <asp:TextBox ID="txtDescripcion" runat="server"></asp:TextBox>
        <label>¿Es la correcta? (1 = sí, 0 = no)</label>
        <asp:TextBox ID="txtCorrecta" runat="server" Text="0"></asp:TextBox>
    </div>
    <div class="botones">
        <asp:Button ID="btnAgregarOpcion" runat="server" Text="Agregar opción" CssClass="boton" OnClick="btnAgregarOpcion_Click" />
        <asp:Button ID="btnActualizarOpcion" runat="server" Text="Actualizar opción" CssClass="boton" OnClick="btnActualizarOpcion_Click" />
        <asp:Button ID="btnEliminarOpcion" runat="server" Text="Eliminar opción" CssClass="boton peligro" OnClick="btnEliminarOpcion_Click" />
    </div>
    <asp:Label ID="lblMensajeOpcion" runat="server" CssClass="mensaje"></asp:Label>

    <div class="tabla-scroll">
        <asp:GridView ID="gvOpciones" runat="server" CssClass="tabla"></asp:GridView>
    </div>

    <h2>Todas las preguntas</h2>
    <div class="tabla-scroll">
        <asp:GridView ID="gvPreguntas" runat="server" CssClass="tabla"></asp:GridView>
    </div>
</asp:Content>
