using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ParkingAreaManagementSystem.Models
{
    public class Floor
    {
        [Key]
        public int FloorId { get; set; }

        [Required(ErrorMessage = "Floor name is required.")]
        [StringLength(50)]
        public string FloorName { get; set; }

        [Required(ErrorMessage = "Capacity is required.")]
        [Range(1, 500)]
        public int Capacity { get; set; }

        [StringLength(200)]
        public string Description { get; set; }

        public virtual ICollection<ParkingSpot> ParkingSpots { get; set; }
    }
}
