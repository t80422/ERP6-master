using ERP6.Models;
using Microsoft.EntityFrameworkCore;
using NPOI.HSSF.Record.PivotTable;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories.USERS
{
    public class UsersRep : Repository<Users>, IUserRep
    {
        public UsersRep(EEPEF01Context context) : base(context)
        {
        }

        public async Task<List<string>> GetListAsync(Users filter)
        {
            try
            {
                var query = _dbSet.AsNoTracking().AsQueryable();

                // 帳號
                if (!string.IsNullOrEmpty(filter.Userid))
                    query = query.Where(x => x.Userid.Contains(filter.Userid));

                // 名稱
                if (!string.IsNullOrEmpty(filter.Username))
                    query = query.Where(x => x.Username.Contains(filter.Username));

                return await query.Select(x => x.Userid).ToListAsync();
            }
            catch (System.Exception)
            {

                throw;
            }
        }
    }
}
