using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hospital.Entities
{
    /// <summary>
    /// Clase que representa un usuario del sistema
    /// Demuestra: Seguridad, autenticación
    /// </summary>
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de usuario es obligatorio")]
        [StringLength(50)]
        public string Username { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [StringLength(500)]
        public string PasswordHash { get; set; }

        [Required]
        [StringLength(20)]
        public string Rol { get; set; } // Admin, Doctor, Recepcionista

        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        public bool Activo { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime? UltimoAcceso { get; set; }

        // Relación opcional con Médico (si el usuario es un médico)
        public int? MedicoId { get; set; }

        [ForeignKey("MedicoId")]
        public virtual Medico Medico { get; set; }
    }
}