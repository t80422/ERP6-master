using ERP6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories
{
    public class In10Rep : Repository<In10>, IIn10Rep
    {
        public In10Rep(EEPEF01Context context) : base(context)
        {

        }
    }
}
