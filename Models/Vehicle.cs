using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ParkingAreaManagementSystem.Models
{
    public class Vehicle
    {
        [Key] //unique
          public int Id { get; set; }
        [Display(Name ="License Plate")]
        [Required(ErrorMessage ="License plate is required.")]
        [StringLength(15,ErrorMessage ="License plate cannot exceed 15 characters.")]
        public string LicensePlate { get; set; }

        [Display(Name ="Ownner Name")]
        [Required(ErrorMessage ="Owner Name is required.")]
        [StringLength(30,ErrorMessage ="Owner name cannot exceed 30 character")]
        public string OwnerName { get; set; }

        [Display(Name="Phone Number")]
        [Required(ErrorMessage ="Phone number is required.")]
        [StringLength(20,ErrorMessage ="Phone number cannot exceed 20 character")]

        public string PhoneNumber { get; set; }

        [Display(Name ="Vehicle Types")]
        [Required(ErrorMessage ="Please select a vehicle type")]
        public string VehicleType { get; set; }
    }
}
