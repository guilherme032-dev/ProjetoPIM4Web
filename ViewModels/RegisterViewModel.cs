using System.ComponentModel.DataAnnotations;

namespace ProjetoPIM4Web.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "O Nome é obrigatório.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "O Nome deve ter entre 2 e 50 caracteres.")]
        [Display(Name = "Nome")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "O Sobrenome é obrigatório.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "O Sobrenome deve ter entre 2 e 50 caracteres.")]
        [Display(Name = "Sobrenome")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@(gmail\.com|hotmail\.com)$", ErrorMessage = "O Email deve ser válido e pertencer aos domínios gmail.com ou hotmail.com.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "O Telefone é obrigatório.")]
        [StringLength(15, MinimumLength = 8, ErrorMessage = "O Telefone deve ter entre 8 e 15 caracteres.")]
        [Display(Name = "Telefone")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "A senha é obrigatória.")]
        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessage = "A {0} deve ter pelo menos {2} caracteres de comprimento.", MinimumLength = 5)]
        [Display(Name = "Senha")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirmar Senha")]
        [Compare("Password", ErrorMessage = "A senha e a senha de confirmação não correspondem.")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "O ID Empresarial é obrigatório.")]
        [StringLength(4, MinimumLength = 4, ErrorMessage = "O ID Empresarial deve ter exatamente 4 caracteres.")]
        [Display(Name = "ID Empresarial")]
        public string EnterpriseId { get; set; }
    }
}
