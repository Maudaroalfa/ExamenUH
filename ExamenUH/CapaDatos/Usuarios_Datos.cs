using ExamenUH.Entidades;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ExamenUH.CapaDatos
{
    public class Usuarios_Datos
    {
        public static DataTable Listar()
        {
            return DBconn.Consultar(new SqlCommand("sp_Usuario_Listar"));
        }

        public static int Agregar(Cls_Usuario usuario, string claveHash)
        {
            SqlCommand cmd = new SqlCommand("sp_Usuario_Agregar");
            cmd.Parameters.AddWithValue("@IdPersona", usuario.IdPersona);
            cmd.Parameters.AddWithValue("@IdRol", usuario.IdRol);
            cmd.Parameters.AddWithValue("@Correo", usuario.Correo);
            cmd.Parameters.AddWithValue("@ClaveHash", claveHash);
            return DBconn.Ejecutar(cmd);
        }

        // Si claveHash es null, el procedimiento deja la clave que ya tenia
        public static int Actualizar(Cls_Usuario usuario, string claveHash)
        {
            SqlCommand cmd = new SqlCommand("sp_Usuario_Actualizar");
            cmd.Parameters.AddWithValue("@IdUsuario", usuario.IdUsuario);
            cmd.Parameters.AddWithValue("@IdPersona", usuario.IdPersona);
            cmd.Parameters.AddWithValue("@IdRol", usuario.IdRol);
            cmd.Parameters.AddWithValue("@Correo", usuario.Correo);
            if (claveHash == null)
                cmd.Parameters.AddWithValue("@ClaveHash", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@ClaveHash", claveHash);
            return DBconn.Ejecutar(cmd);
        }

        public static int Eliminar(int idUsuario)
        {
            SqlCommand cmd = new SqlCommand("sp_Usuario_Eliminar");
            cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
            return DBconn.Ejecutar(cmd);
        }

        // Devuelve el usuario si el correo y el hash coinciden; si no, null
        public static Cls_Usuario Validar(string correo, string claveHash)
        {
            Cls_Usuario usuario = null;
            using (SqlConnection conexion = DBconn.obtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_Usuario_Validar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Correo", correo);
                cmd.Parameters.AddWithValue("@ClaveHash", claveHash);
                SqlDataReader registro = cmd.ExecuteReader();
                if (registro.Read())
                {
                    usuario = new Cls_Usuario();
                    usuario.IdUsuario = Convert.ToInt32(registro["IdUsuario"]);
                    usuario.NombreCompleto = registro["NombreCompleto"].ToString();
                    usuario.Rol = registro["Rol"].ToString();
                    usuario.Correo = correo;
                }
            }
            return usuario;
        }
    }
}
