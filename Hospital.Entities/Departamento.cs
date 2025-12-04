using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hospital.Entities
{
    /// <summary>
    /// Clase que representa un departamento del hospital
    /// </summary
    public class Departamento
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del departamento es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [StringLength(500)]
        public string Descripcion { get; set; }

        [Phone]
        [StringLength(20)]
        public string Telefono { get; set; }

        public bool Activo { get; set; } = true;

        // Propiedades de navegación
        public virtual ICollection<Medico> Medicos { get; set; } = new List<Medico>();
        public virtual ICollection<Enfermera> Enfermeras { get; set; } = new List<Enfermera>();
    }
}