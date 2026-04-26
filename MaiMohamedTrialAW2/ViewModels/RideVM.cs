using MaiMohamedTrialAW2.Models;
using System.ComponentModel.DataAnnotations;

namespace MaiMohamedTrialAW2.ViewModels
{
    public class RideVM
    {
        public string PickUpLocation { get; set; }
        public string DropOffLocation { get; set; }
        public DateTime RideDateTime { get; set; }
        public int Fare { get; set; }
        public string Status { get; set; }
        public int DriverId { get; set; }
        public int VehicleTypeId { get; set; }
        public int UserId { get; set; }
        public List<User> ?Users { get; set; }
        public List<Ride> ? Rides { get; set; }
        public List<VehicleType>? VehicleTypes { get; set; }
        public List<Driver>? Drivers { get; set; }


    }
}
