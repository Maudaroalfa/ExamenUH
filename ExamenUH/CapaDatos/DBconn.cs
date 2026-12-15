using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ExamenUH.CapaDatos
{
    // Unica clase que sabe como conectarse a SQL Server
    public class DBconn
    {
        public static SqlConnection obtenerConexion()
        {
            string s = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conexion = new SqlConnection(s);
            conexion.Open();
            return conexion;
        }

        // Ejecuta un insert, update o delete.
        // Devuelve: 1 = bien, 0 = error, -1 = dato repetido, -2 = esta en uso (llave foranea)
        public static int Ejecutar(SqlCommand cmd)
        {
            int resultado = 0;
            try
            {
                using (SqlConnection conexion = obtenerConexion())
                {
                    cmd.Connection = conexion;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.ExecuteNonQuery();
                    resultado = 1;
                }
            }
            catch (SqlException ex)
            {
                // 2627 y 2601: se repitio un valor unique
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    resultado = -1;
                }
                // 547: se rompio una llave foranea
                else if (ex.Number == 547)
                {
                    resultado = -2;
                }
                else
                {
                    resultado = 0;
                }
            }
            return resultado;
        }

        // Ejecuta un select y devuelve la tabla para el GridView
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
            int numero = 0;
            using (SqlConnection conexion = obtenerConexion())
            {
                cmd.Connection = conexion;
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataReader registro = cmd.ExecuteReader();
                if (registro.Read())
                {
                    numero = registro.GetInt32(0);
                }
            }
            return numero;
        }
    }
}
