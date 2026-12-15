using ExamenUH.CapaDatos;
using ExamenUH.Entidades;
using System.Data;

namespace ExamenUH.CapaLogica
{
    // Reglas del CRUD de preguntas y de sus opciones (respuestas)
    public class Preguntas_Logica
    {
        public static DataTable Listar()
        {
            return Preguntas_Datos.Listar();
        }

        // Si se agrega, deja en pregunta.IdPregunta el codigo nuevo
        public static string Agregar(Cls_Pregunta pregunta)
        {
            if (pregunta.IdTipo <= 0) return "Escriba el código del tipo.";
            if (string.IsNullOrWhiteSpace(pregunta.Enunciado)) return "El enunciado es obligatorio.";

            pregunta.IdPregunta = Preguntas_Datos.Agregar(pregunta);
            if (pregunta.IdPregunta == 0) return "No se pudo agregar la pregunta (revise el código del tipo).";
            return "Pregunta " + pregunta.IdPregunta + " agregada. Ahora agregue sus opciones.";
        }

        public static string Actualizar(Cls_Pregunta pregunta)
        {
            if (pregunta.IdPregunta <= 0) return "Escriba el código de la pregunta.";
            if (pregunta.IdTipo <= 0) return "Escriba el código del tipo.";
            if (string.IsNullOrWhiteSpace(pregunta.Enunciado)) return "El enunciado es obligatorio.";

            int resultado = Preguntas_Datos.Actualizar(pregunta);
            if (resultado == DBconn.EnUso) return "Ese tipo no existe.";
            if (resultado != DBconn.Correcto) return "No se pudo actualizar la pregunta.";
            return "Pregunta actualizada.";
        }

        // Al borrar la pregunta se borran sus opciones (on delete cascade).
        // Si ya alguien la respondio en un examen, la base no deja borrarla.
        public static string Eliminar(int idPregunta)
        {
            if (idPregunta <= 0) return "Escriba el código de la pregunta.";

            int resultado = Preguntas_Datos.Eliminar(idPregunta);
            if (resultado == DBconn.EnUso) return "No se puede eliminar: la pregunta ya fue respondida en algún examen.";
            if (resultado != DBconn.Correcto) return "No se pudo eliminar la pregunta.";
            return "Pregunta eliminada junto con sus opciones.";
        }

        // ---------- Opciones de la pregunta ----------

        public static DataTable ListarOpciones(int idPregunta)
        {
            return Respuestas_Datos.Listar(idPregunta);
        }

        private static string ValidarOpcion(Cls_Respuesta respuesta)
        {
            if (respuesta.IdPregunta <= 0) return "Escriba el código de la pregunta.";
            if (string.IsNullOrWhiteSpace(respuesta.Descripcion)) return "La descripción de la opción es obligatoria.";

            // Regla: una sola respuesta correcta por pregunta
            if (respuesta.EsCorrecta && Respuestas_Datos.ContarCorrectas(respuesta.IdPregunta, respuesta.IdRespuesta) > 0)
                return "Esta pregunta ya tiene una respuesta correcta. Desmárquela primero.";
            return "";
        }

        public static string AgregarOpcion(Cls_Respuesta respuesta)
        {
            string error = ValidarOpcion(respuesta);
            if (error != "") return error;

            int resultado = Respuestas_Datos.Agregar(respuesta);
            if (resultado == DBconn.EnUso) return "Esa pregunta no existe.";
            if (resultado == DBconn.Repetido) return "Esta pregunta ya tiene una respuesta correcta.";
            if (resultado != DBconn.Correcto) return "No se pudo agregar la opción.";
            return "Opción agregada.";
        }

        public static string ActualizarOpcion(Cls_Respuesta respuesta)
        {
            if (respuesta.IdRespuesta <= 0) return "Escriba el código de la opción.";
            string error = ValidarOpcion(respuesta);
            if (error != "") return error;

            int resultado = Respuestas_Datos.Actualizar(respuesta);
            if (resultado == DBconn.Repetido) return "Esta pregunta ya tiene una respuesta correcta.";
            if (resultado != DBconn.Correcto) return "No se pudo actualizar la opción.";
            return "Opción actualizada.";
        }

        public static string EliminarOpcion(int idRespuesta, int idPregunta)
        {
            if (idRespuesta <= 0) return "Escriba el código de la opción.";

            int resultado = Respuestas_Datos.Eliminar(idRespuesta, idPregunta);
            if (resultado == DBconn.EnUso) return "No se puede eliminar: esa opción ya fue elegida en algún examen.";
            if (resultado != DBconn.Correcto) return "No se pudo eliminar la opción.";
            return "Opción eliminada.";
        }
    }
}
