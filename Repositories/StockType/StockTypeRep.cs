using ERP6.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories.StockType
{
    public class StockTypeRep : IStockTypeRep
    {
        private readonly EEPEF01Context _context;
        public StockTypeRep(EEPEF01Context context)
        {
            _context = context;
        }

        public Task<List<string>> GetNamesByIsOpen()
        {
            return _context.STOCK_TYPE
                .Where(x => x.TYPE_ISOPEN)
                .OrderBy(x => x.TYPE_ORDER)
                .Select(x => x.TYPE_NAME)
                .ToListAsync();
        }
    }
}
