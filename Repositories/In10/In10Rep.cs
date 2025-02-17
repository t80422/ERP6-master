using ERP6.Models;
using ERP6.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories
{
    public class In10Rep : Repository<In10>, IIn10Rep
    {
        public In10Rep(EEPEF01Context context) : base(context)
        {
        }

        public async Task<(In10 MainData, IEnumerable<InDetailInfo> Details)> GetDetailsAsync(string inNo)
        {
            try
            {
                var mainData = await GetByIdAsync(inNo);

                if (mainData == null)
                    return (null, null);

                var details = await _context.In20.Where(x => x.InNo == inNo)
                    .Join(_context.Stock10, in20 => in20.PartNo, stock => stock.PartNo, (in20, stock) => new InDetailInfo()
                    {
                        Serno = in20.Serno,
                        PurNo = in20.PurNo ?? "",
                        PartNo = in20.PartNo,
                        Spec = stock.Spec,
                        Qty = in20.Qty ?? 0,
                        Unit = in20.Unit,
                        TaxType = stock.TaxType,
                        Price = in20.Price ?? 0,
                        Discount = in20.Discount ?? 0,
                        Amount = in20.Amount ?? 0,
                        Memo = in20.Memo
                    }).ToListAsync();

                return (mainData, details);
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<string>> GetListAsync()
        {
            try
            {
                return await _dbSet.OrderByDescending(x => x.InNo)
                                   .Select(x => x.InNo)
                                   .ToListAsync();
            }
            catch
            {
                throw;
            }
        }
    }
}
