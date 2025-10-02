using System;
using System.ComponentModel.DataAnnotations;

namespace MottuAPI.API.DTOs
{
    public class MotoDto
    {
        public int IdMoto { get; set; }
        public string PlacaMoto { get; set; }
        public string ChassiMoto { get; set; }
        public string RenavamMoto { get; set; }
        public int? AnoFabricacaoMoto { get; set; }
        public int? AnoModeloMoto { get; set; }
        public string CorMoto { get; set; }
        public string TipoMoto { get; set; }
        public string StatusAtual { get; set; }
        public string FilialBase { get; set; }
        public decimal? UltimaLocalizacaoLatitude { get; set; }
        public decimal? UltimaLocalizacaoLongitude { get; set; }
        public DateTime? TimestampUltimaLocalizacao { get; set; }
        public string ObservacoesMoto { get; set; }
        public DateTime DataCadastroMoto { get; set; }
        public Links Links { get; set; }
    }

    public class CreateMotoDto
    {
        [Required(ErrorMessage = "A placa da moto é obrigatória")]
        [StringLength(8, ErrorMessage = "A placa deve ter no máximo 8 caracteres")]
        public string PlacaMoto { get; set; }

        [Required(ErrorMessage = "O tipo da moto é obrigatório")]
        public int IdTipoMoto { get; set; }

        [StringLength(17, ErrorMessage = "O chassi deve ter no máximo 17 caracteres")]
        public string ChassiMoto { get; set; }

        [StringLength(11, ErrorMessage = "O RENAVAM deve ter no máximo 11 caracteres")]
        public string RenavamMoto { get; set; }

        [Range(1900, 2030, ErrorMessage = "Ano de fabricação deve estar entre 1900 e 2030")]
        public int? AnoFabricacaoMoto { get; set; }

        [Range(1900, 2030, ErrorMessage = "Ano do modelo deve estar entre 1900 e 2030")]
        public int? AnoModeloMoto { get; set; }

        [StringLength(30, ErrorMessage = "A cor deve ter no máximo 30 caracteres")]
        public string CorMoto { get; set; }

        public int? IdFilialBase { get; set; }

        [Required(ErrorMessage = "O status da moto é obrigatório")]
        public int IdStatusMotoAtual { get; set; }

        [StringLength(1000, ErrorMessage = "As observações devem ter no máximo 1000 caracteres")]
        public string ObservacoesMoto { get; set; }
    }

    public class UpdateMotoDto
    {
        [StringLength(8, ErrorMessage = "A placa deve ter no máximo 8 caracteres")]
        public string PlacaMoto { get; set; }

        public int? IdTipoMoto { get; set; }

        [StringLength(17, ErrorMessage = "O chassi deve ter no máximo 17 caracteres")]
        public string ChassiMoto { get; set; }

        [StringLength(11, ErrorMessage = "O RENAVAM deve ter no máximo 11 caracteres")]
        public string RenavamMoto { get; set; }

        [Range(1900, 2030, ErrorMessage = "Ano de fabricação deve estar entre 1900 e 2030")]
        public int? AnoFabricacaoMoto { get; set; }

        [Range(1900, 2030, ErrorMessage = "Ano do modelo deve estar entre 1900 e 2030")]
        public int? AnoModeloMoto { get; set; }

        [StringLength(30, ErrorMessage = "A cor deve ter no máximo 30 caracteres")]
        public string CorMoto { get; set; }

        public int? IdFilialBase { get; set; }
        public int? IdStatusMotoAtual { get; set; }
        public int? IdVagaAtual { get; set; }

        [StringLength(1000, ErrorMessage = "As observações devem ter no máximo 1000 caracteres")]
        public string ObservacoesMoto { get; set; }
    }
}

