using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TestePratico.Models
{
    public class Contato
    {
        public int Id { get; set; }

        [Required]
        [RegularExpression("Residencial|Comercial|Celular", ErrorMessage = "Tipo deve ser: Residencial, Comercial ou Celular")]
        public string? Tipo { get; set; }

        [Required]
        public int DDD { get; set; }

        [Required]        
        public decimal Telefone { get; set; }
        public int ClienteId { get; set; }
        [JsonIgnore]
        public Cliente? Cliente { get; set; }
    }
}
