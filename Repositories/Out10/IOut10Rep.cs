using ERP6.ViewModels.Out;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP6.Repositories.Out10
{
    public interface IOut10Rep : IRepository<Models.Out10>
    {
        public Task<List<string>> GetOutNoByBatchPrintFilter(BatchPrintVM filter);
        public Task<List<OrderListItem>> GetListItemsAsync();

        /// <summary>
        /// 取得今日貨單號
        /// </summary>
        /// <param name="orderType"></param>
        /// <returns>起,迄</returns>
        public Task<(string, string)> GetTodayOrderNoAsync(string orderType);
    }
}
