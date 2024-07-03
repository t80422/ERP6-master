using ERP6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories
{
    public class AreaRep:Repository<STO_AREA>,IAreaRep
    {
        public AreaRep(EEPEF01Context context) : base(context)
        {
        }
    }
}
