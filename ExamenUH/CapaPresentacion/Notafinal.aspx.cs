using ExamenUH.CapaLogica;
using ExamenUH.Entidades;
using System;

namespace ExamenUH.CapaPresentacion
{
    public partial class Notafinal : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IdUsuario"] == null)
            {
                Response.Redirect("Login.aspx");
            }
            if (Session["IdResultado"] == null)
            {
                Response.Redirect("Historial.aspx");
                return;
            }

            Cls_Intento intento = Examen_Logica.ObtenerIntento((int)Session["IdResultado"]);

            // Un estudiante solo puede ver sus propios intentos
            if (intento == null || (intento.IdUsuario != (int)Session["IdUsuario"] && Session["Rol"].ToString() != "Administrador"))
            {
                Response.Redirect("Historial.aspx");
                return;
            }

            lblIntento.Text = intento.IdIntento.ToString();
            lblNombre.Text = intento.NombreCompleto;

            if (!intento.Finalizado)
            {
                lblEstado.Text = "Este examen todavía no se ha finalizado.";
                return;
            }

            lblNota.Text = intento.Nota.ToString("0.##");
            lblAciertos.Text = intento.Aciertos + " de " + intento.TotalPreguntas;

            if (Examen_Logica.Aprobo(intento.Nota))
            {
                lblEstado.Text = "Aprobado";
                lblEstado.CssClass = "aprobado";
            }
            else
            {
                lblEstado.Text = "Reprobado";
                lblEstado.CssClass = "reprobado";
            }

            gvFalladas.DataSource = Examen_Logica.ObtenerFalladas(intento.IdIntento);
            gvFalladas.DataBind();
        }
    }
}
