using ArqBase.Domain.Dto;
using ArqBase.Domain.Entities;
using ArqBase.Domain.Interfaces;
using ArqBase.Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;


namespace ArqBase.Infrastructure.Repositories
{
    public class RegistrosRepository : IRegistrosRepository
    {
        private readonly AppDbContext _context;

        public RegistrosRepository(AppDbContext context)
        {
            _context = context;
        } 

        /// <summary>
        /// Obtiene todos los registros
        /// </summary>
        /// <returns></returns>
        public async Task<List<EstudianteMateriasResponseDto>> ObtenerRegistros()
        {
            var registros = await _context.Registros
                .AsNoTracking()
                .Include(r => r.Estudiante)
                .Include(r => r.Materia)
                    .ThenInclude(m => m.Profesor)
                .ToListAsync();

            var agrupados = registros
                .GroupBy(r => r.Est_Id)
                .Select(g => new EstudianteMateriasResponseDto
                {   

                    Estudiante = new EstudianteResponseDto
                    {
                        Est_Id = g.First().Estudiante.Est_Id,
                        Nombre = g.First().Estudiante.Nombre,
                        Apellido = g.First().Estudiante.Apellido,
                        Correo = g.First().Estudiante.Correo,
                        Cedula = g.First().Estudiante.Cedula,
                        Direccion = g.First().Estudiante.Direccion,
                        Telefono = g.First().Estudiante.Telefono
                    },

                    Materias = g.Select(r => new MateriaResponseDto
                    {
                        Mat_Id = r.Materia.Mat_Id,
                        Mat_Nombre = r.Materia.Mat_Nombre,
                        Creditos = r.Materia.Creditos,
                        Profesor = r.Materia.Profesor.Nombre,
                    }).ToList()                   
                    
                }).ToList();  

            return agrupados;
        }


        /// <summary>
        /// Inserta un registro en base de datos
        /// </summary>
        /// <param name="registro"></param>
        /// <returns></returns>
        public async Task<Registro> Registrar(Registro registro)
        {
            await _context.Registros.AddAsync(registro);
            await _context.SaveChangesAsync();
            return registro;
        }

        /// <summary>
        /// Retorna listado de materias por id de estudiante
        /// </summary>
        /// <param name="idEstudiante"></param>
        /// <returns></returns>
        public async Task<List<MateriaEstudianteResponseDto>> ListadoAlumnosPorClase(int idEstudiante)
        {
            return await _context.Registros
                .AsNoTracking()
                .Where(r => r.Est_Id == idEstudiante)
                .Select(r => new MateriaEstudianteResponseDto
                {
                    Mat_Id = r.Mat_Id,
                    Profesor = r.Materia.Profesor.Nombre,
                    Materia = r.Materia.Mat_Nombre,
                    Creditos = r.Materia.Creditos
                })
                .ToListAsync();
        }


        /// <summary>
        /// Retorna solo los nombres de los alumnos por materia
        /// </summary>
        /// <param name="idMateria"></param>
        /// <returns></returns>
        public async Task<List<string>> AlumnosCompartenClase(int idMateria)
        {
            return await _context.Registros
                .AsNoTracking()
                .Where(r => r.Mat_Id == idMateria)
                .Select(r =>  r.Estudiante.Nombre + " " + r.Estudiante.Apellido)
                .Distinct()
                .ToListAsync();
        }


        /// <summary>
        /// Metodo que consulta si el estudiante ya tiene alguna materia con un profesor
        /// </summary>
        /// <param name="idEstudiante"></param>
        /// <param name="idProfesor"></param>
        /// <returns></returns>
        public async Task<bool> ValidarEstudianteProfesor(int idEstudiante, int idProfesor)
        {
          return  await _context.Registros
                    .AsNoTracking().AnyAsync(r => r.Est_Id == idEstudiante && r.Materia.Pro_Id == idProfesor);         
        }


        /// <summary>
        /// Metodo que cuenta el total de registros por estudiante
        /// </summary>
        /// <param name="idEstudiante"></param>
        /// <returns></returns>
        public async Task<int> TotalRegistrosPorEstudiante(int idEstudiante)
        {
            return await _context.Registros.CountAsync(r => r.Est_Id == idEstudiante);
        }

     }
}
