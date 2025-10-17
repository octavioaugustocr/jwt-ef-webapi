using jwt_ef_webapi.Dtos;
using jwt_ef_webapi.Services.AuthService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace jwt_ef_webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthInterface _authInterface;

        public AuthController(IAuthInterface authInterface)
        {
            _authInterface = authInterface;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar(UsuarioRegistrarDto usuarioRegistrarDto)
        {
            var resultado = await _authInterface.Registrar(usuarioRegistrarDto);
            return Ok(resultado);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UsuarioLoginDto usuarioLoginDto)
        {
            var resultado = await _authInterface.Login(usuarioLoginDto);
            return Ok(resultado);
        }
    }
}
