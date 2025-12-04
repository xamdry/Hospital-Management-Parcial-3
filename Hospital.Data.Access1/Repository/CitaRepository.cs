using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Hospital.Entities;

namespace Hospital.DataAccess.Repository
{
    public class CitaRepository : Repository<Cita>
    {
        public CitaRepository(HospitalDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Cita>> ObtenerCitasDelDiaAsync()
        {
            var hoy = DateTime.Today;

            return await _dbSet
                .Include(c => c.Paciente)
                .Include(c => c.Medico)
                    .ThenInclude(m => m.Departamento)
                .Where(c => c.FechaCita.Date == hoy)
                .OrderBy(c => c.FechaCita)
                .ToListAsync();
        }

        public async Task<IEnumerable<Cita>> BuscarCitasAsync(
            int? pacienteId = null,
            int? medicoId = null,
            DateTime? fechaDesde = null,
            DateTime? fechaHasta = null,
            EstadoCita? estado = null)
        {
            var query = _dbSet
                .Include(c => c.Paciente)
                .Include(c => c.Medico)
                .AsQueryable();

            if (pacienteId.HasValue)
                query = query.Where(c => c.PacienteId == pacienteId.Value);

            if (medicoId.HasValue)
                query = query.Where(c => c.MedicoId == medicoId.Value);

            if (fechaDesde.HasValue)
                query = query.Where(c => c.FechaCita >= fechaDesde.Value);

            if (fechaHasta.HasValue)
                query = query.Where(c => c.FechaCita <= fechaHasta.Value);

            if (estado.HasValue)
                query = query.Where(c => c.Estado == estado.Value);

            return await query
                .OrderByDescending(c => c.FechaCita)
                .ToListAsync();
        }

        public async Task<Dictionary<string, int>> ObtenerEstadisticasPorEstadoAsync()
        {
            return await _dbSet
                .GroupBy(c => c.Estado)
                .Select(g => new { Estado = g.Key.ToString(), Cantidad = g.Count() })
                .ToDictionaryAsync(x => x.Estado, x => x.Cantidad);
        }

        public async Task<IEnumerable<Cita>> ObtenerCitasProximasAVencerAsync(int horas = 2)
        {
            var ahora = DateTime.Now;
            var limite = ahora.AddHours(horas);

            return await _dbSet
                .Include(c => c.Paciente)
                .Include(c => c.Medico)
                .Where(c => c.Estado == EstadoCita.Pendiente &&
                           c.FechaCita >= ahora &&
                           c.FechaCita <= limite)
                .OrderBy(c => c.FechaCita)
                .ToListAsync();
        }
    }
}
