using ExamenUH.Entidades;
using System.Data;
using System.Data.SqlClient;

namespace ExamenUH.CapaDatos
{
    public class Personas_Datos
    {
        public static DataTable Listar()
        {
            return DBconn.Consultar(new SqlCommand("sp_Persona_Listar"));
        }

        public static int Agregar(Cls_Persona persona)
        {
            SqlCommand cmd = new SqlCommand("sp_Persona_Agregar");
            cmd.Parameters.AddWithValue("@Identificacion", persona.Identificacion);
            cmd.Parameters.AddWithValue("@Nombre", persona.Nombre);
            cmd.Parameters.AddWithValue("@Apellidos", persona.Apellidos);
            return DBconn.Ejecutar(cmd);
        }

        public static int Actualizar(Cls_Persona persona)
        {
            SqlCommand cmd = new SqlCommand("sp_Persona_Actualizar");
            cmd.Parameters.AddWithValue("@IdPersona", persona.IdPersona);
            cmd.Parameters.AddWithValue("@Identificacion", persona.Identificacion);
            cmd.Parameters.AddWithValue("@Nombre", persona.Nombre);
            cmd.Parameters.AddWithValue("@Apellidos", persona.Apellidos);
            return DBconn.Ejecutar(cmd);
        }

        public static int Eliminar(int idPersona)
        {
            SqlCommand cmd = new SqlCommand("sp_Persona_Eliminar");
            cmd.Parameters.AddWithValue("@IdPersona", idPersona);
            return DBconn.Ejecutar(cmd);
        }
    }
}
