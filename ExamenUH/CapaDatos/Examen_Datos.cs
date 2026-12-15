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
            DataTable tabla = DBconn.Consultar(new SqlCommand("sp_Examen_Preguntas"));
            List<Cls_Pregunta> lista = new List<Cls_Pregunta>();
            foreach (DataRow fila in tabla.Rows)
            {
                Cls_Pregunta p = new Cls_Pregunta();
                p.IdPregunta = (int)fila["IdPregunta"];
                p.Enunciado = fila["Enunciado"].ToString();
                lista.Add(p);
            }
            return lista;
        }

        public static List<Cls_Respuesta> ObtenerOpciones(int idPregunta)
        {
            SqlCommand cmd = new SqlCommand("sp_Examen_Opciones");
            cmd.Parameters.AddWithValue("@IdPregunta", idPregunta);
            DataTable tabla = DBconn.Consultar(cmd);
            List<Cls_Respuesta> lista = new List<Cls_Respuesta>();
            foreach (DataRow fila in tabla.Rows)
            {
                Cls_Respuesta r = new Cls_Respuesta();
                r.IdRespuesta = (int)fila["IdRespuesta"];
                r.IdPregunta = idPregunta;
                r.Descripcion = fila["Descripcion"].ToString();
                lista.Add(r);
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
            SqlCommand cmd = new SqlCommand("sp_Intento_Detalle");
            cmd.Parameters.AddWithValue("@IdIntento", idIntento);
            DataTable tabla = DBconn.Consultar(cmd);
            List<Cls_DetalleIntento> lista = new List<Cls_DetalleIntento>();
            foreach (DataRow fila in tabla.Rows)
            {
                Cls_DetalleIntento d = new Cls_DetalleIntento();
                d.IdPregunta = (int)fila["IdPregunta"];
                d.Enunciado = fila["Enunciado"].ToString();
                d.RespuestaElegida = fila["RespuestaElegida"].ToString();
                d.Acerto = (bool)fila["Acerto"];
                d.RespuestaCorrecta = fila["RespuestaCorrecta"].ToString();
                lista.Add(d);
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

        public static Cls_Intento ObtenerIntento(int idIntento)
        {
            SqlCommand cmd = new SqlCommand("sp_Intento_Obtener");
            cmd.Parameters.AddWithValue("@IdIntento", idIntento);
            DataTable tabla = DBconn.Consultar(cmd);
            if (tabla.Rows.Count == 0) return null;

            DataRow fila = tabla.Rows[0];
            Cls_Intento i = new Cls_Intento();
            i.IdIntento = (int)fila["IdIntento"];
            i.IdUsuario = (int)fila["IdUsuario"];
            i.NombreCompleto = fila["NombreCompleto"].ToString();
            i.FechaInicio = (DateTime)fila["FechaInicio"];
            if (fila["FechaFin"] != DBNull.Value) i.FechaFin = (DateTime)fila["FechaFin"];
            i.TotalPreguntas = (int)fila["TotalPreguntas"];
            i.Aciertos = (int)fila["Aciertos"];
            i.Nota = (decimal)fila["Nota"];
            i.Finalizado = (bool)fila["Finalizado"];
            return i;
        }

        // idUsuario null = todos los intentos (administrador)
        public static DataTable Historial(int? idUsuario)
        {
            SqlCommand cmd = new SqlCommand("sp_Intento_Historial");
            if (idUsuario == null)
                cmd.Parameters.AddWithValue("@IdUsuario", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario.Value);
            return DBconn.Consultar(cmd);
        }
    }
}
