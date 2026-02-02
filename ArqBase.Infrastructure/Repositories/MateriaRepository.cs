using ArqBase.Domain.Dto;
using ArqBase.Domain.Entities;
using ArqBase.Domain.Interfaces;
using ArqBase.Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;


namespace ArqBase.Infrastructure.Repositories
{
    public class MateriaRepository : IMateriaRepository
    {
        private readonly AppDbContext _context;

        public MateriaRepository(AppDbContext context)
        {
            _context = context;
        }


        /// <summary>
        /// Metodo que obtiene las materias y el nombre del profesor
        /// </summary>
        /// <returns></returns>
        public async Task<List<MateriaResponseDto>> ObtenerMaterias()
        {
            return await _context.Materias
                .Include(m => m.Profesor)  
                 .Select(m => new MateriaResponseDto
                 {
                     Mat_Id = m.Mat_Id,
                     Mat_Nombre = m.Mat_Nombre,
                     Profesor = m.Profesor.Nombre + " " + m.Profesor.Apellido,                     
                     Creditos = m.Creditos
                 })
                 .OrderBy(m => m.Mat_Nombre)   
                 .ToListAsync();
        }

        /// <summary>
        /// Obtiene una materia por id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Materia?> ObtenerMateriaPorId(int id)
        {
            return await _context.Materias.AsNoTracking().FirstOrDefaultAsync(m => m.Mat_Id == id);
        }

    }
}
