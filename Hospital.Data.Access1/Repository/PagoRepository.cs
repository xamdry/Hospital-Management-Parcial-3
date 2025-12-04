using Hospital.DataAccess.Repository;
using Hospital.Entities;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Hospital.Entities;

namespace Hospital.DataAccess.Repository
{
    public class PagoRepository : Repository<Pago>
    {
        public PagoRepository(HospitalDbContext context) : base(context)
        {
        }

        public async Task<decimal> ObtenerTotalPorPeriodoAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            return await _dbSet
                .Where(p => p.FechaPago >= fechaInicio && p.FechaPago <= fechaFin)
                .SumAsync(p => p.Monto);
        }

        public async Task<Dictionary<string, decimal>> ObtenerTotalPorMetodoPagoAsync(DateTime? fecha = null)
        {
            var query = _dbSet.AsQueryable();

            if (fecha.HasValue)
                query = query.Where(p => p.FechaPago.Date == fecha.Value.Date);

            return await query
                .GroupBy(p => p.MetodoPago)
                .Select(g => new { Metodo = g.Key, Total = g.Sum(p => p.Monto) })
                .ToDictionaryAsync(x => x.Metodo, x => x.Total);
        }
    }
}