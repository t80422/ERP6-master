using ERP6.Models;
using Microsoft.EntityFrameworkCore;
using NPOI.OpenXmlFormats;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories.In20
{
    public class In20Rep : Repository<Models.In20>, IIn20Rep
    {
        public In20Rep(EEPEF01Context context) : base(context) { }

        public async Task<List<Models.In20>> GetByInNoAsync(string inNo)
        {
            try
            {
                return await _dbSet.Where(x => x.InNo == inNo).ToListAsync();
            }
            catch
            {
                throw;
            }
        }

        public async Task<Models.In20> GetVendorLastProductInfo(string productId, string vendorId)
        {
            try
            {
                return await (
                    (from in20 in _dbSet
                     join in10 in _context.In10 on in20.InNo equals in10.InNo
                     where in20.PartNo == productId && in10.VendorNo == vendorId
                     orderby in10.InNo descending
                     select new Models.In20
                     {
                         Price = in20.Price,
                         Discount = in20.Discount,
                         Memo = in20.Memo,
                     }).FirstOrDefaultAsync()
                );
            }
            catch
            {
                throw;
            }
        }
    }
}
