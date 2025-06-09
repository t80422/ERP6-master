using ERP6.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP6.Repositories.Customer
{
    public interface ICustomerRep : IRepository<Cstm10>
    {
        Task<IEnumerable<Cstm10>> SearchAsync(Cstm10 criteria);
    }
}
