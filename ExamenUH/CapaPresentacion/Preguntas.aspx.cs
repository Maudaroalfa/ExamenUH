using ExamenUH.CapaLogica;
using ExamenUH.Entidades;
using System;

namespace ExamenUH.CapaPresentacion
{
    // La pregunta y sus opciones se administran en la misma pantalla
    public partial class Preguntas : System.Web.UI.Page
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
                LlenarTipos();
                LlenarPreguntas();
            }
        }

        private void LlenarTipos()
        {
            ddlTipo.DataSource = Tipos_Logica.Listar();
            ddlTipo.DataTextField = "Nombre";
            ddlTipo.DataValueField = "Codigo";
            ddlTipo.DataBind();
        }

        private void LlenarPreguntas()
        {
            gvPreguntas.DataSource = Preguntas_Logica.Listar();
            gvPreguntas.DataBind();
        }

        private void LlenarOpciones(int idPregunta)
        {
            lblOpcionesDe.Text = "Opciones de la pregunta " + idPregunta;
            gvOpciones.DataSource = Preguntas_Logica.ListarOpciones(idPregunta);
            gvOpciones.DataBind();
        }

        private int LeerIdPregunta()
        {
            int id;
            int.TryParse(txtIdPregunta.Text, out id);
            return id;
        }

        private Cls_Pregunta LeerPregunta()
        {
            Cls_Pregunta pregunta = new Cls_Pregunta();
            int idTipo;
            int.TryParse(txtIdTipo.Text, out idTipo);
            pregunta.IdPregunta = LeerIdPregunta();
            pregunta.IdTipo = idTipo;
            pregunta.Enunciado = txtEnunciado.Text;
            return pregunta;
        }

        private Cls_Respuesta LeerOpcion()
        {
            Cls_Respuesta opcion = new Cls_Respuesta();
            int idOpcion;
            int.TryParse(txtIdOpcion.Text, out idOpcion);
            opcion.IdRespuesta = idOpcion;
            opcion.IdPregunta = LeerIdPregunta();
            opcion.Descripcion = txtDescripcion.Text;
            opcion.EsCorrecta = txtCorrecta.Text == "1";
            return opcion;
        }

        // ---------- Pregunta ----------

        // Agrega la pregunta y sus opciones de una sola vez
        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            int idTipo;
            int.TryParse(ddlTipo.SelectedValue, out idTipo);

            Cls_Pregunta pregunta = new Cls_Pregunta();
            pregunta.IdTipo = idTipo;
            pregunta.Enunciado = txtNueva.Text;

            string[] opciones = { txtOpcion1.Text, txtOpcion2.Text, txtOpcion3.Text, txtOpcion4.Text };
            int correcta = int.Parse(ddlCorrecta.SelectedValue);

            lblMensajeNueva.Text = Preguntas_Logica.Agregar(pregunta, opciones, correcta);

            // Si se agrego, se limpian los campos para escribir otra
            if (pregunta.IdPregunta > 0)
            {
                txtNueva.Text = "";
                txtOpcion1.Text = "";
                txtOpcion2.Text = "";
                txtOpcion3.Text = "";
                txtOpcion4.Text = "";
                LlenarPreguntas();
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = Preguntas_Logica.Actualizar(LeerPregunta());
            LlenarPreguntas();
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = Preguntas_Logica.Eliminar(LeerIdPregunta());
            gvOpciones.DataSource = null;
            gvOpciones.DataBind();
            LlenarPreguntas();
        }

        protected void btnVerOpciones_Click(object sender, EventArgs e)
        {
            if (LeerIdPregunta() <= 0)
            {
                lblMensaje.Text = "Escriba el código de la pregunta.";
                return;
            }
            LlenarOpciones(LeerIdPregunta());
        }

        // ---------- Opciones ----------

        protected void btnAgregarOpcion_Click(object sender, EventArgs e)
        {
            lblMensajeOpcion.Text = Preguntas_Logica.AgregarOpcion(LeerOpcion());
            LlenarOpciones(LeerIdPregunta());
            LlenarPreguntas();
        }

        protected void btnActualizarOpcion_Click(object sender, EventArgs e)
        {
            lblMensajeOpcion.Text = Preguntas_Logica.ActualizarOpcion(LeerOpcion());
            LlenarOpciones(LeerIdPregunta());
        }

        protected void btnEliminarOpcion_Click(object sender, EventArgs e)
        {
            lblMensajeOpcion.Text = Preguntas_Logica.EliminarOpcion(LeerOpcion().IdRespuesta, LeerIdPregunta());
            LlenarOpciones(LeerIdPregunta());
            LlenarPreguntas();
        }
    }
}
