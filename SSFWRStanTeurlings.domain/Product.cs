using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SSFWRStanTeurlings.domain
{
    public class Product
    {
        [Key]
        public Guid ProductId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public bool ContainsAlcohol { get; set; }

        [Required]
        public string? Image { get; set; }

        public ICollection<MealPackageProduct> MealPackageProducts { get; set; }
    }
}