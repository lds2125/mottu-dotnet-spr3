using System;

namespace MottuAPI.Domain.Entities
{
    public class Aluguel
    {
        public int IdAluguel { get; set; }
        public int IdMoto { get; set; }
        public int IdUsuario { get; set; }
        public DateTime DataInicioAluguel { get; set; }
        public DateTime DataFimAluguel { get; set; }
        public DateTime? DataDevolucaoReal { get; set; }
        public decimal ValorDiaria { get; set; }
        public decimal? ValorTotal { get; set; }
        public decimal? ValorMulta { get; set; }
        public string StatusAluguel { get; set; } // Ativo, Finalizado, Cancelado
        public string ObservacoesAluguel { get; set; }
        public DateTime DataCadastroAluguel { get; set; }
        public DateTime? DataUltimaAtualizacaoAluguel { get; set; }
        
        // Relacionamentos
        public Moto Moto { get; set; }
        public Usuario Usuario { get; set; }
    }
}

