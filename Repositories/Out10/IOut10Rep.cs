using ERP6.ViewModels.Out;
using iText.Layout.Element;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP6.Repositories.Out10
{
    public interface IOut10Rep : IRepository<Models.Out10>
    {
        public Task<List<string>> GetOutNoByBatchPrintFilter(BatchPrintVM filter);
    }
}
