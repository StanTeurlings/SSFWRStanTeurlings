using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SSFWRStanTeurlings.domain
{
    public class Canteen
    {
        [Key]
        public Guid CanteenId { get; set; }

        [Required]
        public string City { get; set; }

        [Required]
        public string Location { get; set; }

        [Required]
        public bool HotMealAvailable { get; set; }

        public ICollection<CanteenWorker> Workers { get; set; }
        public ICollection<MealPackage> MealPackages { get; set; }
    }
}