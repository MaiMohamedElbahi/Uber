using MaiMohamedTrialAW2.Models;
using System.ComponentModel.DataAnnotations;

namespace MaiMohamedTrialAW2.ViewModels
{
    public class DriverVM
    {
        public string Name { get; set; }
        public string LicenseNumber { get; set; }
       public string Phone { get; set; }
        public string Status { get; set; }
        public int UserId { get; set; }
        public List<User> ?Users { get; set; }
        public List<Driver> ?Drivers { get; set; }
    }
}
