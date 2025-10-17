using jwt_ef_webapi.Dtos;

namespace jwt_ef_webapi.Services.AuthService
{
    public interface IAuthInterface
    {
        Task<string> Registrar(UsuarioRegistrarDto usuarioRegistrarDto);
        Task<string> Login(UsuarioLoginDto usuarioLoginDto);
    }
}
