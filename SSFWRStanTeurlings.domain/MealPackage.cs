using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SSFWRStanTeurlings.domain
{
    public class MealPackage
    {
        [Key]
        public Guid MealPackageId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public Guid CanteenId { get; set; }

        [ForeignKey("CanteenId")]
        public Canteen Canteen { get; set; }

        public DateTime? CollectedDateTime { get; set; }

        [Required]
        public DateTime CollectionDateTime { get; set; }

        [Required]
        public bool ContainsAlcohol { get; set; }

        [Required]
        [Column(TypeName = "decimal(6, 2)")]
        public double Price { get; set; }

        [Required]
        public MealType MealType { get; set; }

        [Required]
        public int StudentNumber { get; set; }

        [ForeignKey("StudentNumber")]
        public Student Student { get; set; }

        public ICollection<MealPackageProduct> MealPackageProducts { get; set; }    
    }
}