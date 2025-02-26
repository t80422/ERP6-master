using ERP6.Models.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP6.Repositories.Out20
{
    public interface IOut20Rep : IRepository<Models.Out20>
    {
        Task<IEnumerable<OrderDetail_Product>> GetByOrderIdAsync(string orderId);
    }
}
