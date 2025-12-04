using Hospital.DataAccess.Repository;
using Hospital.Entities;
using Hospital.Entities.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hospital.Business.Services
{
    public class DepartamentoService
    {
        private readonly DepartamentoRepository _repository;

        public DepartamentoService(DepartamentoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Departamento>> ObtenerTodosAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<ValidationResult> RegistrarAsync(Departamento departamento)
        {
            var resultado = new ValidationResult { EsValido = true };

            await _repository.AddAsync(departamento);
            await _repository.SaveChangesAsync();

            return resultado;
        }

        public async Task<ValidationResult> ActualizarAsync(Departamento departamento)
        {
            var resultado = new ValidationResult { EsValido = true };

            _repository.Update(departamento);
            await _repository.SaveChangesAsync();

            return resultado;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var departamento = await _repository.GetByIdAsync(id);
            if (departamento != null)
            {
                departamento.Activo = false;
                _repository.Update(departamento);
                await _repository.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}