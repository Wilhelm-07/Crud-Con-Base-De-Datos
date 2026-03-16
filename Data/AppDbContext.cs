using ApiProductosCategorias.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace ApiProductosCategorias.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Elemento> Elementos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Categoria>(entity =>
            {
                entity.ToTable("Categorias");
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Nombre)
                      .IsRequired()
                      .HasMaxLength(100);
            });

            modelBuilder.Entity<Elemento>(entity =>
            {
                entity.ToTable("Elementos");
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Nombre)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(x => x.Descripcion)
                      .IsRequired()
                      .HasMaxLength(250);

                entity.HasOne(x => x.Categoria)
                      .WithMany(c => c.Elementos)
                      .HasForeignKey(x => x.CategoriaId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}