

using ArqBase.Domain.Dto;

namespace ArqBase.Application.Services
{
    public interface IMateriaService
    {
        Task<ResponseDto<List<MateriaResponseDto>>> ListadoMaterias();
    }
}
