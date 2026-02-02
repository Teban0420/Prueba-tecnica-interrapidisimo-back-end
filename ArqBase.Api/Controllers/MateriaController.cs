using ArqBase.Application.Interfaces;
using ArqBase.Application.Services;
using ArqBase.Domain.Dto;
using Microsoft.AspNetCore.Mvc;


namespace ArqBase.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MateriaController : ControllerBase
    {
        private readonly IMateriaService _materiaService;

        public MateriaController(IMateriaService materiaService)
        {
            _materiaService = materiaService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerMaterias()
        {
            var listado = await _materiaService.ListadoMaterias();
            return Ok(listado);
        }
    }
}
