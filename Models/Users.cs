using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ProjetoPIM4Web.Models
{
    public class Users : IdentityUser
    {
        [Required(ErrorMessage = "O Nome é obrigatório.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "O Nome deve ter entre 2 e 50 caracteres.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "O Sobrenome é obrigatório.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "O Sobrenome deve ter entre 2 e 50 caracteres.")]
        public string LastName { get; set; }

        public string Fullname => $"{FirstName} {LastName}"; // Propriedade de leitura

        [Required(ErrorMessage = "O ID Empresarial é obrigatório.")]
        [StringLength(4, MinimumLength = 4, ErrorMessage = "O ID Empresarial deve ter exatamente 4 caracteres.")]
        [Display(Name = "ID Empresarial")]
        public string EnterpriseId { get; set; }

        [Required(ErrorMessage = "O Telefone é obrigatório.")]
        [StringLength(15, MinimumLength = 8, ErrorMessage = "O Telefone deve ter entre 8 e 15 caracteres.")]
        [Display(Name = "Telefone")]
        public string PhoneNumber { get; set; }
    }
}