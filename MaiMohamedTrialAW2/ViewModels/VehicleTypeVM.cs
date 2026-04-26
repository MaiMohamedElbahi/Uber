using MaiMohamedTrialAW2.Models;
using System.ComponentModel.DataAnnotations;

namespace MaiMohamedTrialAW2.ViewModels
{
    public class VehicleTypeVM
    {
        public string Name { get; set; }
        public int BaseFare { get; set; }
        public int UserId { get; set; }
        public List<User> ?Users { get; set; }
        public List<VehicleType> ? VehicleTypes { get; set; }
    }
}
