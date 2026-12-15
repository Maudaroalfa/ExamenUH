using ExamenUH.Entidades;
using System.Data;
using System.Data.SqlClient;

namespace ExamenUH.CapaDatos
{
    public class Respuestas_Datos
    {
        public static DataTable Listar(int idPregunta)
        {
            SqlCommand cmd = new SqlCommand("sp_Respuesta_Listar");
            cmd.Parameters.AddWithValue("@IdPregunta", idPregunta);
            return DBconn.Consultar(cmd);
        }

        // Cuantas respuestas correctas tiene la pregunta, sin contar idRespuesta
        public static int ContarCorrectas(int idPregunta, int idRespuesta)
        {
            SqlCommand cmd = new SqlCommand("sp_Respuesta_ContarCorrectas");
            cmd.Parameters.AddWithValue("@IdPregunta", idPregunta);
            cmd.Parameters.AddWithValue("@IdRespuesta", idRespuesta);
            return DBconn.ConsultarNumero(cmd);
        }

        public static int Agregar(Cls_Respuesta respuesta)
        {
            SqlCommand cmd = new SqlCommand("sp_Respuesta_Agregar");
            cmd.Parameters.AddWithValue("@IdPregunta", respuesta.IdPregunta);
            cmd.Parameters.AddWithValue("@Descripcion", respuesta.Descripcion);
            cmd.Parameters.AddWithValue("@EsCorrecta", respuesta.EsCorrecta);
            return DBconn.Ejecutar(cmd);
        }

        public static int Actualizar(Cls_Respuesta respuesta)
        {
            SqlCommand cmd = new SqlCommand("sp_Respuesta_Actualizar");
            cmd.Parameters.AddWithValue("@IdRespuesta", respuesta.IdRespuesta);
            cmd.Parameters.AddWithValue("@IdPregunta", respuesta.IdPregunta);
            cmd.Parameters.AddWithValue("@Descripcion", respuesta.Descripcion);
            cmd.Parameters.AddWithValue("@EsCorrecta", respuesta.EsCorrecta);
            return DBconn.Ejecutar(cmd);
        }

        public static int Eliminar(int idRespuesta, int idPregunta)
        {
            SqlCommand cmd = new SqlCommand("sp_Respuesta_Eliminar");
            cmd.Parameters.AddWithValue("@IdRespuesta", idRespuesta);
            cmd.Parameters.AddWithValue("@IdPregunta", idPregunta);
            return DBconn.Ejecutar(cmd);
        }
    }
}
