using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SSFWRStanTeurlings.domain
{
    public class CanteenWorker
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int WorkerNumber { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public Guid CanteenId { get; set; }

        [ForeignKey("CanteenId")]
        public Canteen Canteen { get; set; }
    }
}