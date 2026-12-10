using System;
using System.ComponentModel.DataAnnotations;

namespace ParkingAreaManagementSystem.Models
{
    public class Subscription
    {
        [Key]//unique
        public int Id { get; set; }


        [Display(Name = "Vehicle")]
        [Required(ErrorMessage = "Vehicle Selection is required.")]
        public int VehicleId { get; set; }
        public virtual Vehicle Vehicle { get; set; }

        [Display(Name = "Subscription Model")]
        [Required(ErrorMessage = "Please select a plan.")]
        public string PlanType { get; set; }

        [Display(Name = "Start Date")]
        [Required(ErrorMessage = " Start time is required.")]
        [DataType(DataType.Date)]
        public DateTime StartTime  {get;set;}

        [Display(Name ="End Time")]
        [Required(ErrorMessage ="End time is Required.")]
        [DataType(DataType.Date)]
        public DateTime EndTime { get; set; }

        [Display(Name ="Price")]
        [Range(1,500000,ErrorMessage ="Price Must be between 1 and 500.000")]
        public decimal Price { get; set; }

        [Display(Name ="Active Status")]
        public bool IsActive { get; set; }


    }
}
