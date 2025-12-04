using System;
using System.ComponentModel.DataAnnotations;

namespace Hospital.Entities
{
    /// <summary>
    /// Clase base abstracta que representa a una persona en el sistema hospitalario
    /// Demuestra: Herencia, Encapsulamiento, POO
    /// </summary>
    public abstract class Persona
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string? Nombre { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(100, ErrorMessage = "El apellido no puede exceder 100 caracteres")]
        public string? Apellido { get; set; }

        [Required(ErrorMessage = "El documento es obligatorio")]
        [StringLength(20)]
        public string? Documento { get; set; }

        [Phone(ErrorMessage = "El teléfono no es válido")]
        [StringLength(20)]
        public string? Telefono { get; set; }

        [EmailAddress(ErrorMessage = "El email no es válido")]
        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(200)]
        public string? Direccion { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public bool Activo { get; set; } = true;

        // Propiedad calculada (solo lectura)
        public string? NombreCompleto => $"{Nombre} {Apellido}";

        // Método virtual que puede ser sobreescrito
        public virtual string ObtenerInformacion()
        {
            return $"{NombreCompleto} - Doc: {Documento}";
        }
    }
}
