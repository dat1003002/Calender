using DRBRubberMaterial.Model;
using Microsoft.EntityFrameworkCore;

namespace DRBRubberMaterial.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() { }
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<Material> Materials { get; set; }
        public DbSet<MaterialWeight> MaterialWeights { get; set; }
        public DbSet<MaterialHistory> MaterialHistories { get; set; } 
        public DbSet<Setting> Settings { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    Configuration.Instance.GetConnectionString()
                );
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Material>()
                .HasIndex(x => x.MaterialNo)
                .IsUnique();

            modelBuilder.Entity<Material>()
                .HasOne(m => m.Weight)
                .WithOne(w => w.Material)
                .HasForeignKey<MaterialWeight>(w => w.MaterialId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}