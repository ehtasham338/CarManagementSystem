using CarManagmentSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CarManagmentSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ================= DbSets =================
        public DbSet<Car> Cars { get; set; }
        public DbSet<ServiceRequests> ServiceRequests { get; set; }
        public DbSet<ServiceType> ServiceTypes { get; set; }
        public DbSet<Bill> Bills { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<StaffAssignment> StaffAssignments { get; set; }
        public DbSet<Staff> Staff { get; set; }

        // ================= RELATION CONFIG =================
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== ServiceRequests → ApplicationUser =====
            modelBuilder.Entity<ServiceRequests>(entity =>
            {
                entity.HasKey(e => e.RequestId);

                entity.Property(e => e.UserId)
                    .HasMaxLength(450)
                    .HasColumnName("UserId");

                entity.HasOne(e => e.User)
                    .WithMany(u => u.ServiceRequests)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== ServiceRequests → Car =====
            modelBuilder.Entity<ServiceRequests>()
                .HasOne(sr => sr.Car)
                .WithMany(c => c.ServiceRequests)
                .HasForeignKey(sr => sr.CarId)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== ServiceRequests → ServiceType =====
            modelBuilder.Entity<ServiceRequests>()
                .HasOne(sr => sr.ServiceType)
                .WithMany(st => st.ServiceRequests)
                .HasForeignKey(sr => sr.ServiceTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== Bill → ServiceRequests =====
            modelBuilder.Entity<Bill>()
                .HasOne(b => b.ServiceRequest)
                .WithMany(sr => sr.Bills)
                .HasForeignKey(b => b.RequestId)
                .OnDelete(DeleteBehavior.Cascade);

            // ===== Feedback → ServiceRequests =====
            modelBuilder.Entity<Feedback>()
                .HasOne(f => f.ServiceRequest)
                .WithMany(sr => sr.Feedbacks)
                .HasForeignKey(f => f.RequestId)
                .OnDelete(DeleteBehavior.Cascade);

            // ===== Staff → ApplicationUser =====
            modelBuilder.Entity<Staff>()
                .HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== StaffAssignment → Staff =====
            modelBuilder.Entity<StaffAssignment>()
                .HasOne(sa => sa.Staff)
                .WithMany()
                .HasForeignKey(sa => sa.StaffId)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== StaffAssignment → ServiceRequests =====
            modelBuilder.Entity<StaffAssignment>()
                .HasOne(sa => sa.ServiceRequest)
                .WithMany(sr => sr.StaffAssignments)
                .HasForeignKey(sa => sa.RequestId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
