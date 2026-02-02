using ArqBase.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace ArqBase.Infrastructure.Settings
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Estudiante> Estudiantes => Set<Estudiante>();
        public DbSet<Profesor> Profesores => Set<Profesor>();
        public DbSet<Materia> Materias => Set<Materia>();
        public DbSet<Registro> Registros => Set<Registro>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Estudiante>(entity =>
            {
                entity.ToTable("Estudiante", "dbo");
                entity.HasKey(est => est.Est_Id);
            });

            modelBuilder.Entity<Profesor>(entity =>
            {
                entity.ToTable("Profesor", "dbo");
                entity.HasKey(P => P.Pro_Id);                
            });

            modelBuilder.Entity<Materia>(entity =>
            {
                entity.ToTable("Materia", "dbo");

                entity.HasKey(m => m.Mat_Id);

                entity.HasOne(m => m.Profesor)
                      .WithMany(p => p.Materias)
                      .HasForeignKey(m => m.Pro_Id)
                      .OnDelete(DeleteBehavior.Restrict);

            });

            modelBuilder.Entity<Registro>(entity =>
            {
                entity.ToTable("Registros", "dbo");

                entity.HasKey(r => r.Reg_Id);

                entity.HasOne(r => r.Estudiante)
                  .WithMany(e => e.Registros)
                  .HasForeignKey(r => r.Est_Id)
                  .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(r => r.Materia)
                  .WithMany(m => m.Registros)
                  .HasForeignKey(r => r.Mat_Id)
                  .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(r => new { r.Est_Id, r.Mat_Id }).IsUnique();
            });

        }

    }
}
