using ArqBase.Application.Interfaces;
using ArqBase.Domain.Dto;
using Microsoft.AspNetCore.Mvc;


namespace ArqBase.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IEstudianteService _estudianteService;

        public LoginController(IEstudianteService estudianteService)
        {
            _estudianteService = estudianteService;
        }

        [HttpPost]
        public async Task<IActionResult> Post(LoginRequestDto request)
        {
            var login = await _estudianteService.Autenticar(request);
            return Ok(login);
        }        
    }
}
