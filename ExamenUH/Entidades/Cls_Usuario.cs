namespace ExamenUH.Entidades
{
    // Representa la tabla Usuario
    public class Cls_Usuario
    {
        public int IdUsuario { get; set; }
        public int IdPersona { get; set; }
        public int IdRol { get; set; }
        public string Correo { get; set; }
        public string Clave { get; set; }      // la que escribe el usuario, nunca se guarda asi
        public string NombreCompleto { get; set; }
        public string Rol { get; set; }
    }
}
