using System.Threading.Tasks;

namespace ERP6.Repositories.Bou10
{
    public interface IBou10Rep
    {
        Task<Models.Bou10> GetList(Models.Bou10 filter);
    }
}
