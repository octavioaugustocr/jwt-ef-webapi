using jwt_ef_webapi.Enums;

namespace jwt_ef_webapi.Models
{
    public class Usuarios
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public int Idade { get; set; }
        public string? Email { get; set; }
        public byte[]? SenhaComHash { get; set; }
        public byte[]? SenhaComSalt { get; set; }
        public TipoUsuarioEnum TipoUsuario { get; set; }
    }
}
