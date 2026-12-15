using ExamenUH.Entidades;
using System.Data;
using System.Data.SqlClient;

namespace ExamenUH.CapaDatos
{
    public class Tipos_Datos
    {
        public static DataTable Listar()
        {
            return DBconn.Consultar(new SqlCommand("sp_Tipo_Listar"));
        }

        public static int Agregar(Cls_Tipo tipo)
        {
            SqlCommand cmd = new SqlCommand("sp_Tipo_Agregar");
            cmd.Parameters.AddWithValue("@Nombre", tipo.Nombre);
            return DBconn.Ejecutar(cmd);
        }

        public static int Actualizar(Cls_Tipo tipo)
        {
            SqlCommand cmd = new SqlCommand("sp_Tipo_Actualizar");
            cmd.Parameters.AddWithValue("@IdTipo", tipo.IdTipo);
            cmd.Parameters.AddWithValue("@Nombre", tipo.Nombre);
            return DBconn.Ejecutar(cmd);
        }

        public static int Eliminar(int idTipo)
        {
            SqlCommand cmd = new SqlCommand("sp_Tipo_Eliminar");
            cmd.Parameters.AddWithValue("@IdTipo", idTipo);
            return DBconn.Ejecutar(cmd);
        }
    }
}
