using Hospital.Entities;

namespace Hospital.DataAccess.Repository
{
    public class EnfermeraRepository : Repository<Enfermera>
    {
        public EnfermeraRepository(HospitalDbContext context) : base(context) { }
    }
}