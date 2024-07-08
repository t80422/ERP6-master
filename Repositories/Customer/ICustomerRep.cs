using ERP6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories
{
    public interface ICustomerRep:IRepository<Cstm10>
    {
        Task<IEnumerable<Cstm10>> SearchAsync(Cstm10 criteria);
    }
}
