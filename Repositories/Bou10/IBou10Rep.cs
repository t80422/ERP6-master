using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP6.Repositories.Bou10
{
    public interface IBou10Rep : IRepository<Models.Bou10>
    {
        Task<List<string>> GetList(Models.Bou10 filter);
        Task<string> GetQuNoAsync();
    }
}
