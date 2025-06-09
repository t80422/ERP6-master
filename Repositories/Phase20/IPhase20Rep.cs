using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace ERP6.Repositories.Phase20
{
    public interface IPhase20Rep : IRepository<Models.Phase20>
    {
        Task<SelectList> GetMemoListAsync();

        /// <summary>
        /// 取得結帳日期下拉選單資料
        /// </summary>
        /// <returns></returns>
        Task<SelectList> GetCheckoutDateDropListAsync();

        /// <summary>
        /// 取得付款方式下拉選單
        /// </summary>
        /// <returns></returns>
        Task<SelectList> GetPayTypeSelectListAsync();
    }
}
