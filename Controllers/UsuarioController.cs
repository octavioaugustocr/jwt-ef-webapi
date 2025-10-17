using jwt_ef_webapi.Data;
using jwt_ef_webapi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace jwt_ef_webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public UsuarioController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [Authorize]
        [HttpGet("{id}")]
        public ActionResult<Usuarios> BuscarUsuarioPorId(int id)
        {
            var usuario = _appDbContext.Usuarios.Find(id);
            if (usuario == null)
                return NotFound("Usuário não encontrado");

            return Ok(usuario);
        }
    }
}
