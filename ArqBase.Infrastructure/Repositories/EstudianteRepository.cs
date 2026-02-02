using ArqBase.Domain.Dto;
using ArqBase.Domain.Entities;
using ArqBase.Domain.Interfaces;
using ArqBase.Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;


namespace ArqBase.Infrastructure.Repositories
{
    public class EstudianteRepository : IEstudianteRepository
    {
        private readonly AppDbContext _context;
         
        public EstudianteRepository(AppDbContext context)  
        {
            _context = context;
        }


        /// <summary>
        /// Metodo para actualizar un estudiante
        /// </summary>
        /// <param name="estudiante"></param>
        /// <returns></returns>
        public async Task<EstudianteResponseDto> ActualizarEstudiante(Estudiante estudiante)
        {
            _context.Estudiantes.Update(estudiante);
            await _context.SaveChangesAsync();

            return new EstudianteResponseDto
            {
                Est_Id = estudiante.Est_Id,
                Nombre = estudiante.Nombre,
                Apellido = estudiante.Apellido,
                Correo = estudiante.Correo,
                Cedula = estudiante.Cedula,
                Telefono = estudiante.Telefono,
                Direccion = estudiante.Direccion
            };
        }

        /// <summary>
        /// Metodo que inserta un estiudiante en db
        /// </summary>
        /// <param name="estudiante"></param>
        /// <returns></returns>
        public async Task<Estudiante> Registrar(Estudiante estudiante)
        {
            await _context.Estudiantes.AddAsync(estudiante);
            await _context.SaveChangesAsync();
            return estudiante;
        }

        /// <summary>
        /// Metodo que busca un estudiante por numero de cedula
        /// </summary>
        /// <param name="cedula"></param>
        /// <returns></returns>
        public async Task<EstudianteResponseDto?> BuscarPorCedula(string cedula)
        {
            return await _context.Estudiantes
                .AsNoTracking()
                .Where(e => e.Cedula == cedula && e.Activo)
                .Select(e => new EstudianteResponseDto
                {
                    Est_Id = e.Est_Id,
                    Nombre = e.Nombre,
                    Apellido = e.Apellido,
                    Correo = e.Correo,
                    Cedula = e.Cedula,
                    Telefono = e.Telefono,
                    Direccion = e.Direccion
                })
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Metodo que busca un estudiante por correo electronico
        /// </summary>
        /// <param name="correo"></param>
        /// <returns></returns>
        public async Task<Estudiante?> BuscarPorCorreo(string correo)
        {
            return await _context.Estudiantes
                .AsNoTracking()                
                .FirstOrDefaultAsync(e => e.Correo == correo && e.Activo);
        }

        /// <summary>
        /// Metodo que busca un estudiante por número de telefono
        /// </summary>
        /// <param name="telefono"></param>
        /// <returns></returns>
        public async Task<EstudianteResponseDto?> BuscarPorTelefono(string telefono)
        {
            return await _context.Estudiantes
                .AsNoTracking()
                .Where(e => e.Telefono == telefono && e.Activo)
                .Select(e => new EstudianteResponseDto
                {
                    Est_Id = e.Est_Id,
                    Nombre = e.Nombre,
                    Apellido = e.Apellido,
                    Correo = e.Correo,
                    Cedula = e.Cedula,
                    Telefono = e.Telefono,
                    Direccion = e.Direccion
                })
                .FirstOrDefaultAsync();
        }


        /// <summary>
        /// Obtiene un estudiante por id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Estudiante?> ObtenerPorId(int id)
        {
            return await _context.Estudiantes
               .AsNoTracking().FirstOrDefaultAsync(e => e.Est_Id == id && e.Activo);
        }


        /// <summary>
        /// Metodo que hace un borrado logico colocando el campo activo en false
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> EliminarEstudiante(int id)
        {
            var estudiante = await _context.Estudiantes.FirstOrDefaultAsync(e => e.Est_Id == id);
            if (estudiante == null) return false;

            estudiante.Activo = false;
            _context.Estudiantes.Update(estudiante);

            await _context.SaveChangesAsync();
            return true;
        }
        /// <summary>
        /// Metodo que implementa una paginacion para retornar una lista de estudiantes
        /// </summary>
        /// <param name="pagina"></param>
        /// <param name="total"></param>
        /// <returns></returns>
        public async Task<List<EstudianteResponseDto>> ObtenerEstudiantes(int pagina, int total)
        {
            return await _context.Estudiantes
               .AsNoTracking()
               .Where(e => e.Activo)               
               .OrderBy(e => e.Est_Id)
               .Skip((pagina - 1) * total)
               .Take(total)
               .Select(e => new EstudianteResponseDto
               {
                   Est_Id = e.Est_Id,
                   Nombre = e.Nombre,
                   Apellido = e.Apellido,
                   Correo = e.Correo,
                   Cedula = e.Cedula,
                   Telefono = e.Telefono,
                   Direccion = e.Direccion
               })
               .ToListAsync();
        }
    }
}
