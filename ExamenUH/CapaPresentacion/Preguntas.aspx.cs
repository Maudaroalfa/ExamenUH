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
                LlenarPreguntas();
            }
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
            pregunta.Enunciado = txtEnunciado.Text.Trim();
            return pregunta;
        }

        private Cls_Respuesta LeerOpcion()
        {
            Cls_Respuesta opcion = new Cls_Respuesta();
            int idOpcion;
            int.TryParse(txtIdOpcion.Text, out idOpcion);
            opcion.IdRespuesta = idOpcion;
            opcion.IdPregunta = LeerIdPregunta();
            opcion.Descripcion = txtDescripcion.Text.Trim();
            opcion.EsCorrecta = txtCorrecta.Text.Trim() == "1";
            return opcion;
        }

        // ---------- Pregunta ----------

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            Cls_Pregunta pregunta = LeerPregunta();
            lblMensaje.Text = Preguntas_Logica.Agregar(pregunta);

            // Si se agrego, se deja seleccionada para agregarle las opciones
            if (pregunta.IdPregunta > 0)
            {
                txtIdPregunta.Text = pregunta.IdPregunta.ToString();
                LlenarOpciones(pregunta.IdPregunta);
            }
            LlenarPreguntas();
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
