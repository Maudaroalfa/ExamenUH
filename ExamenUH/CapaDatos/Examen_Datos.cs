using ExamenUH.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace ExamenUH.CapaDatos
{
    public class Examen_Datos
    {
        // Devuelve el intento abierto del usuario o crea uno nuevo
        public static int IniciarIntento(int idUsuario)
        {
            SqlCommand cmd = new SqlCommand("sp_Intento_Iniciar");
            cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
            return DBconn.ConsultarNumero(cmd);
        }

        public static List<Cls_Pregunta> ObtenerPreguntas()
        {
            List<Cls_Pregunta> lista = new List<Cls_Pregunta>();
            using (SqlConnection conexion = DBconn.obtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_Examen_Preguntas", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataReader registro = cmd.ExecuteReader();
                while (registro.Read())
                {
                    Cls_Pregunta pregunta = new Cls_Pregunta();
                    pregunta.IdPregunta = Convert.ToInt32(registro["IdPregunta"]);
                    pregunta.Enunciado = registro["Enunciado"].ToString();
                    lista.Add(pregunta);
                }
            }
            return lista;
        }

        public static List<Cls_Respuesta> ObtenerOpciones(int idPregunta)
        {
            List<Cls_Respuesta> lista = new List<Cls_Respuesta>();
            using (SqlConnection conexion = DBconn.obtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_Examen_Opciones", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdPregunta", idPregunta);
                SqlDataReader registro = cmd.ExecuteReader();
                while (registro.Read())
                {
                    Cls_Respuesta opcion = new Cls_Respuesta();
                    opcion.IdRespuesta = Convert.ToInt32(registro["IdRespuesta"]);
                    opcion.IdPregunta = idPregunta;
                    opcion.Descripcion = registro["Descripcion"].ToString();
                    lista.Add(opcion);
                }
            }
            return lista;
        }

        public static void GuardarRespuesta(int idIntento, int idUsuario, int idPregunta, int idRespuesta)
        {
            SqlCommand cmd = new SqlCommand("sp_Intento_GuardarRespuesta");
            cmd.Parameters.AddWithValue("@IdIntento", idIntento);
            cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
            cmd.Parameters.AddWithValue("@IdPregunta", idPregunta);
            cmd.Parameters.AddWithValue("@IdRespuesta", idRespuesta);
            DBconn.Ejecutar(cmd);
        }

        public static int ObtenerRespuestaGuardada(int idIntento, int idPregunta)
        {
            SqlCommand cmd = new SqlCommand("sp_Intento_RespuestaGuardada");
            cmd.Parameters.AddWithValue("@IdIntento", idIntento);
            cmd.Parameters.AddWithValue("@IdPregunta", idPregunta);
            return DBconn.ConsultarNumero(cmd);
        }

        public static List<Cls_DetalleIntento> ObtenerDetalle(int idIntento)
        {
            List<Cls_DetalleIntento> lista = new List<Cls_DetalleIntento>();
            using (SqlConnection conexion = DBconn.obtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_Intento_Detalle", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdIntento", idIntento);
                SqlDataReader registro = cmd.ExecuteReader();
                while (registro.Read())
                {
                    Cls_DetalleIntento detalle = new Cls_DetalleIntento();
                    detalle.IdPregunta = Convert.ToInt32(registro["IdPregunta"]);
                    detalle.Enunciado = registro["Enunciado"].ToString();
                    detalle.RespuestaElegida = registro["RespuestaElegida"].ToString();
                    detalle.Acerto = Convert.ToBoolean(registro["Acerto"]);
                    detalle.RespuestaCorrecta = registro["RespuestaCorrecta"].ToString();
                    lista.Add(detalle);
                }
            }
            return lista;
        }

        public static DataTable ObtenerFalladas(int idIntento)
        {
            SqlCommand cmd = new SqlCommand("sp_Intento_Falladas");
            cmd.Parameters.AddWithValue("@IdIntento", idIntento);
            return DBconn.Consultar(cmd);
        }

        public static void FinalizarIntento(int idIntento, int idUsuario, int total, int aciertos, decimal nota)
        {
            SqlCommand cmd = new SqlCommand("sp_Intento_Finalizar");
            cmd.Parameters.AddWithValue("@IdIntento", idIntento);
            cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
            cmd.Parameters.AddWithValue("@TotalPreguntas", total);
            cmd.Parameters.AddWithValue("@Aciertos", aciertos);
            cmd.Parameters.AddWithValue("@Nota", nota);
            DBconn.Ejecutar(cmd);
        }

        // Devuelve el intento, o null si no existe
        public static Cls_Intento ObtenerIntento(int idIntento)
        {
            Cls_Intento intento = null;
            using (SqlConnection conexion = DBconn.obtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_Intento_Obtener", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdIntento", idIntento);
                SqlDataReader registro = cmd.ExecuteReader();
                if (registro.Read())
                {
                    intento = new Cls_Intento();
                    intento.IdIntento = Convert.ToInt32(registro["IdIntento"]);
                    intento.IdUsuario = Convert.ToInt32(registro["IdUsuario"]);
                    intento.NombreCompleto = registro["NombreCompleto"].ToString();
                    intento.TotalPreguntas = Convert.ToInt32(registro["TotalPreguntas"]);
                    intento.Aciertos = Convert.ToInt32(registro["Aciertos"]);
                    intento.Nota = Convert.ToDecimal(registro["Nota"]);
                    intento.Finalizado = Convert.ToBoolean(registro["Finalizado"]);
                }
            }
            return intento;
        }

        // idUsuario = 0 devuelve todos los intentos (administrador)
        public static DataTable Historial(int idUsuario, decimal notaMinima)
        {
            SqlCommand cmd = new SqlCommand("sp_Intento_Historial");
            cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
            cmd.Parameters.AddWithValue("@NotaMinima", notaMinima);
            return DBconn.Consultar(cmd);
        }
    }
}
