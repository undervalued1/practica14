using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF_praktikaa7.Classes;

namespace WPF_praktikaa7.Data
{
    public class AppDbContext: DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<InterestGroup> InterestGroups { get; set; }
        public DbSet<UserInterestGroup> UserInterestGroups { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseSqlServer(@"Server=AZART;Database=Praktika14;Trusted_Connection=True;TrustServerCertificate=True;");
            optionsBuilder.UseSqlServer("Server=sql.ects;Database=Practica14;User ID=student_02;Password=student_02;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Один-к-одному отношение - делаем UserProfile НЕОБЯЗАТЕЛЬНЫМ
            modelBuilder.Entity<User>()
                .HasOne(u => u.UserProfile)
                .WithOne(up => up.User)
                .HasForeignKey<UserProfile>(up => up.UserId)
                .IsRequired(false);

            modelBuilder.Entity<Role>()
                .HasMany(g => g.Users)
                .WithOne(t => t.Role)
                .HasForeignKey(t => t.RoleId);

            // Конфигурация для InterestGroup
            modelBuilder.Entity<InterestGroup>()
                .Property(ig => ig.Title)
                .IsRequired(); // Делаем поле обязательным

            modelBuilder.Entity<InterestGroup>()
                .HasIndex(ig => ig.Title)
                .IsUnique();

            // Конфигурация для UserInterestGroup
            modelBuilder.Entity<UserInterestGroup>()
                .HasKey(uig => new { uig.UserId, uig.InterestGroupId });

            modelBuilder.Entity<UserInterestGroup>()
                .HasOne(uig => uig.User)
                .WithMany(u => u.UserInterestGroups)
                .HasForeignKey(uig => uig.UserId);

            modelBuilder.Entity<UserInterestGroup>()
                .HasOne(uig => uig.InterestGroup)
                .WithMany(ig => ig.UserInterestGroups)
                .HasForeignKey(uig => uig.InterestGroupId);
        }
    }
}
