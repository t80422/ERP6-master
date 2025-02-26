using ERP6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories
{
    public interface IAreaRep : IRepository<STO_AREA>
    {
        Task<STO_AREA> GetByNameAsync(string areaName);
    }
}
