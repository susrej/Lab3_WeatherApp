using Lab3_Weather.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab3_Weather.Data
{
    public class WeatherContext : DbContext
    {
        public DbSet<WeatherRecord> WeatherRecords { get; set; }

        public WeatherContext(DbContextOptions<WeatherContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\\\MSSQLLocalDB;Database=SusanneRejaei_WeatherDB;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WeatherRecord>().ToTable("WeatherRecords");
        }
    }
}