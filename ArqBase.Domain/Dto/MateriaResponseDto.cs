

namespace ArqBase.Domain.Dto
{
    public class MateriaResponseDto
    {
        public int Mat_Id { get; set; }
        public string Mat_Nombre { get; set; } = string.Empty;
        public int Creditos { get; set; }
        public string Profesor { get; set; } = string.Empty;
    }
}
