namespace Digital_Academy_Fusion.Models
{
    public class Asignaciones
    {
        public int Id { get; set; }

        // Nombre del docente asignado
        public string Docente { get; set; }

        // Nombre del grupo al que se asigna
        public string Grupo { get; set; }

        // Id de la materia (relación con tabla Materias)
        public int Materia { get; set; }

        // Año de la asignación
        public string Año { get; set; }
    }
}
