using Hospital.DataAccess.Repository;
using Hospital.Entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Hospital.Business.Services
{
    public class ReporteService
    {
        private readonly CitaRepository _citaRepository;
        private readonly PagoRepository _pagoRepository;

        public ReporteService(CitaRepository citaRepository, PagoRepository pagoRepository)
        {
            _citaRepository = citaRepository;
            _pagoRepository = pagoRepository;
        }

        // ========================================
        // EXPORTAR CITAS A CSV
        // Demuestra: Manejo de archivos
        // ========================================
        public async Task<bool> ExportarCitasACsvAsync(DateTime fechaInicio, DateTime fechaFin, string rutaArchivo)
        {
            try
            {
                var citas = await _citaRepository.BuscarCitasAsync(
                    fechaDesde: fechaInicio,
                    fechaHasta: fechaFin);

                var lineas = new List<string>
                {
                    "ID,Fecha,Paciente,Medico,Estado,Motivo"
                };

                foreach (var cita in citas)
                {
                    var linea = $"{cita.Id}," +
                               $"{cita.FechaCita:yyyy-MM-dd HH:mm}," +
                               $"\"{cita.Paciente?.NombreCompleto ?? "N/A"}\"," +
                               $"\"{cita.Medico?.NombreCompleto ?? "N/A"}\"," +
                               $"{cita.Estado}," +
                               $"\"{cita.Motivo?.Replace("\"", "\"\"") ?? ""}\"";

                    lineas.Add(linea);
                }

                await File.WriteAllLinesAsync(rutaArchivo, lineas);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ========================================
        // REPORTE FINANCIERO
        // ========================================
        public async Task<ReporteFinanciero> GenerarReporteFinancieroAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            var totalIngresos = await _pagoRepository.ObtenerTotalPorPeriodoAsync(fechaInicio, fechaFin);
            var porMetodo = await _pagoRepository.ObtenerTotalPorMetodoPagoAsync();

            return new ReporteFinanciero
            {
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                TotalIngresos = totalIngresos,
                IngresoPorMetodo = porMetodo
            };
        }
    }

    // ========================================
    // CLASE PARA REPORTE FINANCIERO
    // ========================================
    public class ReporteFinanciero
    {
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public decimal TotalIngresos { get; set; }
        public Dictionary<string, decimal> IngresoPorMetodo { get; set; }
    }
}