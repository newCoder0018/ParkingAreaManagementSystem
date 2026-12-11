using System;
using System.ComponentModel.DataAnnotations;

namespace ParkingAreaManagementSystem.Models
{
    public class EntryExit
    {
        [Key]
        public int EntryExitId { get; set; }

        [Required]
        public int VehicleId { get; set; }
        // public virtual Vehicle Vehicle { get; set; }

        [Required]
        public int SpotId { get; set; }
        public virtual ParkingSpot ParkingSpot { get; set; }

        [Required]
        public DateTime EntryTime { get; set; }

        public DateTime? ExitTime { get; set; }

        [Required]
        public decimal HourlyRate { get; set; } = 50;

        public decimal? TotalFee { get; set; }

        public bool IsCompleted { get; set; }
    }
}
