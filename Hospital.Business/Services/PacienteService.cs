using Hospital.DataAccess.Repository;
using Hospital.Entities;
using Hospital.Entities.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hospital.Business.Services
{
    /// <summary>
    /// Servicio completo para gestión de pacientes
    /// </summary>
    public class PacienteService
    {
        private readonly PacienteRepository _repository;

        // Evento que se dispara cuando se registra un paciente
        public event EventHandler<PacienteEventArgs> PacienteRegistrado;
        public event EventHandler<PacienteEventArgs> PacienteActualizado;
        public event EventHandler<PacienteEventArgs> PacienteEliminado;

        public PacienteService(PacienteRepository repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Registrar un nuevo paciente con validaciones
        /// </summary>
        public async Task<ValidationResult> RegistrarPacienteAsync(Paciente paciente)
        {
            var resultado = new ValidationResult { EsValido = true };

            try
            {
                // Validaciones de negocio
                if (string.IsNullOrWhiteSpace(paciente.Nombre))
                {
                    resultado.AgregarError("El nombre es obligatorio");
                }

                if (string.IsNullOrWhiteSpace(paciente.Documento))
                {
                    resultado.AgregarError("El documento es obligatorio");
                }

                // ✅ CAMBIO CLAVE: Usar método más eficiente que no causa conflicto
                var existe = await _repository.ExisteDocumentoAsync(paciente.Documento);
                if (existe)
                {
                    resultado.AgregarError("Ya existe un paciente con ese documento");
                    return resultado;
                }

                if (!resultado.EsValido)
                    return resultado;

                // Establecer valores por defecto
                paciente.Activo = true;
                paciente.FechaRegistro = DateTime.Now;

                // Guardar en la base de datos
                await _repository.AddAsync(paciente);
                await _repository.SaveChangesAsync();

                // Disparar evento
                OnPacienteRegistrado(new PacienteEventArgs
                {
                    Paciente = paciente,
                    Mensaje = "Paciente registrado exitosamente"
                });

                return resultado;
            }
            catch (Exception ex)
            {
                resultado.AgregarError($"Error al registrar paciente: {ex.Message}");
                if (ex.InnerException != null)
                {
                    resultado.AgregarError($"Detalle: {ex.InnerException.Message}");
                }
                return resultado;
            }
        }

        /// <summary>
        /// Actualizar un paciente existente
        /// </summary>
        public async Task<ValidationResult> ActualizarAsync(Paciente paciente)
        {
            var resultado = new ValidationResult { EsValido = true };

            try
            {
                // ✅ Usar método con tracking para obtener la entidad a actualizar
                var existe = await _repository.GetByIdWithTrackingAsync(paciente.Id);
                if (existe == null)
                {
                    resultado.AgregarError("El paciente no existe");
                    return resultado;
                }

                // ✅ CAMBIO: Validar documento único de forma más eficiente
                var documentoDuplicado = await _repository.ExisteDocumentoAsync(
                    paciente.Documento,
                    exceptoId: paciente.Id);

                if (documentoDuplicado)
                {
                    resultado.AgregarError("Ya existe otro paciente con ese documento");
                    return resultado;
                }

                // Actualizar propiedades
                existe.Nombre = paciente.Nombre;
                existe.Apellido = paciente.Apellido;
                existe.Documento = paciente.Documento;
                existe.Genero = paciente.Genero;
                existe.Email = paciente.Email;
                existe.Direccion = paciente.Direccion;
                existe.Telefono = paciente.Telefono;

                // Guardar cambios
                await _repository.SaveChangesAsync();

                // Disparar evento
                OnPacienteActualizado(new PacienteEventArgs
                {
                    Paciente = existe,
                    Mensaje = "Paciente actualizado exitosamente"
                });

                return resultado;
            }
            catch (Exception ex)
            {
                resultado.AgregarError($"Error: {ex.Message}");
                if (ex.InnerException != null)
                {
                    resultado.AgregarError($"Detalle: {ex.InnerException.Message}");
                }
                return resultado;
            }
        }

        /// <summary>
        /// Eliminar un paciente (borrado lógico)
        /// </summary>
        public async Task<bool> EliminarAsync(int id)
        {
            try
            {
                // ✅ Usar método con tracking
                var paciente = await _repository.GetByIdWithTrackingAsync(id);
                if (paciente == null)
                    return false;

                // Borrado lógico (marcar como inactivo)
                paciente.Activo = false;
                await _repository.SaveChangesAsync();

                // Disparar evento
                OnPacienteEliminado(new PacienteEventArgs
                {
                    Paciente = paciente,
                    Mensaje = "Paciente eliminado exitosamente"
                });

                return true;
            }
            catch (Exception ex)
            {
                // Log el error si tienes sistema de logging
                System.Diagnostics.Debug.WriteLine($"Error al eliminar: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Obtener todos los pacientes
        /// </summary>
        public async Task<IEnumerable<Paciente>> ObtenerTodosAsync()
        {
            return await _repository.GetAllAsync();
        }

        /// <summary>
        /// Obtener paciente por ID
        /// </summary>
        public async Task<Paciente> ObtenerPorIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        /// <summary>
        /// Buscar pacientes por nombre o documento usando LINQ
        /// </summary>
        public async Task<IEnumerable<Paciente>> BuscarAsync(string termino)
        {
            if (string.IsNullOrWhiteSpace(termino))
                return await ObtenerTodosAsync();

            return await _repository.BuscarPorNombreODocumentoAsync(termino);
        }

        /// <summary>
        /// Obtener paciente con su historial completo (citas y pagos)
        /// </summary>
        public async Task<Paciente> ObtenerConHistorialAsync(int id)
        {
            return await _repository.ObtenerConCitasAsync(id);
        }

        /// <summary>
        /// Obtener estadísticas de pacientes
        /// </summary>
        public async Task<EstadisticasPacientes> ObtenerEstadisticasAsync()
        {
            var pacientes = await _repository.GetAllAsync();
            var pacientesActivos = pacientes.Where(p => p.Activo).ToList();

            return new EstadisticasPacientes
            {
                TotalPacientes = pacientesActivos.Count,
                PacientesMasculinos = pacientesActivos.Count(p => p.Genero == "Masculino"),
                PacientesFemeninos = pacientesActivos.Count(p => p.Genero == "Femenino"),
                EdadPromedio = pacientesActivos.Any(p => p.Edad.HasValue)
                    ? pacientesActivos.Where(p => p.Edad.HasValue).Average(p => p.Edad.Value)
                    : 0
            };
        }

        // Métodos protegidos para disparar eventos
        protected virtual void OnPacienteRegistrado(PacienteEventArgs e)
        {
            PacienteRegistrado?.Invoke(this, e);
        }

        protected virtual void OnPacienteActualizado(PacienteEventArgs e)
        {
            PacienteActualizado?.Invoke(this, e);
        }

        protected virtual void OnPacienteEliminado(PacienteEventArgs e)
        {
            PacienteEliminado?.Invoke(this, e);
        }
    }

    /// <summary>
    /// Clase para estadísticas de pacientes
    /// </summary>
    public class EstadisticasPacientes
    {
        public int TotalPacientes { get; set; }
        public int PacientesMasculinos { get; set; }
        public int PacientesFemeninos { get; set; }
        public double EdadPromedio { get; set; }
    }

    /// <summary>
    /// Argumentos del evento de paciente
    /// </summary>
    public class PacienteEventArgs : EventArgs
    {
        public Paciente Paciente { get; set; }
        public string Mensaje { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
    }
}









