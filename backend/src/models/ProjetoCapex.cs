using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.src.models
{
    public class ProjetoCapex
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; }

        public string Descricao { get; set; }

        public EnumFaseProjeto FaseProjeto { get; set; } = EnumFaseProjeto.Estimado;

        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

        public DateTime? DataAprovacao { get; set; }

        public decimal ValorInvestimento { get; set; }

        // Relação com Embarcação
        public int EmbarcacaoId { get; set; }
        public Embarcacao Embarcacao { get; set; }

        // Relação com Janela de Operação
        public int JanelaOperacaoId { get; set; }
        public JanelaOperacao JanelaOperacao { get; set; }
        
        // Histórico técnico-financeiro
        public string Historico { get; set; }
    }
}