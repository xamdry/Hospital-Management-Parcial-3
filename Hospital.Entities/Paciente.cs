using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hospital.Entities
{
    /// <summary>
    /// Clase que representa a un paciente - Hereda de Persona
    /// </summary>
    public class Paciente : Persona
    {
        [StringLength(10)]
        public string GrupoSanguineo { get; set; }

        public DateTime? FechaNacimiento { get; set; }

        [StringLength(500)]
        public string Alergias { get; set; }

        [StringLength(1000)]
        public string HistorialMedico { get; set; }

        [StringLength(10)]
        public string Genero { get; set; } // Masculino, Femenino, Otro

        // Propiedades de navegación (relaciones)
        public virtual ICollection<Cita> Citas { get; set; } = new List<Cita>();
        public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();

        // Propiedad calculada - Edad
        [NotMapped]
        public int? Edad
        {
            get
            {
                if (!FechaNacimiento.HasValue) return null;
                var hoy = DateTime.Today;
                var edad = hoy.Year - FechaNacimiento.Value.Year;
                if (FechaNacimiento.Value.Date > hoy.AddYears(-edad)) edad--;
                return edad;
            }
        }

        // Override del método de la clase base
        public override string ObtenerInformacion()
        {
            return $"{base.ObtenerInformacion()} - Grupo: {GrupoSanguineo ?? "N/A"} - Edad: {Edad?.ToString() ?? "N/A"}";
        }
    }
}