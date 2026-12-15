using System;

namespace ExamenUH.CapaPresentacion
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IdUsuario"] == null)
            {
                return;
            }

            lblUsuario.Text = Session["Nombre"] + " (" + Session["Rol"] + ")";

            // Los botones de administracion solo los ve el administrador
            bool esAdmin = Session["Rol"].ToString() == "Administrador";
            btnRoles.Visible = esAdmin;
            btnTipos.Visible = esAdmin;
            btnPersonas.Visible = esAdmin;
            btnUsuarios.Visible = esAdmin;
            btnPreguntas.Visible = esAdmin;
        }

        protected void btnInicio_Click(object sender, EventArgs e)
        {
            Response.Redirect("Inicio.aspx");
        }

        protected void btnHistorial_Click(object sender, EventArgs e)
        {
            Response.Redirect("Historial.aspx");
        }

        protected void btnRoles_Click(object sender, EventArgs e)
        {
            Response.Redirect("Roles.aspx");
        }

        protected void btnTipos_Click(object sender, EventArgs e)
        {
            Response.Redirect("Tipos.aspx");
        }

        protected void btnPersonas_Click(object sender, EventArgs e)
        {
            Response.Redirect("Personas.aspx");
        }

        protected void btnUsuarios_Click(object sender, EventArgs e)
        {
            Response.Redirect("Usuarios.aspx");
        }

        protected void btnPreguntas_Click(object sender, EventArgs e)
        {
            Response.Redirect("Preguntas.aspx");
        }

        protected void btnSalir_Click(object sender, EventArgs e)
        {
            Response.Redirect("Logout.aspx");
        }
    }
}
