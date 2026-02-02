using ArqBase.Domain.Dto;
using ArqBase.Domain.Entities;


namespace ArqBase.Domain.Interfaces
{
    public interface IEstudianteRepository
    {
        Task<Estudiante> Registrar(Estudiante estudiante);
        Task<EstudianteResponseDto?> BuscarPorCedula(string cedula);
        Task<Estudiante?> BuscarPorCorreo(string correo);
        Task<bool> EliminarEstudiante(int id);
        Task<EstudianteResponseDto?> BuscarPorTelefono(string telefono);
        Task<List<EstudianteResponseDto>> ObtenerEstudiantes(int pagina, int total);
        Task<Estudiante?> ObtenerPorId(int id);
        Task<EstudianteResponseDto> ActualizarEstudiante(Estudiante estudiante);
    }
}
