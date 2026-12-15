using ExamenUH.CapaDatos;
using ExamenUH.Entidades;
using System;
using System.Collections.Generic;
using System.Data;

namespace ExamenUH.CapaLogica
{
    // Reglas del examen: calificar y decidir si aprueba
    public class Examen_Logica
    {
        // Nota minima para aprobar
        public static decimal NotaMinima = 70;

        public static int IniciarExamen(int idUsuario)
        {
            return Examen_Datos.IniciarIntento(idUsuario);
        }

        public static List<Cls_Pregunta> ObtenerPreguntas()
        {
            return Examen_Datos.ObtenerPreguntas();
        }

        public static List<Cls_Respuesta> ObtenerOpciones(int idPregunta)
        {
            return Examen_Datos.ObtenerOpciones(idPregunta);
        }

        public static void GuardarRespuesta(int idIntento, int idUsuario, int idPregunta, int idRespuesta)
        {
            Examen_Datos.GuardarRespuesta(idIntento, idUsuario, idPregunta, idRespuesta);
        }

        public static int ObtenerRespuestaGuardada(int idIntento, int idPregunta)
        {
            return Examen_Datos.ObtenerRespuestaGuardada(idIntento, idPregunta);
        }

        // Nota en escala de 0 a 100
        public static decimal CalcularNota(decimal aciertos, decimal total)
        {
            if (total == 0) return 0;
            return aciertos * 100 / total;
        }

        public static bool Aprobo(decimal nota)
        {
            return nota >= NotaMinima;
        }

        // Califica con lo que quedo guardado en la base y guarda la nota.
        // Si el intento ya estaba finalizado, el procedimiento no cambia nada.
        public static void FinalizarExamen(int idIntento, int idUsuario)
        {
            List<Cls_DetalleIntento> detalle = Examen_Datos.ObtenerDetalle(idIntento);

            int aciertos = 0;
            foreach (Cls_DetalleIntento d in detalle)
            {
                if (d.Acerto) aciertos++;
            }

            decimal nota = CalcularNota(aciertos, detalle.Count);
            Examen_Datos.FinalizarIntento(idIntento, idUsuario, detalle.Count, aciertos, nota);
        }

        public static Cls_Intento ObtenerIntento(int idIntento)
        {
            return Examen_Datos.ObtenerIntento(idIntento);
        }

        // Preguntas que fallo (o no respondio) en un intento
        public static DataTable ObtenerFalladas(int idIntento)
        {
            return Examen_Datos.ObtenerFalladas(idIntento);
        }

        // El administrador ve todos los intentos (0); el estudiante solo los suyos
        public static DataTable Historial(int idUsuario, bool esAdministrador)
        {
            if (esAdministrador)
            {
                return Examen_Datos.Historial(0, NotaMinima);
            }
            return Examen_Datos.Historial(idUsuario, NotaMinima);
        }
    }
}
