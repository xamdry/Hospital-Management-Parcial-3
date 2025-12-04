using Hospital.DataAccess.Repository;
using Hospital.Entities;
using Hospital.Entities.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hospital.Business.Services
{
    public class EnfermeraService
    {
        private readonly EnfermeraRepository _repository;

        public EnfermeraService(EnfermeraRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Enfermera>> ObtenerTodosAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<ValidationResult> RegistrarAsync(Enfermera enfermera)
        {
            var resultado = new ValidationResult { EsValido = true };

            await _repository.AddAsync(enfermera);
            await _repository.SaveChangesAsync();

            return resultado;
        }

        public async Task<ValidationResult> ActualizarAsync(Enfermera enfermera)
        {
            var resultado = new ValidationResult { EsValido = true };

            _repository.Update(enfermera);
            await _repository.SaveChangesAsync();

            return resultado;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var enfermera = await _repository.GetByIdAsync(id);
            if (enfermera != null)
            {
                enfermera.Activo = false;
                _repository.Update(enfermera);
                await _repository.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}