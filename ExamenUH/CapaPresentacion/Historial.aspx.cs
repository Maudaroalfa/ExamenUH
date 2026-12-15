using ExamenUH.CapaLogica;
using System;

namespace ExamenUH.CapaPresentacion
{
    public partial class Historial : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IdUsuario"] == null)
            {
                Response.Redirect("Login.aspx");
            }
            if (!IsPostBack)
            {
                // El administrador ve todos; el estudiante solo los suyos
                gvHistorial.DataSource = Examen_Logica.Historial((int)Session["IdUsuario"], Session["Rol"].ToString() == "Administrador");
                gvHistorial.DataBind();
            }
        }

        protected void btnVer_Click(object sender, EventArgs e)
        {
            int idIntento;
            if (!int.TryParse(txtIntento.Text, out idIntento))
            {
                lblMensaje.Text = "Escriba el número de intento.";
                return;
            }
            Session["IdResultado"] = idIntento;
            Response.Redirect("Notafinal.aspx");
        }
    }
}
