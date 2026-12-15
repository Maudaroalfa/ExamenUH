using ExamenUH.Entidades;
using System.Data;
using System.Data.SqlClient;

namespace ExamenUH.CapaDatos
{
    public class Preguntas_Datos
    {
        public static DataTable Listar()
        {
            return DBconn.Consultar(new SqlCommand("sp_Pregunta_Listar"));
        }

        // Devuelve el codigo de la pregunta nueva (0 si fallo)
        public static int Agregar(Cls_Pregunta pregunta)
        {
            SqlCommand cmd = new SqlCommand("sp_Pregunta_Agregar");
            cmd.Parameters.AddWithValue("@IdTipo", pregunta.IdTipo);
            cmd.Parameters.AddWithValue("@Enunciado", pregunta.Enunciado);
            try
            {
                return DBconn.ConsultarNumero(cmd);
            }
            catch (SqlException)
            {
                return 0;
            }
        }

        public static int Actualizar(Cls_Pregunta pregunta)
        {
            SqlCommand cmd = new SqlCommand("sp_Pregunta_Actualizar");
            cmd.Parameters.AddWithValue("@IdPregunta", pregunta.IdPregunta);
            cmd.Parameters.AddWithValue("@IdTipo", pregunta.IdTipo);
            cmd.Parameters.AddWithValue("@Enunciado", pregunta.Enunciado);
            return DBconn.Ejecutar(cmd);
        }

        public static int Eliminar(int idPregunta)
        {
            SqlCommand cmd = new SqlCommand("sp_Pregunta_Eliminar");
            cmd.Parameters.AddWithValue("@IdPregunta", idPregunta);
            return DBconn.Ejecutar(cmd);
        }
    }
}
