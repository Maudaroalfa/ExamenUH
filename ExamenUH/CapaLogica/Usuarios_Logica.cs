using ExamenUH.CapaDatos;
using ExamenUH.Entidades;
using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace ExamenUH.CapaLogica
{
    // Login y CRUD de usuarios
    public class Usuarios_Logica
    {
        // Convierte la clave en su hash SHA-256 (64 caracteres).
        // En la base solo se guarda este hash, nunca la clave.
        public static string CalcularHash(string clave)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(clave));
                return BitConverter.ToString(bytes).Replace("-", "");
            }
        }

        // Devuelve el usuario si el correo y la clave son correctos; si no, null
        public static Cls_Usuario IniciarSesion(string correo, string clave)
        {
            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(clave)) return null;
            return Usuarios_Datos.Validar(correo.Trim(), CalcularHash(clave));
        }

        public static DataTable Listar()
        {
            return Usuarios_Datos.Listar();
        }

        private static string Validar(Cls_Usuario usuario)
        {
            if (usuario.IdPersona <= 0) return "Escriba el código de la persona.";
            if (usuario.IdRol <= 0) return "Escriba el código del rol.";
            if (string.IsNullOrWhiteSpace(usuario.Correo)) return "El correo es obligatorio.";
            if (!usuario.Correo.Contains("@") || !usuario.Correo.Contains(".")) return "El correo no es válido.";
            return "";
        }

        private static string MensajeRepetido()
        {
            return "Ese correo ya está registrado o esa persona ya tiene usuario.";
        }

        public static string Agregar(Cls_Usuario usuario)
        {
            string error = Validar(usuario);
            if (error != "") return error;
            if (string.IsNullOrWhiteSpace(usuario.Clave)) return "La clave es obligatoria.";

            int resultado = Usuarios_Datos.Agregar(usuario, CalcularHash(usuario.Clave));
            if (resultado == DBconn.Repetido) return MensajeRepetido();
            if (resultado == DBconn.EnUso) return "La persona o el rol no existen.";
            if (resultado != DBconn.Correcto) return "No se pudo agregar el usuario.";
            return "Usuario agregado.";
        }

        // Si la clave viene vacia se deja la que tenia
        public static string Actualizar(Cls_Usuario usuario)
        {
            if (usuario.IdUsuario <= 0) return "Escriba el código del usuario que quiere actualizar.";
            string error = Validar(usuario);
            if (error != "") return error;

            string hash = null;
            if (!string.IsNullOrWhiteSpace(usuario.Clave)) hash = CalcularHash(usuario.Clave);

            int resultado = Usuarios_Datos.Actualizar(usuario, hash);
            if (resultado == DBconn.Repetido) return MensajeRepetido();
            if (resultado == DBconn.EnUso) return "La persona o el rol no existen.";
            if (resultado != DBconn.Correcto) return "No se pudo actualizar el usuario.";
            return "Usuario actualizado.";
        }

        public static string Eliminar(int idUsuario, int idUsuarioActual)
        {
            if (idUsuario <= 0) return "Escriba el código del usuario que quiere eliminar.";
            if (idUsuario == idUsuarioActual) return "No puede eliminar su propio usuario.";

            int resultado = Usuarios_Datos.Eliminar(idUsuario);
            if (resultado == DBconn.EnUso) return "No se puede eliminar: el usuario tiene intentos de examen.";
            if (resultado != DBconn.Correcto) return "No se pudo eliminar el usuario.";
            return "Usuario eliminado.";
        }
    }
}
