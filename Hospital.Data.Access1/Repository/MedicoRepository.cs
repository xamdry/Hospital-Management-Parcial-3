using Hospital.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Hospital.DataAccess.Repository
{
    public class MedicoRepository
    {
        private readonly HospitalDbContext _context;

        public MedicoRepository(HospitalDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Agregar un nuevo médico
        /// </summary>
        public async Task AddAsync(Medico medico)
        {
            await _context.Medicos.AddAsync(medico);
        }

        /// <summary>
        /// Guardar cambios
        /// </summary>
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Obtener médico por ID (sin tracking)
        /// </summary>
        public async Task<Medico> GetByIdAsync(int id)
        {
            return await _context.Medicos
                .AsNoTracking()
                .Include(m => m.Departamento)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        /// <summary>
        /// Obtener médico por ID CON TRACKING (para actualizar)
        /// </summary>
        public async Task<Medico> GetByIdWithTrackingAsync(int id)
        {
            return await _context.Medicos
                .Include(m => m.Departamento)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        /// <summary>
        /// Obtener todos los médicos activos
        /// </summary>
        public async Task<IEnumerable<Medico>> GetAllAsync()
        {
            return await _context.Medicos
                .AsNoTracking()
                .Include(m => m.Departamento)
                .Where(m => m.Activo)
                .OrderBy(m => m.Apellido)
                .ThenBy(m => m.Nombre)
                .ToListAsync();
        }

        /// <summary>
        /// Buscar médicos con expresión lambda (SIN TRACKING)
        /// </summary>
        public async Task<IEnumerable<Medico>> FindAsync(Expression<Func<Medico, bool>> predicate)
        {
            return await _context.Medicos
                .AsNoTracking()
                .Include(m => m.Departamento)
                .Where(predicate)
                .ToListAsync();
        }

        /// <summary>
        /// Actualizar un médico
        /// </summary>
        public void Update(Medico medico)
        {
            var entry = _context.Entry(medico);

            if (entry.State == EntityState.Detached)
            {
                _context.Medicos.Attach(medico);
            }

            entry.State = EntityState.Modified;
        }

        /// <summary>
        /// Verificar si existe una matrícula
        /// </summary>
        public async Task<bool> ExisteMatriculaAsync(string matricula, int? exceptoId = null)
        {
            var query = _context.Medicos.AsNoTracking();

            if (exceptoId.HasValue)
            {
                return await query.AnyAsync(m => m.Matricula == matricula && m.Id != exceptoId.Value);
            }

            return await query.AnyAsync(m => m.Matricula == matricula);
        }

        /// <summary>
        /// Obtener médicos por departamento
        /// </summary>
        public async Task<IEnumerable<Medico>> ObtenerPorDepartamentoAsync(int departamentoId)
        {
            return await _context.Medicos
                .AsNoTracking()
                .Include(m => m.Departamento)
                .Where(m => m.DepartamentoId == departamentoId && m.Activo)
                .OrderBy(m => m.Apellido)
                .ToListAsync();
        }

        /// <summary>
        /// Obtener médicos disponibles para una fecha
        /// </summary>
        public async Task<IEnumerable<Medico>> ObtenerDisponiblesParaFechaAsync(DateTime fecha)
        {
            // Médicos que NO tienen cita en esa fecha
            var medicosOcupados = await _context.Citas
                .AsNoTracking()
                .Where(c => c.FechaCita.Date == fecha.Date)
                .Select(c => c.MedicoId)
                .Distinct()
                .ToListAsync();

            return await _context.Medicos
                .AsNoTracking()
                .Include(m => m.Departamento)
                .Where(m => m.Activo && !medicosOcupados.Contains(m.Id))
                .ToListAsync();
        }

        /// <summary>
        /// Obtener médico con sus citas
        /// </summary>
        public async Task<Medico> ObtenerConCitasAsync(int id)
        {
            return await _context.Medicos
                .AsNoTracking()
                .Include(m => m.Departamento)
                .Include(m => m.Citas)
                    .ThenInclude(c => c.Paciente)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        /// <summary>
        /// Buscar médicos por nombre, apellido o especialidad
        /// </summary>
        public async Task<IEnumerable<Medico>> BuscarPorNombreOEspecialidadAsync(string termino)
        {
            termino = termino.ToLower();

            return await _context.Medicos
                .AsNoTracking()
                .Include(m => m.Departamento)
                .Where(m => m.Activo &&
                       (m.Nombre.ToLower().Contains(termino) ||
                        (m.Apellido != null && m.Apellido.ToLower().Contains(termino)) ||
                        (m.Especialidad != null && m.Especialidad.ToLower().Contains(termino)) ||
                        m.Matricula.Contains(termino)))
                .OrderBy(m => m.Apellido)
                .ToListAsync();
        }
    }
}












