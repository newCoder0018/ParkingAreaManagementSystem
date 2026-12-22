using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ParkingAreaManagementSystem.Models
{
    public class ParkingSpot
    {
        [Key]
        public int SpotId { get; set; }

        [Required(ErrorMessage = "Spot code is required.")]
        [StringLength(20)]
        public string SpotCode { get; set; }

        [Required(ErrorMessage = "Spot type is required.")]
        [StringLength(30)]
        public string SpotType { get; set; }

        public bool IsOccupied { get; set; }

        [Required]
        public int FloorId { get; set; }
        public virtual Floor Floor { get; set; }

        public virtual ICollection<EntryExit> EntryExits { get; set; }
    }
}