using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP6.Repositories.In20
{
    public interface IIn20Rep : IRepository<Models.In20>
    {
        Task<List<Models.In20>> GetByInNoAsync(string inNo);
        Task<Models.In20> GetVendorLastProductInfo(string productId, string vendorId);
    }
}
