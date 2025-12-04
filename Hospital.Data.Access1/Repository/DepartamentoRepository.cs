using Hospital.DataAccess.Repository;
using Hospital.Entities;

namespace Hospital.DataAccess.Repository
{
    public class DepartamentoRepository : Repository<Departamento>
    {
        public DepartamentoRepository(HospitalDbContext context) : base(context) { }
    }
}