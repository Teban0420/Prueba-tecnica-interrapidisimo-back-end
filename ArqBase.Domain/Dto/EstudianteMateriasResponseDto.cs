
namespace ArqBase.Domain.Dto
{
    public class EstudianteMateriasResponseDto
    {
        public EstudianteResponseDto Estudiante { get; set; } = null!;
        public List<MateriaResponseDto> Materias { get; set; } = new List<MateriaResponseDto>();

    }
}
