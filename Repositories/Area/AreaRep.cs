using ERP6.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories
{
    public class AreaRep : Repository<STO_AREA>, IAreaRep
    {
        public AreaRep(EEPEF01Context context) : base(context)
        {
        }

        public async Task<STO_AREA> GetByNameAsync(string areaName)
        {
            try
            {
                return await _dbSet.Where(x => x.AREA_NAME == areaName).FirstOrDefaultAsync();
            }
            catch
            {
                throw;
            }
        }
    }
}
