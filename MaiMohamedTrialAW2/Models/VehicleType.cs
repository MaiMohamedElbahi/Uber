using System.ComponentModel.DataAnnotations;

namespace MaiMohamedTrialAW2.Models
{
    public class VehicleType
    {
        [Key]
        public int VehicleTypeId { get; set; }
        [Required]
        public string Name { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "BaseFare Must Be Greater Than 0")]
        public int BaseFare { get; set; }
        public int UserId { get; set; }
        public User ?User { get; set; }
        public List<Ride>? Rides { get; set; }

    }
}
