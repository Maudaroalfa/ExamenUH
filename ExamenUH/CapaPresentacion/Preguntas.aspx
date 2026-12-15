<%@ Page Title="Preguntas" Language="C#" MasterPageFile="~/CapaPresentacion/Site.Master" AutoEventWireup="true" CodeBehind="Preguntas.aspx.cs" Inherits="ExamenUH.CapaPresentacion.Preguntas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Contenido" runat="server">
    <h1>Preguntas y opciones</h1>

    <h2>Agregar una pregunta</h2>
    <div class="formulario">
        <label>Tipo</label>
        <asp:DropDownList ID="ddlTipo" runat="server"></asp:DropDownList>
        <label>Pregunta</label>
        <asp:TextBox ID="txtNueva" runat="server"></asp:TextBox>
        <label>Opción 1</label>
        <asp:TextBox ID="txtOpcion1" runat="server"></asp:TextBox>
        <label>Opción 2</label>
        <asp:TextBox ID="txtOpcion2" runat="server"></asp:TextBox>
        <label>Opción 3 (puede quedar vacía)</label>
        <asp:TextBox ID="txtOpcion3" runat="server"></asp:TextBox>
        <label>Opción 4 (puede quedar vacía)</label>
        <asp:TextBox ID="txtOpcion4" runat="server"></asp:TextBox>
        <label>¿Cuál es la correcta?</label>
        <asp:DropDownList ID="ddlCorrecta" runat="server">
            <asp:ListItem Value="1">Opción 1</asp:ListItem>
            <asp:ListItem Value="2">Opción 2</asp:ListItem>
            <asp:ListItem Value="3">Opción 3</asp:ListItem>
            <asp:ListItem Value="4">Opción 4</asp:ListItem>
        </asp:DropDownList>
    </div>
    <div class="botones">
        <asp:Button ID="btnAgregar" runat="server" Text="Agregar pregunta" CssClass="boton" OnClick="btnAgregar_Click" />
    </div>
    <asp:Label ID="lblMensajeNueva" runat="server" CssClass="mensaje"></asp:Label>

    <h2>Cambiar o eliminar una pregunta</h2>
    <div class="formulario">
        <label>Código de la pregunta (para actualizar, eliminar o ver opciones)</label>
        <asp:TextBox ID="txtIdPregunta" runat="server"></asp:TextBox>
        <label>Código del tipo (1 = Selección única, 2 = Falso o verdadero)</label>
        <asp:TextBox ID="txtIdTipo" runat="server"></asp:TextBox>
        <label>Enunciado</label>
        <asp:TextBox ID="txtEnunciado" runat="server"></asp:TextBox>
    </div>
    <div class="botones">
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
