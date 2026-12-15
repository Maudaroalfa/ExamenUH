using ExamenUH.CapaLogica;
using System;

namespace ExamenUH.CapaPresentacion
{
    public partial class Inicio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IdUsuario"] == null)
            {
                Response.Redirect("Login.aspx");
            }
            if (!IsPostBack)
            {
                lblCantidad.Text = Examen_Logica.ObtenerPreguntas().Count.ToString();
                lblMinima.Text = Examen_Logica.NotaMinima.ToString();
            }
        }

        protected void btnIniciar_Click(object sender, EventArgs e)
        {
            // El intento y la pregunta actual se guardan en la sesion de este usuario
            Session["IdIntento"] = Examen_Logica.IniciarExamen((int)Session["IdUsuario"]);
            Session["Indice"] = 0;
            Response.Redirect("Examen.aspx");
        }
    }
}
