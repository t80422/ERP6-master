using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP6.Repositories.Stock10
{
    public interface IStock10Rep : IRepository<Models.Stock10>
    {
        Task<List<string>> GetAllProductTypeAsync();
        Task<List<Models.Stock10>> GetProductsByTypesAsync(List<string> productTypes);
    }
}
