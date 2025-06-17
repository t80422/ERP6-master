using ERP6.Models;
using ERP6.Models.DTOs;
using ERP6.ViewModels.Bou;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories.Bou20
{
    public class Bou20Rep : Repository<Models.Bou20>, IBou20Rep
    {
        public Bou20Rep(EEPEF01Context context) : base(context)
        {
        }

        public Task<List<Bou20ListDTO>> GetByBouNoAsync(string bouNo, string cusType)
        {
            return _context.Bou20
                .Where(x => x.QuNo == bouNo)
                .Join(_context.Stock10, b20 => b20.PartNo, s10 => s10.PartNo, (b20, s10) => new { b20, s10 })
                .OrderBy(x => x.b20.Serno)
                .Select(x => new Bou20ListDTO()
                {
                    Serno = x.b20.Serno,
                    PartNo = x.b20.PartNo,
                    Spec = x.b20.Spec,
                    Qty = x.b20.Qty ?? 0,
                    Unit = x.b20.Unit,
                    TaxType = x.s10.TaxType,
                    Price = x.b20.Price ?? 0,
                    Discount = x.b20.Discount ?? 0,
                    Amount = x.b20.Amount ?? 0,
                    SPrice = x.b20.SPrice ?? 0,
                    Profit = x.b20.Profit ?? 0,
                    Memo = x.b20.Memo ?? "",
                    PPrice = cusType == "批發價" ? (decimal)x.s10.Price1 :
                             cusType == "門市價" ? (decimal)x.s10.Price2 :
                             cusType == "公教價" ? (decimal)x.s10.Price3 :
                             0.0m // 預設價格，如果沒有匹配的客戶類型
                }).ToListAsync();
        }

        public async Task<List<Models.Bou20>> GetEntitiesByBouNoAsync(string bouNo)
        {
            return await _context.Bou20
                .Where(x => x.QuNo == bouNo).ToListAsync();
        }

        public void AddRange(List<Models.Bou20> models)
        {
            _context.Bou20.AddRange(models);
        }

        public async Task<List<BouPrintItemVM>> GetByBouNoAsync(string bouNo)
        {
            return await _context.Bou20
                .Join(_context.Stock10, b20 => b20.PartNo, s10 => s10.PartNo, (b20, s10) => new { b20, s10 })
                .Where(x => x.b20.QuNo == bouNo)
                .Select(x => new BouPrintItemVM()
                {
                    No = x.b20.Serno,
                    BarCode = x.s10.Barcode,
                    ProductName = x.b20.Spec,
                    Quantity = x.b20.Qty ?? 0,
                    Unit = x.b20.Unit,
                    UnitPrice = x.b20.Price ?? 0,
                    ReferencePrice = x.b20.SPrice ?? 0,
                    GrossProfitPercentage = x.b20.Profit ?? 0,
                    TaxType = x.s10.TaxType,
                    Remark = x.b20.Memo
                }).ToListAsync();
        }
    }
}
