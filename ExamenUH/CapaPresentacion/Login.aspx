<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ExamenUH.CapaPresentacion.Login" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Iniciar sesión - Examen UH</title>
    <link href="~/css/Estilos.css" rel="stylesheet" />
</head>
<body class="fondo-login">
    <form id="form1" runat="server" class="caja-login">
        <h1>Examen UH</h1>
        <p>Inicie sesión para continuar</p>

        <label for="txtCorreo">Correo</label>
        <asp:TextBox ID="txtCorreo" runat="server"></asp:TextBox>

        <label for="txtClave">Clave</label>
        <asp:TextBox ID="txtClave" runat="server" TextMode="Password"></asp:TextBox>

        <asp:Button ID="btnIngresar" runat="server" Text="Ingresar" CssClass="boton" OnClick="btnIngresar_Click" />
        <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje"></asp:Label>
    </form>
</body>
</html>
