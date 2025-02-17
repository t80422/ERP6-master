using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace ERP6.Repositories.Phase20
{
    public interface IPhase20Rep : IRepository<Models.Phase20>
    {
        Task<SelectList> GetMemoListAsync();
    }
}
