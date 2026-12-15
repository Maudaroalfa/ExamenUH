using ExamenUH.CapaDatos;
using ExamenUH.Entidades;
using System.Data;

namespace ExamenUH.CapaLogica
{
    // Reglas del CRUD de personas
    public class Personas_Logica
    {
        public static DataTable Listar()
        {
            return Personas_Datos.Listar();
        }

        private static string Validar(Cls_Persona persona)
        {
            if (string.IsNullOrWhiteSpace(persona.Identificacion)) return "La identificación es obligatoria.";
            if (string.IsNullOrWhiteSpace(persona.Nombre)) return "El nombre es obligatorio.";
            if (string.IsNullOrWhiteSpace(persona.Apellidos)) return "Los apellidos son obligatorios.";
            return "";
        }

        public static string Agregar(Cls_Persona persona)
        {
            string error = Validar(persona);
            if (error != "") return error;

            int resultado = Personas_Datos.Agregar(persona);
            if (resultado == DBconn.Repetido) return "Ya existe una persona con esa identificación.";
            if (resultado != DBconn.Correcto) return "No se pudo agregar la persona.";
            return "Persona agregada.";
        }

        public static string Actualizar(Cls_Persona persona)
        {
            if (persona.IdPersona <= 0) return "Escriba el código de la persona que quiere actualizar.";
            string error = Validar(persona);
            if (error != "") return error;

            int resultado = Personas_Datos.Actualizar(persona);
            if (resultado == DBconn.Repetido) return "Ya existe una persona con esa identificación.";
            if (resultado != DBconn.Correcto) return "No se pudo actualizar la persona.";
            return "Persona actualizada.";
        }

        public static string Eliminar(int idPersona)
        {
            if (idPersona <= 0) return "Escriba el código de la persona que quiere eliminar.";

            int resultado = Personas_Datos.Eliminar(idPersona);
            if (resultado == DBconn.EnUso) return "No se puede eliminar: esa persona tiene un usuario.";
            if (resultado != DBconn.Correcto) return "No se pudo eliminar la persona.";
            return "Persona eliminada.";
        }
    }
}
