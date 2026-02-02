
namespace ArqBase.Domain.Dto
{
    public class RegistroResponseDto
    {
        public int Reg_Id { get; set; }
        public EstudianteResponseDto Estudiante { get; set; } = null!;
        public MateriaResponseDto Materia { get; set; } = null!;
    }
}
