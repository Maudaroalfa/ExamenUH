using ExamenUH.CapaLogica;
using ExamenUH.Entidades;
using System;

namespace ExamenUH.CapaPresentacion
{
    public partial class Usuarios : System.Web.UI.Page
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
            gvDatos.DataSource = Usuarios_Logica.Listar();
            gvDatos.DataBind();
        }

        private int LeerCodigo()
        {
            int codigo;
            int.TryParse(txtCodigo.Text, out codigo);
            return codigo;
        }

        private Cls_Usuario LeerFormulario()
        {
            Cls_Usuario usuario = new Cls_Usuario();
            int numero;
            usuario.IdUsuario = LeerCodigo();
            int.TryParse(txtIdPersona.Text, out numero);
            usuario.IdPersona = numero;
            int.TryParse(txtIdRol.Text, out numero);
            usuario.IdRol = numero;
            usuario.Correo = txtCorreo.Text.Trim();
            usuario.Clave = txtClave.Text;
            return usuario;
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = Usuarios_Logica.Agregar(LeerFormulario());
            LlenarGrid();
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = Usuarios_Logica.Actualizar(LeerFormulario());
            LlenarGrid();
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = Usuarios_Logica.Eliminar(LeerCodigo(), (int)Session["IdUsuario"]);
            LlenarGrid();
        }
    }
}
