using ERP6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories
{
    public interface IVendorRep:IRepository<Vendor10>
    {
        Task<IEnumerable<Vendor10>> SearchAsync(Vendor10 criteria);
    }
}
