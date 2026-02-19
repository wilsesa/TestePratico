using System.ComponentModel.DataAnnotations;
using System.Security.Principal;
using System.Text.Json.Serialization;

namespace TestePratico.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required]
        public string? Nome { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [RegularExpression(@"^\d{3}\.\d{3}\.\d{3}-\d{2}$", ErrorMessage = "CPF deve estar no formato 000.000.000-00")]
        public string? CPF { get; set; }

        [Required]
        [RegularExpression(@"^\d{2}\.\d{3}\.\d{3}-\d{1}$", ErrorMessage = "RG deve estar no formato 00.000.000-0")]
        public string? RG { get; set; }

        public List<Contato>? Contatos { get; set; }
        public List<Endereco>? Enderecos { get; set; }
    }
}
