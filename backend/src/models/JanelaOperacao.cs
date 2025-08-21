using System;
using System.ComponentModel.DataAnnotations;

namespace backend.src.models
{
    public class JanelaOperacao
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string Descricao { get; set; }
        
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
    }
}