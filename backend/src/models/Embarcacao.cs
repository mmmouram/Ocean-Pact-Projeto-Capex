using System.ComponentModel.DataAnnotations;

namespace backend.src.models
{
    public class Embarcacao
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string Nome { get; set; }
    }
}