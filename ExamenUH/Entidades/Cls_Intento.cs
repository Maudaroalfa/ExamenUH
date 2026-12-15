using System;

namespace ExamenUH.Entidades
{
    // Representa la tabla Intento (una vez que alguien hace el examen)
    public class Cls_Intento
    {
        public int IdIntento { get; set; }
        public int IdUsuario { get; set; }
        public string NombreCompleto { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public int TotalPreguntas { get; set; }
        public int Aciertos { get; set; }
        public decimal Nota { get; set; }
        public bool Finalizado { get; set; }
    }
}
