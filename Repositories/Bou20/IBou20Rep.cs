using ERP6.Models.DTOs;
using ERP6.ViewModels.Bou;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP6.Repositories.Bou20
{
    public interface IBou20Rep:IRepository<Models.Bou20>
    {
        Task<List<Bou20ListDTO>> GetByBouNoAsync(string bouNo,string cusType);
        Task<List<Models.Bou20>> GetEntitiesByBouNoAsync(string bouNo);
        Task<List<BouPrintItemVM>> GetByBouNoAsync(string bouNo);
        void AddRange(List<Models.Bou20> models);
    }
}
