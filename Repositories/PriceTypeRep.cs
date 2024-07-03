using ERP6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP6.Repositories
{
    public class PriceTypeRep:Repository<PRICE_TYPE>,IPriceTypeRep
    {
        public PriceTypeRep(EEPEF01Context context) : base(context)
        {
        }
    }
}
