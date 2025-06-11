using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERP6.Models;
using Microsoft.EntityFrameworkCore;

namespace ERP6.Repositories.Stock10
{
    public class Stock10Rep : Repository<Models.Stock10>, IStock10Rep
    {
        public Stock10Rep(EEPEF01Context context) : base(context){}

        public async Task<List<string>> GetAllProductTypeAsync()
        {
            return await _dbSet.Select(x => x.Type).Distinct().ToListAsync();
        }

        public async Task<List<Models.Stock10>> GetProductsByTypesAsync(List<string> productTypes)
        {
            return await _dbSet.Where(x => productTypes.Contains(x.Type)).ToListAsync();
        }
    }
}
