using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TestePratico.Models
{
    public class Endereco
    {
        public int Id { get; set; }

        [Required]
        public string? Tipo { get; set; }

        [Required]
        [RegularExpression(@"^\d{5}-\d{3}$", ErrorMessage = "CEP deve estar no formato 00000-000")]
        public string? CEP { get; set; }
        public string? Logradouro { get; set; }
        public int Numero { get; set; }
        public string? Bairro { get; set; }
        public string? Complemento { get; set; }
        public string? Cidade { get; set; }

        [RegularExpression(@"^[A-Z]{2}$", ErrorMessage = "Estado deve conter a sigla da UF (ex: SP)")]
        public string? Estado { get; set; }
        public string? Referencia { get; set; }
        public int ClienteId { get; set; }
        [JsonIgnore]
        public Cliente? Cliente { get; set; }    
    }
}
