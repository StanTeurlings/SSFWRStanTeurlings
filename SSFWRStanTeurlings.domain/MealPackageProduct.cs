using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SSFWRStanTeurlings.domain
{
    public class MealPackageProduct
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public Guid MealPackageId { get; set; }

        [ForeignKey("MealPackageId")]
        public MealPackage MealPackage { get; set; }

        [Required]
        public Guid ProductId { get; set; }

        [ForeignKey("ProductId")]
        public Product Product { get; set; }
    }
}