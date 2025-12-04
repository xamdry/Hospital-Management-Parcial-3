using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hospital.Entities
{
    /// <summary>
    /// Clase que representa un pago realizado por un paciente
    /// </summary>
    
    public class Pago
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PacienteId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Monto { get; set; }

        [Required]
        [StringLength(50)]
        public string MetodoPago { get; set; } // Efectivo, Tarjeta, Transferencia

        [StringLength(100)]
        public string NumeroTransaccion { get; set; }

        [StringLength(500)]
        public string Concepto { get; set; }

        public DateTime FechaPago { get; set; } = DateTime.Now;

        public EstadoPago Estado { get; set; } = EstadoPago.Completado;

        // Propiedad de navegación
        [ForeignKey("PacienteId")]
        public virtual Paciente Paciente { get; set; }

        // Propiedad calculada
        [NotMapped]
        public string MontoFormateado => $"${Monto:N2}";
    }

    /// <summary>
    /// Enumeración para los estados de pago
    /// </summary>
    public enum EstadoPago
    {
        Pendiente = 0,
        Completado = 1,
        Rechazado = 2,
        Reembolsado = 3
    }
}