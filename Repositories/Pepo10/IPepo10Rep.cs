using ERP6.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP6.Repositories
{
    public interface IPepo10Rep : IRepository<Pepo10>
    {
        Task<IEnumerable<Pepo10>> GetAllSalesAsync();
        Task<IEnumerable<Pepo10>> GetAllDriversAsync();
    }
}
