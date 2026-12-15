namespace ExamenUH.Entidades
{
    // Una pregunta de un intento: lo que respondio y si acerto
    public class Cls_DetalleIntento
    {
        public int IdPregunta { get; set; }
        public string Enunciado { get; set; }
        public string RespuestaElegida { get; set; }
        public bool Acerto { get; set; }
        public string RespuestaCorrecta { get; set; }
    }
}
