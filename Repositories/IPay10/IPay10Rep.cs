using ERP6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories
{
    public class IPay10Rep : Repository<IPay10>, IIPay10Rep
    {
        public IPay10Rep(EEPEF01Context context) : base(context)
        {
        }
    }
}
