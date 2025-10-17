using jwt_ef_webapi.Data;
using jwt_ef_webapi.Dtos;
using jwt_ef_webapi.Models;
using jwt_ef_webapi.Services.SenhaService;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace jwt_ef_webapi.Services.AuthService
{
    public class AuthService : IAuthInterface
    {
        private readonly AppDbContext _appDbContext;
        private readonly ISenhaInterface _senhaInterface;

        public AuthService(AppDbContext appDbContext, ISenhaInterface senhaInterface)
        {
            _appDbContext = appDbContext;
            _senhaInterface = senhaInterface;
        }

        public bool EmailJaExiste(UsuarioRegistrarDto usuario)
        {
            var checandoUsuario = _appDbContext.Usuarios.FirstOrDefault(u => u.Email == usuario.Email);
            if (checandoUsuario == null)
                return false; // Não existe

            return true; // Já existe
        }

        public async Task<string> Registrar(UsuarioRegistrarDto usuarioRegistrarDto)
        {
            try
            {
                if (EmailJaExiste(usuarioRegistrarDto))
                    return "Já existe um usuário cadastrado com esse e-mail!"!;

                _senhaInterface.CriarSenhaComHash(usuarioRegistrarDto.Senha!, out byte[] senhaComHash, out byte[] senhaComSalt);

                Usuarios usuario = new()
                {
                    Nome = usuarioRegistrarDto.Nome,
                    Idade = usuarioRegistrarDto.Idade,
                    Email = usuarioRegistrarDto.Email,
                    SenhaComHash = senhaComHash,
                    SenhaComSalt = senhaComSalt,
                    TipoUsuario = usuarioRegistrarDto.TipoUsuario
                };

                _appDbContext.Usuarios.Add(usuario);
                await _appDbContext.SaveChangesAsync();

                return "Usuário registrado com sucesso!";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public async Task<string> Login(UsuarioLoginDto usuarioLoginDto)
        {
            try
            {
                var usuario = await _appDbContext.Usuarios.FirstOrDefaultAsync(u => u.Email == usuarioLoginDto.Email);
                if (usuario == null)
                    return "Credencias inválidas!";

                if (!_senhaInterface.VerificarSenhaComHash(usuarioLoginDto.Senha!, usuario.SenhaComHash!, usuario.SenhaComSalt!))
                    return "Credencias inválidas!";

                var token = _senhaInterface.CriarToken(usuario);

                return $"Login bem sucedido!\nToken: {token}";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
