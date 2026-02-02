using Microsoft.AspNetCore.Mvc;
using ArqBase.Domain.Dto;
using ArqBase.Application.Interfaces;


namespace ArqBase.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstudianteController : ControllerBase
    {
        private readonly IEstudianteService _estudianteService;
        public EstudianteController(IEstudianteService estudianteService)
        {
            _estudianteService = estudianteService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos(int pagina = 1, int total = 10)
        {
            var estudiantes = await _estudianteService.ObtenerTodosAsync(pagina, total);
            return Ok(estudiantes);
        }

        [HttpPost("/registrar")]
        public async Task<IActionResult> Registrar(EstudianteRequestDto request)
        {
            var registro = await _estudianteService.RegistrarAsync(request);
            return Ok(registro);
        }

        [HttpPut("/actualizar")]
        public async Task<IActionResult> Actualizar(int id, EstudianteRequestDto request)
        {
            var actualizado = await _estudianteService.ActualizarEstudiante(id, request);
            return Ok(actualizado);
        }
        
        [HttpPost("/eliminar")]
        public async Task<IActionResult> Eliminar([FromBody] int id)
        {
            var eliminado = await _estudianteService.EliminarEstudiante(id);
            return Ok(eliminado);
        }
    
    }
}
