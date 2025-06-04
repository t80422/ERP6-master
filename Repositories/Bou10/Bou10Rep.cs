using ERP6.Models;
using System.Threading.Tasks;

namespace ERP6.Repositories.Bou10
{
    public class Bou10Rep : IBou10Rep
    {
        private readonly EEPEF01Context _context;

        public Bou10Rep(EEPEF01Context context)
        {
            _context = context;
        }

        public Task<Models.Bou10> GetList(Models.Bou10 filter)
        {
            throw new System.NotImplementedException();
        }
    }
}
