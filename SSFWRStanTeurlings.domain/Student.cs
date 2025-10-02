using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SSFWRStanTeurlings.domain
{
    public class Student
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int StudentNumber { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public DateOnly BirthDate { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string CityOfStudy { get; set; }

        [Required]
        public string TelephoneNumber { get; set; }

        public ICollection<MealPackage> MealPackages { get; set; }
    }
}