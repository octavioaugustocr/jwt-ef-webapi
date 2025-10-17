using jwt_ef_webapi.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;

namespace jwt_ef_webapi.Services.SenhaService
{
    public class SenhaService : ISenhaInterface
    {
        private readonly IConfiguration _configuration;

        public SenhaService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void CriarSenhaComHash(string senha, out byte[] senhaComHash, out byte[] senhaComSalt)
        {
            using (var hmac = new HMACSHA512())
            {
                senhaComSalt = hmac.Key;
                senhaComHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(senha));
            }
        }


        public bool VerificarSenhaComHash(string senha, byte[] senhaComHash, byte[] senhaComSalt)
        {
            using (var hmac = new HMACSHA512(senhaComSalt))
            {
                var computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(senha));
                return computedHash.SequenceEqual(senhaComHash);
            }
        }

        public string CriarToken(Usuarios usuario)
        {
            List<Claim> claims = new()
            {
                new Claim("TipoUsuario", usuario.TipoUsuario.ToString()),
                new Claim("Email", usuario.Email),
                new Claim("Nome", usuario.Nome)
            };

            var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_configuration.GetSection("AppSettings:Token").Value));

            var credencias = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var token = new JwtSecurityToken(
                    claims: claims,
                    expires: DateTime.Now.AddHours(1),
                    signingCredentials: credencias
                );

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return jwt;
        }
    }
}
