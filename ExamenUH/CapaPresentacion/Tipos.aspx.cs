using ExamenUH.CapaLogica;
using ExamenUH.Entidades;
using System;

namespace ExamenUH.CapaPresentacion
{
    public partial class Tipos : System.Web.UI.Page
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
            gvDatos.DataSource = Tipos_Logica.Listar();
            gvDatos.DataBind();
        }

        private int LeerCodigo()
        {
            int codigo;
            int.TryParse(txtCodigo.Text, out codigo);
            return codigo;
        }

        private Cls_Tipo LeerFormulario()
        {
            Cls_Tipo tipo = new Cls_Tipo();
            tipo.IdTipo = LeerCodigo();
            tipo.Nombre = txtNombre.Text.Trim();
            return tipo;
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = Tipos_Logica.Agregar(LeerFormulario());
            LlenarGrid();
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = Tipos_Logica.Actualizar(LeerFormulario());
            LlenarGrid();
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = Tipos_Logica.Eliminar(LeerCodigo());
            LlenarGrid();
        }
    }
}
