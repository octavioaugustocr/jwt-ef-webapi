using System.ComponentModel.DataAnnotations;

namespace jwt_ef_webapi.Dtos
{
    public class UsuarioLoginDto
    {
        [Required(ErrorMessage = "O campo e-mail é obrigatório!")]
        [EmailAddress(ErrorMessage = "E-mail inválido!")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "O campo senha é obrigatório!")]
        public string? Senha { get; set; }
    }
}
