using ExamenUH.CapaDatos;
using ExamenUH.Entidades;
using System.Data;

namespace ExamenUH.CapaLogica
{
    // Reglas del CRUD de roles. Devuelve el mensaje que se le muestra al usuario.
    public class Roles_Logica
    {
        public static DataTable Listar()
        {
            return Roles_Datos.Listar();
        }

        public static string Agregar(Cls_Rol rol)
        {
            if (string.IsNullOrEmpty(rol.Nombre)) return "El nombre del rol es obligatorio.";

            int resultado = Roles_Datos.Agregar(rol);
            if (resultado == -1) return "Ya existe un rol con ese nombre.";
            if (resultado != 1) return "No se pudo agregar el rol.";
            return "Rol agregado.";
        }

        public static string Actualizar(Cls_Rol rol)
        {
            if (rol.IdRol <= 0) return "Escriba el código del rol que quiere actualizar.";
            if (string.IsNullOrEmpty(rol.Nombre)) return "El nombre del rol es obligatorio.";

            int resultado = Roles_Datos.Actualizar(rol);
            if (resultado == -1) return "Ya existe un rol con ese nombre.";
            if (resultado != 1) return "No se pudo actualizar el rol.";
            return "Rol actualizado.";
        }

        public static string Eliminar(int idRol)
        {
            if (idRol <= 0) return "Escriba el código del rol que quiere eliminar.";

            int resultado = Roles_Datos.Eliminar(idRol);
            if (resultado == -2) return "No se puede eliminar: hay usuarios con ese rol.";
            if (resultado != 1) return "No se pudo eliminar el rol.";
            return "Rol eliminado.";
        }
    }
}
