namespace ExamenUH.Entidades
{
    // Representa la tabla Respuesta (una opcion de una pregunta)
    public class Cls_Respuesta
    {
        public int IdRespuesta { get; set; }
        public int IdPregunta { get; set; }
        public string Descripcion { get; set; }
        public bool EsCorrecta { get; set; }
    }
}
