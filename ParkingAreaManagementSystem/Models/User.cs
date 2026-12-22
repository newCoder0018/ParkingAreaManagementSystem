using System.ComponentModel.DataAnnotations;



namespace ParkingAreaManagementSystem.Models
{
    public class User
    {
        [Key] // this column means Primary Key (unique)
        
        public int Id { get; set; }

        [Display(Name ="Username")]
        [Required(ErrorMessage ="Username is required.")]
        [StringLength(30,ErrorMessage = "Maximum 30 characters allowed.")]
         public string Username { get; set; }

        [Display(Name ="Password")]
        [Required(ErrorMessage ="Password is required.")]
        [StringLength(30,MinimumLength =4,ErrorMessage ="Password must be between 4 and 30 characters.")]
        public string Password { get; set; }

        [Display(Name ="Role")]
        [Required(ErrorMessage ="Role selection is required.")]
        public string Role { get; set; }


    }
}
