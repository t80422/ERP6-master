using ERP6.Models;
using ERP6.Models.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP6.Repositories
{
    public interface IIn10Rep : IRepository<In10>
    {
        Task<List<string>> GetListAsync();
        Task<(In10 MainData, IEnumerable<InDetailInfo> Details)> GetDetailsAsync(string inNo);
    }
}
