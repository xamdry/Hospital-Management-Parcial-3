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
    /// Servicio para gestión de citas
    /// Demuestra: Async/Await, Eventos/Delegados, Validaciones
    /// </summary>
    public class CitaService
    {
        private readonly CitaRepository _citaRepository;
        private readonly PacienteRepository _pacienteRepository;
        private readonly MedicoRepository _medicoRepository;

        // ========== EVENTOS ==========
        // Demuestra: Uso de eventos y delegados
        public event EventHandler<CitaEventArgs> CitaCreada;
        public event EventHandler<CitaEventArgs> CitaProximaAVencer;
        public event EventHandler<CitaEventArgs> CitaCancelada;

        public CitaService(
            CitaRepository citaRepository,
            PacienteRepository pacienteRepository,
            MedicoRepository medicoRepository)
        {
            _citaRepository = citaRepository;
            _pacienteRepository = pacienteRepository;
            _medicoRepository = medicoRepository;
        }

        // ========== MÉTODOS ASÍNCRONOS ==========

        public async Task<ValidationResult> CrearCitaAsync(Cita cita)
        {
            try
            {
                // Validaciones de negocio
                var validacion = await ValidarCitaAsync(cita);
                if (!validacion.EsValido)
                {
                    return validacion;
                }

                // Crear la cita
                await _citaRepository.AddAsync(cita);
                await _citaRepository.SaveChangesAsync();

                // Disparar evento
                OnCitaCreada(new CitaEventArgs
                {
                    Cita = cita,
                    Mensaje = "Cita creada exitosamente",
                    Fecha = DateTime.Now
                });

                validacion.EsValido = true;
                return validacion;
            }
            catch (Exception ex)
            {
                var resultado = new ValidationResult();
                resultado.AgregarError($"Error al crear cita: {ex.Message}");
                return resultado;
            }
        }

        public async Task<ValidationResult> ValidarCitaAsync(Cita cita)
        {
            var resultado = new ValidationResult { EsValido = true };

            // Validar que la fecha sea futura
            if (cita.FechaCita <= DateTime.Now)
            {
                resultado.AgregarError("La fecha de la cita debe ser futura");
            }

            // Validar horario laboral (8 AM - 6 PM)
            if (cita.FechaCita.Hour < 8 || cita.FechaCita.Hour >= 18)
            {
                resultado.AgregarError("Las citas solo pueden ser entre 8:00 AM y 6:00 PM");
            }

            // Validar que el paciente existe
            var paciente = await _pacienteRepository.GetByIdAsync(cita.PacienteId);
            if (paciente == null)
            {
                resultado.AgregarError("El paciente no existe");
            }

            // Validar que el médico existe y está activo
            var medico = await _medicoRepository.GetByIdAsync(cita.MedicoId);
            if (medico == null || !medico.Activo)
            {
                resultado.AgregarError("El médico no existe o no está disponible");
            }

            // Validar que no haya conflicto de horarios
            var citasExistentes = await _citaRepository.FindAsync(c =>
                c.MedicoId == cita.MedicoId &&
                c.FechaCita.Date == cita.FechaCita.Date &&
                c.FechaCita.Hour == cita.FechaCita.Hour &&
                c.Estado != EstadoCita.Cancelada);

            if (citasExistentes.Any())
            {
                resultado.AgregarError("El médico ya tiene una cita en ese horario");
            }

            return resultado;
        }
        public async Task<Cita> ObtenerPorIdAsync(int id)
        {
              return await _citaRepository.GetByIdAsync(id);
        }
        public async Task<bool> ActualizarCitaAsync(Cita cita)
        {
            try
            {
                _citaRepository.Update(cita);
                await _citaRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                // Manejo básico de errores de persistencia
                return false;
            }
        }

        public async Task<IEnumerable<Cita>> ObtenerCitasDelDiaAsync()
        {
            return await _citaRepository.ObtenerCitasDelDiaAsync();
        }

        public async Task<bool> CancelarCitaAsync(int citaId, string motivo)
        {
            var cita = await _citaRepository.GetByIdAsync(citaId);
            if (cita == null) return false;

            cita.Estado = EstadoCita.Cancelada;
            cita.Observaciones = $"Cancelada: {motivo}";
            cita.FechaModificacion = DateTime.Now;

            _citaRepository.Update(cita);
            await _citaRepository.SaveChangesAsync();

            // Disparar evento
            OnCitaCancelada(new CitaEventArgs
            {
                Cita = cita,
                Mensaje = $"Cita cancelada: {motivo}"
            });

            return true;
        }

        public async Task VerificarCitasProximasAsync()
        {
            // Obtener citas próximas (dentro de 2 horas)
            var citasProximas = await _citaRepository.ObtenerCitasProximasAVencerAsync(2);

            foreach (var cita in citasProximas)
            {
                // Disparar evento para cada cita próxima
                OnCitaProximaAVencer(new CitaEventArgs
                {
                    Cita = cita,
                    Mensaje = $"Recordatorio: Cita en {cita.FechaCita:HH:mm}",
                    Fecha = DateTime.Now
                });
            }
        }

        public async Task<Dictionary<string, int>> ObtenerEstadisticasAsync()
        {
            return await _citaRepository.ObtenerEstadisticasPorEstadoAsync();
        }

        // ========== MÉTODOS PROTEGIDOS PARA EVENTOS ==========

        protected virtual void OnCitaCreada(CitaEventArgs e)
        {
            CitaCreada?.Invoke(this, e);
        }

        protected virtual void OnCitaProximaAVencer(CitaEventArgs e)
        {
            CitaProximaAVencer?.Invoke(this, e);
        }

        protected virtual void OnCitaCancelada(CitaEventArgs e)
        {
            CitaCancelada?.Invoke(this, e);
        }
    }

    /// <summary>
    /// Clase para los argumentos del evento de Cita
    /// Demuestra: EventArgs personalizado
    /// </summary>
    public class CitaEventArgs : EventArgs
    {
        public Cita Cita { get; set; }
        public string Mensaje { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
    }

}