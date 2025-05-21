using ERP6.ViewModels.Out;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP6.Services.Out
{
    public interface IOutService
    {
        Task<SelectList> GetSalesListAsync();
        Task<ShippingReportVM> GetShippingReportDataAsync(string orderNo);

        /// <summary>
        /// 取得批次列印資料
        /// </summary>
        /// <param name="filter">條件</param>
        /// <returns></returns>
        Task<List<ShippingReportVM>> GetBatchShippingReportDataAsync(BatchPrintVM filter);
        Task<IndexVM> GetListAsync();
    }
}
