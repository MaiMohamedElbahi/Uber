using MaiMohamedTrialAW2.Models;
using Microsoft.EntityFrameworkCore;

namespace MaiMohamedTrialAW2.Data
{
    public class AppDbContext :DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<VehicleType> VehicleTypes { get; set; }
        public DbSet<Ride> Rides { get; set; }
        public DbSet<Driver> Drivers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Driver>().HasOne(u => u.User)
                .WithMany(d => d.Drivers).HasForeignKey(u => u.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<VehicleType>().HasOne(u => u.User)
                .WithMany(d => d.VehicleTypes).HasForeignKey(u => u.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Ride>().HasOne(u => u.User)
                .WithMany(d => d.Rides).HasForeignKey(u => u.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Ride>().HasOne(u => u.Driver)
               .WithMany(d => d.Rides).HasForeignKey(u => u.DriverId)
               .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Ride>().HasOne(u => u.VehicleType)
               .WithMany(d => d.Rides).HasForeignKey(u => u.VehicleTypeId)
               .OnDelete(DeleteBehavior.NoAction);
        }
    }

}
