using ExamenUH.CapaLogica;
using ExamenUH.Entidades;
using System;

namespace ExamenUH.CapaPresentacion
{
    public partial class Roles : System.Web.UI.Page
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
            gvDatos.DataSource = Roles_Logica.Listar();
            gvDatos.DataBind();
        }

        private int LeerCodigo()
        {
            int codigo;
            int.TryParse(txtCodigo.Text, out codigo);
            return codigo;
        }

        private Cls_Rol LeerFormulario()
        {
            Cls_Rol rol = new Cls_Rol();
            rol.IdRol = LeerCodigo();
            rol.Nombre = txtNombre.Text.Trim();
            return rol;
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = Roles_Logica.Agregar(LeerFormulario());
            LlenarGrid();
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = Roles_Logica.Actualizar(LeerFormulario());
            LlenarGrid();
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = Roles_Logica.Eliminar(LeerCodigo());
            LlenarGrid();
        }
    }
}
