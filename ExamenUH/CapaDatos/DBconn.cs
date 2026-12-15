using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ExamenUH.CapaDatos
{
    // Unica clase que sabe como conectarse a SQL Server
    public class DBconn
    {
        // Resultados de Ejecutar
        public const int Correcto = 1;
        public const int Error = 0;
        public const int Repetido = -1;   // se rompio un unique o una llave primaria
        public const int EnUso = -2;      // se rompio una llave foranea

        public static SqlConnection obtenerConexion()
        {
            string s = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conexion = new SqlConnection(s);
            conexion.Open();
            return conexion;
        }

        // Ejecuta un insert, update o delete y devuelve uno de los resultados de arriba
        public static int Ejecutar(SqlCommand cmd)
        {
            try
            {
                using (SqlConnection conexion = obtenerConexion())
                {
                    cmd.Connection = conexion;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.ExecuteNonQuery();
                    return Correcto;
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601) return Repetido;
                if (ex.Number == 547) return EnUso;
                return Error;
            }
        }

        // Ejecuta un select y devuelve la tabla con los resultados
        public static DataTable Consultar(SqlCommand cmd)
        {
            using (SqlConnection conexion = obtenerConexion())
            {
                cmd.Connection = conexion;
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable tabla = new DataTable();
                da.Fill(tabla);
                return tabla;
            }
        }

        // Ejecuta un select que devuelve un solo numero
        public static int ConsultarNumero(SqlCommand cmd)
        {
            using (SqlConnection conexion = obtenerConexion())
            {
                cmd.Connection = conexion;
                cmd.CommandType = CommandType.StoredProcedure;
                object valor = cmd.ExecuteScalar();
                if (valor == null) return 0;
                return (int)valor;
            }
        }
    }
}
