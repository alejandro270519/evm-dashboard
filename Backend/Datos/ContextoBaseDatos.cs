using Microsoft.EntityFrameworkCore;
using EVMBackend.Modelos;

namespace EVMBackend.Datos
{
    public class ContextoBaseDatos : DbContext
    {
        public ContextoBaseDatos(DbContextOptions<ContextoBaseDatos> opciones)
            : base(opciones)
        {
        }

        public DbSet<Proyecto> Proyectos { get; set; }
        public DbSet<Actividad> Actividades { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Proyecto>(entidad =>
            {
                entidad.HasKey(e => e.Id);
                entidad.Property(e => e.Nombre).IsRequired().HasMaxLength(255);
                entidad.Property(e => e.PresupuestoTotal).HasPrecision(18, 2);
                entidad.HasMany(e => e.Actividades)
                    .WithOne(a => a.Proyecto)
                    .HasForeignKey(a => a.IdProyecto)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Actividad>(entidad =>
            {
                entidad.HasKey(e => e.Id);
                entidad.Property(e => e.Nombre).IsRequired().HasMaxLength(255);
                entidad.Property(e => e.PresupuestoTotal).HasPrecision(18, 2);
                entidad.Property(e => e.ProgresoPlaneado).HasPrecision(5, 2);
                entidad.Property(e => e.ProgresoActual).HasPrecision(5, 2);
                entidad.Property(e => e.CostoReal).HasPrecision(18, 2);
            });
        }
    }
}
