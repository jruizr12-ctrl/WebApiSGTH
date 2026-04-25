using Microsoft.EntityFrameworkCore;
using SGTH.Models;

namespace SGTH.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Paciente> Pacientes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Paciente>().ToTable("pacientes22310");

            modelBuilder.Entity<Paciente>().HasKey(p => p.IdPaciente);

            modelBuilder.Entity<Paciente>().Property(p => p.IdPaciente).HasColumnName("id_paciente");
            modelBuilder.Entity<Paciente>().Property(p => p.NivelGravedad).HasColumnName("nivel_gravedad");
            modelBuilder.Entity<Paciente>().Property(p => p.Estado).HasColumnName("estado");
            modelBuilder.Entity<Paciente>().Property(p => p.MedicoResponsable).HasColumnName("medico_responsable");
        }
    }
}
