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

        // Agrega la pregunta y despues sus opciones.
        // correcta es el numero de la opcion correcta (1, 2, 3 o 4)
        public static string Agregar(Cls_Pregunta pregunta, string[] opciones, int correcta)
        {
            if (pregunta.IdTipo <= 0) return "Escoja el tipo de pregunta.";
            if (string.IsNullOrEmpty(pregunta.Enunciado)) return "Escriba la pregunta.";
            if (opciones[0] == "" || opciones[1] == "") return "Escriba al menos las opciones 1 y 2.";
            if (opciones[correcta - 1] == "") return "La opción correcta está vacía.";

            pregunta.IdPregunta = Preguntas_Datos.Agregar(pregunta);
            if (pregunta.IdPregunta == 0) return "No se pudo agregar la pregunta.";

            for (int i = 0; i < opciones.Length; i++)
            {
                // Las opciones vacias no se guardan
                if (opciones[i] != "")
                {
                    Cls_Respuesta opcion = new Cls_Respuesta();
                    opcion.IdPregunta = pregunta.IdPregunta;
                    opcion.Descripcion = opciones[i];
                    opcion.EsCorrecta = (i + 1 == correcta);

                    int resultado = Respuestas_Datos.Agregar(opcion);
                    if (resultado != 1) return "La pregunta " + pregunta.IdPregunta + " se agregó, pero falló la opción " + (i + 1) + ".";
                }
            }
            return "Pregunta " + pregunta.IdPregunta + " agregada con sus opciones.";
        }

        public static string Actualizar(Cls_Pregunta pregunta)
        {
            if (pregunta.IdPregunta <= 0) return "Escriba el código de la pregunta.";
            if (pregunta.IdTipo <= 0) return "Escriba el código del tipo.";
            if (string.IsNullOrEmpty(pregunta.Enunciado)) return "El enunciado es obligatorio.";

            int resultado = Preguntas_Datos.Actualizar(pregunta);
            if (resultado == -2) return "Ese tipo no existe.";
            if (resultado != 1) return "No se pudo actualizar la pregunta.";
            return "Pregunta actualizada.";
        }

        // Al borrar la pregunta se borran sus opciones (on delete cascade).
        // Si ya alguien la respondio en un examen, la base no deja borrarla.
        public static string Eliminar(int idPregunta)
        {
            if (idPregunta <= 0) return "Escriba el código de la pregunta.";

            int resultado = Preguntas_Datos.Eliminar(idPregunta);
            if (resultado == -2) return "No se puede eliminar: la pregunta ya fue respondida en algún examen.";
            if (resultado != 1) return "No se pudo eliminar la pregunta.";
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
            if (string.IsNullOrEmpty(respuesta.Descripcion)) return "La descripción de la opción es obligatoria.";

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
            if (resultado == -2) return "Esa pregunta no existe.";
            if (resultado == -1) return "Esta pregunta ya tiene una respuesta correcta.";
            if (resultado != 1) return "No se pudo agregar la opción.";
            return "Opción agregada.";
        }

        public static string ActualizarOpcion(Cls_Respuesta respuesta)
        {
            if (respuesta.IdRespuesta <= 0) return "Escriba el código de la opción.";
            string error = ValidarOpcion(respuesta);
            if (error != "") return error;

            int resultado = Respuestas_Datos.Actualizar(respuesta);
            if (resultado == -1) return "Esta pregunta ya tiene una respuesta correcta.";
            if (resultado != 1) return "No se pudo actualizar la opción.";
            return "Opción actualizada.";
        }

        public static string EliminarOpcion(int idRespuesta, int idPregunta)
        {
            if (idRespuesta <= 0) return "Escriba el código de la opción.";

            int resultado = Respuestas_Datos.Eliminar(idRespuesta, idPregunta);
            if (resultado == -2) return "No se puede eliminar: esa opción ya fue elegida en algún examen.";
            if (resultado != 1) return "No se pudo eliminar la opción.";
            return "Opción eliminada.";
        }
    }
}
