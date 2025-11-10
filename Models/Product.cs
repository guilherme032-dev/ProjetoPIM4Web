using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetoPIM4Web.Models
{
    // O enum ProductCategory foi mantido, mas não é usado diretamente no novo modelo Product
    public enum ProductCategory
    {
        AplicativoMobile,
        SistemaERP,
        Consultoria,
        SuporteTecnico,
        Infraestrutura
    }

    [Table("Products")]
    public class Product
    {
        [Key]
        public int Id { get; set; }

        // Removido ProductName, substituído por Name
        // [Required(ErrorMessage = "O nome do produto é obrigatório.")]
        // [Column("ProductName", TypeName = "varchar(100)")]
        // public string ProductName { get; set; }

        [Required(ErrorMessage = "O nome do produto é obrigatório.")]
        [Column("Name", TypeName = "varchar(100)")]
        public string Name { get; set; }

        [Required(ErrorMessage = "A categoria do produto é obrigatória.")]
        [Column("Category", TypeName = "varchar(50)")]
        public string Category { get; set; }

        [Required(ErrorMessage = "A descrição do produto é obrigatória.")]
        [Column("Description", TypeName = "varchar(500)")]
        public string Description { get; set; }

        [Required(ErrorMessage = "O ID do produto é obrigatório.")]
        [Column("ProductId", TypeName = "varchar(50)")]
        public string ProductId { get; set; }

        [Required(ErrorMessage = "O preço é obrigatório.")]
        [Column("Price", TypeName = "decimal(10, 2)")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "A data de fabricação é obrigatória.")]
        [Column("FabricationDate", TypeName = "date")]
        public DateTime FabricationDate { get; set; }

        [Column("ValidityDate", TypeName = "date")]
        public DateTime? ValidityDate { get; set; }

        [Required(ErrorMessage = "A informação de estoque é obrigatória.")]
        [Column("InStock", TypeName = "bit")]
        public bool InStock { get; set; }

        [Column("IsActive", TypeName = "bit")]
        public bool IsActive { get; set; } = true;
    }
}