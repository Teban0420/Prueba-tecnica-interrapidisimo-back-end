
using ArqBase.Application.Interfaces;
using ArqBase.Domain.Dto;
using ArqBase.Domain.Entities;
using ArqBase.Domain.Interfaces;


namespace ArqBase.Application.Services
{
    public class RegistroService : IRegistroService
    {
        private readonly IRegistrosRepository _registroRepository;
        private readonly IEstudianteRepository _estudianteRepository;
        private readonly IMateriaRepository _materiaRepository;
        public RegistroService
        (
            IRegistrosRepository registroRepository,
            IEstudianteRepository estudianteRepository,
            IMateriaRepository materiaRepository
        )
        {
            _registroRepository = registroRepository;
            _estudianteRepository = estudianteRepository;
            _materiaRepository = materiaRepository;
        }


        /// <summary>
        /// Metodo que obtiene los registros
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseDto<List<EstudianteMateriasResponseDto>>> ObtenerRegistros()
        {
            var registros = await _registroRepository.ObtenerRegistros();
            
            return new ResponseDto<List<EstudianteMateriasResponseDto>>
            {
                Succeeded = true,
                Message = "Registros obtenidos correctamente",
                Data = registros
            };
        }


        /// <summary>
        /// Inserta registro en db
        /// </summary>
        /// <param name="registro"></param>
        /// <returns></returns>
        public async Task<ResponseDto<string>> CrearRegistro(RegistroRequestDto request)
        {
            var estudiante = await _estudianteRepository.ObtenerPorId(request.Est_Id);
            var materia = await _materiaRepository.ObtenerMateriaPorId(request.Mat_Id);

            if(estudiante != null && materia != null)
            {
                // valido si ya tiene inscritas materias con el profesor
                bool tieneProfesor = await _registroRepository.ValidarEstudianteProfesor(request.Est_Id, materia.Pro_Id);
                if (tieneProfesor) throw new Exception("El estudiante ya tiene una materia con este profesor");

                // valido total de registros por estudiante
                int total = await _registroRepository.TotalRegistrosPorEstudiante(request.Est_Id);
                if(total >= 3) throw new Exception("El estudiante solo puede registrar 3 materias");

                Registro nuevoRegistro = new()
                {
                    Est_Id = request.Est_Id,
                    Mat_Id = request.Mat_Id,                   
                };
                var registroCreado = await _registroRepository.Registrar(nuevoRegistro);

                return new ResponseDto<string>
                {
                    Succeeded = true,
                    Message = "Registro creado correctamente",
                    Data = null
                };
            }
            else
            {
                return new ResponseDto<string>
                {
                    Succeeded = false,
                    Message = "Hubo un error al crear el registro",
                    Data = null
                };
            }
            
        }


        /// <summary>
        /// Retorna listado de registros por alumno
        /// </summary>
        /// <param name="idEstudiante"></param>
        /// <returns></returns>
        public async Task<ResponseDto<List<MateriaEstudianteResponseDto>>> ListadoMateriasPorEstudiante(int idEstudiante)
        {
            var listado = await _registroRepository.ListadoAlumnosPorClase(idEstudiante);
           
            return new ResponseDto<List<MateriaEstudianteResponseDto>>
            {
                Succeeded = true,
                Message = "Registros obtenidos correctamente",
                Data = listado
            };
        }


        /// <summary>
        /// metodo que obtiene listado de materias por clase
        /// </summary> 
        /// <param name="idMateria"></param>
        /// <returns></returns>
        public async Task<ResponseDto<List<string>>> ListadoAlumnosPorMateria(int idMateria)
        {
            var listado = await _registroRepository.AlumnosCompartenClase(idMateria);

            return new ResponseDto<List<string>>
            {
                Succeeded = true,
                Message = "Registros obtenidos correctamente",
                Data = listado
            };
        }
    }
}
