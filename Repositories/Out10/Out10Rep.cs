using ERP6.Models;
using ERP6.ViewModels.Out;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories.Out10
{
    public class Out10Rep : Repository<Models.Out10>, IOut10Rep
    {
        public Out10Rep(EEPEF01Context context) : base(context)
        {
        }

        public async Task<List<OrderListItem>> GetListItemsAsync()
        {
            return await _dbSet.Join(_context.Cstm10, o => o.CoNo, c => c.CoNo, (o, c) => new { Out10 = o, Cstm10 = c })
                .OrderByDescending(x => x.Out10.OutDate)
                .Take(1000)
                .Select(x => new OrderListItem()
                {
                    OrderNo = x.Out10.OutNo,
                    CusName = x.Cstm10.Coname
                }).ToListAsync();
        }

        public async Task<List<string>> GetOutNoByBatchPrintFilter(BatchPrintVM filter)
        {
            try
            {
                var query = _dbSet.AsNoTracking();
                
                //過濾日期
                if (!string.IsNullOrEmpty(filter.StartDate))
                {
                    var startDate = filter.StartDate.Replace("-", "");
                    query = query.Where(x => string.Compare(x.OutDate, startDate) >= 0);
                }
                    

                if (!string.IsNullOrEmpty(filter.EndDate))
                {
                    var endDate = filter.EndDate.Replace("-", "");
                    query = query.Where(x => string.Compare(x.OutDate, endDate) <= 0);
                }
                    

                //客戶範圍查詢
                if (!string.IsNullOrEmpty(filter.StartCusId))
                    query = query.Where(x => string.Compare(x.CoNo, filter.StartCusId) >= 0);

                if (!string.IsNullOrEmpty(filter.EndCusId))
                    query = query.Where(x => string.Compare(x.CoNo, filter.EndCusId) <= 0);

                //如果沒有指定客戶範圍，則套用其他過濾條件
                if (string.IsNullOrEmpty(filter.StartCusId) && string.IsNullOrEmpty(filter.EndCusId))
                {
                    //過濾訂單編號
                    if (!string.IsNullOrEmpty(filter.StartOrderNo))
                        query = query.Where(x => string.Compare(x.OutNo, filter.StartOrderNo) >= 0);

                    if (!string.IsNullOrEmpty(filter.EndOrderNo))
                        query = query.Where(x => string.Compare(x.OutNo, filter.EndOrderNo) <= 0);

                    //過濾稅務
                    if (!filter.IsTaxIncluded)
                        query = query.Join(_context.Cstm10, o => o.CoNo, c => c.CoNo, (o, c) => new { Out10 = o, Cstm10 = c })
                                     .Where(x => x.Cstm10.TaxType != "1" && x.Cstm10.TaxType != "2")
                                     .Select(x => x.Out10);

                    if (!filter.IsTaxExcluded)
                        query = query.Join(_context.Cstm10, o => o.CoNo, c => c.CoNo, (o, c) => new { Out10 = o, Cstm10 = c })
                                     .Where(x => x.Cstm10.TaxType != "0")
                                     .Select(x => x.Out10);

                    //過濾區域
                    if (filter.Areas != null)
                    {
                        var selectedAreaIds = filter.Areas.Where(x => x.IsChecked).Select(x => x.Id);

                        query = query.Join(_context.Cstm10, o => o.CoNo, c => c.CoNo, (o, c) => new { o, c })
                                     .Where(x => selectedAreaIds.Contains(x.c.AreaNo))
                                     .Select(x => x.o);
                    }
                }

                //判斷表單種類
                query = query.Where(x => x.OutType == filter.FormType);

                //排序
                query = query.OrderBy(x => x.OutDate).ThenBy(x => x.PeNo);

                return await query.Select(x => x.OutNo).ToListAsync();
            }
            catch
            {
                throw;
            }
        }

        public async Task<(string, string)> GetTodayOrderNoAsync(string orderType)
        {
            try
            {
                var today = DateTime.Now.ToString("yyyyMMdd");
                var orders = await _dbSet.Where(x => x.OutDate.Contains(today) && x.OutType == orderType)
                    .OrderBy(x => x.OutNo)
                    .Select(x => x.OutNo)
                    .ToListAsync();

                return (orders.FirstOrDefault(), orders.LastOrDefault());
            }
            catch
            {
                throw;
            }
        }
    }
}
