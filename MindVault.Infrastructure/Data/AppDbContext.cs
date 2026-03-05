using Microsoft.EntityFrameworkCore;
using MindVault.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MindVault.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<MemoryItem> Memories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasPostgresExtension("vector");

            modelBuilder.Entity<MemoryItem>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Embedding)
                  .HasColumnType("vector(768)");
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
