using HotelApi.Models;
using Microsoft.EntityFrameworkCore;
using WpfApp3.Models;

namespace WpfApp3.Data
{
    public class AdminHotelDbContext : DbContext
    {
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Client> Clients { get; set; } // Repr�sente la table "Clients"
        public DbSet<Employe> Employes { get; set; }
        public DbSet<Chambre> Chambres { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<TypeChambre> TypeChambres { get; set; }
        public DbSet<Payment> Payments { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-ENP51VP\\MSSQLSERVER01;Database=HotelDatabase;Trusted_Connection=true;Encrypt=True;TrustServerCertificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Admin>().HasData(
                new Admin
                {
                    Id = 1,
                    Nom = "admin",
                    Mail = "admin@gmail.com",
                    Mdps = BCrypt.Net.BCrypt.HashPassword("admin123") // Hachage du mot de passe
                }
            );
        }


    }
}