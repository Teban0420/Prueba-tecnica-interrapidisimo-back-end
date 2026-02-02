
namespace ArqBase.Domain.Entities
{
    public class Registro
    {
        public int Reg_Id { get; set; }        
        public int Est_Id { get; set; }
        public int Mat_Id { get; set; }
        public Estudiante Estudiante { get; set; } = null!;
        public Materia Materia { get; set; } = null!;
    }
}
