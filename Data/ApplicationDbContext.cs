// Data/ApplicationDbContext.cs
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartAgri.Models;

namespace SmartAgri.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Equipment> Equipment { get; set; }
        public DbSet<WorkerProfile> WorkerProfiles { get; set; }
        public DbSet<EquipmentRequest> EquipmentRequests { get; set; }
        public DbSet<WorkerRequest> WorkerRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<EquipmentRequest>()
                .HasOne(r => r.Farmer)
                .WithMany(u => u.EquipmentRequestsAsFarmer)
                .HasForeignKey(r => r.FarmerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<EquipmentRequest>()
                .HasOne(r => r.Equipment)
                .WithMany(e => e.Requests)
                .HasForeignKey(r => r.EquipmentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<WorkerRequest>()
                .HasOne(r => r.Farmer)
                .WithMany(u => u.WorkerRequestsAsFarmer)
                .HasForeignKey(r => r.FarmerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<WorkerRequest>()
                .HasOne(r => r.WorkerProfile)
                .WithMany(wp => wp.Requests)
                .HasForeignKey(r => r.WorkerProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<WorkerProfile>()
                .HasOne(wp => wp.Worker)
                .WithOne(u => u.WorkerProfile)
                .HasForeignKey<WorkerProfile>(wp => wp.WorkerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Equipment>()
                .HasOne(e => e.Owner)
                .WithMany(u => u.Equipment)
                .HasForeignKey(e => e.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
