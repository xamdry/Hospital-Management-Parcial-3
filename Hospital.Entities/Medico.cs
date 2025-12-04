using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hospital.Entities
{
    /// <summary>
    /// Clase que representa a un médico - Hereda de Persona
    /// </summary>
    public class Medico : Persona
    {
        [Required(ErrorMessage = "La matrícula es obligatoria")]
        [StringLength(50)]
        public string Matricula { get; set; }

        [Required(ErrorMessage = "El departamento es obligatorio")]
        public int DepartamentoId { get; set; }

        public DateTime? FechaIngreso { get; set; } = DateTime.Now;

        [StringLength(200)]
        public string Especialidad { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? TarifaConsulta { get; set; }

        // Propiedades de navegación
        [ForeignKey("DepartamentoId")]
        public virtual Departamento Departamento { get; set; }

        public virtual ICollection<Cita> Citas { get; set; } = new List<Cita>();

        // Propiedad calculada - Años de servicio
        [NotMapped]
        public int AnosServicio
        {
            get
            {
                if (!FechaIngreso.HasValue) return 0;
                return DateTime.Now.Year - FechaIngreso.Value.Year;
            }
        }

        // Override del método de la clase base
        public override string ObtenerInformacion()
        {
            return $"Dr(a). {base.ObtenerInformacion()} - Mat: {Matricula} - Esp: {Especialidad ?? "N/A"}";
        }
    }
}
