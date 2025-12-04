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
    /// Servicio para gestión de médicos
    /// </summary>
    public class MedicoService
    {
        private readonly MedicoRepository _repository;

        public event EventHandler<MedicoEventArgs> MedicoRegistrado;
        public event EventHandler<MedicoEventArgs> MedicoActualizado;
        public event EventHandler<MedicoEventArgs> MedicoEliminado;

        public MedicoService(MedicoRepository repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Registrar un nuevo médico
        /// </summary>
        public async Task<ValidationResult> RegistrarMedicoAsync(Medico medico)
        {
            var resultado = new ValidationResult { EsValido = true };

            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(medico.Nombre))
                {
                    resultado.AgregarError("El nombre es obligatorio");
                }

                if (string.IsNullOrWhiteSpace(medico.Matricula))
                {
                    resultado.AgregarError("La matrícula es obligatoria");
                }

                // ✅ Validar matrícula única de forma eficiente
                var existe = await _repository.ExisteMatriculaAsync(medico.Matricula);
                if (existe)
                {
                    resultado.AgregarError("Ya existe un médico con esa matrícula");
                    return resultado;
                }

                if (!resultado.EsValido)
                    return resultado;

                // Establecer valores por defecto
                medico.Activo = true;
                medico.FechaRegistro = DateTime.Now;
                medico.FechaIngreso = medico.FechaIngreso ?? DateTime.Now;

                await _repository.AddAsync(medico);
                await _repository.SaveChangesAsync();

                OnMedicoRegistrado(new MedicoEventArgs
                {
                    Medico = medico,
                    Mensaje = "Médico registrado exitosamente"
                });

                return resultado;
            }
            catch (Exception ex)
            {
                resultado.AgregarError($"Error al registrar médico: {ex.Message}");
                if (ex.InnerException != null)
                {
                    resultado.AgregarError($"Detalle: {ex.InnerException.Message}");
                }
                return resultado;
            }
        }

        /// <summary>
        /// Actualizar un médico existente
        /// </summary>
        public async Task<ValidationResult> ActualizarAsync(Medico medico)
        {
            var resultado = new ValidationResult { EsValido = true };

            try
            {
                // ✅ Usar método con tracking
                var existe = await _repository.GetByIdWithTrackingAsync(medico.Id);
                if (existe == null)
                {
                    resultado.AgregarError("El médico no existe");
                    return resultado;
                }

                // Validar matrícula única
                var matriculaDuplicada = await _repository.ExisteMatriculaAsync(
                    medico.Matricula,
                    exceptoId: medico.Id);

                if (matriculaDuplicada)
                {
                    resultado.AgregarError("Ya existe otro médico con esa matrícula");
                    return resultado;
                }

                // Actualizar propiedades
                existe.Nombre = medico.Nombre;
                existe.Apellido = medico.Apellido;
                existe.Matricula = medico.Matricula;
                existe.Especialidad = medico.Especialidad;
                existe.DepartamentoId = medico.DepartamentoId;
                existe.Telefono = medico.Telefono;
                existe.Email = medico.Email;
                existe.TarifaConsulta = medico.TarifaConsulta;

                await _repository.SaveChangesAsync();

                OnMedicoActualizado(new MedicoEventArgs
                {
                    Medico = existe,
                    Mensaje = "Médico actualizado exitosamente"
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
        /// Eliminar un médico (borrado lógico)
        /// </summary>
        public async Task<bool> EliminarAsync(int id)
        {
            try
            {
                var medico = await _repository.GetByIdWithTrackingAsync(id);
                if (medico == null)
                    return false;

                medico.Activo = false;
                await _repository.SaveChangesAsync();

                OnMedicoEliminado(new MedicoEventArgs
                {
                    Medico = medico,
                    Mensaje = "Médico eliminado exitosamente"
                });

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al eliminar: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Obtener todos los médicos activos
        /// </summary>
        public async Task<IEnumerable<Medico>> ObtenerTodosAsync()
        {
            return await _repository.GetAllAsync();
        }

        /// <summary>
        /// Obtener médico por ID
        /// </summary>
        public async Task<Medico> ObtenerPorIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        /// <summary>
        /// Buscar médicos por nombre, apellido o especialidad
        /// </summary>
        public async Task<IEnumerable<Medico>> BuscarAsync(string termino)
        {
            if (string.IsNullOrWhiteSpace(termino))
                return await ObtenerTodosAsync();

            return await _repository.BuscarPorNombreOEspecialidadAsync(termino);
        }

        /// <summary>
        /// Obtener médicos por departamento
        /// </summary>
        public async Task<IEnumerable<Medico>> ObtenerPorDepartamentoAsync(int departamentoId)
        {
            return await _repository.ObtenerPorDepartamentoAsync(departamentoId);
        }

        /// <summary>
        /// Obtener médicos disponibles para una fecha
        /// </summary>
        public async Task<IEnumerable<Medico>> ObtenerDisponiblesAsync(DateTime fecha)
        {
            return await _repository.ObtenerDisponiblesParaFechaAsync(fecha);
        }

        /// <summary>
        /// Obtener médico con su historial de citas
        /// </summary>
        public async Task<Medico> ObtenerConHistorialAsync(int id)
        {
            return await _repository.ObtenerConCitasAsync(id);
        }

        /// <summary>
        /// Obtener estadísticas de médicos
        /// </summary>
        public async Task<EstadisticasMedicos> ObtenerEstadisticasAsync()
        {
            var medicos = await _repository.GetAllAsync();
            var medicosActivos = medicos.Where(m => m.Activo).ToList();

            return new EstadisticasMedicos
            {
                TotalMedicos = medicosActivos.Count,
                AnosPromedioServicio = medicosActivos.Any(m => m.FechaIngreso.HasValue)
                    ? medicosActivos.Where(m => m.FechaIngreso.HasValue)
                                   .Average(m => m.AnosServicio)
                    : 0,
                TarifaPromedio = medicosActivos.Any(m => m.TarifaConsulta.HasValue)
                    ? medicosActivos.Where(m => m.TarifaConsulta.HasValue)
                                   .Average(m => m.TarifaConsulta.Value)
                    : 0
            };
        }

        // Métodos protegidos para disparar eventos
        protected virtual void OnMedicoRegistrado(MedicoEventArgs e)
        {
            MedicoRegistrado?.Invoke(this, e);
        }

        protected virtual void OnMedicoActualizado(MedicoEventArgs e)
        {
            MedicoActualizado?.Invoke(this, e);
        }

        protected virtual void OnMedicoEliminado(MedicoEventArgs e)
        {
            MedicoEliminado?.Invoke(this, e);
        }
    }

    /// <summary>
    /// Clase para estadísticas de médicos
    /// </summary>
    public class EstadisticasMedicos
    {
        public int TotalMedicos { get; set; }
        public double AnosPromedioServicio { get; set; }
        public decimal TarifaPromedio { get; set; }
    }

    /// <summary>
    /// Argumentos del evento de médico
    /// </summary>
    public class MedicoEventArgs : EventArgs
    {
        public Medico Medico { get; set; }
        public string Mensaje { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
    }
}












