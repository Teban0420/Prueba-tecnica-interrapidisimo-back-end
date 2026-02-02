
namespace ArqBase.Domain.Entities
{
    public class Materia
    {
        public int Mat_Id { get; set; }
        public string Mat_Nombre { get; set; } = string.Empty;
        public int Creditos { get; set; }
        public int Pro_Id { get; set; }
        public Profesor Profesor { get; set; } = null!;
        public ICollection<Registro> Registros { get; set; } = new List<Registro>();

    }
}
