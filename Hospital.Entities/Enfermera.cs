using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hospital.Entities
{
    /// <summary>
    /// Clase que representa a una enfermera - Hereda de Persona
    /// </summary>
    public class Enfermera : Persona
    {
        [StringLength(50)]
        public string Licencia { get; set; }

        public int? DepartamentoId { get; set; }

        public DateTime? FechaIngreso { get; set; } = DateTime.Now;

        [StringLength(50)]
        public string Turno { get; set; } // Mañana, Tarde, Noche

        // Propiedad de navegación
        [ForeignKey("DepartamentoId")]
        public virtual Departamento Departamento { get; set; }

        // Override del método de la clase base
        public override string ObtenerInformacion()
        {
            return $"Enf. {base.ObtenerInformacion()} - Turno: {Turno ?? "N/A"}";
        }
    }
}
