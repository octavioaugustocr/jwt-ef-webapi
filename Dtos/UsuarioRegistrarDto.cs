using jwt_ef_webapi.Enums;
using System.ComponentModel.DataAnnotations;

namespace jwt_ef_webapi.Dtos
{
    public class UsuarioRegistrarDto
    {
        [Required(ErrorMessage = "O campo nome é obrigatório!")]
        public string? Nome { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "A idade não pode ser negativa.")]
        [Required(ErrorMessage = "O campo idade é obrigatório!")]
        public int Idade { get; set; }

        [Required(ErrorMessage = "O campo e-mail é obrigatório!")]
        [EmailAddress(ErrorMessage = "E-mail inválido!")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "O campo senha é obrigatório!")]
        public string? Senha { get; set; }

        [Compare("Senha", ErrorMessage = "As senhas não coincidem!")]
        public string? ConfirmarSenha { get; set; }

        [Required(ErrorMessage = "O campo tipo usuário é obrigatório")]
        public TipoUsuarioEnum TipoUsuario { get; set; }
    }
}
