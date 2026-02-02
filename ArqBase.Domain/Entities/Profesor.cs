
namespace ArqBase.Domain.Entities
{
    public class Profesor 
    {
        public int Pro_Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public ICollection<Materia> Materias { get; set; } = new List<Materia>();

    }
}
