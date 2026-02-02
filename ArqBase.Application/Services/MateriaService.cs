using ArqBase.Domain.Dto;
using ArqBase.Domain.Interfaces;

namespace ArqBase.Application.Services
{
    public class MateriaService : IMateriaService
    {
        private readonly IMateriaRepository _materiaRepository;

        public MateriaService(IMateriaRepository materiaRepository)
        {
            _materiaRepository = materiaRepository;
        }


        /// <summary>
        /// metodo que retorna todas las materias
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseDto<List<MateriaResponseDto>>> ListadoMaterias()
        {
            var listado = await _materiaRepository.ObtenerMaterias();

            return new ResponseDto<List<MateriaResponseDto>>
            {
                Succeeded = true,
                Message = "Registros obtenidos correctamente",
                Data = listado
            };
        }
    }
}
