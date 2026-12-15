using ExamenUH.CapaDatos;
using ExamenUH.Entidades;
using System.Data;

namespace ExamenUH.CapaLogica
{
    // Reglas del CRUD de tipos de pregunta
    public class Tipos_Logica
    {
        public static DataTable Listar()
        {
            return Tipos_Datos.Listar();
        }

        public static string Agregar(Cls_Tipo tipo)
        {
            if (string.IsNullOrWhiteSpace(tipo.Nombre)) return "El nombre del tipo es obligatorio.";

            int resultado = Tipos_Datos.Agregar(tipo);
            if (resultado == DBconn.Repetido) return "Ya existe un tipo con ese nombre.";
            if (resultado != DBconn.Correcto) return "No se pudo agregar el tipo.";
            return "Tipo agregado.";
        }

        public static string Actualizar(Cls_Tipo tipo)
        {
            if (tipo.IdTipo <= 0) return "Escriba el código del tipo que quiere actualizar.";
            if (string.IsNullOrWhiteSpace(tipo.Nombre)) return "El nombre del tipo es obligatorio.";

            int resultado = Tipos_Datos.Actualizar(tipo);
            if (resultado == DBconn.Repetido) return "Ya existe un tipo con ese nombre.";
            if (resultado != DBconn.Correcto) return "No se pudo actualizar el tipo.";
            return "Tipo actualizado.";
        }

        public static string Eliminar(int idTipo)
        {
            if (idTipo <= 0) return "Escriba el código del tipo que quiere eliminar.";

            int resultado = Tipos_Datos.Eliminar(idTipo);
            if (resultado == DBconn.EnUso) return "No se puede eliminar: hay preguntas de ese tipo.";
            if (resultado != DBconn.Correcto) return "No se pudo eliminar el tipo.";
            return "Tipo eliminado.";
        }
    }
}
