using System.ComponentModel.DataAnnotations;

namespace MaiMohamedTrialAW2.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password Has to be at least 8 chars long")]
        public string Password { get; set; }
        [Required]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "Phone's Length Has to Be 11 Digits")]
        public string Phone { get; set; }   
        public string Role { get; set; }

        public List<Driver> ?Drivers {  get; set; }
        public List<VehicleType> ? VehicleTypes {  get; set; }
        public List<Ride> ? Rides {  get; set; }
    }
}
