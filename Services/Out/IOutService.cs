using ERP6.ViewModels.Out;
using iText.Layout.Element;
using Microsoft.AspNetCore.Mvc.Rendering;
using NPOI.HSSF.Record.PivotTable;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP6.Services.Out
{
    public interface IOutService
    {
        Task<SelectList> GetSalesListAsync();
        Task<ShippingReportVM> GetShippingReportDataAsync(string orderNo);
        Task<List<ShippingReportVM>> GetBatchShippingReportDataAsync(BatchPrintVM filter);
        Task<IndexVM> GetListAsync();
    }
}
