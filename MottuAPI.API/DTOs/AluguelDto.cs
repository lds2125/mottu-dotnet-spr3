using System;
using System.ComponentModel.DataAnnotations;

namespace MottuAPI.API.DTOs
{
    public class AluguelDto
    {
        public int IdAluguel { get; set; }
        public string PlacaMoto { get; set; }
        public string NomeUsuario { get; set; }
        public DateTime DataInicioAluguel { get; set; }
        public DateTime DataFimAluguel { get; set; }
        public DateTime? DataDevolucaoReal { get; set; }
        public decimal ValorDiaria { get; set; }
        public decimal? ValorTotal { get; set; }
        public decimal? ValorMulta { get; set; }
        public string StatusAluguel { get; set; }
        public string ObservacoesAluguel { get; set; }
        public DateTime DataCadastroAluguel { get; set; }
        public int DiasAluguel { get; set; }
        public bool EmAtraso { get; set; }
        public Links Links { get; set; }
    }

    public class CreateAluguelDto
    {
        [Required(ErrorMessage = "O ID da moto é obrigatório")]
        public int IdMoto { get; set; }

        [Required(ErrorMessage = "O ID do usuário é obrigatório")]
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = "A data de início é obrigatória")]
        public DateTime DataInicioAluguel { get; set; }

        [Required(ErrorMessage = "A data de fim é obrigatória")]
        public DateTime DataFimAluguel { get; set; }

        [Required(ErrorMessage = "O valor da diária é obrigatório")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O valor da diária deve ser maior que zero")]
        public decimal ValorDiaria { get; set; }

        [StringLength(1000, ErrorMessage = "As observações devem ter no máximo 1000 caracteres")]
        public string ObservacoesAluguel { get; set; }
    }

    public class UpdateAluguelDto
    {
        public DateTime? DataFimAluguel { get; set; }
        public DateTime? DataDevolucaoReal { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "O valor da diária deve ser maior que zero")]
        public decimal? ValorDiaria { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "O valor total deve ser maior ou igual a zero")]
        public decimal? ValorTotal { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "O valor da multa deve ser maior ou igual a zero")]
        public decimal? ValorMulta { get; set; }

        [StringLength(20, ErrorMessage = "O status deve ter no máximo 20 caracteres")]
        public string StatusAluguel { get; set; }

        [StringLength(1000, ErrorMessage = "As observações devem ter no máximo 1000 caracteres")]
        public string ObservacoesAluguel { get; set; }
    }

    public class FinalizarAluguelDto
    {
        [Required(ErrorMessage = "A data de devolução é obrigatória")]
        public DateTime DataDevolucaoReal { get; set; }

        [StringLength(1000, ErrorMessage = "As observações devem ter no máximo 1000 caracteres")]
        public string ObservacoesAluguel { get; set; }
    }
}

