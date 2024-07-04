using ERP6.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories
{
    public class VendorRep : Repository<Vendor10>, IVendorRep
    {
        public VendorRep(EEPEF01Context context) : base(context)
        {
        }

        public async Task<IEnumerable<Vendor10>> SearchAsync(Vendor10 criteria)
        {
            var query = _context.Vendor10.AsQueryable();

            if (criteria != null)
            {
                //廠商編號
                if (!string.IsNullOrEmpty(criteria.VendorNo))
                    query = query.Where(x => x.VendorNo.Contains(criteria.VendorNo));

                //統一編號
                if (!string.IsNullOrEmpty(criteria.Uniform))
                    query = query.Where(x => x.Uniform.Contains(criteria.Uniform));

                //廠商簡稱
                if (!string.IsNullOrEmpty(criteria.Vename))
                    query = query.Where(x => x.Vename.Contains(criteria.Vename));

                //公司名稱
                if (!string.IsNullOrEmpty(criteria.Company))
                    query = query.Where(x => x.Company.Contains(criteria.Company));

                //發票抬頭
                if (!string.IsNullOrEmpty(criteria.Invocomp))
                    query = query.Where(x => x.Invocomp.Contains(criteria.Invocomp));

                //電話一
                if (!string.IsNullOrEmpty(criteria.Tel1))
                    query = query.Where(x => x.Tel1.Contains(criteria.Tel1));

                //負責人
                if (!string.IsNullOrEmpty(criteria.Boss))
                    query = query.Where(x => x.Boss.Contains(criteria.Boss));

                //傳真
                if (!string.IsNullOrEmpty(criteria.Fax))
                    query = query.Where(x => x.Fax.Contains(criteria.Fax));

                //電話二
                if (!string.IsNullOrEmpty(criteria.Tel2))
                    query = query.Where(x => x.Tel2.Contains(criteria.Tel2));

                //聯絡人
                if (!string.IsNullOrEmpty(criteria.Sales))
                    query = query.Where(x => x.Sales.Contains(criteria.Sales));

                //行動電話
                if (!string.IsNullOrEmpty(criteria.Mobile))
                    query = query.Where(x => x.Mobile.Contains(criteria.Mobile));

                //LineId
                if (!string.IsNullOrEmpty(criteria.LineId))
                    query = query.Where(x => x.LineId.Contains(criteria.LineId));

                //Email
                if (!string.IsNullOrEmpty(criteria.Email))
                    query = query.Where(x => x.Email.Contains(criteria.Email));
            }

            return await query.ToListAsync();
        }
    }
}