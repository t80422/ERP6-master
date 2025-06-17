using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP6.Repositories.StockType
{
    public interface IStockTypeRep
    {
        /// <summary>
        /// 取得開放的類型名稱
        /// </summary>
        /// <returns></returns>
        Task<List<string>> GetNamesByIsOpen();
    }
}
