
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Models;
namespace Data
{
    public class GesEmpDbContext: DbContext
    {
        public DbSet<Departement> Departements {get;set;}=null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Departement>().ToTable("departement");
            modelBuilder.Entity<Departement>()
                .HasKey(d =>d.Name);
                modelBuilder.Entity<Departement>()
                .Property(d => d.Name)
                .IsRequired()
                .HasMaxLength(100);
                modelBuilder.Entity<Departement>()
                .Property(d =>d.DateCreation)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
             optionsBuilder.UseMySql("Server=localhost;Port=8889;Database=GesEmpDB;User=root;Password=root;", new MySqlServerVersion(new Version(5, 7, 39)));
        }
    }
}
