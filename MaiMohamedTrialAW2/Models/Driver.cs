using System.ComponentModel.DataAnnotations;

namespace MaiMohamedTrialAW2.Models
{
    public class Driver
    {
        [Key]
        public int DriverId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        
        public string LicenseNumber { get; set; }
        [Required]
        [StringLength(11, MinimumLength =11, ErrorMessage = "Phone's Length Has to Be 11 Digits")]
        public string Phone { get; set; }
        public string Status { get; set; }
        public int UserId { get; set; }
        public User ?User { get; set; }
        public List<Ride>? Rides { get; set; }

    }
}
