using ERP6.ViewModels.Bou;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP6.Repositories.Bou10
{
    public interface IBou10Rep : IRepository<Models.Bou10>
    {
        Task<List<ListItem>> GetList(Models.Bou10 filter);
        Task<string> GetQuNoAsync();
    }
}
