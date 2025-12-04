using Hospital.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Hospital.DataAccess.Repository
{
    public class PacienteRepository
    {
        private readonly HospitalDbContext _context;

        public PacienteRepository(HospitalDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Agregar un nuevo paciente
        /// </summary>
        public async Task AddAsync(Paciente paciente)
        {
            await _context.Pacientes.AddAsync(paciente);
        }

        /// <summary>
        /// Guardar cambios en la base de datos
        /// </summary>
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Obtener paciente por ID (sin tracking para consultas)
        /// </summary>
        public async Task<Paciente> GetByIdAsync(int id)
        {
            return await _context.Pacientes
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        /// <summary>
        /// Obtener paciente por ID CON TRACKING (para actualizar)
        /// </summary>
        public async Task<Paciente> GetByIdWithTrackingAsync(int id)
        {
            return await _context.Pacientes
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        /// <summary>
        /// Obtener todos los pacientes activos
        /// </summary>
        public async Task<IEnumerable<Paciente>> GetAllAsync()
        {
            return await _context.Pacientes
                .AsNoTracking()
                .Where(p => p.Activo)
                .OrderBy(p => p.Nombre)
                .ToListAsync();
        }

        /// <summary>
        /// Buscar pacientes con expresión lambda (SIN TRACKING - CLAVE PARA EVITAR ERROR)
        /// </summary>
        public async Task<IEnumerable<Paciente>> FindAsync(Expression<Func<Paciente, bool>> predicate)
        {
            return await _context.Pacientes
                .AsNoTracking() // ✅ CRÍTICO: Esto evita el error de threading
                .Where(predicate)
                .ToListAsync();
        }

        /// <summary>
        /// Actualizar un paciente existente
        /// </summary>
        public void Update(Paciente paciente)
        {
            var entry = _context.Entry(paciente);

            // Si la entidad no está siendo rastreada, adjuntarla
            if (entry.State == EntityState.Detached)
            {
                _context.Pacientes.Attach(paciente);
            }

            entry.State = EntityState.Modified;
        }

        /// <summary>
        /// Obtener paciente con sus citas y pagos relacionados
        /// </summary>
        public async Task<Paciente> ObtenerConCitasAsync(int id)
        {
            return await _context.Pacientes
                .AsNoTracking()
                .Include(p => p.Citas)
                    .ThenInclude(c => c.Medico)
                .Include(p => p.Pagos)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        /// <summary>
        /// Buscar pacientes por nombre o documento
        /// </summary>
        public async Task<IEnumerable<Paciente>> BuscarPorNombreODocumentoAsync(string termino)
        {
            termino = termino.ToLower();

            return await _context.Pacientes
                .AsNoTracking()
                .Where(p => p.Activo &&
                       (p.Nombre.ToLower().Contains(termino) ||
                        p.Documento.Contains(termino) ||
                        (p.Apellido != null && p.Apellido.ToLower().Contains(termino))))
                .OrderBy(p => p.Nombre)
                .ToListAsync();
        }

        /// <summary>
        /// Verificar si existe un documento (más eficiente que FindAsync)
        /// </summary>
        public async Task<bool> ExisteDocumentoAsync(string documento, int? exceptoId = null)
        {
            var query = _context.Pacientes.AsNoTracking();

            if (exceptoId.HasValue)
            {
                return await query.AnyAsync(p => p.Documento == documento && p.Id != exceptoId.Value);
            }

            return await query.AnyAsync(p => p.Documento == documento);
        }
    }
}









