using Microsoft.EntityFrameworkCore;
using RC.Data.DTOs.Raw;


namespace RC.Data.Contexts
{
    public class AppDbContext : DbContext
    { 
        

        public DbSet<RegionDTO> RegionDTOs { get; set; }
        public DbSet<ComunaDTO> ComunaDTOs { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // para no tener problemas al hacer las consultas a los SPs
            modelBuilder.Entity<RegionDTO>().HasNoKey();
            modelBuilder.Entity<ComunaDTO>().HasNoKey();

            base.OnModelCreating(modelBuilder);
        }
    }
}
