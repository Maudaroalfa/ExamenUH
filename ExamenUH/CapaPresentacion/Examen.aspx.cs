using ExamenUH.CapaLogica;
using ExamenUH.Entidades;
using System;
using System.Collections.Generic;

namespace ExamenUH.CapaPresentacion
{
    public partial class Examen : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IdUsuario"] == null)
            {
                Response.Redirect("Login.aspx");
            }
            if (Session["IdIntento"] == null)
            {
                Response.Redirect("Inicio.aspx");
                return;
            }

            if (!IsPostBack)
            {
                MostrarPregunta();
            }
        }

        private void MostrarPregunta()
        {
            List<Cls_Pregunta> preguntas = Examen_Logica.ObtenerPreguntas();
            if (preguntas.Count == 0)
            {
                lblMensaje.Text = "No hay preguntas registradas.";
                return;
            }

            // El intento y la pregunta actual estan en la sesion (cada usuario tiene la suya)
            int idIntento = (int)Session["IdIntento"];
            int indice = (int)Session["Indice"];

            Cls_Pregunta actual = preguntas[indice];
            lblNumero.Text = (indice + 1).ToString();
            lblTotal.Text = preguntas.Count.ToString();
            lblPregunta.Text = actual.Enunciado;

            // Se crean tantas opciones como tenga la pregunta en la base
            rblOpciones.DataSource = Examen_Logica.ObtenerOpciones(actual.IdPregunta);
            rblOpciones.DataTextField = "Descripcion";
            rblOpciones.DataValueField = "IdRespuesta";
            rblOpciones.DataBind();

            // Si ya la habia respondido, se marca la que eligio
            int guardada = Examen_Logica.ObtenerRespuestaGuardada(idIntento, actual.IdPregunta);
            if (guardada > 0)
            {
                rblOpciones.SelectedValue = guardada.ToString();
            }

            btnAnterior.Enabled = indice > 0;
            btnSiguiente.Visible = indice < preguntas.Count - 1;
            btnFinalizar.Visible = indice == preguntas.Count - 1;
        }

        // Guarda en la base la opcion marcada en la pregunta actual
        private void GuardarSeleccion()
        {
            if (rblOpciones.SelectedIndex == -1) return;

            List<Cls_Pregunta> preguntas = Examen_Logica.ObtenerPreguntas();
            int indice = (int)Session["Indice"];
            int idPregunta = preguntas[indice].IdPregunta;
            int idRespuesta = int.Parse(rblOpciones.SelectedValue);
            Examen_Logica.GuardarRespuesta((int)Session["IdIntento"], (int)Session["IdUsuario"], idPregunta, idRespuesta);
        }

        protected void btnSiguiente_Click(object sender, EventArgs e)
        {
            GuardarSeleccion();
            int indice = (int)Session["Indice"];
            if (indice < Examen_Logica.ObtenerPreguntas().Count - 1)
            {
                Session["Indice"] = indice + 1;
            }
            MostrarPregunta();
        }

        protected void btnAnterior_Click(object sender, EventArgs e)
        {
            GuardarSeleccion();
            int indice = (int)Session["Indice"];
            if (indice > 0)
            {
                Session["Indice"] = indice - 1;
            }
            MostrarPregunta();
        }

        protected void btnFinalizar_Click(object sender, EventArgs e)
        {
            GuardarSeleccion();

            int idIntento = (int)Session["IdIntento"];
            Examen_Logica.FinalizarExamen(idIntento, (int)Session["IdUsuario"]);

            Session["IdIntento"] = null;
            Session["Indice"] = null;
            Session["IdResultado"] = idIntento;
            Response.Redirect("Notafinal.aspx");
        }
    }
}
