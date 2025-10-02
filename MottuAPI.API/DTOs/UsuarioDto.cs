using System;
using System.ComponentModel.DataAnnotations;

namespace MottuAPI.API.DTOs
{
    public class UsuarioDto
    {
        public int IdUsuario { get; set; }
        public string NomeCompletoUsuario { get; set; }
        public string LoginUsuario { get; set; }
        public string EmailUsuario { get; set; }
        public string TelefoneUsuario { get; set; }
        public string StatusUsuario { get; set; }
        public string TipoUsuario { get; set; }
        public string FilialAssociada { get; set; }
        public DateTime DataCadastroUsuario { get; set; }
        public DateTime? DataUltimoLogin { get; set; }
        public Links Links { get; set; }
    }

    public class CreateUsuarioDto
    {
        [Required(ErrorMessage = "O nome completo é obrigatório")]
        [StringLength(150, ErrorMessage = "O nome deve ter no máximo 150 caracteres")]
        public string NomeCompletoUsuario { get; set; }

        [Required(ErrorMessage = "O login é obrigatório")]
        [StringLength(50, ErrorMessage = "O login deve ter no máximo 50 caracteres")]
        public string LoginUsuario { get; set; }

        [Required(ErrorMessage = "A senha é obrigatória")]
        [StringLength(255, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 255 caracteres")]
        public string SenhaUsuario { get; set; }

        [Required(ErrorMessage = "O email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        [StringLength(100, ErrorMessage = "O email deve ter no máximo 100 caracteres")]
        public string EmailUsuario { get; set; }

        [StringLength(20, ErrorMessage = "O telefone deve ter no máximo 20 caracteres")]
        public string TelefoneUsuario { get; set; }

        [Required(ErrorMessage = "O tipo de usuário é obrigatório")]
        public int IdTipoUsuario { get; set; }

        public int? IdFilialAssociada { get; set; }
    }

    public class UpdateUsuarioDto
    {
        [StringLength(150, ErrorMessage = "O nome deve ter no máximo 150 caracteres")]
        public string NomeCompletoUsuario { get; set; }

        [StringLength(50, ErrorMessage = "O login deve ter no máximo 50 caracteres")]
        public string LoginUsuario { get; set; }

        [StringLength(255, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 255 caracteres")]
        public string SenhaUsuario { get; set; }

        [EmailAddress(ErrorMessage = "Email inválido")]
        [StringLength(100, ErrorMessage = "O email deve ter no máximo 100 caracteres")]
        public string EmailUsuario { get; set; }

        [StringLength(20, ErrorMessage = "O telefone deve ter no máximo 20 caracteres")]
        public string TelefoneUsuario { get; set; }

        public int? IdTipoUsuario { get; set; }
        public int? IdFilialAssociada { get; set; }

        [StringLength(10, ErrorMessage = "O status deve ter no máximo 10 caracteres")]
        public string StatusUsuario { get; set; }
    }
}

