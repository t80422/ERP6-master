using ERP6.Models;
using ERP6.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories.Out20
{
    public class Out20Rep : Repository<Models.Out20>, IOut20Rep
    {
        public Out20Rep(EEPEF01Context context) : base(context)
        {
        }

        public async Task<IEnumerable<OrderDetail_Product>> GetByOrderIdAsync(string orderId)
        {
            try
            {
                return await _dbSet.Where(x => x.OutNo == orderId).
                    Join(_context.Stock10, x => x.PartNo, y => y.PartNo, (x, y) => new OrderDetail_Product()
                    {
                        BarCode = y.Barcode,
                        ProductName = y.Spec,
                        Quantity = x.Qty ?? 0,
                        Unit = y.Unit,
                        UnitPrice=x.Price ?? 0,
                        Discount = x.Discount ?? 0,
                        Amount = x.Amount ?? 0,
                        ReferencePrice = x.PPrice,
                        Tax = y.TaxType,
                        Memo = x.Memo,
                        Broken = x.BROKEN ?? 0,
                        Expired = x.EXPIRED ?? 0,
                        Perfect = x.PERFECT ?? 0,
                        Other = x.OTHER ?? 0
                    }).ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
