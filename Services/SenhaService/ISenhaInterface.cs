using jwt_ef_webapi.Models;

namespace jwt_ef_webapi.Services.SenhaService
{
    public interface ISenhaInterface
    {
        void CriarSenhaComHash(string senha, out byte[] senhaComHash, out byte[] senhaComSalt);
        bool VerificarSenhaComHash(string senha, byte[] senhaComHash, byte[] senhaComSalt);
        string CriarToken(Usuarios usuario);
    }
}
