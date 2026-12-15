using ExamenUH.CapaLogica;
using ExamenUH.Entidades;
using System;

namespace ExamenUH.CapaPresentacion
{
    public partial class Personas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IdUsuario"] == null)
            {
                Response.Redirect("Login.aspx");
            }
            // Solo el administrador puede entrar
            if (Session["Rol"].ToString() != "Administrador")
            {
                Response.Redirect("Inicio.aspx");
            }

            if (!IsPostBack)
            {
                LlenarGrid();
            }
        }

        private void LlenarGrid()
        {
            gvDatos.DataSource = Personas_Logica.Listar();
            gvDatos.DataBind();
        }

        private int LeerCodigo()
        {
            int codigo;
            int.TryParse(txtCodigo.Text, out codigo);
            return codigo;
        }

        private Cls_Persona LeerFormulario()
        {
            Cls_Persona persona = new Cls_Persona();
            persona.IdPersona = LeerCodigo();
            persona.Identificacion = txtIdentificacion.Text.Trim();
            persona.Nombre = txtNombre.Text.Trim();
            persona.Apellidos = txtApellidos.Text.Trim();
            return persona;
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = Personas_Logica.Agregar(LeerFormulario());
            LlenarGrid();
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = Personas_Logica.Actualizar(LeerFormulario());
            LlenarGrid();
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = Personas_Logica.Eliminar(LeerCodigo());
            LlenarGrid();
        }
    }
}
