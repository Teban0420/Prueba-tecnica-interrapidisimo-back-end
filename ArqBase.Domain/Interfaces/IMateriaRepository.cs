

using ArqBase.Domain.Dto;
using ArqBase.Domain.Entities;

namespace ArqBase.Domain.Interfaces
{
    public interface IMateriaRepository
    {
        Task<List<MateriaResponseDto>> ObtenerMaterias();
        Task<Materia?> ObtenerMateriaPorId(int id);
    }
}
