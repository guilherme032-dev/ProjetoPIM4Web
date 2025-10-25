using System.ComponentModel.DataAnnotations;

namespace ProjetoPIM4.Models
{
    // Novo Enum para Categorias
    public enum ProductCategory
    {
        AplicativoMobile,
        SistemaERP,
        Consultoria,
        SuporteTecnico,
        Infraestrutura
    }

    public class ProductService
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do produto/serviço é obrigatório.")]
        [StringLength(100, MinimumLength = 10, ErrorMessage = "O nome do produto/serviço deve ter entre 10 e 100 caracteres.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "A categoria do produto/serviço é obrigatória.")]
        public ProductCategory Category { get; set; } // Tipo alterado

        [Required(ErrorMessage = "A descrição do produto/serviço é obrigatória.")]
        [StringLength(50, MinimumLength = 10, ErrorMessage = "A descrição deve ter entre 10 e 50 caracteres.")]
        public string Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
