using ERP6.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories.Bou10
{
    public class Bou10Rep : Repository<Models.Bou10>, IBou10Rep
    {

        public Bou10Rep(EEPEF01Context context) : base(context)
        {
        }

        public async Task<List<string>> GetList(Models.Bou10 filter = null)
        {
            var query = _dbSet.AsNoTracking().AsQueryable();

            if (filter != null)
            {
                // 報價日期
                if (!string.IsNullOrEmpty(filter.QuDate))
                {
                    var quDate = filter.QuDate.Replace("-", "");
                    query = query.Where(x => x.QuDate == quDate);
                }

                // 客戶
                if (!string.IsNullOrEmpty(filter.CoNo))
                    query = query.Where(x => x.CoNo.Contains(filter.CoNo));

                // 報價單號
                if (!string.IsNullOrEmpty(filter.QuNo))
                    query = query.Where(x => x.QuNo.Contains(filter.QuNo));

                // 公司名稱
                if (!string.IsNullOrEmpty(filter.Corp))
                    query = query.Where(x => x.Corp.Contains(filter.Corp));

                // 聯絡人
                if (!string.IsNullOrEmpty(filter.Atte))
                    query = query.Where(x => x.Atte.Contains(filter.Atte));

                // 連絡電話
                if (!string.IsNullOrEmpty(filter.Tel))
                    query = query.Where(x => x.Tel.Contains(filter.Tel));

                // 傳真
                if (!string.IsNullOrEmpty(filter.Fax))
                    query = query.Where(x => x.Fax.Contains(filter.Fax));

                // 生效日期
                if (!string.IsNullOrEmpty(filter.SendDate))
                {
                    var sendDate = filter.SendDate.Replace("-", "");
                    query = query.Where(x => x.SendDate == sendDate);
                }

                // 付款方式
                if (!string.IsNullOrEmpty(filter.Payment))
                    query = query.Where(x => x.Payment.Contains(filter.Payment));

                // 送貨地址
                if (!string.IsNullOrEmpty(filter.SendAddr))
                    query = query.Where(x => x.SendAddr.Contains(filter.SendAddr));

                // 業務代號
                if (!string.IsNullOrEmpty(filter.Sales))
                    query = query.Where(x => x.Sales == filter.Sales);

                // 備註
                if (!string.IsNullOrEmpty(filter.Memo))
                    query = query.Where(x => x.Memo.Contains(filter.Memo));
            }

            return await query
                .OrderByDescending(x => x.QuNo)
                .Select(x => x.QuNo)
                .Take(100)
                .ToListAsync();
        }

        public async Task<string> GetQuNoAsync()
        {
            var strDate = DateTime.Now.ToString("yyyyMM");
            var bou10DataCount = await _dbSet.Where(x => x.QuNo.Contains(strDate)).CountAsync() + 1;
            return strDate + bou10DataCount.ToString("D4");
        }
    }
}
