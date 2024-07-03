using ERP6.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories
{
    public class PePo10Rep:Repository<Pepo10>,IPepo10Rep
    {
        public PePo10Rep(EEPEF01Context context) : base(context)
        {

        }

        public async Task<IEnumerable<Pepo10>> GetAllDriversAsync()
        {
            return await _dbSet.Where(x => x.Posi == "司機").ToListAsync();
        }

        public async Task<IEnumerable<Pepo10>> GetAllSalesAsync()
        {
            return await _dbSet.Where(x => x.Dep == "業務部").ToListAsync();
        }
    }
}
