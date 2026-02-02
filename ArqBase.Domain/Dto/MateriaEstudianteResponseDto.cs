
namespace ArqBase.Domain.Dto
{
    public class MateriaEstudianteResponseDto
    {
        public int Mat_Id { get; set; }
        public string Profesor { get; set; } = string.Empty;
        public string Materia { get; set; } = string.Empty;
        public int Creditos { get; set; }

    }
}
