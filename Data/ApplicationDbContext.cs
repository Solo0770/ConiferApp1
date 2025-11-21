using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ConiferApp.Models;

namespace ConiferApp.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Conifer> Conifers { get; set; }
        public DbSet<Species> Species { get; set; }
        public DbSet<SoilType> SoilTypes { get; set; }
        public DbSet<HabitatRegion> HabitatRegions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Conifer>(e =>
            {
                e.HasIndex(x => x.Name);
                e.HasOne(c => c.Species).WithMany(s => s.Conifers).HasForeignKey(c => c.SpeciesId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(c => c.SoilType).WithMany(st => st.Conifers).HasForeignKey(c => c.SoilTypeId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(c => c.HabitatRegion).WithMany(hr => hr.Conifers).HasForeignKey(c => c.HabitatRegionId).OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<Species>(e => e.HasIndex(x => x.Name));
            modelBuilder.Entity<SoilType>(e => e.HasIndex(x => x.Name));
            modelBuilder.Entity<HabitatRegion>(e => e.HasIndex(x => x.Name));
        }
    }
}


