using ExamenUH.Entidades;
using System.Data;
using System.Data.SqlClient;

namespace ExamenUH.CapaDatos
{
    public class Roles_Datos
    {
        public static DataTable Listar()
        {
            return DBconn.Consultar(new SqlCommand("sp_Rol_Listar"));
        }

        public static int Agregar(Cls_Rol rol)
        {
            SqlCommand cmd = new SqlCommand("sp_Rol_Agregar");
            cmd.Parameters.AddWithValue("@Nombre", rol.Nombre);
            return DBconn.Ejecutar(cmd);
        }

        public static int Actualizar(Cls_Rol rol)
        {
            SqlCommand cmd = new SqlCommand("sp_Rol_Actualizar");
            cmd.Parameters.AddWithValue("@IdRol", rol.IdRol);
            cmd.Parameters.AddWithValue("@Nombre", rol.Nombre);
            return DBconn.Ejecutar(cmd);
        }

        public static int Eliminar(int idRol)
        {
            SqlCommand cmd = new SqlCommand("sp_Rol_Eliminar");
            cmd.Parameters.AddWithValue("@IdRol", idRol);
            return DBconn.Ejecutar(cmd);
        }
    }
}
