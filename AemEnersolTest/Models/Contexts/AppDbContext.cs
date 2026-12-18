using AemEnersolTest.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AemEnersolTest.Models.Contexts
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        #region DBSet Definition
        public virtual DbSet<Platform> Platforms { get; set; }
        public virtual DbSet<Well> Wells { get; set; }
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Platform>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasMany(e => e.Wells).WithOne(e => e.Platform).HasForeignKey(x => x.PlatformId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Well>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasIndex(e => new { e.PlatformId, e.UpdatedAt }).HasDatabaseName("IX_Well_PlatformId_UpdatedAt");
            });
        }
    }
}
