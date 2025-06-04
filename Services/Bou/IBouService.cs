using ERP6.Models;
using ERP6.ViewModels.Bou;
using System.Threading.Tasks;

namespace ERP6.Services.Bou
{
    public interface IBouService
    {
        Task<IndexViewModel> GetList(Bou10 filter);
    }
}
