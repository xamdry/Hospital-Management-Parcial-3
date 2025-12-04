using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hospital.Entities
{
    /// <summary>
    /// Clase que representa una cita médica
    /// Demuestra: Enumeraciones, Relaciones entre entidades
    /// </summary>
    public class Cita
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PacienteId { get; set; }

        [Required]
        public int MedicoId { get; set; }

        [Required]
        public DateTime FechaCita { get; set; }

        public EstadoCita Estado { get; set; } = EstadoCita.Pendiente;

        [StringLength(500)]
        public string Motivo { get; set; }

        [StringLength(1000)]
        public string Observaciones { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime? FechaModificacion { get; set; }

        // Propiedades de navegación
        [ForeignKey("PacienteId")]
        public virtual Paciente Paciente { get; set; }

        [ForeignKey("MedicoId")]
        public virtual Medico Medico { get; set; }

        // Propiedad calculada
        [NotMapped]
        public bool EsProxima => FechaCita > DateTime.Now &&
                                 FechaCita <= DateTime.Now.AddDays(7);

        [NotMapped]
        public string EstadoTexto => Estado.ToString();
    }

    /// <summary>
    /// Enumeración para los estados de una cita
    /// Demuestra: Uso de enums
    /// </summary>
        public enum EstadoCita
        {
            Pendiente,
            Confirmada,
            Atendida,
            Cancelada
        }

}
