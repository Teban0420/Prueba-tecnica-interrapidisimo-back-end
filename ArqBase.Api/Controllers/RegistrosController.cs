using ArqBase.Application.Interfaces;
using ArqBase.Domain.Dto;
using Microsoft.AspNetCore.Mvc;

namespace ArqBase.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrosController : ControllerBase
    {
        private readonly IRegistroService _registroService;

        public RegistrosController(IRegistroService registroService)
        {
            _registroService = registroService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerRegistros()
        {
            var registros = await _registroService.ObtenerRegistros();
            return Ok(registros);
        }

        [HttpGet("materiasPorAlumno")]
        public async Task<IActionResult> ObtenerMateriasPorAlumno(int idEstudiante)
        {
            var data = await _registroService.ListadoMateriasPorEstudiante(idEstudiante);
            return Ok(data);
        }

        [HttpGet("alumnosPorMateria")]
        public async Task<IActionResult> ObtenerAlumnosPorMateria(int idMateria)
        {
            var data = await _registroService.ListadoAlumnosPorMateria(idMateria);
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(RegistroRequestDto request)
        {
            var registro = await _registroService.CrearRegistro(request);
            return Ok(registro);
        }
    }
}
