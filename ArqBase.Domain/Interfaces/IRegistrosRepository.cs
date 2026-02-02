
using ArqBase.Domain.Dto;
using ArqBase.Domain.Entities;

namespace ArqBase.Domain.Interfaces
{
    public interface IRegistrosRepository
    {
        Task<List<EstudianteMateriasResponseDto>> ObtenerRegistros();
        Task<Registro> Registrar(Registro registro);
        Task<List<MateriaEstudianteResponseDto>> ListadoAlumnosPorClase(int idEstudiante);
        Task<List<string>> AlumnosCompartenClase(int idMateria);
        Task<bool> ValidarEstudianteProfesor(int idEstudiante, int idProfesor);
        Task<int> TotalRegistrosPorEstudiante(int idEstudiante);
    }
}
