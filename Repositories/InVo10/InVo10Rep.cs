using ERP6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories
{
    public class InVo10Rep : Repository<Invo10>, IInVo10Rep
    {
        public InVo10Rep(EEPEF01Context context) : base(context)
        {
        }
    }
}
