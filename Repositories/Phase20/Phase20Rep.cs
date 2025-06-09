using ERP6.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories.Phase20
{
    public class Phase20Rep : Repository<Models.Phase20>, IPhase20Rep
    {
        public Phase20Rep(EEPEF01Context context) : base(context) { }

        public async Task<SelectList> GetCheckoutDateDropListAsync()
        {
            try
            {
                return await _dbSet.AsNoTracking().Where(x => x.Whereuse == "結帳日期")
                    .Select(x => new SelectListItem
                    {
                        Value = x.Phase,
                        Text = x.Phase
                    }).ToListAsync().ContinueWith(t => new SelectList(t.Result, "Value", "Text"));
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<SelectList> GetMemoListAsync()
        {
            try
            {
                var datas = await _dbSet.AsNoTracking().Where(x => x.Whereuse == "明細備註").Select(x => x.Phase).ToListAsync();
                return new SelectList(datas);
            }
            catch
            {
                throw;
            }
        }

        public async Task<SelectList> GetPayTypeSelectListAsync()
        {
            try
            {
                return await _dbSet.AsNoTracking().Where(x => x.Whereuse == "付款方式")
                    .Select(x => new SelectListItem()
                    {
                        Value = x.Phase,
                        Text = x.Phase
                    }).ToListAsync().ContinueWith(t => new SelectList(t.Result, "Value", "Text"));
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
