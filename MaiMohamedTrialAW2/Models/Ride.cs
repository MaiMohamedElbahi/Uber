using System.ComponentModel.DataAnnotations;

namespace MaiMohamedTrialAW2.Models
{
    public class Ride
    {
        public int RideId { get; set; }
        [Required]
        public string PickUpLocation { get; set; }
        [Required]
        public string DropOffLocation { get; set; }
        [Required]
        public DateTime RideDateTime { get; set; }
        [Range(1, int.MaxValue,ErrorMessage ="Fare Must Be Greater Than 0")]
        public int Fare {  get; set; }
        public string Status { get; set; }
        public int DriverId { get; set; }
        public Driver ?Driver { get; set; }

        public int VehicleTypeId { get; set; }
        public VehicleType? VehicleType { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
