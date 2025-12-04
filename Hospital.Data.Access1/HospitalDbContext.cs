using System;
using Microsoft.EntityFrameworkCore;
using Hospital.Entities;

namespace Hospital.DataAccess
{
    public class HospitalDbContext : DbContext
    {
        // ✅ ESTE CONSTRUCTOR ES CORRECTO Y ES LO ÚNICO QUE NECESITAS
        // ✅ ESTE CONSTRUCTOR ES LO ÚNICO QUE NECESITAS PARA LA CONEXIÓN
        public HospitalDbContext(DbContextOptions<HospitalDbContext> options)
            : base(options)
        {
            ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        }

        // DbSets
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<Medico> Medicos { get; set; }
        public DbSet<Enfermera> Enfermeras { get; set; }
        public DbSet<Departamento> Departamentos { get; set; }
        public DbSet<Cita> Citas { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de herencia TPH
            modelBuilder.Entity<Persona>()
                .ToTable("Personas")
                .HasDiscriminator<string>("TipoPersona")
                .HasValue<Paciente>("Paciente")
                .HasValue<Medico>("Medico")
                .HasValue<Enfermera>("Enfermera");

            // ... (Resto de tu configuración igual que antes) ...

            modelBuilder.Entity<Paciente>().HasBaseType<Persona>();
            modelBuilder.Entity<Medico>().HasBaseType<Persona>();
            modelBuilder.Entity<Enfermera>().HasBaseType<Persona>();

            modelBuilder.Entity<Departamento>().ToTable("Departamentos");
            modelBuilder.Entity<Cita>().ToTable("Citas");
            modelBuilder.Entity<Pago>().ToTable("Pagos");
            modelBuilder.Entity<Usuario>().ToTable("Usuarios");

            // Índices
            modelBuilder.Entity<Persona>().HasIndex(p => p.Documento).IsUnique();
            modelBuilder.Entity<Usuario>().HasIndex(u => u.Username).IsUnique();

            // Relaciones
            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Paciente)
                .WithMany(p => p.Citas)
                .HasForeignKey(c => c.PacienteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Medico)
                .WithMany(m => m.Citas)
                .HasForeignKey(c => c.MedicoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Pago>()
                .HasOne(p => p.Paciente)
                .WithMany(pac => pac.Pagos)
                .HasForeignKey(p => p.PacienteId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
