using ArqBase.Domain.Dto;
using ArqBase.Domain.Entities;

namespace ArqBase.Application.Interfaces
{
    public interface IEstudianteService
    {
        Task<ResponseDto<LoginResponseDto>> Autenticar(LoginRequestDto request);
        Task<ResponseDto<EstudianteResponseDto>> ActualizarEstudiante(int id, EstudianteRequestDto request);
        Task<ResponseDto<Estudiante>> RegistrarAsync(EstudianteRequestDto request);
        Task<ResponseDto<List<EstudianteResponseDto>>> ObtenerTodosAsync(int pagina, int total);
        Task<ResponseDto<string>> EliminarEstudiante(int id);
    }
}
