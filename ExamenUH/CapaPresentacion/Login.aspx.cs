using ExamenUH.CapaLogica;
using ExamenUH.Entidades;
using System;

namespace ExamenUH.CapaPresentacion
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            if (txtCorreo.Text.Trim() == "" || txtClave.Text == "")
            {
                lblMensaje.Text = "Escriba el correo y la clave.";
                return;
            }

            Cls_Usuario usuario = Usuarios_Logica.IniciarSesion(txtCorreo.Text, txtClave.Text);

            if (usuario == null)
            {
                // No se dice si fallo el correo o la clave
                lblMensaje.Text = "Correo o clave incorrectos.";
                return;
            }

            // Se guarda el usuario en la sesion de ASP.NET (cada usuario tiene la suya)
            Session["IdUsuario"] = usuario.IdUsuario;
            Session["Nombre"] = usuario.NombreCompleto;
            Session["Rol"] = usuario.Rol;
            Response.Redirect("Inicio.aspx");
        }
    }
}
