using ArqBase.Domain.Dto;


namespace ArqBase.Application.Interfaces
{
    public interface IRegistroService
    {
        Task<ResponseDto<List<EstudianteMateriasResponseDto>>> ObtenerRegistros();
        Task<ResponseDto<string>> CrearRegistro(RegistroRequestDto request);
        Task<ResponseDto<List<MateriaEstudianteResponseDto>>> ListadoMateriasPorEstudiante(int idEstudiante);
        Task<ResponseDto<List<string>>> ListadoAlumnosPorMateria(int idMateria);
    }
}
