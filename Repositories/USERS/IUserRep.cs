using ERP6.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP6.Repositories.USERS
{
    public interface IUserRep : IRepository<Users>
    {
        Task<List<string>> GetListAsync(Users filter);
    }
}
